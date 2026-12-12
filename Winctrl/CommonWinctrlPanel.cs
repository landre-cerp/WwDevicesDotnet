// SPDX-FileCopyrightText: 2025 Andrew Whewell
// SPDX-License-Identifier: BSD-3-Clause

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HidSharp;

namespace WwDevicesDotNet.Winctrl
{
    /// <summary>
    /// Code that all Winctrl panels have in common.
    /// </summary>

    abstract class CommonWinctrlPanel : IDisposable, ICdu

    {
        protected abstract byte CommandPrefix { get; }
        // One of the differences between panels seems to be that the first byte of the
        // XXBB commands differs between each device. That sequence is 4 characters in
        // string commands, so a two character name that holds the correct XXBB sequence
        // for the device will be 4 characters long when surrounded by the {} inline
        // string substitution characters, and not make the packets look squiggly when
        // written as hex strings. Hence why the name is particularly terse.
        protected string CP { get; }

        protected abstract Dictionary<Led, byte> LedIndicatorCodeMap { get; }

        protected abstract Func<Key, (int Flag, int Offset)> KeyToFlagOffsetCallback { get; }

        /// <summary>
        /// The character grid this panel starts on. Override to give a panel a different
        /// default - the device is told the size during initialisation and lays screen
        /// data out accordingly, and <see cref="SetScreenSize"/> can change it later.
        /// </summary>
        protected virtual (int Lines, int Columns) ScreenSize => (Metrics.Lines, Metrics.Columns);

        /// <inheritdoc/>
        public (int Lines, int Columns) DefaultScreenSize => ScreenSize;

        protected Screen _EmptyScreen;
        protected HidDevice _HidDevice;
        protected HidStream _HidStream;
        protected UsbWriter _UsbWriter;
        protected ScreenWriter _ScreenWriter;
        protected IlluminationWriter _IlluminationWriter;
        private FontWriter _FontWriter;
        private PaletteWriter _PaletteWriter;
        private KeyboardReader _KeyboardReader;
        private CancellationTokenSource _InputLoopCancellationTokenSource;
        private Task _InputLoopTask;

        /// <inheritdoc/>
        public DeviceIdentifier DeviceId { get; }

        /// <inheritdoc/>
        public Screen Screen { get; private set; }

        /// <inheritdoc/>
        public Leds Leds { get; }

        /// <inheritdoc/>
        public IReadOnlyList<Led> SupportedLeds { get; }

        /// <inheritdoc/>
        public IReadOnlyList<Key> SupportedKeys { get; }

        /// <inheritdoc/>
        public Palette Palette { get; }

        /// <inheritdoc/>
        public int XOffset { get; set; }

        /// <inheritdoc/>
        public int YOffset { get; set; }

        /// <inheritdoc/>
        public Compositor Output { get; private set; }

        private int _DisplayBrightnessPercent = 100;
        /// <inheritdoc/>
        public int DisplayBrightnessPercent
        {
            get => _DisplayBrightnessPercent;
            set {
                var normalised = Percent.Clamp(value);
                if(normalised != DisplayBrightnessPercent) {
                    _DisplayBrightnessPercent = normalised;
                    _IlluminationWriter?.SendDisplayBrightnessPercent(_DisplayBrightnessPercent);
                }
            }
        }

        private int _BacklightBrightnessPercent = 0;
        public int BacklightBrightnessPercent
        {
            get => _BacklightBrightnessPercent;
            set {
                var normalised = Percent.Clamp(value);
                if(normalised != BacklightBrightnessPercent) {
                    _BacklightBrightnessPercent = normalised;
                    // Null once disposed: a render tick still in flight must not throw here.
                    _IlluminationWriter?.SendBacklightPercent(_BacklightBrightnessPercent);
                }
            }
        }

        private int _LedBrightnessPercent = 100;
        /// <inheritdoc/>
        public int LedBrightnessPercent
        {
            get => _LedBrightnessPercent;
            set {
                var normalised = Percent.Clamp(value);
                if(normalised != LedBrightnessPercent) {
                    _LedBrightnessPercent = normalised;
                    _IlluminationWriter?.SendLedBrightnessPercent(_LedBrightnessPercent);
                }
            }
        }

        /// <inheritdoc/>
        public AutoBrightnessSettings AutoBrightness { get; } = new AutoBrightnessSettings();

