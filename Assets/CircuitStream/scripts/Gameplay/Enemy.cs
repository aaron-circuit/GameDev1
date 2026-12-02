using System;
// Unit 2, Lecture 3, Sections 1 and 2.
//
// Enemy is abstract too, for the same reason PlayableObject is: "an enemy of
// no particular kind" is not a thing that should exist.
//
// GetScoreValue is an ABSTRACT METHOD. There is no sensible default -- the
// base class genuinely cannot know what a given enemy is worth -- so it
// refuses to guess and makes every subclass answer.
//
// It is a method tonight because properties are Section 2. Once you have
// them, this is better written as a property, and Section 2 shows how.
//
// Last week this was a hard-coded `GameStats.AddScore(10)`, which made a
// Machine Gunner worth exactly as much as the weakest thing in the game.
public abstract class Enemy : PlayableObject
{
    // TODO 8. One line, and it changes who this class has to know about:
    //
    public static event Action<Enemy> OnAnyEnemyDied;
    //
    // You will need `using System;` at the top of the file.

    public EnemyType type;

    // A semicolon where the body should be: every subclass MUST write this.
    // Same shape as the interface methods coming in Section 3.
    public abstract int GetScoreValue();

    public Enemy(string name, float speed, int maxHealth, EnemyType type)
        : base(name, speed, maxHealth)
    {
        this.type = type;
        GameStats.enemiesAlive++;
    }

    public override void Die()
    {
        base.Die();

        GameStats.enemiesAlive--;
        GameStats.enemiesKilled++;

        // Each enemy is now worth what it says it is worth.
        GameStats.AddScore(GetScoreValue());

        GameStats.LogKill(objectName + " down, +" + GetScoreValue());

        // TODO 8. The same news, announced instead of delivered:
        if (OnAnyEnemyDied != null)
        {
            OnAnyEnemyDied(this);
        }

        // Compare the four lines above this one. Each names exactly one place
        // the news has to go. This one names nobody.
    }
}
