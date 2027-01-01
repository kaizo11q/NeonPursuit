using UnityEngine;

// Leans the body of the car over its wheels: outwards in a bend, back when it speeds up, forward when it brakes.
// It also keeps the body out of the road when the springs are pressed down hard.
// This moves only the model. It does not change how the car drives.
// Sits on the root object of the car prefab, next to CarController.
// Unity calls FixedUpdate before every physics step and LateUpdate every frame, after the wheels have moved.
public class CarBodyMotion : MonoBehaviour
{
    [SerializeField] private Transform[] bodyParts;         // "Body", and the siren lights of the police car; never the wheels

    [Header("Degrees of lean for each m/s² of acceleration")]
    [SerializeField] private float sideLean = 0.12f;
    [SerializeField] private float forwardLean = 0.08f;

    [Header("Limits")]
    [SerializeField] private float maxSideLean = 3f;        // degrees
    [SerializeField] private float maxForwardLean = 1.8f;   // degrees
    [SerializeField] private float response = 8f;           // how quickly the body follows

    [Header("Landing")]
    [SerializeField] private float roomUnderBody = 0.1f;    // metres the body can go down before it touches the road

    private CarController car;
    private Rigidbody body;
    private CarWheel[] wheels;
    private Vector3[] restPositions;
    private float lastSpeed;
    private float wantedSideLean;
    private float wantedForwardLean;
    private float sideAngle;
    private float forwardAngle;

    private void Awake()
    {
        car = GetComponent<CarController>();
        body = GetComponent<Rigidbody>();
        wheels = GetComponentsInChildren<CarWheel>();

        restPositions = new Vector3[bodyParts.Length];
        for (int i = 0; i < bodyParts.Length; i++)
        {
            restPositions[i] = bodyParts[i].localPosition;
        }
    }

    private void FixedUpdate()
    {
        // In a bend, the sideways acceleration is the speed times the turning rate.
        float turnRate = Vector3.Dot(body.angularVelocity, transform.up);
        float sideAcceleration = car.ForwardSpeed * turnRate;
        float forwardAcceleration = (car.ForwardSpeed - lastSpeed) / Time.fixedDeltaTime;
        lastSpeed = car.ForwardSpeed;

        wantedSideLean = Mathf.Clamp(sideAcceleration * sideLean, -maxSideLean, maxSideLean);
        wantedForwardLean = Mathf.Clamp(-forwardAcceleration * forwardLean, -maxForwardLean, maxForwardLean);
    }

    private void LateUpdate()
    {
        sideAngle = Mathf.Lerp(sideAngle, wantedSideLean, response * Time.deltaTime);
        forwardAngle = Mathf.Lerp(forwardAngle, wantedForwardLean, response * Time.deltaTime);

        // A wheel that is pushed high into the car means that the road is close. Then the body moves up with it.
        float highestWheel = 0f;
        foreach (CarWheel wheel in wheels)
        {
            highestWheel = Mathf.Max(highestWheel, wheel.ModelHeight);
        }
        Vector3 lift = Vector3.up * Mathf.Max(0f, highestWheel - roomUnderBody);

        // All parts turn around the middle of the car, so they stay together.
        Quaternion lean = Quaternion.Euler(forwardAngle, 0f, sideAngle);
        for (int i = 0; i < bodyParts.Length; i++)
        {
            bodyParts[i].localPosition = lean * restPositions[i] + lift;
            bodyParts[i].localRotation = lean;
        }
    }
}
