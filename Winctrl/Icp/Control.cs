// SPDX-FileCopyrightText: 2025 Laurent André
// SPDX-License-Identifier: BSD-3-Clause

namespace WwDevicesDotNet.Winctrl.Icp
{
    /// <summary>
    /// The buttons and switches of the Winctrl ViperAce ICP, in the order of their USB button
    /// numbers: the value is the number - 1.
    /// </summary>
    /// <remarks>
    /// Only the six named keys are identified. The others take the name of their key once
    /// somebody has matched them.
    /// </remarks>
    public enum Control
    {
        Com1,   // 1  COM 1
        Com2,   // 2  COM 2
        Iff,   // 3  IFF
        List,   // 4  LIST
        AA,   // 5  A-A
        AG,   // 6  A-G
        Button7,
        Button8,
        Button9,
        Button10,
        Button11,
        Button12,
        Button13,
        Button14,
        Button15,
        Button16,
        Button17,
        Button18,
        Button19,
        Button20,
        Button21,
        Button22,
        Button23,
        Button24,
        Button25,
        Button26,
        Button27,
        Button28,
        Button29,
        Button30,
        Button31,
        Button32,
        Button33,
        Button34,
    }
}
