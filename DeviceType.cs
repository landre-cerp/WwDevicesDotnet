// SPDX-FileCopyrightText: 2025 Andrew Whewell
// SPDX-License-Identifier: BSD-3-Clause

namespace WwDevicesDotNet
{
    /// <summary>
    /// The broad category of device that the hardware replicates.
    /// </summary>
    public enum DeviceType
    {
        NotSpecified,

        AirbusA320Mcdu,

        Boeing777Pfp,

        Boeing737NGPfp,

        AirbusA320Fcu,

        AirbusA320Efis,

        Boeing737FrontPanel,

        Boeing747Cdu,

        PDC3N,
        PDC3M,

        Agp32,

        Rmp32,

        F16Icp,

        FA18Ufc,
    }
}
