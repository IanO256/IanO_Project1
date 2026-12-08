using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class UIPlayerInteraction : MonoBehaviour, IInteractable
{
    [SerializeField] private Camera playerCamera; //camera
    [SerializeField] public TextMeshProUGUI myText;
    [SerializeField] public float morality = 0.0f; // morality of player (e.g., Good/Evil)
    [SerializeField] public GameObject dialogBox;
    public static Action<float> moralityChange;
    private InputAction goodAction;
    private InputAction badAction;
    private InputAction action;
    public bool wasClicked;

    

    //code for camera rotation
    public Transform Player;
    public float MouseSensitivity = 3f;
    private Vector3 startingOffset;
    private Quaternion startingRotation;
    private float rotationAngle;
    private void Awake()
    {
        morality = 0.0f;

    }

    private void Start()
    {
        goodAction = InputSystem.actions.FindAction("Interact");
        action = InputSystem.actions.FindAction("NPCInteract");
        badAction = InputSystem.actions.FindAction("BadInteract");
        //code for camera rotation
        startingOffset = transform.position - Player.position;
        startingRotation = transform.rotation;
        LockCursor();
    }
    void Update()
    {
        //
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }
        if (action.WasPressedThisFrame())
        {
            LockCursor();
        }
        if(Cursor.lockState == CursorLockMode.Locked)
        {
            rotationAngle += Input.GetAxis("Mouse X") * MouseSensitivity;
        }
        InteractWithCharacter();


    if (wasClicked == true)
        {
            //Checks the result of the player interaction
            
            if (goodAction.WasPressedThisFrame())
            {
                morality++;
                myText.text = "You made the good choice!";
                moralityChange?.Invoke(morality);
                // GetComponent<MeshRenderer>().color = Color.blue;
                wasClicked = false;
                
                    dialogBox.SetActive(false);
                
                
            }
            else if (badAction.WasPressedThisFrame())
            {
                morality--;
                moralityChange?.Invoke(morality);
                myText.text = "You chose the Bad Choice.";
                wasClicked = false;
                
                dialogBox.SetActive(false);

            }
        }
    }
    void LateUpdate()
    {
        Quaternion rotation = Quaternion.Euler(0f, rotationAngle, 0f);
        transform.position = Player.position + rotation * startingOffset;
        transform.rotation = rotation * startingRotation;
    }


    private void InteractWithCharacter()
    {
        //will be false if all actions do not work. 
        
        
        if (action.WasPressedThisFrame())
        {
            
            // Create a ray from the center of the camera viewport
            Ray originRay = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit hit;
            
            
            if (Physics.Raycast(originRay, out hit))
            {
                

                // Try to find the IInteractable component on the hit object
                if (hit.collider.TryGetComponent(out IInteractable interactable))
                {

                    dialogBox.SetActive(true);
                        // UI prompt (e.g., "Press E to Interact for Good interaction, R for Bad")
                        Debug.Log("Will you choose the good or bad interaction?");
                        Debug.Log("Good Interaction = Press E");
                        Debug.Log("Bad Interaction = Press R");
                        myText.text = "Will you choose the good or bad interaction? " +
                            "Good Interaction = Press E. " +
                            "Bad Interaction = Press R. ";
                        wasClicked = true;

                }
            }
        }
        
       
        
    }
    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    
}