        /// <inheritdoc/>
        public int GlyphPixelWidth => _FontWriter?.GlyphPixelWidth ?? 0;

        /// <inheritdoc/>
        public int GlyphPixelHeight => _FontWriter?.GlyphPixelHeight ?? 0;

        /// <inheritdoc/>
        public virtual int MaxGlyphHeight => 32;

        /// <inheritdoc/>
        public bool HasAmbientLightSensor => true;

        /// <inheritdoc/>
        public int LeftAmbientLightNative { get; private set; }

        /// <inheritdoc/>
        public int RightAmbientLightNative { get; private set; }

        /// <inheritdoc/>
        public int AmbientLightPercent { get; private set; }

        /// <inheritdoc/>
        public event EventHandler LeftAmbientLightChanged;

        protected virtual void OnLeftAmbientLightChanged() => LeftAmbientLightChanged?.Invoke(this, EventArgs.Empty);

        /// <inheritdoc/>
        public event EventHandler RightAmbientLightChanged;

        protected virtual void OnRightAmbientLightChanged() => RightAmbientLightChanged?.Invoke(this, EventArgs.Empty);

        /// <inheritdoc/>
        public event EventHandler AmbientLightChanged;

        protected virtual void OnAmbientLightChanged() => AmbientLightChanged?.Invoke(this, EventArgs.Empty);

        public event EventHandler<KeyEventArgs> KeyDown;

        /// <summary>
        /// Raises <see cref="KeyDown"/>. Doesn't bother creating args unless something is listening.
        /// </summary>
        /// <param name="createArgs"></param>
        protected virtual void OnKeyDown(Func<KeyEventArgs> createArgs)
        {
            if(KeyDown != null) {
                KeyDown?.Invoke(this, createArgs());
            }
        }

        /// <inheritdoc/>
        public event EventHandler<KeyEventArgs> KeyUp;

        /// <summary>
        /// Raises <see cref="KeyUp"/>. Doesn't bother creating args unless something is listening.
        /// </summary>
        /// <param name="createArgs"></param>
        protected virtual void OnKeyUp(Func<KeyEventArgs> createArgs)
        {
            if(KeyUp != null) {
                KeyUp?.Invoke(this, createArgs());
            }
        }

        /// <inheritdoc/>
        public event EventHandler<DisplayChangingEventArgs> DisplayChanging;

        /// <summary>
        /// Raises <see cref="DisplayChanging"/>.
        /// </summary>
        /// <param name="args"></param>
        protected virtual void OnDisplayChanging(DisplayChangingEventArgs args) => DisplayChanging?.Invoke(this, args);

        /// <inheritdoc/>
        public event EventHandler<PaletteChangingEventArgs> PaletteChanging;

        /// <summary>
        /// Raises <see cref="PaletteChanging"/>.
        /// </summary>
        /// <param name="args"></param>
        protected virtual void OnPaletteChanging(PaletteChangingEventArgs args) => PaletteChanging?.Invoke(this, args);

        /// <inheritdoc/>
        public event EventHandler<FontChangingEventArgs> FontChanging;

        /// <summary>
        /// Raises <see cref="FontChanging"/>.
        /// </summary>
        /// <param name="args"></param>
        protected virtual void OnFontChanging(FontChangingEventArgs args) => FontChanging?.Invoke(this, args);

        public event EventHandler Disconnected;

        protected virtual void OnDisconnected() => Disconnected?.Invoke(this, EventArgs.Empty);

        public CommonWinctrlPanel(HidDevice hidDevice, DeviceIdentifier deviceId)
        {
            CP = $"{CommandPrefix:x2}bb";
            _HidDevice = hidDevice;
            DeviceId = deviceId;
            Leds = new Leds();
            SupportedLeds = LedIndicatorCodeMap.Select(r => r.Key).ToArray();
            Screen = new Screen(ScreenSize.Lines, ScreenSize.Columns);
            _EmptyScreen = new Screen(ScreenSize.Lines, ScreenSize.Columns);
            Output = new Compositor(Screen);
            Palette = new Palette();
            HidSharp.DeviceList.Local.Changed += HidSharpDeviceList_Changed;

            SupportedKeys = Enum.GetValues(typeof(Key))
                .OfType<Key>()
                .Where(key => IsKeySupported(key))
                .ToArray();
        }

