using UnityEngine;

public class PickupDisplay : MonoBehaviour
{

    [SerializeField] private SpriteRenderer spriteRenderer;


    public void SetSprite(Sprite sprite)
    {
        spriteRenderer.sprite = sprite;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
