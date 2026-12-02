// Unit 2, Lecture 5, Section 2.
//
// A power-up is a NAME and an EFFECT. The name is what the dictionary files
// it under. The effect is what Apply does to whoever picked it up.
//
// Apply is ABSTRACT, so every power-up has to say what it does -- the same
// shape as Enemy.GetScoreValue. That is on purpose: the dictionary stores
// PowerUps and never asks what kind each one is. Last lecture's idea, doing
// the work inside this lecture's data structure.
public abstract class PowerUp
{
    public string powerUpName;

    public PowerUp(string name)
    {
        powerUpName = name;
    }

    // No body. Every power-up answers this its own way.
    public abstract void Apply(PlayableObject target);
}
