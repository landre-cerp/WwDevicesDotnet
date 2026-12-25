// SPDX-FileCopyrightText: 2025 Andrew Whewell
// SPDX-License-Identifier: BSD-3-Clause

using System;
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace WwDevicesDotNet.Winctrl
{
    /// <summary>
    /// Manages the sending of an entire screen buffer to the device.
    /// </summary>
    class ScreenWriter
    {
        private UsbWriter _UsbWriter;
        private DisplayBuffer _DisplayBuffer;
        // Measured on an MCDU: the panel draws about 18.6 screens a second, whatever the number
        // of packets in each. Above that its queue fills up, packets are lost without any write
        // error, and the F2 path can stop drawing until the panel is unplugged.
        private const int _MinimumScreenIntervalMilliseconds = 65;
        private readonly Stopwatch _ScreenTimer = new Stopwatch();
        private readonly byte[] _DisplayPacket = new byte[64];
        private readonly char[] _DisplayCharacterBuffer = new char[1];
        private int _DisplayPacketOffset = 0;

        public Action<DisplayChangingEventArgs> UpdatingDeviceCallback { get; set; }

        public ScreenWriter(UsbWriter usbWriter)
        {
            _UsbWriter = usbWriter;
            _DisplayPacket[0] = 0xF2;
        }

        /// <summary>
        /// Sends a screen buffer to the device.
        /// </summary>
        /// <param name="screen"></param>
        /// <param name="skipDuplicateCheck"></param>
        /// <param name="suppressUpdatingDeviceCallback"></param>
        public void SendScreenToDisplay(
            Screen screen,
            bool skipDuplicateCheck,
            bool suppressUpdatingDeviceCallback
        )
        {
            _UsbWriter.LockForOutput(() => {
                // The buffer is what tells a repeat send from a real change, so it is kept
                // between sends - but the panel can be moved to another grid while it runs,
                // and a buffer of the old size refuses a screen of the new one. Rebuilding it
                // starts the comparison from blank, which is what a resized screen wants
                // anyway: every cell has to be sent again.
                if(_DisplayBuffer == null
                    || _DisplayBuffer.CountRows != screen.Rows.Length
                    || _DisplayBuffer.CountCells != screen.Rows[0].Cells.Length
                ) {
                    _DisplayBuffer = new DisplayBuffer(screen.Rows.Length, screen.Rows[0].Cells.Length);
                }
                var hasChanged = _DisplayBuffer.CopyFrom(screen);
                if(skipDuplicateCheck || hasChanged) {
                    if(UpdatingDeviceCallback != null && !suppressUpdatingDeviceCallback) {
                        var args = new DisplayChangingEventArgs(_DisplayBuffer.Clone());
                        Task.Run(() => UpdatingDeviceCallback?.Invoke(args));
                    }

                    _ScreenTimer.Restart();
                    InitialiseDisplayPacket();
                    for(var rowIdx = 0;rowIdx < _DisplayBuffer.CountRows;++rowIdx) {
                        for(var cellIdx = 0;cellIdx < _DisplayBuffer.CountCells;++cellIdx) {
                            AddCellToDisplayPacket(
                                _DisplayBuffer.Characters[rowIdx, cellIdx],
                                _DisplayBuffer.FontsAndColours[rowIdx, cellIdx],
                                rowIdx == 0 && cellIdx == 0,
                                rowIdx == _DisplayBuffer.CountRows - 1 && cellIdx == _DisplayBuffer.CountCells - 1
                            );
                        }
                    }
                    PadAndSendDisplayPacket();

                    // Counted from the start of the screen, so that this rate is never exceeded,
                    // even when the packets go out quickly or the system timer is precise.
                    long remaining;
                    while((remaining = _MinimumScreenIntervalMilliseconds - _ScreenTimer.ElapsedMilliseconds) > 0) {
                        Thread.Sleep((int)remaining);
                    }
                }
            });
        }

        private void InitialiseDisplayPacket()
        {
            _DisplayPacketOffset = 1;
        }

        private void AddCellToDisplayPacket(
            char character,
            DisplayBufferFontAndColour fontAndColour,
            bool isFirstCell,
            bool isLastCell
        )
        {
            _DisplayCharacterBuffer[0] = character;
            var utf8Bytes = Encoding.UTF8.GetBytes(_DisplayCharacterBuffer);
            AddColourIndexAndBytesToDisplayPacket(
                fontAndColour,
                isFirstCell,
                isLastCell
            );
            for(var chIdx = 0;chIdx < utf8Bytes.Length;++chIdx) {
                AddToDisplayPacketSendWhenFull(utf8Bytes[chIdx]);
            }
        }

        private void AddColourIndexAndBytesToDisplayPacket(
            DisplayBufferFontAndColour fontAndColour,
            bool isFirstCell,
            bool isLastCell
        )
        {
            (var b1, var b2) = fontAndColour.ToWinctrlUsbColourAndFontCode(isFirstCell, isLastCell);
            AddToDisplayPacketSendWhenFull(b1);
            AddToDisplayPacketSendWhenFull(b2);
        }

        private void AddToDisplayPacketSendWhenFull(byte value)
        {
            _DisplayPacket[_DisplayPacketOffset++] = value;
            if(_DisplayPacketOffset == _DisplayPacket.Length) {
                _UsbWriter.SendPacket(_DisplayPacket);
                InitialiseDisplayPacket();
            }
        }

        private void PadAndSendDisplayPacket()
        {
            if(_DisplayPacketOffset > 1) {
                for(var idx = _DisplayPacketOffset;idx < _DisplayPacket.Length;++idx) {
                    _DisplayPacket[idx] = 0;
                }
                _UsbWriter.SendPacket(_DisplayPacket);
                InitialiseDisplayPacket();
            }
        }
    }
}
