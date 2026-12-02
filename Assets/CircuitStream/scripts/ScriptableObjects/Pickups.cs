using UnityEngine;

[CreateAssetMenu(fileName = "Pickups", menuName = "CircuitStream/Pickups")]
public class Pickups : ScriptableObject
{
    
    public string pickupName;
    public Sprite pickupIcon;
    public int pickupWeight; // Higher weight is more common

}
