using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public InputActionReference moveAction;
    public InputActionReference lookAction;
    float speed = 5f;
    float mouseSense = 0.4f;
    public PlayerInteraction playerInteractionScript;

    CharacterController controller;

    public MusicHandler sfxScript;
    bool moving;
    public Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void MovePlayer()
    {

        //mouse movement
        Vector2 mouseDirection = lookAction.action.ReadValue<Vector2>();
        transform.Rotate(0, mouseDirection.x * mouseSense, 0); 

        //WASD
        Vector2 direction = moveAction.action.ReadValue<Vector2>();
        Vector3 move = (transform.forward * direction.y) + (transform.right * direction.x);
        move.y = -1f;
        controller.Move(move * speed * Time.deltaTime);

        if (direction.sqrMagnitude > 0.1f)
        {
           moving = true; 
        }
        else
        {
            moving = false;
        }

        if (moving)
        {
            sfxScript.StartWalkingSFX();
        }
        else
        {
            sfxScript.StopWalkingSFX();
        }
        

    }

    // Update is called once per frame
    void Update()
    {
        if(playerInteractionScript.gaming == false && playerInteractionScript.isInPauseMenu == false && playerInteractionScript.isInShopMenu == false)
        {
            MovePlayer();
            Cursor.lockState = CursorLockMode.Locked;
        }

        animator.SetBool("isWalking", moving);
        
    }
}
