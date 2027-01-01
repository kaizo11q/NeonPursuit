using UnityEngine;
using UnityEngine.UI;

// Shows the speed of the player's car on the round dial, and the charge of the nitro under it.
// Sits on the Speed Dial object in the HUD. Unity calls Update every frame.
public class SpeedDial : MonoBehaviour
{
    [SerializeField] private PlayerCars cars;
    [SerializeField] private Text speedText;
    [SerializeField] private RectTransform needle;
    [SerializeField] private float dialMax = 220f;          // the last number on the dial, in km/h
    [SerializeField] private Slider nitroBar;

    private CarController car;
    private Rigidbody body;
    private int shownSpeed;

    private void Start()
    {
        car = cars.Current;
        body = car.GetComponent<Rigidbody>();
        shownSpeed = -1;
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

        nitroBar.value = car.Nitro.Charge;
    }
}
