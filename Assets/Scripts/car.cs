using UnityEngine;
using UnityEngine.InputSystem;


public class car : MonoBehaviour
{
    [SerializeField] float speed = 10.0f;
    [SerializeField] bool crashed = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 direction = new Vector2(0, 0);

        /*if(Input.GetKey(KeyCode.W)){
            direction.y += 1;
        }
        if(Input.GetKey(KeyCode.S)){
            direction.y -= 1;
        }
        if(Input.GetKey(KeyCode.A)){
            direction.x -= 1;
        }
        if(Input.GetKey(KeyCode.D)){
            direction.y += 1;
        }*/ //this is old input and is deprecated

        if(Keyboard.current.wKey.IsPressed()){
            direction.y += 1;
        }

        direction.Normalize();

        GetComponent<Rigidbody2D>().linearVelocity = direction * speed;

    }
  

}
