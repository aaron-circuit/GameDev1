using UnityEngine;

// Unit 2, Lecture 4, Section 2. The overloading lecture finally reaches the
// file that has been overloaded since Lecture 1.
//
// TWO ADDITIONS.
//
// 1. CONSTRUCTOR CHAINING. The short constructor used to repeat all three
//    assignments with a default bulletSpeed. Now it hands the work to the
//    long one with `: this(...)` and has an empty body. One constructor that
//    assigns, two ways to call it.
//
// 2. Shoot(int count). Same name, different parameter list. The burst loop
//    used to live inside MachineGunEnemy; now every weapon in the game can
//    fire a burst, and the loop is written once.
public class Weapon
{
    public string weaponName;

    public WeaponDamage damage;

    public float bulletSpeed;

    // `: this(...)` calls the OTHER constructor in this same class. Compare
    // `: base(...)`, which calls the one in the parent. Same syntax, same
    // idea, different direction.
    public Weapon(string name, WeaponDamage damage) : this(name, damage, 10f)
    {
    }

    // The only constructor that actually assigns anything.
    public Weapon(string name, WeaponDamage damage, float bulletSpeed)
    {
        weaponName = name;
        this.damage = damage;
        this.bulletSpeed = bulletSpeed;
    }

    public void SetDamage(WeaponDamage newDamage)
    {
        damage = newDamage;
    }

    public void Shoot()
    {
        Debug.Log(weaponName + " fires for " + damage.damageAmount + " damage (" + damage.damageType + ")");
    }

    // An OVERLOAD: same name, different parameters. It calls its own sibling,
    // so there is still exactly one line in this class that logs a shot.
    public void Shoot(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Shoot();
        }
    }
}
