//========= Copyright 2016-2024, HTC Corporation. All rights reserved. ===========

using HTC.UnityPlugin.Utility;

namespace HTC.UnityPlugin.VRModuleManagement
{
    /// <summary>
    /// VR tracking space type
    /// Determines the coordinate system origin for tracking
    /// </summary>
    public enum VRModuleTrackingSpaceType
    {
        /// <summary>Seated/stationary experience - origin at initial position</summary>
        Stationary,
        /// <summary>Room-scale experience - origin at play area center</summary>
        RoomScale,
    }

    /// <summary>
    /// VR platform module selection
    /// Used to manually select which VR backend to use
    /// </summary>
    public enum VRModuleSelectEnum
    {
        /// <summary>Automatically select best available module</summary>
        Auto = -1,
        /// <summary>No VR module active</summary>
        None = 0,
        /// <summary>Keyboard/mouse simulator for development</summary>
        Simulator = 1,
        /// <summary>Legacy Unity VR (deprecated)</summary>
        UnityNativeVR = 2,
        /// <summary>SteamVR/OpenVR</summary>
        SteamVR = 3,
        /// <summary>Oculus SDK</summary>
        OculusVR = 4,
        /// <summary>Google Daydream</summary>
        DayDream = 5,
        /// <summary>Wave SDK (VIVE Focus)</summary>
        WaveVR = 6,
        /// <summary>Unity XR Plugin Framework</summary>
        UnityXR = 7,
    }

    /// <summary>
    /// Currently active VR module
    /// Read-only status of which backend is running
    /// </summary>
    public enum VRModuleActiveEnum
    {
        /// <summary>System not yet initialized</summary>
        Uninitialized = -1,
        None = VRModuleSelectEnum.None,
        Simulator = VRModuleSelectEnum.Simulator,
        UnityNativeVR = VRModuleSelectEnum.UnityNativeVR,
        SteamVR = VRModuleSelectEnum.SteamVR,
        OculusVR = VRModuleSelectEnum.OculusVR,
        DayDream = VRModuleSelectEnum.DayDream,
        WaveVR = VRModuleSelectEnum.WaveVR,
        UnityXR = VRModuleSelectEnum.UnityXR,
    }

    /// <summary>
    /// VRModule - Core VR abstraction layer providing unified API across platforms
    /// Manages VR device states, tracking, and input across SteamVR, Oculus, Wave, and other platforms
    /// This is a singleton - access via static methods or VRModule.Instance
    /// </summary>
    public partial class VRModule : SingletonBehaviour<VRModule>
    {
        /// <summary>Maximum number of tracked devices supported</summary>
        public const uint MAX_DEVICE_COUNT = 64u;
        /// <summary>Special value indicating an invalid/unassigned device index</summary>
        public const uint INVALID_DEVICE_INDEX = 4294967295u;
        /// <summary>Device index for the HMD (always 0)</summary>
        public const uint HMD_DEVICE_INDEX = 0u;

        /// <summary>
        /// Lock physics update rate to match VR render frequency
        /// Improves physics stability in VR by syncing fixed timestep with HMD refresh rate
        /// </summary>
        public static bool lockPhysicsUpdateRateToRenderFrequency
        {
            get
            {
                return Instance == null ? true : Instance.m_lockPhysicsUpdateRateToRenderFrequency;
            }
            set
            {
                if (Instance != null)
                {
                    Instance.m_lockPhysicsUpdateRateToRenderFrequency = value;
                }
            }
        }

        /// <summary>
        /// Selected VR module (can be set to force specific platform)
        /// Set to Auto to automatically detect best available platform
        /// </summary>
        public static VRModuleSelectEnum selectModule
        {
            get
            {
                return Instance == null ? VRModuleSelectEnum.Auto : Instance.m_selectModule;
            }
            set
            {
                if (Instance != null)
                {
                    Instance.m_selectModule = value;
                }
            }
        }

        /// <summary>
        /// Currently active VR module (read-only)
        /// Indicates which VR backend is currently running
        /// </summary>
        public static VRModuleActiveEnum activeModule
        {
            get
            {
                return Instance == null ? VRModuleActiveEnum.Uninitialized : Instance.m_activatedModule;
            }
        }

        /// <summary>
        /// Default device state returned for invalid/disconnected devices
        /// All properties return default values (disconnected, invalid pose, etc.)
        /// </summary>
        public static IVRModuleDeviceState defaultDeviceState
        {
            get
            {
                return s_defaultState;
            }
        }

