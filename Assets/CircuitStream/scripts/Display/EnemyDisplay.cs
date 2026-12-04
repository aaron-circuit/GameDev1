using UnityEngine;

public class EnemyDisplay : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Enemy enemyDefinition; // shorthand inspector for new Enemy()

    public void SetSprite(Sprite sprite)
    {
        spriteRenderer.sprite = sprite;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Debug.Log($"{gameObject.name} is type: {enemyDefinition.enemyType.ToString()}");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
