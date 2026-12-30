// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

namespace WwDevicesDotNet.Winctrl.Icp
{
    /// <summary>
    /// The buttons and switches of the Winctrl ViperAce ICP, in the order of their USB button
    /// numbers: the value is the number - 1.
    /// </summary>
    /// <remarks>
    /// All confirmed on hardware. The two three-position switches hold the button of their
    /// position, so two of them are down when the device connects.
    /// </remarks>
    public enum Control
    {
        Com1,             // 1  COM 1
        Com2,             // 2  COM 2
        Iff,              // 3  IFF
        List,             // 4  LIST
        AA,               // 5  A-A
        AG,               // 6  A-G
        Digit1,           // 7  1
        Digit2,           // 8  2
        Digit3,           // 9  3
        Rcl,              // 10  RCL
        Digit4,           // 11  4
        Digit5,           // 12  5
        Digit6,           // 13  6
        Entr,             // 14  ENTR
        Digit7,           // 15  7
        Digit8,           // 16  8
        Digit9,           // 17  9
        Digit0,           // 18  0 / M-SEL
        Increment,        // 19  up arrow of the two-way rocker
        Decrement,        // 20  down arrow of the two-way rocker

        // Button 21 does not exist on the panel.
        DcsUp = 21,       // 22  DCS up
        DcsSeq,           // 23  DCS right, SEQ
        DcsDown,          // 24  DCS down
        DcsRtn,           // 25  DCS left, RTN
        DriftCutOut,      // 26  DRIFT C/O switch up
        DriftNorm,        // 27  DRIFT C/O switch in the middle, NORM
        WarnReset,        // 28  DRIFT C/O switch down, WARN RESET, springs back
        Wx,               // 29  WX
        FlirUp,           // 30  FLIR rocker up
        FlirDown,         // 31  FLIR rocker down
        Gain,             // 32  GAIN / LVL / AUTO switch up
        Lvl,              // 33  GAIN / LVL / AUTO switch in the middle
        Auto,             // 34  GAIN / LVL / AUTO switch down
    }
}
