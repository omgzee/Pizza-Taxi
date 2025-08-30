using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float steerSpeed = 5f;
    [SerializeField] float moveSpeed = 5f;

    [SerializeField] float slowSpeed = 10f;
    [SerializeField] float boostSpeed = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Movement();
    }

    private void Movement()
    {
        float forwardInput = Input.GetAxis("Vertical");
        float turnInput = Input.GetAxis("Horizontal");

        // Move forward/backward
        float moveAmount = forwardInput * moveSpeed * Time.deltaTime;
        transform.Translate(0, moveAmount, 0);

        // Only turn if moving
        if (Mathf.Abs(forwardInput) > 0.1f)
        {
            // Turning amount depends on forward input (normalizes reverse)
            float speedFactor = Mathf.Clamp(Mathf.Abs(moveAmount) * 10f, 0.5f, 1f);
            float turnAmount = turnInput * steerSpeed * Time.deltaTime * speedFactor;

            // Flip steering if going backwards
            if (forwardInput < 0)
                turnAmount = -turnAmount;

            transform.Rotate(0, 0, -turnAmount);
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
        {

        if (collision.CompareTag("Booster"))
        {
            moveSpeed = boostSpeed;

        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        moveSpeed = slowSpeed;
    }
}

        
    

    
    
        
    


