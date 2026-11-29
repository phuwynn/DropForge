using UnityEngine;

public class MenuMusic : MonoBehaviour
{
    public AudioClip musicClip;
    [Range(0f, 1f)] public float volume = 0.4f;

    void Start()
    {
        // no clip yet = do nothing
        if (musicClip == null)
        {
            return;
        }

        // loop the music until the scene changes
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.clip = musicClip;
        source.loop = true;
        source.volume = volume;
        source.Play();
    }
}