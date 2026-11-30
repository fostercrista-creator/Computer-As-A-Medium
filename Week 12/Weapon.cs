using UnityEngine;
using UnityEngine.InputSystem;
public class Weapon : MonoBehaviour
{
    public float moveSpeed;
    private float speedX = 0f;
    private float speedY = 0f;

    public SpriteRenderer spriteRenderer;

    public Sprite weapon; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Start()
    {
    }
    // Update is called once per frame
    void Update()
    {
        Movement();
    }
    void Movement()
    {
        // Horizontal Movement
        if (Keyboard.current.aKey.isPressed)
        {
            speedX = -moveSpeed;
            transform.localScale = new Vector3(-1, 1, 1); 

        }
        else if (Keyboard.current.dKey.isPressed)
        {
            speedX = moveSpeed;
            transform.localScale = new Vector3(1, 1, 1);
        }
        else
        {
            speedX = 0;
        }

        // Vertical Movement
        if (Keyboard.current.wKey.isPressed)
        {
            speedY = moveSpeed;
            //transform.localScale = new Vector3(1, -1, 1);
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            speedY = -moveSpeed;
            //transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            speedY = 0;
        }
    }
}