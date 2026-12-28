// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

namespace WwDevicesDotNet.Winctrl.Ufc2
{
    /// <summary>
    /// The buttons, switches and encoders of the Winctrl CarrierAce UFC 2 and of the HUD
    /// control panel below it. Values are the USB button number - 1.
    /// </summary>
    /// <remarks>
    /// Only the six named keys are identified. The others are the numbers SimAppPro lists for
    /// the two panels, and take the name of their key once somebody has matched them.
    /// </remarks>
    public enum Control
    {
        Button1 = 0,
        Button2 = 1,
        Button3 = 2,
        Button4 = 3,
        Button5 = 4,
        Button6 = 5,
        Button7 = 6,
        Button8 = 7,
        Button9 = 8,
        Button10 = 9,
        Button11 = 10,
        Button12 = 11,
        Button13 = 12,
        Button14 = 13,
        Button15 = 14,
        Button16 = 15,
        Button17 = 16,
        Button18 = 17,
        Button19 = 18,
        Ap = 19,   // 20  A/P
        Iff = 20,   // 21  IFF
        Tcn = 21,   // 22  TCN
        Ils = 22,   // 23  ILS
        Dl = 23,   // 24  D/L
        Bcn = 24,   // 25  BCN
        Button26 = 25,
        Button27 = 26,
        Button28 = 27,
        Button29 = 28,
        Button30 = 29,
        Button31 = 30,
        Button32 = 31,

        Button39 = 38,
        Button40 = 39,
        Button41 = 40,

        // HUD control panel
        Button65 = 64,
        Button66 = 65,
        Button67 = 66,
        Button68 = 67,
        Button69 = 68,
        Button70 = 69,
        Button71 = 70,
        Button72 = 71,
        Button73 = 72,
        Button74 = 73,
        Button75 = 74,
        Button76 = 75,
        Button77 = 76,
        Button78 = 77,
        Button79 = 78,
        Button80 = 79,
        Button81 = 80,
        Button82 = 81,
        Button83 = 82,
    }
}
