using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    
    public string weaponName;
    public WeaponDamage damage;

    private void OnTriggerEnter(Collider other)
    {
        // Logic for when the player collides with the weapon pickup
        PlayerDisplay playerDisplay;
        if (other.gameObject.TryGetComponent<PlayerDisplay>(out playerDisplay))
        {
            playerDisplay.EquipWeapon(weaponName, damage);
            Destroy(gameObject);
        }
    }



}
