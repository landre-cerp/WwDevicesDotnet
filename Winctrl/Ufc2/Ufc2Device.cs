// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

using HidSharp;
using System;

namespace WwDevicesDotNet.Winctrl.Ufc2
{
    /// <summary>
    /// Winctrl CarrierAce UFC 2 (0xBBD0). With its HUD control panel it is one USB device
    /// (0xBBDE) holding two parts, the UFC (D0 BB) and the HUD panel (0E BE). See README.md for the protocol.
    /// </summary>
    public class Ufc2Device : BaseFrontpanelDevice<Control>
    {
        const ushort UfcPrefix = 0xD0BB;
        const ushort HudPrefix = 0x0EBE;

        const byte UfcPanelBacklight = 0x00;
        const byte UfcLcdBacklight = 0x01;
        const byte HudPanelBacklight = 0x01;    // the HUD panel has no index 0

        // Without the HUD panel the report is shorter: the axes sit where its buttons would be.
        const Control FirstHudControl = Control.Button65;

        const byte CmdSetLcds = 0x4C;
        const int GroupLength = 4;

        // Guards _Displayed, and keeps the groups of two display updates from mixing.
        readonly object _WriteLock = new object();

        // What the panel shows. Null when unknown, which makes the next update write everything:
        // the panel keeps its display when the host goes away.
        byte[] _Displayed;

        /// <inheritdoc/>
        public override IFrontpanelCapabilities Capabilities { get; } = new Ufc2Capabilities();

        bool HasHudPanel => DeviceId.UsbProductId == SupportedDevices.WinctrlUfc2HudDevice.UsbProductId;

        /// <inheritdoc/>
        // The longest report the UFC 2 accepts is 14 bytes, and everything sent here is that long.
        protected override int MinimumOutputReportLength => 14;

        public Ufc2Device(HidDevice hidDevice, DeviceIdentifier deviceId)
            : base(hidDevice, deviceId)
        {
        }

        /// <inheritdoc/>
        protected override void SendInitPacket()
        {
            // The UFC needs none.
        }

        /// <inheritdoc/>
        protected override Control? GetControl(int offset, byte flag)
        {
            foreach(Control control in Enum.GetValues(typeof(Control))) {
                var (mapFlag, mapOffset) = ControlMap.InputReport01FlagAndOffset(control);
                if(mapOffset == offset && mapFlag == flag && (HasHudPanel || control < FirstHudControl)) {
                    return control;
                }
            }
            return null;
        }

        /// <inheritdoc/>
        /// <remarks>
        /// <paramref name="panelBacklight"/> drives both the UFC and the HUD panel. The device
        /// has no indicator LEDs, so <paramref name="ledBacklight"/> is ignored.
        /// </remarks>
        public override void SetBrightness(byte panelBacklight, byte lcdBacklight, byte ledBacklight)
        {
            if(!IsConnected) {
                return;
            }

            lock(_WriteLock) {
                SendBrightnessCommand(UfcPrefix, UfcPanelBacklight, panelBacklight);
                SendBrightnessCommand(UfcPrefix, UfcLcdBacklight, lcdBacklight);
                if(HasHudPanel) {
                    SendBrightnessCommand(HudPrefix, HudPanelBacklight, panelBacklight);
                }
            }
        }

        /// <inheritdoc/>
        public override void UpdateDisplay(IFrontpanelState state)
        {
            if(!IsConnected || !(state is Ufc2State ufcState)) {
                return;
            }

            var buffer = SegmentMap.Render(ufcState);
            lock(_WriteLock) {
                var displayed = _Displayed;
                _Displayed = null;      // stays unknown if a write below throws
                for(var offset = 0; offset < buffer.Length; offset += GroupLength) {
                    if(displayed == null || !SameGroup(buffer, displayed, offset)) {
                        SendCommand(BuildGroupCommand(buffer, offset));
                    }
                }
                _Displayed = buffer;
            }
        }

        /// <inheritdoc/>
        /// <remarks>The UFC 2 has no indicator LEDs, so this does nothing.</remarks>
        public override void UpdateLeds(IFrontpanelLeds leds)
        {
        }

        /// <inheritdoc/>
        public override void Reset()
        {
            base.Reset();

            lock(_WriteLock) {
                _Displayed = null;
            }
            UpdateDisplay(new Ufc2State());
        }

        static bool SameGroup(byte[] left, byte[] right, int offset)
        {
            for(var i = offset; i < offset + GroupLength; ++i) {
                if(left[i] != right[i]) {
                    return false;
                }
            }
            return true;
        }

        static byte[] BuildGroupCommand(byte[] buffer, int offset)
        {
            var packet = new byte[14];
            packet[0] = 0x02;
            packet[1] = UfcPrefix >> 8;
            packet[2] = UfcPrefix & 0xFF;
            packet[5] = 0x06;
            packet[6] = CmdSetLcds;
            packet[7] = (byte)(offset / GroupLength);
            Array.Copy(buffer, offset, packet, 8, GroupLength);
            return packet;
        }
    }
}
