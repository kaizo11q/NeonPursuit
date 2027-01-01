using UnityEngine;
using UnityEngine.UI;

// Shows the player's lap, place, race time, the new lap message and the name of a hazard pad. SpeedDial shows the speed.
// Sits on the HUD canvas inside Player1 and Player2. Unity calls Update every frame.
public class PlayerHud : MonoBehaviour
{
    [SerializeField] private RaceManager race;
    [SerializeField] private PlayerProgress progress;
    [SerializeField] private PlayerCars cars;
    [SerializeField] private Text lapText;
    [SerializeField] private Text placeText;
    [SerializeField] private Text timeText;
    [SerializeField] private Text messageText;
    [SerializeField] private Text hazardText;
    [SerializeField] private float messageSeconds = 1.5f;
    [SerializeField] private AudioSource sound;
    [SerializeField] private AudioClip lapSound;

    private CarController car;
    private int shownLap;
    private float messageTimeLeft;

    private void Start()
    {
        car = cars.Current;
        shownLap = 1;
        messageTimeLeft = 0f;
        lapText.text = "LAP 1 / " + race.LapsToWin;
        messageText.text = "";
    }

    private void Update()
    {
        // The race ends when the last lap is finished, so there is no lap 4 to show.
        if (progress.Lap != shownLap && progress.Lap <= race.LapsToWin)
        {
            shownLap = progress.Lap;
            lapText.text = "LAP " + shownLap + " / " + race.LapsToWin;
            messageText.text = shownLap == race.LapsToWin ? "FINAL LAP" : "LAP " + shownLap;
            messageTimeLeft = messageSeconds;
            sound.PlayOneShot(lapSound, 0.5f);
        }

        placeText.text = race.GetPlace(progress) == 1 ? "1ST" : "2ND";
        timeText.text = FormatTime(progress.Finished ? progress.FinishTime : race.RaceTime);

        messageTimeLeft -= Time.deltaTime;
        if (messageTimeLeft <= 0f)
        {
            messageText.text = "";
        }

        // Show the penalty for its whole duration, even after the tile is out of view.
        if (race.Over || progress.Finished) hazardText.text = "";
        else if (car.Burning) hazardText.text = "<color=#FF654E>BURN</color>";
        else if (car.Stuck) hazardText.text = "<color=#DA83FF>STICKY</color>";
        else if (car.OnIce) hazardText.text = "<color=#73EBFF>ICE</color>";
        else hazardText.text = "";
    }

    // 83.25 seconds become 1:23.2. ResultScreen uses it too.
    public static string FormatTime(float seconds)
    {
        int tenths = Mathf.FloorToInt(seconds * 10f);
        return tenths / 600 + ":" + (tenths / 10 % 60).ToString("00") + "." + tenths % 10;
    }
}
