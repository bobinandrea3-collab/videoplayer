using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.Sprites;
using UnityEngine.UI;

public class startstop : MonoBehaviour
{
   [SerializeField] private VideoPlayer player;
   [SerializeField] public Button button;
   [SerializeField] public Sprite startSprite;
   [SerializeField] public Sprite stopSprite;
    void Start()
    {
        // Safety check: Make sure you didn't forget to assign anything in the inspector
        if (button != null)
        {
            // This tells the button to trigger our TogglePlay method whenever it's clicked
            button.onClick.AddListener(TogglePlay);
        }
        else
        {
            Debug.LogError("Button reference is missing on " + gameObject.name);
        }
    }

    // We changed Update() to a custom method called by the button click
    public void TogglePlay()
    {
        // Double check that our player and sprites aren't null before using them
        if (player == null || button == null || startSprite == null || stopSprite == null)
        {
            Debug.LogError("Please assign all references in the Inspector!");
            return;
        }

        if (player.isPlaying == false)
        {
            player.Play();
            button.image.sprite = stopSprite;
        }
        else
        {
            player.Pause();
            button.image.sprite = startSprite;
        }
    }
}
