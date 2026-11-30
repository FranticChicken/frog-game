using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Text.RegularExpressions;
using System.Collections;


public class CardRandomization : MonoBehaviour
{
    public Image [] placedCardHolders;
    public Image [] playerCardHolders;
    public Sprite [] cardSprites;

    public Button dealButton;

    [HideInInspector]
    public Sprite[] placedCardsSprites;
    [HideInInspector]
    public Sprite [] playerCardsSprites;
    public GameObject cardGameObject;
    Coroutine cardCoroutine;
    public GameOverUI gameOverUIScript;

    
    public Image[] glowImages;

    int score;

    float timer;
    //float glowTimer;

    public TextMeshProUGUI timerText;

    //audio 
    public MusicHandler musicScript;

    public MoveCards card1MoveScript;
    public MoveCards card2MoveScript;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dealButton.onClick.AddListener(DealPlacedCards);
        //Sprite mySprite = new Sprite();
        //System.Object myObject = (System.Object)mySprite;
    }

    public void StartCardGame()
    {
        if(cardCoroutine != null)
        {
            StopCoroutine(cardCoroutine);
            cardCoroutine = null;
        }
       
        cardCoroutine = StartCoroutine(PlayCardGame());
    }

    public void ExitGame()
    {
        if(cardCoroutine!= null)
        {
            StopCoroutine(cardCoroutine);
            cardCoroutine = null;
            gameOverUIScript.MakeRetryMenuAppear(2, score);
            musicScript.PlaySFX(0);
            card1MoveScript.ResetCards();
            card2MoveScript.ResetCards();
            
        }

        cardGameObject.SetActive(false);
        
    }

    public IEnumerator PlayCardGame()
    {
        DealPlayerCards();
        DealPlacedCards();
        
        score = 0;
        Cursor.lockState = CursorLockMode.None;
        timer = 30;
        cardGameObject.SetActive(true);
        for (int i = 0; i < playerCardHolders.Length; i++)
        {
            playerCardHolders[i].gameObject.SetActive(true);
        }
        for (int i = 0; i < placedCardHolders.Length; i++)
        {
            placedCardHolders[i].gameObject.SetActive(true);
        }
        
        while(timer > 0f)
        {

            timer -= Time.deltaTime;
            timerText.text = "0:" + Mathf.CeilToInt(timer).ToString();
            yield return null;
        }
        
        ExitGame();
    }
    
    void DealPlacedCards()
    {
        //choose 4 cards from deck with no repeats
        
        
        

        //InputActionReference[] requiredSequence = new InputActionReference[arrowImageHolders.Length];
        placedCardsSprites = new Sprite[placedCardHolders.Length];
        Sprite [] spritesToCheck = new Sprite[placedCardHolders.Length];
        
        for (int i = 0; i < placedCardHolders.Length; i++)
        {
            bool checkedForDuplicates = false; 
            
            while(checkedForDuplicates == false)
            {
                
                
                int randomIndex = UnityEngine.Random.Range(0, cardSprites.Length);
                spritesToCheck[i] = cardSprites[randomIndex]; 

                Match placedCardValue = Regex.Match(spritesToCheck[i].texture.name, @"\d+");
                int parsedPlacedCardValue = int.Parse(placedCardValue.Value);

                bool check1 = false;
                bool check2 = false;
                bool check3 = false;
                bool check4 = false;

                if(spritesToCheck[0] != null && i != 0)
                {
                    Match  parse = Regex.Match(spritesToCheck[0].texture.name, @"\d+");
                    int value = int.Parse(parse.Value);

                    if(parsedPlacedCardValue != value)
                    {
                        check1 = true;
                    }

                }
                else if(spritesToCheck[0] == null || i == 0)
                {
                    check1 = true;
                }

                if(spritesToCheck[1] != null && i != 1)
                {
                    Match  parse = Regex.Match(spritesToCheck[1].texture.name, @"\d+");
                    int value = int.Parse(parse.Value);

                    if(parsedPlacedCardValue != value)
                    {
                        check2 = true;
                    }

                }
                else if(spritesToCheck[1] == null || i == 1)
                {
                    check2 = true;
                }

                if(spritesToCheck[2] != null && i != 2)
                {
                    Match  parse = Regex.Match(spritesToCheck[2].texture.name, @"\d+");
                    int value = int.Parse(parse.Value);

                    if(parsedPlacedCardValue != value)
                    {
                        check3 = true;
                    }

                }
                else if(spritesToCheck[2] == null || i == 2)
                {
                    check3 = true;
                }

                if(spritesToCheck[3] != null && i != 3)
                {
                    Match  parse = Regex.Match(spritesToCheck[3].texture.name, @"\d+");
                    int value = int.Parse(parse.Value);

                    if(parsedPlacedCardValue != value)
                    {
                        check4 = true;
                    }

                }
                else if(spritesToCheck[3] == null || i == 3)
                {
                    check4 = true;
                }
                if(check1 && check2 && check3 && check4)
                {
                    checkedForDuplicates = true;
                    placedCardsSprites[i] = spritesToCheck[i];  
                }

                
            
            }
            
        }

        for (int i = 0; i < placedCardHolders.Length; i++ )
        {
            placedCardHolders[i].sprite = placedCardsSprites[i];
            placedCardHolders[i].preserveAspect = true;
        }
        
        //send placed cards info (array) to dropping script

       
        StartCoroutine(musicScript.PlayDealingSFX());
    }

    void DealPlayerCards()
    {
        //choose 2 cards from deck with no repeats
        playerCardsSprites = new Sprite[playerCardHolders.Length];
        
        for (int i = 0; i < playerCardHolders.Length; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, cardSprites.Length);
            playerCardsSprites[i] = cardSprites[randomIndex]; 
        }

        for (int i = 0; i < playerCardHolders.Length; i++ )
        {
            playerCardHolders[i].sprite = playerCardsSprites[i];
            playerCardHolders[i].preserveAspect = true;
        }
    }
    

    public void UpdateCards(int placedCardIndex, int playerCardIndex)
    {
        //placed card turns into dropped card
        placedCardHolders[placedCardIndex].sprite = playerCardHolders[playerCardIndex].sprite;
        score +=5;
        
        StartCoroutine(GlowCard(placedCardIndex));
        musicScript.PlaySFX(1);
        //dropped card is given random sprite
        int randomIndex = UnityEngine.Random.Range(0, cardSprites.Length);
        playerCardsSprites[playerCardIndex] = cardSprites[randomIndex];
        playerCardHolders[playerCardIndex].sprite = playerCardsSprites[playerCardIndex];
        
    }

    public IEnumerator GlowCard(int placedCardIndex)
    {
        //animate
        float glowTimer = 2f;
        glowImages[placedCardIndex].gameObject.SetActive(true);

        while(glowTimer > 0f)
        {
            
            glowTimer -= Time.deltaTime;
            
            yield return null;
        }

        glowImages[placedCardIndex].gameObject.SetActive(false);
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
