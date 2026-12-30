// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

namespace WwDevicesDotNet.Winctrl.Ufc2
{
    /// <summary>
    /// The buttons, switches and encoders of the Winctrl CarrierAce UFC 2 and of the HUD
    /// control panel below it. Values are the USB button number - 1.
    /// </summary>
    /// <remarks>
    /// The HUD panel's controls (65-83) keep their number until they are matched, and are only
    /// reported by a UFC 2 that has that panel.
    /// </remarks>
    public enum Control
    {
        Ip = 0,   // 1
        Digit1 = 1,   // 2
        Digit2 = 2,   // 3
        Digit3 = 3,   // 4
        Digit4 = 4,   // 5
        Digit5 = 5,   // 6
        Digit6 = 6,   // 7
        Digit7 = 7,   // 8
        Digit8 = 8,   // 9
        Digit9 = 9,   // 10
        Clr = 10,   // 11
        Digit0 = 11,   // 12
        Ent = 12,   // 13
        Option1 = 13,   // 14
        Option2 = 14,   // 15
        Option3 = 15,   // 16
        Option4 = 16,   // 17
        Option5 = 17,   // 18
        Emcon = 18,   // 19
        Ap = 19,   // 20  A/P
        Iff = 20,   // 21  IFF
        Tcn = 21,   // 22  TCN
        Ils = 22,   // 23  ILS
        Dl = 23,   // 24  D/L
        Bcn = 24,   // 25  BCN
        OnOff = 25,   // 26
        Comm1Left = 26,   // 27  COMM 1 knob, one step left
        Comm1Right = 27,   // 28  COMM 1 knob, one step right
        Comm1Pull = 28,   // 29  COMM 1 knob pulled
        Comm2Left = 29,   // 30  COMM 2 knob, one step left
        Comm2Right = 30,   // 31  COMM 2 knob, one step right
        Comm2Pull = 31,   // 32  COMM 2 knob pulled

        Adf1 = 38,   // 39  ADF switch at 1
        AdfOff = 39,   // 40  ADF switch at OFF
        Adf2 = 40,   // 41  ADF switch at 2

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
