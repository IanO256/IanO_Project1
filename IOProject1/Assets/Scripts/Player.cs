
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    private InputAction moveAction;

    //change camera direction
    public Transform cameraTransform;
   

    private void Awake()
    {
        
       
    }

    private void Update()
    {

        Move();

    }

    private void Move()
    {
 
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();
        Vector3 adjustedMove = (camForward * moveValue.y) + (camRight * moveValue.x);
        transform.position += speed * Time.deltaTime * adjustedMove;
    }
    private void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        UIPlayerInteraction.moralityChange += changeMorality;
    }

    private void changeMorality(float newMorality)
    {
        Debug.Log("was here");
        Renderer renderer = GetComponent<Renderer>();
        if(newMorality < 0)
        {
            renderer.material.color = Color.red;
        }
        else if (newMorality > 0)
        {
            renderer.material.color = Color.blue;
            Debug.Log("blue");
        }
        else if(newMorality == 0)
        {
            renderer.material.color = Color.purple;
        }
        
    }
    private void OnDestroy()
    {
        UIPlayerInteraction.moralityChange -= changeMorality;
    }
    
}