using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    public InputActionReference interactAction;
    public InputActionReference escapeAction; 
    public InputActionReference tabAction;
    public PianoGame pianoGameScript;
    public PouringGame pouringGameScript;
    public CardRandomization cardGameScript;

    public GameObject cardGameObject;
    public GameObject pianoGameObject;
    public GameObject pouringGameObject;

    bool canGame;
    float rayDistance = 10.0f;
    [HideInInspector]
    public bool gaming;
    public bool playingPouringGame;

    //audio
    public MusicHandler musicScript;

    public Image pauseMenu; 

    public Image shopMenu;

    public bool isInShopMenu;
   

   public bool isInPauseMenu;
   public CameraController camScript;
    public GameObject rayRef;

    public MusicHandler sfxScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isInPauseMenu = false;
        isInShopMenu = false;
        canGame = false;
        gaming = false;
        playingPouringGame = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("GameTrigger"))
        {
           canGame = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("GameTrigger"))
        {
            canGame = false;
        }
        
    }

    //if player is in trigger collider and looking at correct object while pressing E

    // Update is called once per frame
    void Update()
    {

        if (canGame)
        {
            
        
            RaycastHit hit;

            
            if (Physics.Raycast(rayRef.transform.position, transform.forward, out hit, rayDistance, ~LayerMask.GetMask("Player")))
            {
                // Check if the hit object has the specific tag
                if (hit.collider.CompareTag("PourGame"))
                {
                    if (interactAction.action.WasPressedThisFrame())
                    {
                        Debug.Log("Playing Game");
                        gaming = true;
                        playingPouringGame = true;
                        pouringGameScript.StartGame();
                        camScript.SwitchCam(1,15);
                        musicScript.StartMusic(1);
                        sfxScript.StopWalkingSFX();
                        
                    }
                    
                }

                if (hit.collider.CompareTag("PianoGame"))
                {   
                    if (interactAction.action.WasPressedThisFrame())
                    {
                        gaming = true;
                        Debug.Log("Playing Game");
                        pianoGameScript.StartGame();
                        camScript.SwitchCam(0,15);
                        //musicScript.StartMusic(3);
                        sfxScript.StopWalkingSFX();
                    }
                    
                }

                if (hit.collider.CompareTag("CardGame"))
                {
                    if (interactAction.action.WasPressedThisFrame())
                    {
                        Debug.Log("Playing Game");
                        gaming = true;
                        cardGameScript.StartCardGame();
                        camScript.SwitchCam(2,15);
                        musicScript.StartMusic(2);
                        sfxScript.StopWalkingSFX();
                        //start game in proper script
                    }
                    
                }
            }
        }

        // Draw the ray in the scene
        Debug.DrawRay(rayRef.transform.position, transform.forward * rayDistance, Color.red);

        if (escapeAction.action.WasPressedThisFrame())
        {
            Cursor.lockState = CursorLockMode.None;
            cardGameObject.SetActive(false);
            cardGameScript.ExitGame();

            pouringGameScript.ExitGame();

            pianoGameObject.SetActive(false);
            pianoGameScript.ExitGame();
            musicScript.LowerMusicVolume(true);
            if(gaming == false)
            {
                sfxScript.StopWalkingSFX();
            }
            
            //gaming = false;
            //playingPouringGame =false;
            
            if(gaming == false && isInShopMenu == false)
            {
                isInPauseMenu = true;
                pauseMenu.gameObject.SetActive(true);
            }
        }


        if(gaming == true)
        {
            //audioSrc.Pause();
            
        }
        else
        {
            //musicScript.StartMusic(0);
        }

        if (tabAction.action.WasPressedThisFrame())
        {
            if(gaming == false && isInPauseMenu == false)
            {
                shopMenu.gameObject.SetActive(true);
                isInShopMenu = true;
                Cursor.lockState = CursorLockMode.None;
            }
        }
    }
}
