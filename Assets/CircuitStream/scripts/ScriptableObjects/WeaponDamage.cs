using UnityEngine;

[CreateAssetMenu(fileName = "WeaponDamage", menuName = "CircuitStream/Weapons/WeaponDamage")]
public class WeaponDamage : ScriptableObject
{
    public float damageAmount;
    public int numberOfShots;
    public DamageType damageType;
    public GameObject weaponEquippedPrefab;

    public enum DamageType
    {
        Physical,
        Fire,
        Explosive,
        Energy
    }
}