        /// <inheritdoc/>
public void SetScreenSize(int lines, int columns)
{
    if(lines == Screen.LineCount && columns == Screen.ColumnCount) {
        return;
    }

    var writer = _UsbWriter;
    if(writer != null) {
        writer.LockForOutput(() => {
            Screen = new Screen(lines, columns);
            _EmptyScreen = new Screen(lines, columns);
            Output = new Compositor(Screen);

            // The grid origin moves with the column count, so cells the old grid
            // painted can sit where the new one has nothing to draw over them.
            ClearFramebuffer();
            InitialiseFormatTable();
        });
    } else {
        Screen = new Screen(lines, columns);
        _EmptyScreen = new Screen(lines, columns);
        Output = new Compositor(Screen);
    }
}

        /// <inheritdoc/>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if(disposing) {
                HidSharp.DeviceList.Local.Changed -= HidSharpDeviceList_Changed;

                _InputLoopCancellationTokenSource?.Cancel();
                // Disposed from one of its own key handlers, the loop is the caller: waiting
                // for it would only stall that handler for the whole timeout.
                var inputLoop = _InputLoopTask;
                if(inputLoop != null && Task.CurrentId != inputLoop.Id) {
                    inputLoop.Wait(5000);
                }
                _InputLoopTask = null;
                _KeyboardReader = null;

                _UsbWriter = null;
                _ScreenWriter = null;
                _IlluminationWriter = null;
                _FontWriter = null;
                _PaletteWriter = null;

