using UnityEngine;

public class AudioManager : MonoBehaviour
{
    //background music and sound effect noises are separated to prevent sound effects from playing over the background music.
    public AudioSource musicSource;
    public AudioSource SFXSource;

    //BG music
    public AudioClip background;

    //SFX
    public AudioClip clickSound;
    public AudioClip crossSound;


    private void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }

    //when PlaySFX is called by any other script, it will play the sound clip once
    //It will not activate again unless the input that called it is pressed again.
    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}
