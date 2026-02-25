using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class player : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] float moveSpeed;
    Rigidbody2D rb;

    [SerializeField] InputSys inputSys;

    //public DodgerAttributes PlayerAttributes; - 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //PlayerAttributes = new DodgerAttributes(3, 3, 0);
    }

    void Update()
    {
      int moveDir = 0;

      Vector2 screenPos;

      if (inputSys.IsPressing(out screenPos))
        {
            Vector3 touchPos = Camera.main.ScreenToWorldPoint
                (new Vector3(screenPos.x, screenPos.y, 0f));

            if (touchPos.x < 0)
            {
                moveDir = -1;
            }
            else
            {
                moveDir = 1;
            }
        }  

        Vector3 viewportPos = Camera.main.WorldToViewportPoint(rb.position);

        if ((viewportPos.x <= 0f && moveDir < 0) || (viewportPos.x >= 1f && moveDir > 0))
        {
            moveDir = 0;
        }

        rb.linearVelocityX = moveDir * moveSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            //PlayerAttributes.DodgerCurrentHealth =- 1;
            //if (PlayerAttributes.DodgerCurrentHealth <= 0)
            //{
               //SceneManager.LoadScene(0); 
            //}
            SceneManager.LoadScene(0);
        }
    }
    
}
