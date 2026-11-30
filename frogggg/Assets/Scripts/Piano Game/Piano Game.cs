using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;
using System.Security.Cryptography;


public class PianoGame : MonoBehaviour
{
    
    public Image [] arrowImageHolders;
    public Sprite arrowUpSprite;
    public Sprite arrowDownSprite;
    public Sprite arrowRightSprite;
    public Sprite arrowLeftSprite;
    
    public GameObject pianoGameObject;
    

    public TextMeshProUGUI timerText;

    float inputTimer;
    float timeLeft = 1.5f;

    public InputActionReference rightArrowInput;
    public InputActionReference leftArrowInput;
    public InputActionReference downArrowInput;
    public InputActionReference upArrowInput;

    //audio
    public MusicHandler musicScript;

    public PlayerInteraction playerInteractionScript;

    [HideInInspector]
    public bool isPlayingPianoGame;

    Coroutine pianoCoroutine;

    public GameOverUI gameOverUIScript;
    int score; 
    float timerTextTimer;

    float newTimer;
    float newTimeLeft = 1.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void StartGame()
    {
        if(pianoCoroutine != null)
        {
            StopCoroutine(pianoCoroutine);
        }
        pianoCoroutine = StartCoroutine(PlayPianoGame());
    }

    public void ExitGame()
    {
       if(pianoCoroutine != null)
        {
            StopCoroutine(pianoCoroutine);
            pianoCoroutine = null;
            gameOverUIScript.MakeRetryMenuAppear(0, score);
        }

        //prepare for out of minigame experience lol
        //music
        //ui
        pianoGameObject.SetActive(false);
    }

    public IEnumerator PlayPianoGame()
    {
        //lock cursor
        Cursor.lockState = CursorLockMode.None;

        //make UI elements appear
        pianoGameObject.SetActive(true);

        musicScript.StartMusic(3);
        
        score = 0;

        isPlayingPianoGame = true;

        //set array of possible inputs
        InputActionReference[] inputPool = new InputActionReference[] 
        { 
            rightArrowInput, 
            leftArrowInput, 
            downArrowInput, 
            upArrowInput 
        };

        while (isPlayingPianoGame)
        {
            
        
            //set array that will change the required inputs each interaction
            InputActionReference[] requiredSequence = new InputActionReference[arrowImageHolders.Length];

            //choose random input required
            for (int i = 0; i < requiredSequence.Length; i++)
            {
                int randomIndex = UnityEngine.Random.Range(0, inputPool.Length);
                requiredSequence[i] = inputPool[randomIndex]; 
            }

            //show the input required through UI images
            SetArrowImagePositions(requiredSequence);

            //start timer at 0
            inputTimer = 0;
            //timerTextTimer = 1;
            //timerText.text = "0:00";
            newTimer = 0;
            
            bool failedInputs = false;

            //go through the array of actions and make sure player has pressed those keys in that order before time runs out
            for(int i = 0; i < requiredSequence.Length; i++)
            {
                InputAction currentRequiredInput = requiredSequence[i].action;
                bool inputCompleted = false;
                

                
                while(inputTimer < timeLeft && inputCompleted == false && failedInputs == false)
                {
                    
                    newTimer += Time.deltaTime;
                    Color tempColour = Color.white;
                    tempColour.a = 0.2f;
                    
                    if(newTimer < 0.5f)
                    {
                        tempColour = Color.yellow;
                        arrowImageHolders[i].color = tempColour;
                    }
                    else if(newTimer >= 0.5f && newTimer < 1)
                    {
                        tempColour = Color.orange;
                        arrowImageHolders[i].color = tempColour;
                    }
                    else if(newTimer >= 1 && newTimer < 1.5f)
                    {
                        tempColour = Color.red;
                        arrowImageHolders[i].color = tempColour;
                    }
                    else if(newTimer >= 1.5f)
                    {
                        tempColour = Color.white;
                        arrowImageHolders[i].color = tempColour;
                    }
                    

                    if (currentRequiredInput.WasPressedThisFrame() && newTimer > newTimeLeft)
                    {
                        inputCompleted = true;
                        
                        tempColour.a = 0f;
                        arrowImageHolders[i].color = tempColour;
                        inputTimer = 0;
                        //timerTextTimer = 1;
                        //timerText.text = "0:00";
                        newTimer = 0;
                        
                    }
                    else if(upArrowInput.action.WasPressedThisFrame() || downArrowInput.action.WasPressedThisFrame() 
                    || rightArrowInput.action.WasPressedThisFrame() || leftArrowInput.action.WasPressedThisFrame())
                    {
                        
                        
                        musicScript.StopMusic();
                        musicScript.PlaySFX(0);
                        failedInputs = true;
                        break;
                    }
                    
                    if(newTimer > newTimeLeft)
                    {
                        inputTimer += Time.deltaTime;
                        //timerTextTimer -= Time.deltaTime;
                        //timerText.text = "0:0" + Mathf.CeilToInt(timerTextTimer).ToString();
                    }
                   
                    yield return null;
                }

                //time check
                if(failedInputs || inputTimer >= timeLeft)
                {
                    
                
                    musicScript.StopMusic();
                    
                    musicScript.PlaySFX(0);
                    failedInputs = true;
                    break;
                }
                
            }

            if (failedInputs)
            {
                isPlayingPianoGame = false;
            }
            else
            {
                score += 5;
                
                musicScript.PlaySFX(1);
            }
        }

        ExitGame();
    }
    

    
    
    void SetArrowImagePositions(InputActionReference[] newArrowInputs)
    {
        for (int i = 0; i < newArrowInputs.Length; i++)
        {
            string actionName = newArrowInputs[i].action.name;

            //set sprite based on action name in randomized action array
            if (actionName.Contains("Right")) arrowImageHolders[i].sprite = arrowRightSprite;
            else if (actionName.Contains("Left")) arrowImageHolders[i].sprite = arrowLeftSprite;
            else if (actionName.Contains("Down")) arrowImageHolders[i].sprite = arrowDownSprite;
            else if (actionName.Contains("Up")) arrowImageHolders[i].sprite = arrowUpSprite;
            
            // make fully visable
            //Color tempColour = arrowImageHolders[i].color;
            Color tempColour = Color.white;
            tempColour.a = 0.2f;
            arrowImageHolders[i].color = tempColour;
            
        }
    }

    

    // Update is called once per frame
    void Update()
    {
     Debug.Log(newTimer);   
    }
    
}
