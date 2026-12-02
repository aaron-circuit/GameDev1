using UnityEngine;

// Unit 2, Lecture 3. Unchanged from last week except for GetScoreValue.
public class MeleeEnemy : Enemy
{
    // The abstract method from Enemy, answered. Nothing new in the syntax --
    // this is an override like any other, it just had no base version.
    public override int GetScoreValue()
    {
        return 10;
    }

    public MeleeEnemy() : base("Melee", 4f, 60, EnemyType.Melee)
    {
        // weapon = new Weapon("Fists", 15);
    }

    public override void Shoot()
    {
        Debug.Log(objectName + " swings for " + weapon.damage);
    }
}