        /// <summary>
        /// Check if a device index is valid and within range
        /// Returns false if VRModule is not active or index is out of bounds
        /// </summary>
        public static bool IsValidDeviceIndex(uint deviceIndex)
        {
            if (!Active) { return false; }
            return deviceIndex < Instance.GetDeviceStateLength();
        }

        /// <summary>
        /// Check if the application currently has VR input focus
        /// Returns false when system overlay is active or app is not focused
        /// Important for pausing input handling when user interacts with system UI
        /// </summary>
        public static bool HasInputFocus()
        {
            return Instance == null || Instance.m_activatedModuleBase == null ? true : Instance.m_activatedModuleBase.HasInputFocus();
        }

        public static bool IsDeviceConnected(string deviceSerialNumber)
        {
            return (string.IsNullOrEmpty(deviceSerialNumber) || s_deviceSerialNumberTable == null) ? false : s_deviceSerialNumberTable.ContainsKey(deviceSerialNumber);
        }

        public static uint GetConnectedDeviceIndex(string deviceSerialNumber)
        {
            uint deviceIndex;
            if (string.IsNullOrEmpty(deviceSerialNumber) || s_deviceSerialNumberTable == null || !s_deviceSerialNumberTable.TryGetValue(deviceSerialNumber, out deviceIndex))
            {
                return INVALID_DEVICE_INDEX;
            }
            else
            {
                return deviceIndex;
            }
        }

        public static bool TryGetConnectedDeviceIndex(string deviceSerialNumber, out uint deviceIndex)
        {
            if (string.IsNullOrEmpty(deviceSerialNumber) || s_deviceSerialNumberTable == null)
            {
                deviceIndex = INVALID_DEVICE_INDEX;
                return false;
            }
            else
            {
                return s_deviceSerialNumberTable.TryGetValue(deviceSerialNumber, out deviceIndex);
            }
        }

        public static uint GetDeviceStateCount() { return Instance == null ? 0u : Instance.GetDeviceStateLength(); }

        public static IVRModuleDeviceState GetCurrentDeviceState(uint deviceIndex)
        {
            if (Instance == null || Instance.m_currStates == null || !IsValidDeviceIndex(deviceIndex)) { return s_defaultState; }
            return Instance.m_currStates[deviceIndex] ?? s_defaultState;
        }

        public static IVRModuleDeviceState GetPreviousDeviceState(uint deviceIndex)
        {
            if (Instance == null || Instance.m_currStates == null || !IsValidDeviceIndex(deviceIndex)) { return s_defaultState; }
            return Instance.m_prevStates[deviceIndex] ?? s_defaultState;
        }

        public static IVRModuleDeviceState GetDeviceState(uint deviceIndex, bool usePrevious = false)
        {
            return usePrevious ? GetPreviousDeviceState(deviceIndex) : GetCurrentDeviceState(deviceIndex);
        }

        public static uint GetLeftControllerDeviceIndex()
        {
            return Instance == null || Instance.m_activatedModuleBase == null ? INVALID_DEVICE_INDEX : Instance.m_activatedModuleBase.GetLeftControllerDeviceIndex();
        }

        public static uint GetRightControllerDeviceIndex()
        {
            return Instance == null || Instance.m_activatedModuleBase == null ? INVALID_DEVICE_INDEX : Instance.m_activatedModuleBase.GetRightControllerDeviceIndex();
        }

        public static VRModuleTrackingSpaceType trackingSpaceType
        {
            get
            {
                return Instance == null ? VRModuleTrackingSpaceType.RoomScale : Instance.m_trackingSpaceType;
            }
            set
            {
                if (Instance != null)
                {
                    Instance.m_trackingSpaceType = value;

                    if (Instance.m_activatedModuleBase != null)
                    {
                        Instance.m_activatedModuleBase.UpdateTrackingSpaceType();
                    }
                }
            }
        }

        public static ISimulatorVRModule Simulator { get { return s_simulator; } }

        public static void TriggerViveControllerHaptic(uint deviceIndex, ushort durationMicroSec = 500)
        {
            if (Instance != null && Instance.m_activatedModuleBase != null && IsValidDeviceIndex(deviceIndex))
            {
                Instance.m_activatedModuleBase.TriggerViveControllerHaptic(deviceIndex, durationMicroSec);
            }
        }

        public static void TriggerHapticVibration(uint deviceIndex, float durationSeconds = 0.01f, float frequency = 85f, float amplitude = 0.125f, float startSecondsFromNow = 0f)
        {
            if (Instance != null && Instance.m_activatedModuleBase != null && IsValidDeviceIndex(deviceIndex))
            {
                Instance.m_activatedModuleBase.TriggerHapticVibration(deviceIndex, durationSeconds, frequency, amplitude, startSecondsFromNow);
            }
        }
    }
}