using UnityEngine;

// Drives one car: speed, steering and side grip.
// Sits on the root object of the car prefab, next to the Rigidbody.
// PlayerCarInput calls SetInput with the player's keys. Unity calls FixedUpdate before every physics step.
public class CarController : MonoBehaviour
{
    [Header("Speed in metres per second (10 m/s = 36 km/h)")]
    [SerializeField] private float maxSpeed = 35f;
    [SerializeField] private float maxReverseSpeed = 10f;
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float braking = 30f;
    [SerializeField] private float coasting = 5f;           // slowing down with no key pressed

    [Header("Steering")]
    [SerializeField] private float turnSpeed = 80f;         // degrees per second at low speed
    [SerializeField] private float turnSpeedAtMax = 55f;    // degrees per second at maxSpeed
    [SerializeField] private float speedForFullSteering = 10f; // m/s needed for full steering
    [SerializeField] private float steerResponse = 5f;      // how quickly the wheels follow the keys
    [SerializeField] private float grip = 8f;               // how quickly a sideways slide stops
    [SerializeField, Range(0f, 1f)] private float airSteering = 0.2f; // fraction of steering available in the air

    private Rigidbody body;
    private CarWheel[] wheels;
    private float throttleInput;
    private float steerInput;

    // CarWheel reads these two to spin and turn the wheel models.
    public float ForwardSpeed { get; private set; }
    public float Steer { get; private set; }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        wheels = GetComponentsInChildren<CarWheel>();
    }

    // Both values go from -1 to 1. Throttle: back to forward. Steer: left to right.
    public void SetInput(float throttle, float steer)
    {
        throttleInput = throttle;
        steerInput = steer;
    }

    private void FixedUpdate()
    {
        ForwardSpeed = Vector3.Dot(body.linearVelocity, transform.forward);
        Steer = Mathf.MoveTowards(Steer, steerInput, steerResponse * Time.fixedDeltaTime);

        // Check all four springs before deciding which forces to apply this step.
        bool grounded = false;
        foreach (CarWheel wheel in wheels)
        {
            wheel.ApplySuspension();
            if (wheel.IsGrounded)
            {
                grounded = true;
            }
        }

        Turn(grounded);

        // Only the tyres can accelerate, brake or resist a sideways slide.
        if (grounded)
        {
            ChangeSpeed();
            ApplySideGrip();
        }
    }

    private void ChangeSpeed()
    {
        float wantedSpeed = throttleInput * (throttleInput > 0f ? maxSpeed : maxReverseSpeed);

        float rate = acceleration;
        if (throttleInput == 0f)
        {
            rate = coasting;
        }
        else if (throttleInput * ForwardSpeed < 0f)
        {
            rate = braking;     // the key points against the movement
        }

        float newSpeed = Mathf.MoveTowards(ForwardSpeed, wantedSpeed, rate * Time.fixedDeltaTime);
        body.AddForce(transform.forward * (newSpeed - ForwardSpeed), ForceMode.VelocityChange);
    }

    private void Turn(bool grounded)
    {
        // The faster the car, the wider it turns. A parked car cannot turn, and reverse turns the other way.
        float speedShare = Mathf.Abs(ForwardSpeed) / maxSpeed;
        float degreesPerSecond = Mathf.Lerp(turnSpeed, turnSpeedAtMax, speedShare);
        degreesPerSecond *= Steer * Mathf.Clamp(ForwardSpeed / speedForFullSteering, -1f, 1f);

        // Allow small corrections in the air. Releasing the key still stops the turn.
        if (!grounded)
        {
            degreesPerSecond *= airSteering;
        }

        float wantedTurn = degreesPerSecond * Mathf.Deg2Rad;
        float currentTurn = Vector3.Dot(body.angularVelocity, transform.up);
        body.AddTorque(transform.up * (wantedTurn - currentTurn), ForceMode.VelocityChange);
    }

    private void ApplySideGrip()
    {
        float sideSpeed = Vector3.Dot(body.linearVelocity, transform.right);
        body.AddForce(-transform.right * (sideSpeed * grip * Time.fixedDeltaTime), ForceMode.VelocityChange);
    }
}
