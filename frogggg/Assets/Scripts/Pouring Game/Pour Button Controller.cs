using UnityEngine;

public class PourButtonController : MonoBehaviour
{
    private float pressTime;
    public PouringGame pouringGameScript;
    int index;

    public MusicHandler musicScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    public void StartTimer()
    {
        pressTime = Time.time;
        pouringGameScript.SetPourImageActive(true);
        musicScript.PlaySFX(2);
    }

    public void EndTimer()
    {

        float holdDuration = Time.time - pressTime;
        Debug.Log($"Held for: {holdDuration:F2} seconds");
        pouringGameScript.Pour(holdDuration, index);
        pouringGameScript.SetPourImageActive(false);
        pouringGameScript.SetIsCupMoving2(true);
        musicScript.StopSFX();
        musicScript.PlaySFX(0);
        
        
    }

    public void SetIndex(int i)
    {
        index = i;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
