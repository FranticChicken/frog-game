using UnityEngine;

public class MusicHandler : MonoBehaviour
{
    public AudioSource audioSrc;
    public AudioClip [] songs; 
    /*
        audio clips:
        0 = main jazz song
        1 = pouring game song 
        2 = card game song 
        3 = piano game song
        4 = burgeria
    */


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartMusic(0);
    }

    public void StopMusic()
    {
        audioSrc.Stop();
    }

    public void StartMusic(int song)
    {
        audioSrc.Stop();
        audioSrc.clip = songs[song];
        audioSrc.Play();
        audioSrc.volume = 1; 

    }

    public void LowerMusicVolume(bool volume)
    {
        if(volume == true){audioSrc.volume = 0.2f;}
        if(volume == false){audioSrc.volume = 1;}
    }

    

    



    // Update is called once per frame
    void Update()
    {
        
    }
}
