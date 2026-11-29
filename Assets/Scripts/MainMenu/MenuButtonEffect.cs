using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class MenuButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public TMP_Text label;                   // leave empty = find the text inside this button
    public Color hoverColor = Color.white;
    public AudioClip clickClip;
    [Range(0f, 1f)] public float volume = 0.8f;

    Color normalColor;
    bool ready = false;

    void Awake()
    {
        // [1] find the text and remember its normal color
        if (label == null)
        {
            label = GetComponentInChildren<TMP_Text>();
        }
        if (label != null)
        {
            normalColor = label.color;
            ready = true;
        }
    }

    // mouse moves onto the button = white text
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (ready)
        {
            label.color = hoverColor;
        }
    }

    // mouse leaves the button = back to the normal color
    public void OnPointerExit(PointerEventData eventData)
    {
        if (ready)
        {
            label.color = normalColor;
        }
    }

    // the button is hidden while the mouse is on it (for example the menu switches page):
    // OnPointerExit is not called, so reset the color here
    void OnDisable()
    {
        if (ready)
        {
            label.color = normalColor;
        }
    }

    // click = play the click sound
    public void OnPointerClick(PointerEventData eventData)
    {
        if (clickClip == null)
        {
            return;
        }

        // the sound object survives the scene change, so the sound is not cut when the Play button loads the game
        GameObject sound = new GameObject("ClickSound");
        AudioSource source = sound.AddComponent<AudioSource>();
        source.clip = clickClip;
        source.volume = volume;
        source.Play();
        DontDestroyOnLoad(sound);
        Destroy(sound, clickClip.length + 0.1f);
    }
}