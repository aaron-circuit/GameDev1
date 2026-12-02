// Unit 2, Lecture 3, Section 2. Unchanged tonight, and worth a look anyway.
//
// CurrentHealth is a PROPERTY: it looks like a field from the outside and
// runs like a method on the inside, so every change to health goes through
// the clamp in one place. That is why a Medkit in Section 2 cannot push
// you past your maximum, even though the Medkit knows nothing about
// maximums.
public class Health
{
    // The real storage. Private, so this file is the only one that can
    // touch it directly.
    private int currentHealth;

    // An AUTO-PROPERTY. The compiler writes the hidden field for you.
    // `private set` means: readable by anyone, writable only in here.
    public int MaxHealth { get; private set; }

    // A FULL PROPERTY: a getter and a setter that are really methods.
    // `value` is the keyword for whatever was assigned.
    public int CurrentHealth
    {
        get { return currentHealth; }

        private set
        {
            // The clamp now lives in ONE place, and nothing can go round it.
            if (value < 0)
            {
                currentHealth = 0;
            }
            else if (value > MaxHealth)
            {
                currentHealth = MaxHealth;
            }
            else
            {
                currentHealth = value;
            }
        }
    }

    public Health(int max)
    {
        MaxHealth = max;
        CurrentHealth = max;   // goes through the setter, like everything else
    }

    // Both of these got SHORTER. The clamping moved into the property, so
    // they only have to say what they mean.
    public void AddHealth(int amount)
    {
        CurrentHealth = CurrentHealth + amount;
    }

    public void DeductHealth(int amount)
    {
        CurrentHealth = CurrentHealth - amount;
    }

    public bool IsDead()
    {
        return CurrentHealth <= 0;
    }
}
