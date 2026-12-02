using UnityEngine;

// Unit 2, Lecture 5, Section 2. Reaches through to the Weapon, which is a
// public field on PlayableObject, so a boost does not need its own way in.
public class DamageBoost : PowerUp
{
    public int amount;

    public DamageBoost(string name, int amount) : base(name)
    {
        this.amount = amount;
    }

    public override void Apply(PlayableObject target)
    {
        // Debug.Log(target.objectName + "'s " + target.weapon.weaponName
        //     + " damage " + target.weapon.damage
        //     + " -> " + (target.weapon.damage + amount));

        // target.weapon.damage = target.weapon.damage + amount;
    }

    public override string ToString()
    {
        return "+" + amount + " damage";
    }
}
