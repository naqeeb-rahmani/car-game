using UnityEngine;
using UnityEngine.InputSystem;
using VectorMath;


public class Car : MonoBehaviour
{
    [SerializeField] float speed = 10.0f;
    [SerializeField] float rotationSpeed = 200.0f;
    bool crashed = false;

    Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        int dirY = 0;

        if (Keyboard.current.wKey.isPressed) dirY++;
        if (Keyboard.current.sKey.isPressed) dirY--;

        if (dirY != 0) //so the player can only rotate whilst moving
        {
            if (Keyboard.current.dKey.isPressed) transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
            if (Keyboard.current.aKey.isPressed) transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        }

        transform.Translate(0, -dirY * speed * Time.deltaTime, 0);

    }
  

}