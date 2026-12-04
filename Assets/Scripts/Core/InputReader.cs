using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace NeonSiege
{
    /// <summary>
    /// Single place that reads input. Works with both the new Input System package and the
    /// legacy Input Manager, so the project runs whatever "Active Input Handling" is set to.
    /// </summary>
    public static class InputReader
    {
        public static Vector2 Move
        {
            get
            {
                Vector2 v = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
                var k = Keyboard.current;
                if (k != null)
                {
                    if (k.aKey.isPressed || k.leftArrowKey.isPressed) v.x -= 1f;
                    if (k.dKey.isPressed || k.rightArrowKey.isPressed) v.x += 1f;
                    if (k.sKey.isPressed || k.downArrowKey.isPressed) v.y -= 1f;
                    if (k.wKey.isPressed || k.upArrowKey.isPressed) v.y += 1f;
                }
                var pad = Gamepad.current;
                if (pad != null)
                {
                    Vector2 stick = pad.leftStick.ReadValue();
                    if (stick.sqrMagnitude > 0.04f) v = stick;
                }
#else
                if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) v.x -= 1f;
                if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) v.x += 1f;
                if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) v.y -= 1f;
                if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) v.y += 1f;
#endif
                return Vector2.ClampMagnitude(v, 1f);
            }
        }

        public static Vector2 PointerScreenPosition
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
                return Input.mousePosition;
#endif
            }
        }

        public static bool FireHeld
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                bool mouse = Mouse.current != null && Mouse.current.leftButton.isPressed;
                bool pad = Gamepad.current != null && Gamepad.current.rightTrigger.isPressed;
                return mouse || pad;
#else
                return Input.GetMouseButton(0);
#endif
            }
        }

        public static bool DashPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                bool key = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
                bool pad = Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;
                return key || pad;
#else
                return Input.GetKeyDown(KeyCode.Space);
#endif
            }
        }

        public static bool ConfirmPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var k = Keyboard.current;
                bool key = k != null && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame || k.rKey.wasPressedThisFrame);
                bool pad = Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame;
                return key || pad;
#else
                return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.R);
#endif
            }
        }

        public static bool PausePressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var k = Keyboard.current;
                return k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame);
#else
                return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
#endif
            }
        }
    }
}
