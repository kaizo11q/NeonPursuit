using UnityEngine;
using UnityEngine.UI;

// Shows the player's speed, lap, new lap message and nitro bar.
// Sits on the HUD canvas inside Player1 and Player2. Unity calls Update every frame.
public class PlayerHud : MonoBehaviour
{
    [SerializeField] private PlayerProgress progress;
    [SerializeField] private PlayerCars cars;
    [SerializeField] private Text lapText;
    [SerializeField] private Text messageText;
    [SerializeField] private Text speedText;
    [SerializeField] private RectTransform needle;
    [SerializeField] private float dialMax = 220f;          // the last number on the dial, in km/h
    [SerializeField] private Slider nitroBar;
    [SerializeField] private float messageSeconds = 1.5f;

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
        lapText.text = "LAP 1";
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

        if (progress.Lap != shownLap)
        {
            shownLap = progress.Lap;
            lapText.text = "LAP " + shownLap;
            messageText.text = lapText.text;
            messageTimeLeft = messageSeconds;
        }

        messageTimeLeft -= Time.deltaTime;
        if (messageTimeLeft <= 0f)
        {
            messageText.text = "";
        }

        nitroBar.value = car.Nitro.Charge;
    }
}
