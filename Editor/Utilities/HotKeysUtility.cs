using System;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;

namespace DialogueGraph.Editor
{
    public class HotKeysUtility : IDisposable
    {
        public Action OnShiftPressed { get; set; }
        public Action OnShiftReleased { get; set; }
        public Action OnCtrlSPressed { get; set; }
        public Action OnShiftOPressed { get; set; }
        public Action OnShiftEPressed { get; set; }

        private IDisposable m_EventListener;
        private Key _lastControl;
        private Keyboard _keyboard;

        public HotKeysUtility()
        {
            _keyboard = Keyboard.current;
            
            m_EventListener = InputSystem.onEvent
                .ForDevice(_keyboard)
                .Call(evt =>
                {
                    if (evt.type != StateEvent.Type && evt.type != DeltaStateEvent.Type)
                        return;
                    foreach (var c in evt.EnumerateChangedControls())
                    {
                        if (c is not KeyControl control)
                            continue;
                        //its not a bug!
                        if (control.IsPressed() && control.keyCode == Key.LeftShift)
                        {
                            OnShiftReleased?.Invoke();
                        }

                        if (!control.IsPressed() && control.keyCode == Key.LeftShift)
                        {
                            OnShiftPressed?.Invoke();
                        }

                        if (_lastControl == Key.LeftCtrl && control.keyCode == Key.S)
                            OnCtrlSPressed?.Invoke();
                        if (_lastControl == Key.LeftShift && control.keyCode == Key.O)
                            OnShiftOPressed?.Invoke();
                        if (_lastControl == Key.LeftShift && control.keyCode == Key.E)
                            OnShiftEPressed?.Invoke();

                        _lastControl = control.keyCode;
                    }
                });
        }


//         public void Update()
//         {
// #if ENABLE_INPUT_SYSTEM
//             // New input system backends are enabled.
//             if (_keyboard.shiftKey.wasPressedThisFrame)
//                 OnShiftPressed?.Invoke();
//             else if (_keyboard.shiftKey.wasReleasedThisFrame)
//                 OnShiftReleased?.Invoke();
//
//             if (_keyboard.ctrlKey.wasPressedThisFrame && _keyboard.sKey.wasPressedThisFrame)
//                 OnCtrlSPressed?.Invoke();
//             
//             if (_keyboard.ctrlKey.wasPressedThisFrame && _keyboard.oKey.wasPressedThisFrame)
//                 OnShiftOPressed?.Invoke();
//             
//             if (_keyboard.ctrlKey.wasPressedThisFrame && _keyboard.bKey.wasPressedThisFrame)
//                 OnShiftEPressed?.Invoke();
//
//
// #else
//             if (Input.GetKeyDown(KeyCode.LeftShift))
//                     OnShiftPressed?.Invoke();
//                 else if (Input.GetKeyUp(KeyCode.LeftShift))
//                     OnShiftReleased?.Invoke();
// #endif
//         }

        // private void OnButtonPressed(InputControl control)
        // {
        //     var d = control.device;
        //     if (d.displayName != "Keyboard")
        //         return;
        //     if (control.displayName == "Shift")
        //         OnShiftPressed?.Invoke();
        //     if (_lastControl == "Ctrl" && control.displayName == "S")
        //         OnCtrlSPressed?.Invoke();
        //
        //     _lastControl = control.displayName;
        // }

        public void Dispose()
        {
            OnShiftPressed = null;
            OnCtrlSPressed = null;
            OnShiftOPressed = null;
            OnShiftEPressed = null;
            m_EventListener?.Dispose();
        }
    }
}