using UnityEngine;

// Leans the body of the car over its wheels: outwards in a bend, back when it speeds up, forward when it brakes.
// This moves only the model. It does not change how the car drives.
// Sits on the root object of the car prefab, next to CarController.
// Unity calls FixedUpdate before every physics step and Update every frame.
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

    private CarController car;
    private Rigidbody body;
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

    private void Update()
    {
        sideAngle = Mathf.Lerp(sideAngle, wantedSideLean, response * Time.deltaTime);
        forwardAngle = Mathf.Lerp(forwardAngle, wantedForwardLean, response * Time.deltaTime);

        // All parts turn around the middle of the car, so they stay together.
        Quaternion lean = Quaternion.Euler(forwardAngle, 0f, sideAngle);
        for (int i = 0; i < bodyParts.Length; i++)
        {
            bodyParts[i].localPosition = lean * restPositions[i];
            bodyParts[i].localRotation = lean;
        }
    }
}
