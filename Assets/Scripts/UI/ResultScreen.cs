using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Shows who won when the race is over.
// Sits on the Race Screens canvas. Unity calls Update every frame.
// Its two buttons call Restart and OpenMainMenu of PauseMenu.
public class ResultScreen : MonoBehaviour
{
    [SerializeField] private RaceManager race;
    [SerializeField] private GameObject panel;
    [SerializeField] private Text title;
    [SerializeField] private Text details;
    [SerializeField] private GameObject firstButton;
    [SerializeField] private float buttonDelay = 1.5f;      // the players still hold the driving keys, so do not react at once

    [Header("Colours and sounds")]
    [SerializeField] private Color winColor = Color.cyan;
    [SerializeField] private Color loseColor = Color.red;
    [SerializeField] private AudioSource sound;
    [SerializeField] private AudioClip win;
    [SerializeField] private AudioClip lose;

    private float shownTime;

    private void Start()
    {
        panel.SetActive(false);
        shownTime = 0f;
    }

    private void Update()
    {
        if (race.Winner == null)
        {
            return;
        }

        if (!panel.activeSelf)
        {
            Show();
        }

        float before = shownTime;
        shownTime += Time.deltaTime;
        if (before < buttonDelay && shownTime >= buttonDelay)
        {
            EventSystem.current.SetSelectedGameObject(firstButton);
        }
    }

    private void Show()
    {
        bool firstWon = race.Winner == race.Players[0];
        bool lost = race.VersusComputer && !firstWon;

        if (race.VersusComputer)
        {
            title.text = firstWon ? "YOU WIN!" : "YOU LOSE!";
        }
        else
        {
            title.text = firstWon ? "PLAYER 1 WINS!" : "PLAYER 2 WINS!";
        }

        string secondName = race.VersusComputer ? "COMPUTER" : "PLAYER 2";
        string winnerName = firstWon ? "PLAYER 1" : secondName;
        string loserName = firstWon ? secondName : "PLAYER 1";
        PlayerProgress loser = race.Players[firstWon ? 1 : 0];
        details.text = "1ST   " + winnerName + "   " + PlayerHud.FormatTime(race.RaceTime)
            + "\n2ND   " + loserName + "   LAP " + loser.Lap + " / " + race.LapsToWin;

        title.color = lost ? loseColor : winColor;
        sound.PlayOneShot(lost ? lose : win);
        panel.SetActive(true);
    }
}
