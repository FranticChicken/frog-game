using System.Collections;
using System.Xml.Serialization;
using UnityEngine;

public class MusicHandler : MonoBehaviour
{
    public AudioSource audioSrc;
    public AudioSource sfxAudioSrc;
    public AudioClip [] songs; 
    public AudioClip [] soundEffects;
    /*
        audio clips:
        0 = main jazz song
        1 = pouring game song 
        2 = card game song 
        3 = piano game song
        4 = burgeria

        sound effects:
        0 = piano fail/cup movement
        1 = piano success
        2 = pouring
        3 = dealing
        4 = shuffling 
        5 = footsteps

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

    public void PlaySFX(int sfx)
    {
        sfxAudioSrc.PlayOneShot(soundEffects[sfx]);
        
    }

    public void StopSFX()
    {
        sfxAudioSrc.Stop();
    }
    
    public IEnumerator PlayDealingSFX()
    {   
        sfxAudioSrc.volume = 0.5f;
        PlaySFX(3);
        yield return new WaitForSeconds(3f);
        StopSFX();
        sfxAudioSrc.volume = 0.1f;
    }

    public void StopWalkingSFX()
    {
        if (sfxAudioSrc.isPlaying)
        {
            sfxAudioSrc.Stop();
            sfxAudioSrc.volume = 0.1f;
        }
    }

    public void StartWalkingSFX()
    {
        if (!sfxAudioSrc.isPlaying)
        {
            sfxAudioSrc.clip = soundEffects[5];
            sfxAudioSrc.Play();
            sfxAudioSrc.volume = 1.0f;
        }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
