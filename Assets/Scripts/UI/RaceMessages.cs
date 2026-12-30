using UnityEngine;
using UnityEngine.UI;

// Shows 3, 2, 1, GO! in the middle of the screen and plays the beeps.
// Sits on the Race Screens canvas. Unity calls Update every frame.
public class RaceMessages : MonoBehaviour
{
    [SerializeField] private RaceManager race;
    [SerializeField] private Text countdownText;
    [SerializeField] private AudioSource sound;
    [SerializeField] private AudioClip beep;
    [SerializeField] private AudioClip go;
    [SerializeField] private float goSeconds = 1f;

    private int shownNumber;
    private float goTimeLeft;

    private void Start()
    {
        shownNumber = 0;
        goTimeLeft = goSeconds;
        countdownText.text = "";
    }

    private void Update()
    {
        if (!race.Started)
        {
            int number = Mathf.CeilToInt(race.CountdownLeft);
            if (number != shownNumber)
            {
                shownNumber = number;
                countdownText.text = number.ToString();
                sound.PlayOneShot(beep);
            }
            return;
        }

        if (goTimeLeft == goSeconds)
        {
            countdownText.text = "GO!";
            sound.PlayOneShot(go);
        }

        goTimeLeft -= Time.deltaTime;
        if (goTimeLeft <= 0f)
        {
            // Nothing is left to do in this race.
            countdownText.text = "";
            enabled = false;
        }
    }
}
