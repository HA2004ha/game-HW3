using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChickenStorm
{
    /// <summary>Listens for the pause action regardless of game phase.</summary>
    public sealed class PauseDriver : MonoBehaviour
    {
        public ShipControls controls;

        private void Update()
        {
            if (controls == null) return;
            if (!controls.PausePressedThisFrame()) return;

            var gm = GameManager.Instance;
            if (gm == null) return;
            if (gm.Phase == GamePhase.Playing || gm.Phase == GamePhase.Paused) gm.TogglePause();
        }
    }
}
