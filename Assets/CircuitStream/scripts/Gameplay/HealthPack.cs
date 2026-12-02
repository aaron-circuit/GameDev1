// Unit 2, Lecture 5, Section 2. One of the three things on the shelf.
//
// ToString() is an override of object.ToString(), same as last lecture. It
// returns the EFFECT, not the name, so the catalogue can print the name and
// the effect side by side without saying either twice.
public class HealthPack : PowerUp
{
    public int amount;

    public HealthPack(string name, int amount) : base(name)
    {
        this.amount = amount;
    }

    public override void Apply(PlayableObject target)
    {
        target.Heal(amount);
    }

    public override string ToString()
    {
        return "+" + amount + " health";
    }
}
