using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public Button retryButton;
    public Button quitButton;
    public Image retryMenu;
    public TextMeshProUGUI retryText;
    public TextMeshProUGUI scoreText;
    int gameInt2;
    public PianoGame pianoGameScript;
    public PouringGame pouringGameScript;
    public CardRandomization cardGameScript;
    public PlayerInteraction playerInteractionScript;
    public CameraController camScript;

    public HUD hudScript;
    public MusicHandler musicScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        retryButton.onClick.AddListener(OnRetryButtonClick);
        quitButton.onClick.AddListener(OnQuitButtonClick);

        retryMenu.gameObject.SetActive(false);
    }

    void OnRetryButtonClick()
    {
        //0 = piano game
        //1 = pouring game
        //2 = card game
        //3 = burgeria game

        retryMenu.gameObject.SetActive(false);
        musicScript.LowerMusicVolume(false);

        if(gameInt2 == 0)
        {
            pianoGameScript.StartGame();
        }
        if(gameInt2 == 1)
        {
            pouringGameScript.StartGame();
        }
        if(gameInt2 == 2)
        {
            cardGameScript.StartCardGame();
        }
        if(gameInt2 == 3)
        {
            
        }


    }

    void OnQuitButtonClick()
    {
        retryMenu.gameObject.SetActive(false);
        //return player movement
        playerInteractionScript.gaming = false;
        Cursor.lockState = CursorLockMode.Locked;
        camScript.SwitchCam(gameInt2, 5);
        musicScript.StartMusic(0);
        musicScript.LowerMusicVolume(false);
        

        
    }

    public void MakeRetryMenuAppear(int gameInt, int score)
    {
        retryMenu.gameObject.SetActive(true);
        gameInt2 = gameInt;
        Cursor.lockState = CursorLockMode.None;
        hudScript.UpdatePlayerMoney(score);
        musicScript.LowerMusicVolume(true);
        //return player cursor

        //0 = piano game
        //1 = pouring game
        //2 = card game
        //3 = burgeria game


        if(gameInt == 0)
        {
            
            scoreText.text = "You got " + score + " points!";

            if(score == 0)
            {
                retryText.text = "You really played off key!";
            }
            else if(score >= 50)
            {
                retryText.text = "A true musician!";
            }
            else
            {
                retryText.text = "So melodic!";
            }
        }
        else if(gameInt == 1)
        {
            
            scoreText.text = "You got " + score + " points!";
            if(score == 0)
            {
                retryText.text = "You overfilled the glass!";
            }
            else if(score == 100)
            {
                retryText.text = "You were spot on!";
            }
            else
            {
                retryText.text = "Nice pouring!";
            }
        }
        else if(gameInt == 2)
        {
            
            scoreText.text = "You got " + score + " points!";
            if(score == 0)
            {
                retryText.text = "Better luck next time!";
            }
            else if(score >= 50)
            {
                retryText.text = "Amazing card skills!";
            }
            else
            {
                retryText.text = "Game Over!";
            }
        }
        else if(gameInt == 3)
        {
            retryText.text = "Game Over!";
            scoreText.text = "You got " + score + " points!";
        }

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
