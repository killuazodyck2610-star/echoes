using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 4f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        float moveX = 0f;
        float moveY = 0f;

       if (Input.GetKey(KeyCode.A)) moveX = -1;
       if (Input.GetKey(KeyCode.D)) moveX = 1;
       if (Input.GetKey(KeyCode.W)) moveY = 1;
       if (Input.GetKey(KeyCode.S)) moveY = -1;

       movement = new Vector2(moveX, moveY).normalized;

       anim.SetFloat("moveX", moveX);
       anim.SetFloat("moveY", moveY);
       anim.SetBool("iswalk", movement != Vector2.zero);
    }

     void FixedUpdate()
     {
       rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
     }
}