                var hidStream = _HidStream;
                _HidStream = null;
                try {
                    hidStream?.Dispose();
                } catch {
                    ;
                }
            }
        }

        public void Initialise()
        {
            var maxOutputReportLength = _HidDevice.GetMaxOutputReportLength();
            if(maxOutputReportLength < 64) {
                throw new WwDeviceException(
                    $"HID device {_HidDevice} reported an invalid max output report length of {maxOutputReportLength}"
                );
            }
            if(!_HidDevice.TryOpen(out _HidStream)) {
                throw new WwDeviceException($"Could not open a stream to {_HidDevice}");
            }
            _UsbWriter = new UsbWriter(_HidStream);

            _KeyboardReader = new KeyboardReader(
                _HidStream,
                KeyToFlagOffsetCallback,
                ProcessKeyboardEvent,
                ProcessAmbientLightChange
            );

            _ScreenWriter = new ScreenWriter(_UsbWriter) {
                UpdatingDeviceCallback = args => OnDisplayChanging(args),
            };
            _IlluminationWriter = new IlluminationWriter(
                _UsbWriter,
                CommandPrefix,
                LedIndicatorCodeMap
            );
            _FontWriter = new FontWriter(_UsbWriter) {
                UpdatingDeviceCallback = args => OnFontChanging(args),
            };
            _PaletteWriter = new PaletteWriter(_UsbWriter, CP) {
                UpdatingDeviceCallback = args => OnPaletteChanging(args),
            };

            _InputLoopCancellationTokenSource = new CancellationTokenSource();
            _InputLoopTask = Task.Run(() => _KeyboardReader.RunInputLoop(
                _InputLoopCancellationTokenSource.Token
            ));

            PanelSpecificInitialisation();

            InitialiseFormatTable();
            RefreshLeds();
            RefreshBrightnesses();
        }

        protected virtual void PanelSpecificInitialisation()
        {
        }

        private const int StructuredFunctionClearFeatureInfo = 0x11E;
        private const int StructuredFunctionSetScreenInfo = 0x118;
        private const int StructuredFunctionSetFeatureInfo = 0x119;
        private const int StructuredFunctionSetCompositeIndexBytes = 0x11A;
        private const int StructuredFunctionBuildFormatTable = 0x11C;

        private const int StructuredFunctionRefreshLcd = 0x103;
        private const int StructuredFunctionFillRect = 0x110;
        private const int StructuredFunctionSetTextColour = 0x112;
        private const int StructuredFunctionSetBackColour = 0x113;

        private static readonly byte[] _StructuredTimestamp = { 0x5F, 0x63, 0x31, 0x00 };

        /// <summary>
        /// The addressable framebuffer behind the character grid. Screen refreshes only
        /// repaint the grid, so anything outside it has to be cleared separately.
        /// </summary>
        protected virtual (int Width, int Height) FramebufferSize => (640, 480);

        private static readonly string[] _FeatureDeclarations = {
            "0100050000000200000000000000", "0100060000000300000000000000",
            "0200000000ff0400000000000000", "020000a5ffff0500000000000000",
            "0200ffffffff0600000000000000", "0200ffff00ff0700000000000000",
            "02003dff00ff0800000000000000", "0200ff63ffff0900000000000000",
            "02000000ffff0a00000000000000", "020000ffffff0b00000000000000",
            "0200425c61ff0c00000000000000", "0200777777ff0d00000000000000",
            "02005e7379ff0e00000000000000", "0300000000ff0f00000000000000",
            "030000a5ffff1000000000000000", "0300ffffffff1100000000000000",
            "0300ffff00ff1200000000000000", "03003dff00ff1300000000000000",
            "0300ff63ffff1400000000000000", "03000000ffff1500000000000000",
            "030000ffffff1600000000000000", "0300425c61ff1700000000000000",
            "0300777777ff1800000000000000", "03005e7379ff1900000000000000",
            "0400000000001a00000000000000", "0400010000001b00000000000000",
            "0400020000001c00000000000000",
        };

        /// <summary>
        /// Builds one structured sub-command for report 0xF0.
        /// </summary>
        /// <param name="functionId"></param>
        /// <param name="data"></param>
        private byte[] StructuredCommand(int functionId, byte[] data = null)
        {
            data = data ?? Array.Empty<byte>();
            var result = new byte[17 + data.Length];
            result[0] = CommandPrefix;
            result[1] = 0xBB;
            BitConverter.GetBytes(functionId).CopyTo(result, 4);
            _StructuredTimestamp.CopyTo(result, 8);
            BitConverter.GetBytes(data.Length).CopyTo(result, 13);
            data.CopyTo(result, 17);
            return result;
        }

        /// <summary>
        /// Splits a stream of structured sub-commands into 64 byte 0xF0 reports. A
        /// sub-command may straddle a packet boundary, the device reassembles the stream.
        /// </summary>
        /// <param name="stream"></param>
        private void SendStructuredCommands(IEnumerable<byte> stream)
        {
            var bytes = stream.ToArray();
            const int maxChunk = 56;
            var sequence = 1;
            for(var offset = 0;offset < bytes.Length;offset += maxChunk) {
                var length = Math.Min(maxChunk, bytes.Length - offset);
                var packet = new byte[64];
                packet[0] = 0xF0;
                packet[2] = (byte)sequence++;
                packet[3] = (byte)length;
                Array.Copy(bytes, offset, packet, 4, length);
                _UsbWriter.SendPacket(packet);
            }
        }

        /// <summary>
        /// The step the device advances by between characters. Once a font has been sent
        /// this is what it actually advances by, so that the grid origin declared here and
        /// the one the font upload carries cannot disagree; before then it is the step the
        /// fonts this library ships all use.
        /// </summary>
        protected virtual int CellAdvancePixels => GlyphPixelWidth > 0 ? GlyphPixelWidth : 23;

        /// <summary>
        /// The grid the device is told to lay screen data out on. Sent during
        /// initialisation, and taken from <see cref="Screen"/> so that a panel driven
        /// with a non-default screen size gets the matching declaration.
        /// </summary>
        protected virtual (int X, int Y) ScreenOrigin =>
            (Metrics.TextOriginX(CellAdvancePixels, Screen.ColumnCount), 0x18);

        /// <inheritdoc/>
        public void ClearFramebuffer()
        {
            var black = new byte[] { 0xFF, 0x00, 0x00, 0x00 };
            var size = FramebufferSize;
            var rectangle = new List<byte>();
            rectangle.AddRange(BitConverter.GetBytes((ushort)0));
            rectangle.AddRange(BitConverter.GetBytes((ushort)0));
            rectangle.AddRange(BitConverter.GetBytes((ushort)size.Width));
            rectangle.AddRange(BitConverter.GetBytes((ushort)size.Height));

            var stream = new List<byte>();
            stream.AddRange(StructuredCommand(StructuredFunctionSetTextColour, black));
            stream.AddRange(StructuredCommand(StructuredFunctionSetBackColour, black));
            stream.AddRange(StructuredCommand(StructuredFunctionFillRect, rectangle.ToArray()));
            stream.AddRange(StructuredCommand(StructuredFunctionRefreshLcd));

            _UsbWriter?.LockForOutput(() => SendStructuredCommands(stream));
        }

        protected void InitialiseFormatTable()
        {
            var stream = new List<byte>();
            stream.AddRange(StructuredCommand(StructuredFunctionClearFeatureInfo));

            var origin = ScreenOrigin;
            var screenInfo = new List<byte>();
            screenInfo.AddRange(BitConverter.GetBytes((ushort)origin.X));
            screenInfo.AddRange(BitConverter.GetBytes((ushort)origin.Y));
            screenInfo.AddRange(BitConverter.GetBytes((ushort)Screen.LineCount));
            screenInfo.AddRange(BitConverter.GetBytes((ushort)Screen.ColumnCount));
            stream.AddRange(StructuredCommand(StructuredFunctionSetScreenInfo, screenInfo.ToArray()));

            foreach(var declaration in _FeatureDeclarations) {
                stream.AddRange(StructuredCommand(StructuredFunctionSetFeatureInfo, declaration.ToByteArray()));
            }

            stream.AddRange(StructuredCommand(StructuredFunctionSetCompositeIndexBytes, new byte[] { 2 }));
            stream.AddRange(StructuredCommand(StructuredFunctionBuildFormatTable));

            _UsbWriter?.LockForOutput(() => SendStructuredCommands(stream));
        }

        /// <inheritdoc/>
        public event EventHandler<InputHandlerFailedEventArgs> InputHandlerFailed;

        /// <summary>
        /// Runs an event raise on the input thread, reporting an exception through
        /// <see cref="InputHandlerFailed"/> instead of letting it end the report being
        /// processed - which used to drop every other key in it, silently.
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

        protected virtual void ProcessKeyboardEvent(Key key, bool pressed)
        {
            if(pressed) {
                RaiseSafely(() => OnKeyDown(() => new KeyEventArgs(key, pressed)));
            } else {
                RaiseSafely(() => OnKeyUp(() => new KeyEventArgs(key, pressed)));
            }
        }

        protected virtual void ProcessAmbientLightChange(UInt16 leftSensor, UInt16 rightSensor)
        {
            var left = LeftAmbientLightNative;
            var right = RightAmbientLightNative;
            var avg = AmbientLightPercent;

            LeftAmbientLightNative = leftSensor;
            RightAmbientLightNative = rightSensor;
            var mul = ((double)LeftAmbientLightNative + (double)RightAmbientLightNative) / 2.0;
            mul /= 0xfff;
            AmbientLightPercent = (int)(100.0 * mul);

            ApplyAutoBrightness();

            if(left != LeftAmbientLightNative) {
                RaiseSafely(OnLeftAmbientLightChanged);
            }
            if(right != RightAmbientLightNative) {
                RaiseSafely(OnRightAmbientLightChanged);
            }
            if(avg != AmbientLightPercent) {
                RaiseSafely(OnAmbientLightChanged);
            }
        }

        /// <inheritdoc/>
        public void RefreshDisplay(bool skipDuplicateCheck = false)
        {
            _ScreenWriter?.SendScreenToDisplay(
                Screen,
                skipDuplicateCheck,
                suppressUpdatingDeviceCallback: DisplayChanging == null
            );
        }

        /// <inheritdoc/>
        public void RefreshBrightnesses()
        {
            _IlluminationWriter?.SendBacklightPercent(BacklightBrightnessPercent);
            _IlluminationWriter?.SendDisplayBrightnessPercent(DisplayBrightnessPercent);
            _IlluminationWriter?.SendLedBrightnessPercent(LedBrightnessPercent);
        }

        /// <inheritdoc/>
        public void ApplyAutoBrightness()
        {
            if(AutoBrightness.Enabled) {
                BacklightBrightnessPercent = AutoBrightness
                    .KeyboardBacklight
                    .BrightnessForAmbientPercent(AmbientLightPercent);
                DisplayBrightnessPercent = AutoBrightness
                    .DisplayBacklight
                    .BrightnessForAmbientPercent(AmbientLightPercent);
                LedBrightnessPercent = AutoBrightness
                    .LedIntensity
                    .IntensityForAmbientPercent(AmbientLightPercent);
            }
        }

        /// <inheritdoc/>
        public void RefreshLeds(bool skipDuplicateCheck = false)
        {
            _IlluminationWriter?.ApplyLeds(Leds, skipDuplicateCheck);
        }

        /// <inheritdoc/>
        public void UseFont(McduFontFile fontFileContent, bool useFullWidth, bool skipDuplicateCheck = true)
        {
            _UsbWriter?.LockForOutput(() => {
                var fontUploaded = _FontWriter.SendFont(
                    fontFileContent,
                    CP,
                    useFullWidth,
                    () => {
                        _ScreenWriter.SendScreenToDisplay(
                            _EmptyScreen,
                            skipDuplicateCheck: false,
                            suppressUpdatingDeviceCallback: DisplayChanging == null
                        );
                    },
                    DisplayBrightnessPercent,
                    XOffset,
                    YOffset,
                    Screen.ColumnCount,
                    skipDuplicateCheck,
                    suppressUpdatingDeviceCallback: FontChanging == null
                );
                if(fontUploaded) {
                    // The packet map carries a setScreenInfo of its own, and the grid in it is
                    // part of the capture: the x and y are substituted but the 14 rows and 24
                    // columns are literal bytes. Uploading a font therefore puts the device
                    // back on a 24 column grid, and the cell stream then wraps a column early -
                    // each row pushing its last character onto the next one. Harmless while
                    // every panel ran 24; not once one of them does not. Re-declare the grid
                    // before the refresh below paints on it.
                    InitialiseFormatTable();

                    // As of time of writing the packet map includes a pile of {CP}...1901 commands to
                    // set the colours to Winctrl's defaults. If I remove this then the font goes weird.
                    // So for now I'm just resending the colour palette to override the colours that the
                    // font set up. This will need refining at some point once I understand the meaning
                    // of the {CP}s being sent at the end of the font setup.
                    // TODO: Try to remove colour setup from font upload.
                    //
                    // One advantage of resending the palette is that we also refresh the display, which
                    // we need to do anyway. If SendPalette() is removed in the future then you will have
                    // to replace it with RefreshDisplay.
                    _PaletteWriter.ReestablishPaletteAndRefreshDisplay(_ScreenWriter, Screen);
                }
            });
        }

        /// <inheritdoc/>
        public void RefreshPalette(
            bool skipDuplicateCheck = false,
            bool forceDisplayRefresh = true
        )
        {
            _PaletteWriter?.SendPalette(
                Palette?.ToWinctrlOrdinalColours(),
                _ScreenWriter,
                Screen,
                skipDuplicateCheck,
                forceDisplayRefresh,
                suppressUpdatingDeviceCallback: PaletteChanging == null
            );
        }

        /// <inheritdoc/>
        public void Cleanup(
            int ledBrightnessPercent = 0,
            int displayBrightnessPercent = 0,
            int backlightBrightnessPercent = 0
        )
        {
            ClearFramebuffer();
            Screen.Clear();
            Leds.TurnAllOn(false);
            _IlluminationWriter?.SendLedBrightnessPercent(ledBrightnessPercent);
            _IlluminationWriter?.SendDisplayBrightnessPercent(displayBrightnessPercent);
            _IlluminationWriter?.SendBacklightPercent(backlightBrightnessPercent);
            RefreshDisplay();
            RefreshLeds();
        }

        /// <inheritdoc/>
        public void Reset()
        {
            InitialiseFormatTable();
            ClearFramebuffer();
            Screen.Clear();
            Leds.TurnAllOn(false);
            DisplayBrightnessPercent = 100;
            BacklightBrightnessPercent = 100;
            LedBrightnessPercent = 100;
            RefreshBrightnesses();
            RefreshDisplay(skipDuplicateCheck: true);
            RefreshLeds();
        }

        /// <inheritdoc/>
        public bool IsKeySupported(Key key) => KeyToFlagOffsetCallback(key).Flag != 0;

        /// <summary>
        /// True if the device supports the LED passed across.
        /// </summary>
        /// <param name="led"></param>
        /// <returns></returns>
        public bool IsLedSupported(Led led) => LedIndicatorCodeMap.ContainsKey(led);

        protected void HidSharpDeviceList_Changed(object sender, DeviceListChangedEventArgs e)
        {
            var devicePresent = HidSharp
                .DeviceList
                .Local
                .GetHidDevices()
                .Any(device => device.DevicePath == _HidDevice.DevicePath);
            if(!devicePresent) {
                OnDisconnected();
            }
        }
    }
}
