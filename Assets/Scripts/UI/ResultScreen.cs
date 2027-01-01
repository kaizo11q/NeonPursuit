using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Shows who won.
// Two players: each one gets a panel in the own half of the screen after the own last lap. The other one drives on.
// Against the computer: one panel over the whole screen, as soon as the first car has finished.
// Sits on the Race Screens canvas. Unity calls Update every frame.
// The buttons call Restart and OpenMainMenu of PauseMenu.
public class ResultScreen : MonoBehaviour
{
    [SerializeField] private RaceManager race;
    [SerializeField] private float buttonDelay = 1.5f;      // the players still hold the driving keys, so do not react at once

    [Header("Against the computer")]
    [SerializeField] private GameObject panel;
    [SerializeField] private Text title;
    [SerializeField] private Text details;
    [SerializeField] private GameObject firstButton;

    [Header("Two players: Player 1, then Player 2")]
    [SerializeField] private GameObject[] halfPanels;
    [SerializeField] private Text[] halfTitles;
    [SerializeField] private Text[] halfDetails;
    [SerializeField] private GameObject middleButtons;      // appear when both have finished
    [SerializeField] private GameObject firstMiddleButton;

    [Header("Colours and sounds")]
    [SerializeField] private Color winColor = Color.cyan;
    [SerializeField] private Color loseColor = Color.red;
    [SerializeField] private AudioSource sound;
    [SerializeField] private AudioClip win;
    [SerializeField] private AudioClip lose;

    private float overTime;     // seconds since the end of the race

    private void Start()
    {
        panel.SetActive(false);
        halfPanels[0].SetActive(false);
        halfPanels[1].SetActive(false);
        middleButtons.SetActive(false);
        overTime = 0f;
    }

    private void Update()
    {
        if (race.VersusComputer)
        {
            if (race.Over && !panel.activeSelf)
            {
                ShowWholeScreen();
            }
        }
        else
        {
            ShowHalf(0);
            ShowHalf(1);
            middleButtons.SetActive(race.Over);
        }

        if (!race.Over)
        {
            return;
        }

        float before = overTime;
        overTime += Time.deltaTime;
        if (before < buttonDelay && overTime >= buttonDelay)
        {
            EventSystem.current.SetSelectedGameObject(race.VersusComputer ? firstButton : firstMiddleButton);
        }
    }

    // Number 0 is Player 1 in the upper half, number 1 is Player 2 in the lower half.
    private void ShowHalf(int number)
    {
        PlayerProgress player = race.Players[number];
        if (!player.Finished)
        {
            return;
        }

        bool won = player == race.Winner;
        if (!halfPanels[number].activeSelf)
        {
            ShowTitle(halfTitles[number], won);
            halfPanels[number].SetActive(true);
        }

        string otherName = number == 0 ? "PLAYER 2" : "PLAYER 1";
        string text = (won ? "1ST   " : "2ND   ") + PlayerHud.FormatTime(player.FinishTime);
        if (!won)
        {
            // Count in tenths of a second, so that the difference fits the two times on the screen.
            int behind = Mathf.FloorToInt(player.FinishTime * 10f) - Mathf.FloorToInt(race.Winner.FinishTime * 10f);
            text += "\n" + behind / 10 + "." + behind % 10 + " SECONDS BEHIND " + otherName;
        }
        else if (!race.Over)
        {
            text += "\n" + otherName + " IS STILL RACING";
        }
        halfDetails[number].text = text;
    }

    private void ShowWholeScreen()
    {
        bool won = race.Winner == race.Players[0];
        PlayerProgress loser = race.Players[won ? 1 : 0];
        details.text = "1ST   " + (won ? "PLAYER 1" : "COMPUTER") + "   " + PlayerHud.FormatTime(race.RaceTime)
            + "\n2ND   " + (won ? "COMPUTER" : "PLAYER 1") + "   LAP " + loser.Lap + " / " + race.LapsToWin;

        ShowTitle(title, won);
        panel.SetActive(true);
    }

    private void ShowTitle(Text text, bool won)
    {
        text.text = won ? "YOU WIN!" : "YOU LOSE!";
        text.color = won ? winColor : loseColor;
        sound.PlayOneShot(won ? win : lose);
    }
}
