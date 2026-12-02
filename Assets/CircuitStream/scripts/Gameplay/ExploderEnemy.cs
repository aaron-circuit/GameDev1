using UnityEngine;

// Unit 2, Lecture 3.
//
// Explode now takes an IDamageable instead of a PlayableObject, so an
// exploder can take a cargo pod with it. Same one-word change as the Bullet.
public class ExploderEnemy : Enemy
{
    public int blastDamage = 40;

    public override int GetScoreValue()
    {
        return 25;
    }

    public ExploderEnemy() : base("Exploder", 6f, 20, EnemyType.Exploder)
    {
        //weapon = new Weapon("Self", blastDamage);
    }

    public override void Shoot()
    {
        Debug.Log(objectName + " has nothing to shoot with");
    }

    public void Explode(IDamageable target)
    {
        Debug.Log(objectName + " EXPLODES");
        target.TakeDamage(blastDamage);
        Die();
    }
}
