using UnityEngine;
using UnityEngine.InputSystem;

namespace ChickenStorm
{
    /// <summary>
    /// Thin adapter over the ChickenInput action asset: the only place the
    /// New Input System is touched. Gameplay reads the actions through this.
    /// </summary>
    public sealed class ShipControls : MonoBehaviour
    {
        public InputActionAsset actions;

        public InputAction Move { get; private set; }
        public InputAction FirePrimary { get; private set; }
        public InputAction FireSecondary { get; private set; }
        public InputAction Pause { get; private set; }

        /// <summary>Test hook: when set, overrides keyboard movement each frame.</summary>
        public Vector2 SimulatedMove;
        public bool SimulateFire;
        public bool SimulateSecondaryEdge;

        private void OnEnable()
        {
            if (actions == null) return;
            var map = actions.FindActionMap("Ship");
            Move = map.FindAction("Move");
            FirePrimary = map.FindAction("FirePrimary");
            FireSecondary = map.FindAction("FireSecondary");
            Pause = map.FindAction("Pause");
            actions.Enable();
        }

        private void OnDisable()
        {
            if (actions != null) actions.Disable();
        }

        public Vector2 ReadMove()
        {
            var v = Move.enabled ? Move.ReadValue<Vector2>() : Vector2.zero;
            return SimulatedMove.sqrMagnitude > 0.0001f ? SimulatedMove : v;
        }

        public bool FireHeld()
        {
            var real = FirePrimary.enabled && FirePrimary.IsPressed();
            return real || SimulateFire;
        }

        public bool SecondaryPressedThisFrame()
        {
            var real = FireSecondary.enabled && FireSecondary.WasPressedThisFrame();
            if (SimulateSecondaryEdge)
            {
                SimulateSecondaryEdge = false;
                return true;
            }

            return real;
        }

        public bool PausePressedThisFrame()
        {
            return Pause.enabled && Pause.WasPressedThisFrame();
        }
    }
}
