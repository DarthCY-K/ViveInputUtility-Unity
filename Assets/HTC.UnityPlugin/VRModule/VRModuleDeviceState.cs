//========= Copyright 2016-2024, HTC Corporation. All rights reserved. ===========

using HTC.UnityPlugin.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace HTC.UnityPlugin.VRModuleManagement
{
    /// <summary>
    /// Defines the class/type of VR devices
    /// Used to categorize different types of tracked devices in the VR system
    /// </summary>
    public enum VRModuleDeviceClass
    {
        /// <summary>Invalid or uninitialized device</summary>
        Invalid,
        /// <summary>Head-mounted display</summary>
        HMD,
        /// <summary>Hand controller device</summary>
        Controller,
        /// <summary>Generic tracker (e.g., VIVE Tracker)</summary>
        GenericTracker,
        /// <summary>Tracking base station or sensor</summary>
        TrackingReference,
        /// <summary>Tracked hand (for hand tracking)</summary>
        TrackedHand,
    }

    /// <summary>
    /// Specific device model identifiers for various VR hardware
    /// Supports multiple VR platforms including VIVE, Oculus, WMR, Wave, etc.
    /// </summary>
    public enum VRModuleDeviceModel
    {
        Unknown,
        // VIVE devices
        ViveHMD,
        ViveController,
        ViveTracker,
        ViveBaseStation,
        // Oculus devices
        OculusHMD,
        OculusTouchLeft,
        OculusTouchRight,
        OculusSensor,
        // Valve Index (Knuckles)
        KnucklesLeft,
        KnucklesRight,
        // Google Daydream
        DaydreamHMD,
        DaydreamController,
        // VIVE Focus
        ViveFocusHMD,
        ViveFocusFinch,
        ViveFocusChirp,
        // Oculus standalone
        OculusGoController,
        OculusGearVrController,
        // Windows Mixed Reality
        WMRHMD,
        WMRControllerLeft,
        WMRControllerRight,
        ViveCosmosControllerLeft,
        ViveCosmosControllerRight,
        OculusQuestOrRiftSControllerLeft,
        OculusQuestOrRiftSControllerRight,
        [HideInInspector]
        OculusQuestControllerLeft = OculusQuestOrRiftSControllerLeft,
        [HideInInspector]
        OculusQuestControllerRight = OculusQuestOrRiftSControllerRight,
        IndexHMD,
        IndexControllerLeft,
        IndexControllerRight,
        MagicLeapHMD,
        MagicLeapController,
        ViveHandTrackingTrackedHandLeft,
        ViveHandTrackingTrackedHandRight,
        WaveLegacyTrackedHandLeft,
        WaveLegacyTrackedHandRight,
        WaveTrackedHandLeft,
        WaveTrackedHandRight,
        OculusTrackedHandLeft,
        OculusTrackedHandRight,
        KhronosSimpleController,
        ViveFocus3ControllerLeft,
        ViveFocus3ControllerRight,
        [HideInInspector, Obsolete("Use ViveFocus3ControllerLeft instead.")]
        WaveCRControllerLeft = ViveFocus3ControllerLeft,
        [HideInInspector, Obsolete("Use ViveFocus3ControllerRight instead.")]
        WaveCRControllerRight = ViveFocus3ControllerRight,
        ViveTracker3,
        ViveFlowPhoneController,
        OculusQuest2ControllerLeft,
        OculusQuest2ControllerRight,
        ViveWristTracker,
        OculusTouchProLeft,
        OculusTouchProRight,
        ViveUltimateTracker,
        UnityXRHandLeft,
        UnityXRHandRight,
    }

    /// <summary>
    /// Raw button identifiers for VR controllers
    /// Provides a unified mapping across different VR platforms
    /// </summary>
    public enum VRModuleRawButton
    {
        System = 0,
        ApplicationMenu = 1,
        Grip = 2,
        DPadLeft = 3,
        DPadUp = 4,
        DPadRight = 5,
        DPadDown = 6,
        A = 7,
        Joystick = 8,
        ProximitySensor = 31,
        DashboardBack = 2, // Grip
        Touchpad = 32, // Axis0
        Trigger = 33, // Axis1
        CapSenseGrip = 34, // Axis2
        Bumper = 35, // Axis3

        // alias
        Axis0 = 32,
        Axis1 = 33,
        Axis2 = 34,
        Axis3 = 35,
        Axis4 = 36,

        // Gestures
        GestureIndexPinch,
        GestureMiddlePinch,
        GestureRingPinch,
        GesturePinkyPinch,
        GestureFist,
        GestureFive,
        GestureOk,
        GestureThumbUp,
        GestureIndexUp,
    }

    /// <summary>
    /// Raw axis identifiers for VR controller analog inputs
    /// Supports up to 5 2D axes (10 float values total)
    /// </summary>
    public enum VRModuleRawAxis
    {
        [HideInInspector]
        TouchpadX = Axis0X,
        [HideInInspector]
        TouchpadY = Axis0Y,
        Trigger = Axis1X,
        CapSenseGrip = Axis2X,
        IndexCurl = Axis3X,
        MiddleCurl = Axis3Y,
        RingCurl = Axis4X,
        PinkyCurl = Axis4Y,

        [HideInInspector]
        JoystickX = Axis2X,
        [HideInInspector]
        JoystickY = Axis2Y,

        Primary2DX = Axis0X,
        Primary2DY = Axis0Y,
        Secondary2DX = Axis2X,
        Secondary2DY = Axis2Y,

        // alias
        Axis0X = 0,
        Axis0Y,
        Axis1X,
        Axis1Y,
        Axis2X,
        Axis2Y,
        Axis3X,
        Axis3Y,
        Axis4X,
        Axis4Y,

        // Gestures
        IndexPinch,
        MiddlePinch,
        RingPinch,
        PinkyPinch,
    }

    /// <summary>
    /// Defines the type of 2D input available on a controller
    /// Used to distinguish between touchpad, thumbstick, or both
    /// </summary>
    public enum VRModuleInput2DType
    {
        None,
        Unknown,
        TouchpadOnly,
        ThumbstickOnly,
        Both,

        TrackpadOnly = TouchpadOnly,
        JoystickOnly = ThumbstickOnly,
    }

    // Enum resolvers for faster enum-to-int conversion (avoids boxing)
    internal class VRModuleDeviceClassResolver : EnumToIntResolver<VRModuleDeviceClass> { public override int Resolve(VRModuleDeviceClass e) { return (int)e; } }
    internal class VRModuleDeviceModelResolver : EnumToIntResolver<VRModuleDeviceModel> { public override int Resolve(VRModuleDeviceModel e) { return (int)e; } }
    internal class VRModuleRawButtonReslver : EnumToIntResolver<VRModuleRawButton> { public override int Resolve(VRModuleRawButton e) { return (int)e; } }
    internal class VRModuleRawAxisReslver : EnumToIntResolver<VRModuleRawAxis> { public override int Resolve(VRModuleRawAxis e) { return (int)e; } }
    internal class VRModuleInput2DTypeReslver : EnumToIntResolver<VRModuleInput2DType> { public override int Resolve(VRModuleInput2DType e) { return (int)e; } }

    /// <summary>
    /// Read-Write interface for VR device state
    /// Used internally by VRModule implementations to update device state
    /// </summary>
    public interface IVRModuleDeviceStateRW
    {
        uint deviceIndex { get; }
        string serialNumber { get; set; }
        string modelNumber { get; set; }
        string renderModelName { get; set; }
        VRModuleDeviceClass deviceClass { get; set; }
        VRModuleDeviceModel deviceModel { get; set; }
        VRModuleInput2DType input2DType { get; set; }

        bool isConnected { get; set; }
        bool isPoseValid { get; set; }
        bool isOutOfRange { get; set; }
        bool isCalibrating { get; set; }
        bool isUninitialized { get; set; }
        Vector3 velocity { get; set; }
        Vector3 angularVelocity { get; set; }
        Vector3 position { get; set; }
        Quaternion rotation { get; set; }
        RigidPose pose { get; set; }
        JointEnumArray handJoints { get; }

        ulong buttonPressed { get; set; }
        ulong buttonTouched { get; set; }
        float[] axisValue { get; }

        bool GetButtonPress(VRModuleRawButton button);
        bool GetButtonTouch(VRModuleRawButton button);
        float GetAxisValue(VRModuleRawAxis axis);

        /// <summary>Set button press state</summary>
        void SetButtonPress(VRModuleRawButton button, bool value);
        /// <summary>Set button touch state</summary>
        void SetButtonTouch(VRModuleRawButton button, bool value);
        /// <summary>Set axis analog value</summary>
        void SetAxisValue(VRModuleRawAxis axis, float value);
        /// <summary>Reset all axis values to zero</summary>
        void ResetAxisValues();
        /// <summary>Reset device state to default values</summary>
        void Reset();
    }

    /// <summary>
    /// Read-only interface for VR device state
    /// Used by application code to query device state
    /// </summary>
    public interface IVRModuleDeviceState
    {
        uint deviceIndex { get; }
        string serialNumber { get; }
        string modelNumber { get; }
        string renderModelName { get; }
        VRModuleDeviceClass deviceClass { get; }
        VRModuleDeviceModel deviceModel { get; }
        VRModuleInput2DType input2DType { get; }

        bool isConnected { get; }
        bool isPoseValid { get; }
        bool isOutOfRange { get; }
        bool isCalibrating { get; }
        bool isUninitialized { get; }
        Vector3 velocity { get; }
        Vector3 angularVelocity { get; }
        Vector3 position { get; }
        Quaternion rotation { get; }
        RigidPose pose { get; }

        ulong buttonPressed { get; }
        ulong buttonTouched { get; }

        /// <summary>Check if a button is currently pressed</summary>
        bool GetButtonPress(VRModuleRawButton button);
        /// <summary>Check if a button is currently touched</summary>
        bool GetButtonTouch(VRModuleRawButton button);
        /// <summary>Get analog axis value (-1 to 1 for 2D axes, 0 to 1 for triggers)</summary>
        float GetAxisValue(VRModuleRawAxis axis);

        /// <summary>Get read-only access to hand joint poses (for hand tracking)</summary>
        JointEnumArray.IReadOnly readOnlyHandJoints { get; }

        /// <summary>Get count of valid hand joints (non-zero for hand tracking devices)</summary>
        int GetValidHandJointCount();
        /// <summary>Try to get a specific hand joint pose by name</summary>
        bool TryGetHandJointPose(HandJointName jointName, out JointPose pose);
    }

    /// <summary>
    /// Array of hand joint poses indexed by HandJointName enum
    /// </summary>
    [Serializable]
    public class JointEnumArray : EnumArray<HandJointName, JointPose> { }

    public partial class VRModule : SingletonBehaviour<VRModule>
    {
        /// <summary>
        /// Internal implementation of device state
        /// Stores all tracking, input, and metadata for a single VR device
        /// </summary>
        [Serializable]
        private class DeviceState : IVRModuleDeviceState, IVRModuleDeviceStateRW
        {
            [SerializeField]
            private string m_serialNumber;
            [SerializeField]
            private string m_modelNumber;
            [SerializeField]
            private string m_renderModelName;
            [SerializeField]
            private VRModuleDeviceClass m_deviceClass;
            [SerializeField]
            private VRModuleDeviceModel m_deviceModel;
            [SerializeField]
            private VRModuleInput2DType m_input2DType;

            [SerializeField]
            private bool m_isPoseValid;
            [SerializeField]
            private bool m_isConnected;
            [SerializeField]
            private bool m_isOutOfRange;
            [SerializeField]
            private bool m_isCalibrating;
            [SerializeField]
            private bool m_isUninitialized;
            [SerializeField]
            private Vector3 m_velocity;
            [SerializeField]
            private Vector3 m_angularVelocity;
            [SerializeField]
            private Vector3 m_position;
            [SerializeField]
            private Quaternion m_rotation;
            [SerializeField]
            private JointEnumArray m_handJoints;
            private JointEnumArray.IReadOnly m_cachedReadOnlyHandJoints; // Cache to avoid repeated creation

            // Device properties - changed only when connected or disconnected
            public uint deviceIndex { get; private set; }
            public string serialNumber { get { return m_serialNumber; } set { m_serialNumber = value; } }
            public string modelNumber { get { return m_modelNumber; } set { m_modelNumber = value; } }
            public string renderModelName { get { return m_renderModelName; } set { m_renderModelName = value; } }
            public VRModuleDeviceClass deviceClass { get { return m_deviceClass; } set { m_deviceClass = value; } }
            public VRModuleDeviceModel deviceModel { get { return m_deviceModel; } set { m_deviceModel = value; } }
            public VRModuleInput2DType input2DType { get { return m_input2DType; } set { m_input2DType = value; } }

            // Device pose state (updated every frame for connected devices)
            public bool isPoseValid { get { return m_isPoseValid; } set { m_isPoseValid = value; } }
            public bool isConnected { get { return m_isConnected; } set { m_isConnected = value; } }
            public bool isOutOfRange { get { return m_isOutOfRange; } set { m_isOutOfRange = value; } }
            public bool isCalibrating { get { return m_isCalibrating; } set { m_isCalibrating = value; } }
            public bool isUninitialized { get { return m_isUninitialized; } set { m_isUninitialized = value; } }
            public Vector3 velocity { get { return m_velocity; } set { m_velocity = value; } }
            public Vector3 angularVelocity { get { return m_angularVelocity; } set { m_angularVelocity = value; } }
            public Vector3 position { get { return m_position; } set { m_position = value; } }
            public Quaternion rotation { get { return m_rotation; } set { m_rotation = value; } }
            public RigidPose pose { get { return new RigidPose(m_position, m_rotation); } set { m_position = value.pos; m_rotation = value.rot; } }

            public JointEnumArray handJoints
            {
                get
                {
                    if (m_handJoints == null) { m_handJoints = new JointEnumArray(); }
                    return m_handJoints;
                }
            }

            // Optimized: Cache the read-only wrapper to avoid repeated creation
            public JointEnumArray.IReadOnly readOnlyHandJoints
            {
                get
                {
                    if (m_handJoints == null) { return null; }
                    if (m_cachedReadOnlyHandJoints == null)
                    {
                        m_cachedReadOnlyHandJoints = m_handJoints.ReadOnly;
                    }
                    return m_cachedReadOnlyHandJoints;
                }
            }

            // Device input state (updated every frame for connected devices)
            [SerializeField]
            private ulong m_buttonPressed;  // Bit field for button press states
            [SerializeField]
            private ulong m_buttonTouched;  // Bit field for button touch states
            [SerializeField]
            private float[] m_axisValue;    // Array of analog axis values

            public ulong buttonPressed { get { return m_buttonPressed; } set { m_buttonPressed = value; } }
            public ulong buttonTouched { get { return m_buttonTouched; } set { m_buttonTouched = value; } }
            public float[] axisValue { get { return m_axisValue; } }

            public bool GetButtonPress(VRModuleRawButton button) { return EnumUtils.GetFlag(m_buttonPressed, (int)button); }
            public bool GetButtonTouch(VRModuleRawButton button) { return EnumUtils.GetFlag(m_buttonTouched, (int)button); }
            public float GetAxisValue(VRModuleRawAxis axis) { return m_axisValue[(int)axis]; }

            public bool TryGetHandJointPose(HandJointName jointName, out JointPose pose)
            {
                if (m_handJoints == null || !m_handJoints[jointName].isValid)
                {
                    pose = default(JointPose);
                    return false;
                }

                pose = m_handJoints[jointName];
                return true;
            }

            public int GetValidHandJointCount()
            {
                int count = 0;
                if (m_handJoints != null)
                {
                    foreach (var handPose in m_handJoints)
                    {
                        if (handPose.isValid) { ++count; }
                    }
                }
                return count;
            }

            public void SetButtonPress(VRModuleRawButton button, bool value) { m_buttonPressed = value ? EnumUtils.SetFlag(m_buttonPressed, (int)button) : EnumUtils.UnsetFlag(m_buttonPressed, (int)button); }
            public void SetButtonTouch(VRModuleRawButton button, bool value) { m_buttonTouched = value ? EnumUtils.SetFlag(m_buttonTouched, (int)button) : EnumUtils.UnsetFlag(m_buttonTouched, (int)button); }
            public void SetAxisValue(VRModuleRawAxis axis, float value) { m_axisValue[(int)axis] = value; }
            public void ResetAxisValues() { Array.Clear(m_axisValue, 0, m_axisValue.Length); }

            /// <summary>
            /// Constructor - initializes a device state for the given device index
            /// </summary>
            public DeviceState(uint deviceIndex)
            {
                this.deviceIndex = deviceIndex;
                this.m_axisValue = new float[EnumArrayBase<VRModuleRawAxis>.StaticLength];
                Reset();
            }

            /// <summary>
            /// Deep copy from another device state
            /// Used to maintain previous frame state for delta calculations
            /// </summary>
            public void CopyFrom(DeviceState state)
            {
                m_serialNumber = state.m_serialNumber;
                m_modelNumber = state.m_modelNumber;
                m_renderModelName = state.m_renderModelName;
                m_deviceClass = state.m_deviceClass;
                m_deviceModel = state.m_deviceModel;
                m_input2DType = state.m_input2DType;

                m_isPoseValid = state.m_isPoseValid;
                m_isConnected = state.m_isConnected;
                m_isOutOfRange = state.m_isOutOfRange;
                m_isCalibrating = state.m_isCalibrating;
                m_isUninitialized = state.m_isUninitialized;
                m_velocity = state.m_velocity;
                m_angularVelocity = state.m_angularVelocity;
                m_position = state.m_position;
                m_rotation = state.m_rotation;

                m_buttonPressed = state.m_buttonPressed;
                m_buttonTouched = state.m_buttonTouched;
                Array.Copy(state.m_axisValue, m_axisValue, m_axisValue.Length);

                if (state.m_handJoints == null)
                {
                    m_handJoints = null;
                    m_cachedReadOnlyHandJoints = null;
                }
                else
                {
                    if (m_handJoints == null) { m_handJoints = new JointEnumArray(); }
                    m_handJoints.CopyFrom(state.m_handJoints);
                    m_cachedReadOnlyHandJoints = null; // Invalidate cache after copy
                }
            }

            /// <summary>
            /// Reset device state to default disconnected state
            /// Called when device is disconnected or module is deactivated
            /// </summary>
            public void Reset()
            {
                deviceClass = VRModuleDeviceClass.Invalid;
                input2DType = VRModuleInput2DType.None;
                serialNumber = string.Empty;
                modelNumber = string.Empty;
                renderModelName = string.Empty;
                isConnected = false;
                isPoseValid = false;
                isOutOfRange = false;
                isCalibrating = false;
                isUninitialized = false;
                velocity = Vector3.zero;
                angularVelocity = Vector3.zero;
                m_position = Vector3.zero;
                m_rotation = Quaternion.identity;

                m_buttonPressed = 0ul;
                m_buttonTouched = 0ul;
                ResetAxisValues();

                if (m_handJoints != null) { m_handJoints.Clear(); }
            }
        }
    }

    /// <summary>
    /// Extension methods for VRModuleDeviceModel enum
    /// Provides helper methods to determine device handedness
    /// </summary>
    public static class VRModuleDeviceModelExtension
    {
        /// <summary>
        /// Check if this device model represents a right-hand device
        /// </summary>
        public static bool IsRight(this VRModuleDeviceModel deviceModel)
        {
            switch (deviceModel)
            {
                case VRModuleDeviceModel.OculusTouchRight:
                case VRModuleDeviceModel.OculusQuest2ControllerRight:
                case VRModuleDeviceModel.KnucklesRight:
                case VRModuleDeviceModel.WMRControllerRight:
                case VRModuleDeviceModel.ViveCosmosControllerRight:
                case VRModuleDeviceModel.OculusQuestOrRiftSControllerRight:
                case VRModuleDeviceModel.IndexControllerRight:
                case VRModuleDeviceModel.ViveHandTrackingTrackedHandRight:
                case VRModuleDeviceModel.WaveLegacyTrackedHandRight:
                case VRModuleDeviceModel.WaveTrackedHandRight:
                case VRModuleDeviceModel.OculusTrackedHandRight:
                case VRModuleDeviceModel.ViveFocus3ControllerRight:
                case VRModuleDeviceModel.OculusTouchProRight:
                case VRModuleDeviceModel.UnityXRHandRight:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Check if this device model represents a left-hand device
        /// </summary>
        public static bool IsLeft(this VRModuleDeviceModel deviceModel)
        {
            switch (deviceModel)
            {
                case VRModuleDeviceModel.OculusTouchLeft:
                case VRModuleDeviceModel.OculusQuest2ControllerLeft:
                case VRModuleDeviceModel.KnucklesLeft:
                case VRModuleDeviceModel.WMRControllerLeft:
                case VRModuleDeviceModel.ViveCosmosControllerLeft:
                case VRModuleDeviceModel.OculusQuestOrRiftSControllerLeft:
                case VRModuleDeviceModel.IndexControllerLeft:
                case VRModuleDeviceModel.ViveHandTrackingTrackedHandLeft:
                case VRModuleDeviceModel.WaveLegacyTrackedHandLeft:
                case VRModuleDeviceModel.WaveTrackedHandLeft:
                case VRModuleDeviceModel.OculusTrackedHandLeft:
                case VRModuleDeviceModel.ViveFocus3ControllerLeft:
                case VRModuleDeviceModel.OculusTouchProLeft:
                case VRModuleDeviceModel.UnityXRHandLeft:
                    return true;
                default:
                    return false;
            }
        }
    }
}