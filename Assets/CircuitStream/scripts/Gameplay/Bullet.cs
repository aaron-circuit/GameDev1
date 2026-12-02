using System.Collections.Generic;
using UnityEngine;

// Unit 2, Lecture 5, Section 1.
//
// A THIRD WAY IN. Last lecture this file learned to take a whole array of
// targets. Tonight it learns to take a List as well, and the method that
// actually deals the damage is still the same one line.
//
//   OccurDamage(target)    one thing
//   OccurDamage(targets)   an array of things
//   OccurDamage(targets)   a List of things
//
// Three front doors, one room. The compiler picks the door by what you hand
// it -- which is overloading, and it is decided while the code compiles, not
// while the game runs.
public class Bullet
{
    public float speed;
    public int damage;

    public Bullet(float speed, int damage)
    {
        this.speed = speed;
        this.damage = damage;
    }

    public void Move()
    {
        Debug.Log("Bullet travelling at " + speed);
    }

    public void OccurDamage(IDamageable target)
    {
        target.TakeDamage(damage);
    }

    public void OccurDamage(IDamageable[] targets)
    {
        foreach (IDamageable target in targets)
        {
            OccurDamage(target);
        }
    }

    // The new one. The body is a copy of the array version, because foreach
    // reads both the same way. In a real project you would write this once
    // for anything you can walk through -- that is a term 3 topic, and it is
    // worth knowing it exists.
    public void OccurDamage(List<IDamageable> targets)
    {
        foreach (IDamageable target in targets)
        {
            OccurDamage(target);
        }
    }
}
