using UnityEngine;
using UnityEngine.UI;

// Shows the player's speed, lap, place, race time, new lap message and nitro bar.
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
    [SerializeField] private Text speedText;
    [SerializeField] private RectTransform needle;
    [SerializeField] private float dialMax = 220f;          // the last number on the dial, in km/h
    [SerializeField] private Slider nitroBar;
    [SerializeField] private float messageSeconds = 1.5f;
    [SerializeField] private AudioSource sound;
    [SerializeField] private AudioClip lapSound;

    private CarController car;
    private int shownLap;
    private Rigidbody body;
    private int shownSpeed;
    private float messageTimeLeft;

    private void Start()
    {
        car = cars.Current;
        body = car.GetComponent<Rigidbody>();
        shownSpeed = -1;
        shownLap = 1;
        messageTimeLeft = 0f;
        lapText.text = "LAP 1 / " + race.LapsToWin;
        messageText.text = "";
    }

    private void Update()
    {
        // Horizontal speed in km/h. Falling or jumping should not add to the reading.
        Vector3 velocity = body.linearVelocity;
        velocity.y = 0f;
        int speed = Mathf.RoundToInt(velocity.magnitude * 3.6f);
        if (speed != shownSpeed)
        {
            shownSpeed = speed;
            speedText.text = speed.ToString();

            // The dial runs clockwise from 0 to dialMax over 256 degrees.
            float angle = Mathf.Lerp(128f, -128f, speed / dialMax);
            needle.localRotation = Quaternion.Euler(0f, 0f, angle);
        }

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
        timeText.text = FormatTime(race.RaceTime);

        messageTimeLeft -= Time.deltaTime;
        if (messageTimeLeft <= 0f)
        {
            messageText.text = "";
        }

        nitroBar.value = car.Nitro.Charge;

        // Show the penalty for its whole duration, even after the tile is out of view.
        if (race.Winner != null) hazardText.text = "";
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
