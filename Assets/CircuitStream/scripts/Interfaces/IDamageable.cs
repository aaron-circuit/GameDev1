// Unit 2, Lecture 3, Section 3.
//
// AN INTERFACE. A contract, and nothing else. No fields, no constructor, no
// method bodies -- just a list of what you must be able to do.
//
// Inheritance is about what something IS. An interface is about what
// something CAN DO. A Crate is not a PlayableObject and never will be, but
// it can certainly be shot.
//
// The I prefix is a C# convention, not a rule. Everyone follows it.
public interface IDamageable
{
    // No body. The semicolon is the whole method.
    void TakeDamage(int amount);
    bool IsAlive();
}
