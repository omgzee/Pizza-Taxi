using Unity.VisualScripting;
using UnityEngine;

public class CollisionHandler : MonoBehaviour
{
    bool hasPizza;
    [SerializeField] float destroyDelay = 0.5f;
    [SerializeField] Sprite defaultCar;
    [SerializeField] Sprite carAfterPizzaTriggered;
    SpriteRenderer spriteRenderer;
    public ScoreManager scoremanager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("You hit something!");
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag==("Pizza") &&!hasPizza)
        {
            hasPizza = true;
            spriteRenderer.sprite = carAfterPizzaTriggered;
            Destroy(collision.gameObject, destroyDelay);
            Debug.Log("Pizza has been picked up,Please Deliver it to the Customer.");
           

        }

        if (collision.tag==("Customer") && hasPizza)
        {
            hasPizza = false;
            spriteRenderer.sprite = defaultCar;
            scoremanager.AddScore(10);
            Debug.Log("Pizza has been delivered,You Scored +10 pts!");
            Destroy(collision.gameObject, destroyDelay);



        }

    }

    
    


}
   
