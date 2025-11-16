using UnityEngine;

public class SC_DamageReceiver : MonoBehaviour, IEntity
{
    // Player HP
    public float playerHP = 100;
    public SC_CharacterController playerController;
    public SC_WeaponManager weaponManager;

    // Flag for dead state
    public bool isDead { get; private set; } = false;

    public void ApplyDamage(float points)
    {
        if (isDead) return; // prevent further damage

        playerHP -= points;

        if (playerHP <= 0)
        {
            playerHP = 0;
            isDead = true;

            // Stop player movement
            if (playerController != null)
                playerController.canMove = false;

            // Disable weapons
            if (weaponManager != null)
            {
                if (weaponManager.primaryWeapon != null)
                    weaponManager.primaryWeapon.ActivateWeapon(false);
                if (weaponManager.secondaryWeapon != null)
                    weaponManager.secondaryWeapon.ActivateWeapon(false);
            }
        }
    }
}
