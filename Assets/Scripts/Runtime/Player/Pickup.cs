using UnityEngine;

namespace ChickenStorm
{
    /// <summary>Gift boxes and food drops share one tiny pickup component.</summary>
    public sealed class Pickup : PooledBehaviour
    {
        public bool isWeaponGift;

        public void Collect()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Phase != GamePhase.Playing) return;

            if (isWeaponGift)
            {
                gm.UpgradePower();
                GameEvents.RaiseSound("powerup");
            }
            else
            {
                gm.AddFood(GameRules.FoodPerDrop);
                GameEvents.RaiseSound("pickup_food");
            }

            Release();
        }
    }
}
