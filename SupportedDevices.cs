// SPDX-FileCopyrightText: 2025 Andrew Whewell
// SPDX-License-Identifier: BSD-3-Clause

using System.Collections.Generic;

namespace WwDevicesDotNet
{
    /// <summary>
    /// An enumeration of all supported devices.
    /// </summary>
    public static class SupportedDevices
    {
        /// <summary>
        /// The identifier for a Winctrl MCDU device set to the left-hand seat position.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlMcduCaptainDevice = new DeviceIdentifier(
            "MCDU (Captain)", 0x4098, 0xBB36, Device.WinctrlMcdu, DeviceUser.Captain, DeviceType.AirbusA320Mcdu
        );

        /// <summary>
        /// The identifier for a Winctrl MCDU device set to the right-hand seat position.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlMcduFirstOfficerDevice = new DeviceIdentifier(
            "MCDU (F/O)", 0x4098, 0xBB3E, Device.WinctrlMcdu, DeviceUser.FirstOfficer, DeviceType.AirbusA320Mcdu
        );

        /// <summary>
        /// The identifier for a Winctrl MCDU device set to the observer seat position.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlMcduObserverDevice = new DeviceIdentifier(
            "MCDU (Observer)", 0x4098, 0xBB3A, Device.WinctrlMcdu, DeviceUser.Observer, DeviceType.AirbusA320Mcdu
        );

        /// <summary>
        /// The identifier for a Winctrl PFP-3N device set to the left-hand seat position.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlPfp3NCaptainDevice = new DeviceIdentifier(
            "PFP-3N (Captain)", 0x4098, 0xBB35, Device.WinctrlPfp3N, DeviceUser.Captain, DeviceType.Boeing737NGPfp
        );

        /// <summary>
        /// The identifier for a Winctrl PFP-3N device set to the right-hand seat position.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlPfp3NFirstOfficerDevice = new DeviceIdentifier(
            "PFP-3N (F/O)", 0x4098, 0xBB3D, Device.WinctrlPfp3N, DeviceUser.FirstOfficer, DeviceType.Boeing737NGPfp
        );

        /// <summary>
        /// The identifier for a Winctrl PFP-3N device set to the observer seat position.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlPfp3NObserverDevice = new DeviceIdentifier(
            "PFP-3N (Observer)", 0x4098, 0xBB39, Device.WinctrlPfp3N, DeviceUser.Observer, DeviceType.Boeing737NGPfp
        );

        /// <summary>
        /// The identifier for a Winctrl PFP-7 device set to the left-hand seat position.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlPfp7CaptainDevice = new DeviceIdentifier(
            "PFP-7 (Captain)", 0x4098, 0xBB37, Device.WinctrlPfp7, DeviceUser.Captain, DeviceType.Boeing777Pfp
        );

        /// <summary>
        /// The identifier for a Winctrl PFP-7 device set to the right-hand seat position.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlPfp7FirstOfficerDevice = new DeviceIdentifier(
            "PFP-7 (F/O)", 0x4098, 0xBB3F, Device.WinctrlPfp7, DeviceUser.FirstOfficer, DeviceType.Boeing777Pfp
        );

        /// <summary>
        /// The identifier for a Winctrl PFP-7 device set to the observer seat position.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlPfp7ObserverDevice = new DeviceIdentifier(
            "PFP-7 (Observer)", 0x4098, 0xBB3B, Device.WinctrlPfp7, DeviceUser.Observer, DeviceType.Boeing777Pfp
        );

        /// <summary>
        /// The identifier for a Winctrl FCU device (standalone, no EFIS).
        /// </summary>
        public static readonly DeviceIdentifier WinctrlFcuDevice = new DeviceIdentifier(
            "FCU", 0x4098, 0xBB10, Device.WinctrlFcu, DeviceUser.NotApplicable, DeviceType.AirbusA320Fcu
        );

        /// <summary>
        /// The identifier for a Winctrl FCU device with left EFIS attached.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlFcuLeftEfisDevice = new DeviceIdentifier(
            "FCU + Left EFIS", 0x4098, 0xBC1D, Device.WinctrlFcuLeftEfis, DeviceUser.NotApplicable, DeviceType.AirbusA320Fcu
        );

        /// <summary>
        /// The identifier for a Winctrl FCU device with right EFIS attached.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlFcuRightEfisDevice = new DeviceIdentifier(
            "FCU + Right EFIS", 0x4098, 0xBC1E, Device.WinctrlFcuRightEfis, DeviceUser.NotApplicable, DeviceType.AirbusA320Fcu
        );

        /// <summary>
        /// The identifier for a Winctrl FCU device with both left and right EFIS attached.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlFcuBothEfisDevice = new DeviceIdentifier(
            "FCU + Both EFIS", 0x4098, 0xBA01, Device.WinctrlFcuBothEfis, DeviceUser.NotApplicable, DeviceType.AirbusA320Fcu
        );

        /// <summary>
        /// The identifier for a Winctrl PAP-3 Primary Autopilot Panel.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlPap3Device = new DeviceIdentifier(
            "PAP-3", 0x4098, 0xBF0F, Device.WinctrlPap3, DeviceUser.NotApplicable, DeviceType.Boeing737FrontPanel
        );

        /// <summary>
        /// The identifier for a Winctrl PFP-4 device set as Captain/Left seat.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlPfp4CaptainDevice = new DeviceIdentifier(
            "PFP-4 (Captain)", 0x4098, 0xBB38, Device.WinctrlPfp4, DeviceUser.NotApplicable, DeviceType.Boeing747Cdu
        );

        /// <summary>
        /// The identifier for a Winctrl PFP-4 device set as Observer seat.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlPfp4ObserverDevice = new DeviceIdentifier(
            "PFP-4 (Observer)", 0x4098, 0xBB3C, Device.WinctrlPfp4, DeviceUser.NotApplicable, DeviceType.Boeing747Cdu
        );

        /// <summary>
        /// The identifier for a Winctrl PFP-4 device set as First Officer/Right seat.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlPfp4FirstOfficerDevice = new DeviceIdentifier(
            "PFP-4 (First Officer)", 0x4098, 0xBB40, Device.WinctrlPfp4, DeviceUser.NotApplicable, DeviceType.Boeing747Cdu
        );

        /// <summary>
        /// The identifier for a Winctrl PDC-3 device Left PDC unit.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlPdc3NDeviceLeft = new DeviceIdentifier(
            "PDC-3NL", 0x4098, 0xBB61, Device.WinctrlPdc3n, DeviceUser.NotApplicable, DeviceType.PDC3N
        );

        /// <summary>
        /// The identifier for a Winctrl PDC-3 device configured as Right unit.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlPdc3NDeviceRight = new DeviceIdentifier(
            "PDC-3NR", 0x4098, 0xBB62, Device.WinctrlPdc3n, DeviceUser.NotApplicable, DeviceType.PDC3N
        );

        /// <summary>
        /// The identifier for a Winctrl 32 AGP Metal panel.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlAgp32Device = new DeviceIdentifier(
            "32 AGP Metal", 0x4098, 0xBB80, Device.WinctrlAgp32, DeviceUser.NotApplicable, DeviceType.Agp32
        );

        /// <summary>
        /// The identifier for a Winctrl 32 RMP configured as Left unit.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlRmp32LeftDevice = new DeviceIdentifier(
            "32 RMP L", 0x4098, 0xBB83, Device.WinctrlRmp32, DeviceUser.NotApplicable, DeviceType.Rmp32
        );

        /// <summary>
        /// The identifier for a Winctrl 32 RMP configured as Right unit.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlRmp32RightDevice = new DeviceIdentifier(
            "32 RMP R", 0x4098, 0xBB84, Device.WinctrlRmp32, DeviceUser.NotApplicable, DeviceType.Rmp32
        );

        /// <summary>
        /// The identifier for a Winctrl 32 RMP configured as Centre unit.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlRmp32CentreDevice = new DeviceIdentifier(
            "32 RMP C", 0x4098, 0xBB85, Device.WinctrlRmp32, DeviceUser.NotApplicable, DeviceType.Rmp32
        );

        /// <summary>
        /// The identifier for a Winctrl ViperAce ICP.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlIcpDevice = new DeviceIdentifier(
            "ViperAce ICP", 0x4098, 0xBF06, Device.WinctrlIcp, DeviceUser.NotApplicable, DeviceType.F16Icp
        );

        /// <summary>
        /// The identifier for a Winctrl CarrierAce UFC 2 with its HUD control panel.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlUfc2HudDevice = new DeviceIdentifier(
            "CarrierAce UFC 2 + HUD", 0x4098, 0xBBDE, Device.WinctrlUfc2, DeviceUser.NotApplicable, DeviceType.FA18Ufc
        );

        /// <summary>
        /// The identifier for a Winctrl CarrierAce UFC 2 alone.
        /// </summary>
        public static readonly DeviceIdentifier WinctrlUfc2Device = new DeviceIdentifier(
            "CarrierAce UFC 2", 0x4098, 0xBBD0, Device.WinctrlUfc2, DeviceUser.NotApplicable, DeviceType.FA18Ufc
        );


        private static readonly DeviceIdentifier[] _AllSupportedDevices = new DeviceIdentifier[] {
            WinctrlMcduCaptainDevice,
            WinctrlMcduFirstOfficerDevice,
            WinctrlMcduObserverDevice,

            WinctrlPfp3NCaptainDevice,
            WinctrlPfp3NFirstOfficerDevice,
            WinctrlPfp3NObserverDevice,

            WinctrlPfp7CaptainDevice,
            WinctrlPfp7FirstOfficerDevice,
            WinctrlPfp7ObserverDevice,

            WinctrlPfp4CaptainDevice,
            WinctrlPfp4FirstOfficerDevice,
            WinctrlPfp4ObserverDevice
        };

        private static readonly DeviceIdentifier[] _AllSupportedFrontpanels = new DeviceIdentifier[] {
            WinctrlFcuDevice,
            WinctrlFcuLeftEfisDevice,
            WinctrlFcuRightEfisDevice,
            WinctrlFcuBothEfisDevice,
            WinctrlPap3Device,
            WinctrlPdc3NDeviceLeft,
            WinctrlPdc3NDeviceRight,
            WinctrlAgp32Device,
            WinctrlRmp32LeftDevice,
            WinctrlRmp32RightDevice,
            WinctrlRmp32CentreDevice,
            WinctrlIcpDevice,
            WinctrlUfc2HudDevice,
            WinctrlUfc2Device,
        };

        /// <summary>
        /// A collection of device identifiers for all supported CDU devices.
        /// </summary>
        public static IReadOnlyList<DeviceIdentifier> AllSupportedDevices => _AllSupportedDevices;

        /// <summary>
        /// A collection of device identifiers for all supported frontpanel devices (FCU, EFIS, PAP-3, etc.).
        /// </summary>
        public static IReadOnlyList<DeviceIdentifier> AllSupportedFrontpanels => _AllSupportedFrontpanels;
    }
}
