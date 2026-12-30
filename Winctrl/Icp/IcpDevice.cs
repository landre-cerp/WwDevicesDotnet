// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

using HidSharp;
using System;
using System.Diagnostics;

namespace WwDevicesDotNet.Winctrl.Icp
{
    /// <summary>
    /// Winctrl ViperAce ICP (0xBF06), the F-16C's Integrated Control Panel with its DED on a
    /// monochrome pixel screen. See README.md for the protocol.
    /// </summary>
    public class IcpDevice : BaseFrontpanelDevice<Control>
    {
        const ushort Prefix = 0x06BF;

        const byte PanelBacklight = 0x00;
        const byte ScreenBacklight = 0x01;

        const byte CmdWriteFramebuffer = 0x02;
        const byte CmdCommit = 0x03;
        const int MessageHeaderLength = 17;
        const int AddressLength = 4;
        const int ReportLength = 64;
        const int ReportHeaderLength = 4;

        // 225 bytes, the longest write DCS Signal Converter has confirmed on the panel.
        // SimAppPro goes up to the whole screen.
        const int MaxRowsPerWrite = 9;

        // Guards the fields below, and keeps the reports of two display updates from mixing.
        readonly object _StreamLock = new object();
        readonly Stopwatch _Uptime = Stopwatch.StartNew();
        byte _SequenceNumber;

        // What the panel shows. Null when unknown, which makes the next update write everything:
        // the panel keeps its screen when the host goes away.
        byte[] _Displayed;

        /// <inheritdoc/>
        public override IFrontpanelCapabilities Capabilities { get; } = new IcpCapabilities();

        public IcpDevice(HidDevice hidDevice, DeviceIdentifier deviceId)
            : base(hidDevice, deviceId)
        {
        }

        /// <inheritdoc/>
        protected override void SendInitPacket()
        {
            // The ICP needs none: it takes the first write as it comes.
        }

        /// <inheritdoc/>
        protected override Control? GetControl(int offset, byte flag)
        {
            foreach(Control control in Enum.GetValues(typeof(Control))) {
                var (mapFlag, mapOffset) = ControlMap.InputReport01FlagAndOffset(control);
                if(mapOffset == offset && mapFlag == flag) {
                    return control;
                }
            }
            return null;
        }

        /// <inheritdoc/>
        /// <remarks>
        /// <paramref name="lcdBacklight"/> lights the DED. The device has no indicator LEDs, so
        /// <paramref name="ledBacklight"/> is ignored.
        /// </remarks>
        public override void SetBrightness(byte panelBacklight, byte lcdBacklight, byte ledBacklight)
        {
            if(!IsConnected) {
                return;
            }

            lock(_StreamLock) {
                SendBrightnessCommand(Prefix, PanelBacklight, panelBacklight);
                SendBrightnessCommand(Prefix, ScreenBacklight, lcdBacklight);
            }
        }

        /// <inheritdoc/>
        public override void UpdateDisplay(IFrontpanelState state)
        {
            if(!IsConnected || !(state is IcpState icpState)) {
                return;
            }

            var framebuffer = DedRenderer.Render(icpState);
            lock(_StreamLock) {
                var displayed = _Displayed;
                _Displayed = null;      // stays unknown if a write below throws
                if(WriteChangedRows(framebuffer, displayed)) {
                    // Nothing shows until the commit.
                    SendMessage(BuildMessage(CmdCommit, 1));
                }
                _Displayed = framebuffer;
            }
        }

        /// <inheritdoc/>
        /// <remarks>The ICP has no indicator LEDs, so this does nothing.</remarks>
        public override void UpdateLeds(IFrontpanelLeds leds)
        {
        }

        /// <inheritdoc/>
        public override void Reset()
        {
            base.Reset();

            lock(_StreamLock) {
                _Displayed = null;
            }
            UpdateDisplay(new IcpState());
        }

        /// <summary>
        /// Sends each run of rows that differ from what the panel shows, all of them if that is
        /// not known. Returns false if there was nothing to send.
        /// </summary>
        bool WriteChangedRows(byte[] framebuffer, byte[] displayed)
        {
            var written = false;
            var row = 0;
            while(row < DedRenderer.RowCount) {
                var first = row;
                while(row < DedRenderer.RowCount
                    && row - first < MaxRowsPerWrite
                    && (displayed == null || !SameRow(framebuffer, displayed, row))
                ) {
                    ++row;
                }

                if(row == first) {
                    ++row;
                } else {
                    WriteRows(framebuffer, first, row - first);
                    written = true;
                }
            }
            return written;
        }

        void WriteRows(byte[] framebuffer, int firstRow, int rowCount)
        {
            var length = rowCount * DedRenderer.BytesPerRow;
            var message = BuildMessage(CmdWriteFramebuffer, AddressLength + length);
            // The address counts pixels, not bytes.
            PutUInt32(message, MessageHeaderLength, (uint)(firstRow * DedRenderer.PixelsPerRow));
            Array.Copy(
                framebuffer, firstRow * DedRenderer.BytesPerRow,
                message, MessageHeaderLength + AddressLength,
                length
            );
            SendMessage(message);
        }

        /// <summary>
        /// Builds a message with its data left at zero: unit ID, command, timestamp, length, data.
        /// </summary>
        byte[] BuildMessage(byte command, int dataLength)
        {
            var message = new byte[MessageHeaderLength + dataLength];
            message[0] = Prefix >> 8;
            message[1] = Prefix & 0xFF;
            message[4] = command;
            message[5] = 0x01;
            PutUInt32(message, 8, (uint)_Uptime.ElapsedMilliseconds);
            PutUInt32(message, 13, (uint)dataLength);
            return message;
        }

        /// <summary>
        /// Splits a message over as many F0 reports as it takes.
        /// </summary>
        void SendMessage(byte[] message)
        {
            const int maxChunkLength = ReportLength - ReportHeaderLength;
            for(var offset = 0; offset < message.Length; offset += maxChunkLength) {
                var chunkLength = Math.Min(maxChunkLength, message.Length - offset);
                var packet = new byte[ReportLength];
                packet[0] = 0xF0;
                // One byte, back to 0 after 255. Carrying into packet[1] would end up making the
                // report start with F0 02, which freezes the RMP32 and the AGP32.
                packet[2] = unchecked(++_SequenceNumber);
                packet[3] = (byte)chunkLength;
                Array.Copy(message, offset, packet, ReportHeaderLength, chunkLength);
                SendCommand(packet);
            }
        }

        static bool SameRow(byte[] left, byte[] right, int row)
        {
            var start = row * DedRenderer.BytesPerRow;
            for(var i = start; i < start + DedRenderer.BytesPerRow; ++i) {
                if(left[i] != right[i]) {
                    return false;
                }
            }
            return true;
        }

        static void PutUInt32(byte[] buffer, int offset, uint value)
        {
            buffer[offset] = (byte)value;
            buffer[offset + 1] = (byte)(value >> 8);
            buffer[offset + 2] = (byte)(value >> 16);
            buffer[offset + 3] = (byte)(value >> 24);
        }
    }
}
