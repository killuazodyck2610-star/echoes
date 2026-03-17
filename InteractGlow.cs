using UnityEngine;

public class InteractGlow : MonoBehaviour
{
    public Sprite glowSprite;   // ảnh phát sáng
    private SpriteRenderer sr;

    bool playerNear = false;

    void Start()
    { 
        sr = GetComponent<SpriteRenderer>();
    
    }

    void Update()
    {
        if(playerNear && Input.GetKeyDown(KeyCode.E))
        {
            sr.sprite = glowSprite;
        }
        
     }
     void OnTriggerEnter2D(Collider2D other)
     {
         if(other.CompareTag("Player"))
         {
             playerNear = true;
            Debug.Log("Có thể bấm E");
         }
     }
     void OnTriggerExit2D(Collider2D other)
     {
          if(other.CompareTag("Player"))
          {
              playerNear = false;
          }
     }
}
