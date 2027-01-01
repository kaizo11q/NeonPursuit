using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// The result screen of the chase. It opens a moment after the police have stopped the player.
// Sits on the Chase Screens canvas. Unity calls Update every frame.
// Its two buttons call Restart and OpenMainMenu of PauseMenu.
public class BustedScreen : MonoBehaviour
{
    [SerializeField] private PolicePursuit pursuit;
    [SerializeField] private PauseMenu pauseMenu;
    [SerializeField] private GameObject panel;
    [SerializeField] private Text title;
    [SerializeField] private Text details;
    [SerializeField] private GameObject firstButton;
    [SerializeField] private Color titleColour = new Color(1f, 0.25f, 0.3f);
    [SerializeField] private float panelDelay = 1.5f;       // PursuitHud shows BUSTED! first
    [SerializeField] private float buttonDelay = 3f;        // the player still holds the driving keys, so do not react at once

    private float bustedTime;

    private void Start()
    {
        panel.SetActive(false);
    }

    private void Update()
    {
        if (pursuit.Now != PolicePursuit.State.Busted)
        {
            return;
        }

        if (pauseMenu.enabled)
        {
            // Esc has no use any more. Resume, in case the player pressed it at the very same moment.
            pauseMenu.Resume();
            pauseMenu.enabled = false;
        }

        float before = bustedTime;
        bustedTime += Time.deltaTime;
        if (before < panelDelay && bustedTime >= panelDelay)
        {
            title.text = "BUSTED!";
            title.color = titleColour;
            details.text = "TIME WANTED   " + PlayerHud.FormatTime(pursuit.WantedTime) + "\nESCAPES   " + pursuit.Escapes;
            panel.SetActive(true);
        }
        if (before < buttonDelay && bustedTime >= buttonDelay)
        {
            EventSystem.current.SetSelectedGameObject(firstButton);
        }
    }
}
