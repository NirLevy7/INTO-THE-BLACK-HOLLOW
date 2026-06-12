using UnityEngine;

public class MainMenuMusicController : MonoBehaviour
{
    private AudioSource music;

    void Start()
    {
        music = GetComponent<AudioSource>();
        music.Play();
    }

    public void StopMusic()
    {
        music.Stop();
    }
}
