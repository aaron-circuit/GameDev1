using UnityEngine;

// Unit 2, Lecture 5, Section 2.
//
// ONE ADDITION TONIGHT: Heal(int).
//
// The Health object is protected, so a power-up has no way to reach it.
// This is that way in, and it goes through Health.AddHealth, which means
// the clamp from Lecture 3 still applies -- a Medkit cannot push you past
// your maximum.
//
// ToString() is still here from last lecture, still doing the printing in
// GameStats.Scan, and it now prints out of a List instead of an array
// without noticing.
[System.Serializable]
public abstract class PlayableObject : IDamageable
{
    public string objectName;
    public float speed;

    protected Health health;
    public Weapon weapon;

    public PlayableObject(string name, float speed, int maxHealth)
    {
        objectName = name;
        this.speed = speed;
        health = new Health(maxHealth);
    }


    public virtual void Shoot()
    {
        weapon.Shoot();
    }

    public virtual void TakeDamage(int amount)
    {
        health.DeductHealth(amount);
        Debug.Log(objectName + " took " + amount + ", now on " + health.CurrentHealth);

        if (health.IsDead())
        {
            Die();
        }
    }

    public virtual void Die()
    {
        Debug.Log(objectName + " died");
    }

    // Section 2 needs a way in to the Health object, which is protected and
    // staying that way. One signature, no float version: healing by points
    // and healing by a fraction of max are different jobs, so they would get
    // different names rather than the same name twice.
    public virtual void Heal(int amount)
    {
        health.AddHealth(amount);
        Debug.Log(objectName + " healed " + amount + ", now on " + health.CurrentHealth);
    }

    public bool IsAlive()
    {
        return !health.IsDead();
    }

    // `override`, because object.ToString() already exists and is virtual.
    // The default returns the class name, which is why an un-overridden
    // Debug.Log(thing) prints "MeleeEnemy" and nothing else.
    public override string ToString()
    {
        return objectName + " " + health.CurrentHealth + "/" + health.MaxHealth;
    }
}
