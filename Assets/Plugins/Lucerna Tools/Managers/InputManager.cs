using System;

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XInput;
using UnityEngine.InputSystem.DualShock;

using Lucerna.Common.Singletons;

public enum InputMode { Keyboard, Gamepad, None }

namespace Lucerna.Managers
{

    public class InputManager<T> : Singleton<T> where T : Component
    {
        // VARIABLES
        [Header("Debug")]
        [SerializeField] private InputMode debugMode = InputMode.None;

        public bool UsingKeyboard
        {
            get
            {
                if (debugMode == InputMode.Keyboard)
                {
                    return true;
                }
                else if (debugMode != InputMode.None)
                {
                    return false;
                }

                if (playerInput == null)
                {
                    playerInput = FindFirstObjectByType<PlayerInput>();
                }

                return playerInput.currentControlScheme == "Keyboard&Mouse";
            }
        }

        public bool UsingGamepad
        {
            get
            {
                if (debugMode == InputMode.Gamepad)
                {
                    return true;
                }
                else if (debugMode != InputMode.None)
                {
                    return false;
                }

                if (playerInput == null)
                {
                    playerInput = FindFirstObjectByType<PlayerInput>();
                }

                return playerInput.currentControlScheme == "Gamepad";
            }
        }

        public bool UsingXbox
        {
            get
            {
                if (playerInput == null)
                {
                    playerInput = FindFirstObjectByType<PlayerInput>();
                }

                if (!UsingGamepad)
                {
                    return false;
                }

                if (Gamepad.current == null)
                {
                    return false;
                }

                return Gamepad.current is XInputController || Gamepad.current is XInputControllerWindows;
            }
        }

        public bool UsingPlaystation
        {
            get
            {
                if (playerInput == null)
                {
                    playerInput = GetComponent<PlayerInput>();
                }

                if (!UsingGamepad)
                {
                    return false;
                }

                if (Gamepad.current == null)
                {
                    return false;
                }

                return Gamepad.current is DualShockGamepad || Gamepad.current is DualSenseGamepadHID;
            }
        }

        private PlayerInput playerInput;

        public event Action<InputMode> OnInputChanged;
        public event EventHandler<InputDevice> OnInputRemoved;
        public event EventHandler<InputDevice> OnInputDisconnected;

        private InputMode lastInputMode;
        public bool InputSwitchEventsAreActive { get; private set; } = true;

        // EXECUTION FUNCTIONS
        private void Start()
        {
            InputSystem.onDeviceChange += (device, change) =>
            {
                switch (change)
                {
                    case InputDeviceChange.Removed:
                        OnInputRemoved?.Invoke(this, device);

                        break;
                    case InputDeviceChange.Disconnected:
                        OnInputDisconnected?.Invoke(this, device);

                        break;
                    default:
                        break;
                }
            };
        }

        protected virtual void Update()
        {
            if (UsingKeyboard)
            {
                SetMode(InputMode.Keyboard);
            }
            else if (UsingGamepad)
            {
                SetMode(InputMode.Gamepad);
            }
        }

        // METHODS
        public void SetMode(InputMode mode)
        {
            if (!InputSwitchEventsAreActive)
            {
                //return;
            }

            if (lastInputMode != mode)
            {
                //Debug.Log("Change to " + mode.ToString());
                OnInputChanged?.Invoke(mode);
            }

            lastInputMode = mode;
        }

        // METHODS
        public void SetInputSwitchEventsActive(bool active)
        {
            InputSwitchEventsAreActive = active;
        }
    }
}