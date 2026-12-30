// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HidSharp;

namespace WwDevicesDotNet.Winctrl
{
    /// <summary>
    /// Base class for Winctrl frontpanel devices (FCU, EFIS, PAP-3, etc.).
    /// Handles common HID communication, input loop, and event infrastructure.
    /// </summary>
    /// <typeparam name="TControl">The control enum type for this device.</typeparam>
    public abstract class BaseFrontpanelDevice<TControl> : IFrontpanel
        where TControl : struct, Enum
    {
        protected HidDevice _HidDevice;
        protected HidStream _HidStream;
        protected bool _Disposed;
        protected CancellationTokenSource _InputLoopCancellationTokenSource;
        protected Task _InputLoopTask;
        protected readonly byte[] _LastInputReport = new byte[25];

        const int _LegacyLeftAmbientLightSensorOffset = 17;
        const int _LegacyRightAmbientLightSensorOffset = 19;
        const int _AxisLeftAmbientLightSensorOffset = 16;
        const int _AxisRightAmbientLightSensorOffset = 18;
        const int _AxisOutputSwitchMarkerOffset = 20;
        const byte _AxisOutputSwitchMarkerLow = 0xFE;
        const byte _AxisOutputSwitchMarkerHigh = 0xFF;

        /// <inheritdoc/>
        public DeviceIdentifier DeviceId { get; }

        /// <inheritdoc/>
        public bool IsConnected => _HidStream != null;

        /// <inheritdoc/>
        public abstract IFrontpanelCapabilities Capabilities { get; }

        /// <inheritdoc/>
        public event EventHandler<FrontpanelEventArgs> ControlActivated;

        /// <inheritdoc/>
        public event EventHandler<FrontpanelEventArgs> ControlDeactivated;

        /// <inheritdoc/>
        public event EventHandler Disconnected;

        /// <inheritdoc/>
        public event EventHandler<FrontpanelInputReportEventArgs> InputReportReceived;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseFrontpanelDevice{TControl}"/> class.
        /// </summary>
        /// <param name="hidDevice">The HID device to communicate with.</param>
        /// <param name="deviceId">The device identifier.</param>
        protected BaseFrontpanelDevice(HidDevice hidDevice, DeviceIdentifier deviceId)
        {
            _HidDevice = hidDevice;
            DeviceId = deviceId;
        }

        /// <summary>
        /// The shortest output report, in bytes, that the device has to accept.
        /// </summary>
        protected virtual int MinimumOutputReportLength => 64;

        /// <summary>
        /// Initializes the device connection and starts reading input.
        /// </summary>
        public void Initialise()
        {
            var maxOutputReportLength = _HidDevice.GetMaxOutputReportLength();
            if(maxOutputReportLength < MinimumOutputReportLength) {
                throw new WwDeviceException(
                    $"HID device {_HidDevice} reported an invalid max output report length of {maxOutputReportLength}"
                );
            }

            if(!_HidDevice.TryOpen(out _HidStream)) {
                throw new WwDeviceException($"Could not open a stream to {_HidDevice}");
            }

            SendInitPacket();

            DeviceList.Local.Changed += HidSharpDeviceList_Changed;

            _InputLoopCancellationTokenSource = new CancellationTokenSource();
            _InputLoopTask = Task.Run(() => RunInputLoop(_InputLoopCancellationTokenSource.Token));
        }

        /// <summary>
        /// Sends device-specific initialization packet(s).
        /// </summary>
        protected abstract void SendInitPacket();

        /// <summary>
        /// Gets the control enum value for the given input report offset and flag.
        /// </summary>
        /// <param name="offset">The byte offset in the input report.</param>
        /// <param name="flag">The bit flag within the byte.</param>
        /// <returns>The control enum value, or null if no control matches.</returns>
        protected abstract TControl? GetControl(int offset, byte flag);

        /// <inheritdoc/>
        public abstract void UpdateDisplay(IFrontpanelState state);

        /// <inheritdoc/>
        public abstract void UpdateLeds(IFrontpanelLeds leds);

        /// <inheritdoc/>
        public abstract void SetBrightness(byte panelBacklight, byte lcdBacklight, byte ledBacklight);

        /// <inheritdoc/>
        /// <remarks>
        /// The default implementation restores full brightness. Devices with
        /// displays or LEDs override this to also blank them.
        /// </remarks>
        public virtual void Reset()
        {
            SetBrightness(255, 255, 255);
        }

        /// <summary>
        /// Sends a command to the device.
        /// </summary>
        /// <param name="data">The data to send.</param>
        protected void SendCommand(byte[] data)
        {
            if(!IsConnected)
                throw new InvalidOperationException("Device is not connected.");

            _HidStream.Write(data);
        }

        /// <summary>
        /// Sends a brightness command to the device.
        /// </summary>
        /// <param name="prefix">The device-specific command prefix.</param>
        /// <param name="variableType">The brightness variable type.</param>
        /// <param name="value">The brightness value (0-255).</param>
        protected void SendBrightnessCommand(ushort prefix, byte variableType, byte value)
        {
            var packet = new byte[14];
            packet[0] = 0x02;
            packet[1] = (byte)((prefix >> 8) & 0xFF);
            packet[2] = (byte)(prefix & 0xFF);
            packet[3] = 0x00;
            packet[4] = 0x00;
            packet[5] = 0x03;
            packet[6] = 0x49;
            packet[7] = variableType;
            packet[8] = value;

            SendCommand(packet);
        }

        /// <summary>
        /// Runs the input loop on a background thread.
        /// </summary>
        /// <param name="cancellationToken">Cancellation token to stop the loop.</param>
        protected virtual void RunInputLoop(CancellationToken cancellationToken)
        {
            var readBuffer = new byte[25];
            _HidStream.ReadTimeout = 1000;

            while(!cancellationToken.IsCancellationRequested) {
                var stream = _HidStream;
                if(stream == null) {
                    break;
                }

                int bytesRead;
                try {
                    if(!stream.CanRead) {
                        break;
                    }
                    bytesRead = stream.Read(readBuffer, 0, readBuffer.Length);
                } catch(TimeoutException) {
                    // Expected when no data available - Read() blocks until data or timeout
                    continue;
                } catch(ObjectDisposedException) {
                    break;
                } catch(System.IO.IOException) {
                    break;
                }

                if(bytesRead > 0 && readBuffer[0] == 0x01) {
                    var reportData = new byte[bytesRead];
                    Array.Copy(readBuffer, reportData, bytesRead);

                    // Only the read above tells a dead device. Whatever is thrown from here on
                    // comes from the application's handlers (or a subclass raising its own
                    // events), and must not stop the panel reporting input - an IOException
                    // thrown by a handler that writes to another device included.
                    RaiseSafely(() => InputReportReceived?.Invoke(this, new FrontpanelInputReportEventArgs(reportData)));
                    RaiseSafely(() => ProcessReport(reportData, bytesRead));
                }
            }
        }

        /// <inheritdoc/>
        public event EventHandler<InputHandlerFailedEventArgs> InputHandlerFailed;

        /// <summary>
        /// Runs an event raise on the input thread, reporting an exception through
        /// <see cref="InputHandlerFailed"/> instead of letting it end the input loop.
        /// </summary>
        /// <param name="raise"></param>
        protected void RaiseSafely(Action raise)
        {
            try {
                raise();
            } catch(Exception ex) {
                try {
                    InputHandlerFailed?.Invoke(this, new InputHandlerFailedEventArgs(ex));
                } catch {
                    // The error handler failed too. There is nobody left to tell.
                }
            }
        }

        /// <summary>
        /// Processes an input report from the device.
        /// </summary>
        /// <param name="data">The report data.</param>
        /// <param name="length">The length of the data.</param>
        protected virtual void ProcessReport(byte[] data, int length)
        {
            // Some panels (RMP32) send 24-byte reports, others 25.
            if(length < 13)
                return;

            for(var i = 1; i < 13; i++) {
                var currentByte = data[i];
                var lastByte = _LastInputReport[i];
                
                if(currentByte != lastByte) {
                    var changed = (byte)(currentByte ^ lastByte);
                    
                    for(byte bit = 0; bit < 8; bit++) {
                        var mask = (byte)(1 << bit);
                        if((changed & mask) != 0) {
                            var pressed = (currentByte & mask) != 0;
                            var control = GetControl(i, mask);
                            
                            if(control.HasValue) {
                                // Raised one at a time, so that a handler failing on one
                                // control neither hides the others in the same report nor
                                // keeps the report below from being recorded (which would
                                // raise the same changes again on the next one).
                                var controlId = control.Value.ToString();
                                if(pressed) {
                                    RaiseSafely(() => ControlActivated?.Invoke(this, new FrontpanelEventArgs(controlId, data)));
                                } else {
                                    RaiseSafely(() => ControlDeactivated?.Invoke(this, new FrontpanelEventArgs(controlId, data)));
                                }
                            }
                        }
                    }
                }
            }

            Array.Copy(data, _LastInputReport, length);
        }

        protected bool TryReadAmbientLightSensors(byte[] data, int length, out ushort leftSensor, out ushort rightSensor)
        {
            leftSensor = 0;
            rightSensor = 0;

            if(length <= _LegacyRightAmbientLightSensorOffset + 1) {
                return false;
            }

            var useAxisOffsets = length > _AxisOutputSwitchMarkerOffset + 1
                && data[_AxisOutputSwitchMarkerOffset] == _AxisOutputSwitchMarkerLow
                && data[_AxisOutputSwitchMarkerOffset + 1] == _AxisOutputSwitchMarkerHigh;

            var leftOffset = useAxisOffsets ? _AxisLeftAmbientLightSensorOffset : _LegacyLeftAmbientLightSensorOffset;
            var rightOffset = useAxisOffsets ? _AxisRightAmbientLightSensorOffset : _LegacyRightAmbientLightSensorOffset;

            leftSensor = ReadSensorValue(data, leftOffset);
            rightSensor = ReadSensorValue(data, rightOffset);
            return true;
        }

        ushort ReadSensorValue(byte[] data, int offset)
        {
            return (ushort)(data[offset] | (data[offset + 1] << 8));
        }

        /// <summary>
        /// Handles device list changes to detect disconnection.
        /// </summary>
        void HidSharpDeviceList_Changed(object sender, DeviceListChangedEventArgs e)
        {
            if(_HidDevice != null) {
                var devicePresent = DeviceList.Local
                    .GetHidDevices()
                    .Any(device => device.DevicePath == _HidDevice.DevicePath);
                
                if(!devicePresent) {
                    OnDisconnected();
                }
            }
        }

        /// <summary>
        /// Raises the Disconnected event.
        /// </summary>
        protected virtual void OnDisconnected()
        {
            Disconnected?.Invoke(this, EventArgs.Empty);
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            if(_Disposed)
                return;

            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Disposes resources used by this device.
        /// </summary>
        /// <param name="disposing">True if disposing managed resources.</param>
        protected virtual void Dispose(bool disposing)
        {
            if(disposing) {
                DeviceList.Local.Changed -= HidSharpDeviceList_Changed;

                _InputLoopCancellationTokenSource?.Cancel();
                // Disposed from one of its own input handlers, the loop is the caller: waiting
                // for it would only stall that handler for the whole timeout. The cancellation
                // above ends it once the handler returns.
                var inputLoop = _InputLoopTask;
                if(inputLoop != null && Task.CurrentId != inputLoop.Id) {
                    inputLoop.Wait(5000);
                }
                _InputLoopTask = null;

                var hidStream = _HidStream;
                _HidStream = null;
                try {
                    hidStream?.Dispose();
                } catch {
                    ;
                }

                _HidDevice = null;
            }

            _Disposed = true;
        }
    }
}
