using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;



public class PouringGame : MonoBehaviour
{
    //images
    public Image glassCupImage;
    public Image liquidFill;
    public Image bottleImage;
    public Image liquidPouringImage;

    //text
    public TextMeshProUGUI scoreText;

    //fill mechanic
    public float amountFilled, maxFill;

    //[SerializeField]
    //private RectTransform liquidFillRect;

    //[SerializeField]
    //private RectTransform glassRect;

    public GameObject [] glassStuff;
    public RectTransform [] liquidFillRects;
    public RectTransform [] glassRects;
    public RectTransform [] fillReferences;

    //buttons
    public Button pourButton;

    //demo 
    bool demo = true;
    

    //cup moving animation
    bool isCupMoving = false;
    bool isCupMoving2 = false;
    Vector2 targetPosition;

    [SerializeField]
    private RectTransform glassStuffRect;
    
    public float moveSpeed = 100f;

    public GameObject pouringGameObject;

    public PlayerInteraction playerInteractionScript;

    Coroutine pouringCoroutine;

    public GameOverUI gameOverUIScript; 
    public GameObject mainPouringGameObject;
    int score;

    public PourButtonController pourButtonControllerScript; 

    //audio
    public MusicHandler musicScript;

    Vector2 originalGlassStuffPos;
    bool soundPlayed = false;
    bool soundPlayed2 = false;
    public Image[] overfillAnimations;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        originalGlassStuffPos = glassStuffRect.anchoredPosition;
        
    }

    public void StartGame()
    {
        if(pouringCoroutine != null)
        {
            StopCoroutine(pouringCoroutine);
            pouringCoroutine = null;
            overfillAnimations[0].gameObject.SetActive(false);
            overfillAnimations[1].gameObject.SetActive(false);
            overfillAnimations[2].gameObject.SetActive(false);
        }
        
        pouringCoroutine = StartCoroutine(PlayPouringGame());
    }

    public void ExitGame()
    {
        if(pouringCoroutine != null)
        {
            StopCoroutine(pouringCoroutine);
            pouringCoroutine = null;
            gameOverUIScript.MakeRetryMenuAppear(1, score);
            glassStuffRect.anchoredPosition = originalGlassStuffPos;
            soundPlayed = false;
            soundPlayed2 = false;
            overfillAnimations[0].gameObject.SetActive(false);
            overfillAnimations[1].gameObject.SetActive(false);
            overfillAnimations[2].gameObject.SetActive(false);
            glassStuff[0].gameObject.SetActive(false);
            glassStuff[1].gameObject.SetActive(false);
            glassStuff[2].gameObject.SetActive(false);
            
        }
        overfillAnimations[0].gameObject.SetActive(false);
        overfillAnimations[1].gameObject.SetActive(false);
        overfillAnimations[2].gameObject.SetActive(false);
        glassStuff[0].gameObject.SetActive(false);
        glassStuff[1].gameObject.SetActive(false);
        glassStuff[2].gameObject.SetActive(false);
        mainPouringGameObject.SetActive(false);
        musicScript.StopSFX();

    }



    public IEnumerator PlayPouringGame()
    {
        pouringGameObject.SetActive(true);
        yield return null;
        Cursor.lockState = CursorLockMode.None; 
        scoreText.gameObject.SetActive(false);
        score = 0;
        pourButton.gameObject.SetActive(false);
        liquidPouringImage.gameObject.SetActive(true);
        

        amountFilled = 0;
        int randomIndex = UnityEngine.Random.Range(0, liquidFillRects.Length);
        glassStuff[randomIndex].SetActive(true);
        pourButtonControllerScript.SetIndex(randomIndex);
        SetMaxFill(randomIndex);
        SetFillAmount(randomIndex);
        

        demo = true;
        float demotimer = 2.0f;

        //targetPosition = new Vector2(targetX, targetY);
        //targetX = 0;
        //targetY = -200f;
        

        while(demo)
        {
            amountFilled += (25 * Time.deltaTime);
            SetFillAmount(randomIndex);
            if (!soundPlayed2)
            {
                musicScript.StopSFX();
                musicScript.PlaySFX(2);
                soundPlayed2 = true;

            }
            
            if (amountFilled >= maxFill)
            {
                liquidPouringImage.gameObject.SetActive(false);
                
            
                //pause after the demo before it is the players turn
                demotimer -= Time.deltaTime;
                if( demotimer <= 0)
                {
                    amountFilled = 0;
                    SetFillAmount(randomIndex);
                    //isCupMoving = true;
                    if (!soundPlayed)
                    {
                        musicScript.StopSFX();
                        musicScript.PlaySFX(0);
                        soundPlayed = true;
                    }
                    demo = false;
                }
                
            }

            //PourDemo();
            //break;
            yield return null;
        }

        isCupMoving = true; 

        while(isCupMoving)
        {
            MoveCupUp(false);

            if(glassStuffRect.anchoredPosition.y <= -250)
            {
                isCupMoving = false;
                SetPourButtonActive(true);
            }
            yield return null;
        }

        while(isCupMoving2 == false)
        {
            yield return null;
        }
        if(amountFilled > maxFill)
        {
            overfillAnimations[randomIndex].gameObject.SetActive(true);
        }
        
        while(isCupMoving2 == true)
        {
            MoveCupUp(true);
            SetPourButtonActive(false);

            if(glassStuffRect.anchoredPosition.y >= 27)
            {
                isCupMoving2 = false;
                
            }
            yield return null;
        }
        
        
        if(amountFilled == maxFill)
        {
            score = 100;
        }
        else if(amountFilled <= maxFill / 4)
        {
            score = 1;
        }
        else if(amountFilled <= maxFill/2 && amountFilled > maxFill / 4)
        {
            score = 5;
        }
        else if(amountFilled <= maxFill/4 * 3 && amountFilled > maxFill/2)
        {
            score = 10;
        }
        else if(amountFilled < maxFill && amountFilled > maxFill/ 4 * 3)
        {
            score = 35;
        }
        else
        {
            score = 0;
        }



        yield return new WaitForSeconds(3.0f);


        
        ExitGame();
    }

    //sets the max fill height to the same as the glass height (important for when we change the glass later)
    public void SetMaxFill(int index)
    {
        
        maxFill = fillReferences[index].rect.height;
    }

    //visually shows how filled the glass is
    public void SetFillAmount(int index)
    {
        float newHeight = (amountFilled / maxFill) * maxFill;

        if(amountFilled > maxFill)
        {
            //if the amount filled is more than the glass height, do not overfill)
            liquidFillRects[index].sizeDelta = new Vector2(fillReferences[index].rect.width, maxFill);
        }
        else
        {
            //otherwise just show normal filled amount visually
            liquidFillRects[index].sizeDelta = new Vector2(fillReferences[index].rect.width, newHeight);
        }
    }

    //makes the amount filled based off time the player poured
    //function called in the Pour Button Controller script
    public void Pour(float timePoured, int index) 
    {
        amountFilled = timePoured * 25;
        SetFillAmount(index);
    }
    
    
    

    public void MoveCupUp(bool moveUp)
    {
        if(moveUp == true)
        {

            glassStuffRect.anchoredPosition += new Vector2(0, moveSpeed * Time.deltaTime);
        }
        else if(moveUp == false)
        {
            
            glassStuffRect.anchoredPosition -= new Vector2(0, moveSpeed * Time.deltaTime);
        }
    }


    
    public void SetPourImageActive(bool active)
    {
        liquidPouringImage.gameObject.SetActive(active);
    }

    public void SetPourButtonActive(bool active)
    {
        pourButton.gameObject.SetActive(active);
    }

    public void SetIsCupMoving2(bool isIt)
    {
        isCupMoving2 = isIt;
    }
    // Update is called once per frame
    void Update()
    {
        
            
        

    }
    
}
