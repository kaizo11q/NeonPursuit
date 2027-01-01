using UnityEngine;

// One wheel: holds up its corner of the car like a spring, and moves the wheel model.
// Sits on Wheel_FL, Wheel_FR, Wheel_RL and Wheel_RR inside the car prefab.
// CarController calls ApplySuspension every physics step. Update moves the model each frame.
public class CarWheel : MonoBehaviour
{
    [SerializeField] private float steerAngle;          // degrees: 25 on the front wheels, 0 on the rear ones
    [SerializeField] private float travel = 0.15f;      // metres the wheel can move up, and the same down
    [SerializeField] private float damping = 5000f;     // stops the spring from bouncing
    [SerializeField] private float roadHold = 18000f;   // newtons that keep a lifting wheel on the road
    [SerializeField] private LayerMask groundLayers;    // what the car can drive on: Road and Obstacle

    private CarController car;
    private Rigidbody body;
    private Vector3 restPosition;
    private float radius;
    private float springStrength;
    private float compression;
    private float spinAngle;

    public bool IsGrounded { get; private set; }
    // How far the wheel model is above its normal place in the car. CarBodyMotion reads it.
    public float ModelHeight { get; private set; }
    // The skid marks use the same contact point and normal as the suspension.
    public RaycastHit GroundHit { get; private set; }

    private void Awake()
    {
        car = GetComponentInParent<CarController>();
        body = GetComponentInParent<Rigidbody>();

        // The car model stands on height 0, so the centre of a wheel is one radius above it.
        restPosition = transform.localPosition;
        radius = restPosition.y;

        // At rest each spring supports a quarter of the car's weight at half compression.
        springStrength = body.mass * Physics.gravity.magnitude / (4f * travel);
    }

    public void ApplySuspension()
    {
        // The closer the road, the more the spring is pressed.
        Vector3 up = body.transform.up;
        Vector3 springTop = body.transform.TransformPoint(restPosition + Vector3.up * travel);
        float fullLength = 2f * travel + radius;

        IsGrounded = FindRoad(out RaycastHit hit);
        GroundHit = hit;
        if (!IsGrounded)
        {
            compression = 0f;
            return;
        }

        compression = fullLength - hit.distance;
        float upSpeed = Vector3.Dot(body.GetPointVelocity(springTop), up);

        // After full travel, a rubber bump stop adds ten times the spring stiffness.
        // This limits how far the body sinks on landing and at the bottom of a slope.
        float pastTravel = Mathf.Max(0f, compression - 2f * travel);
        float push = (compression + 10f * pastTravel) * springStrength - upSpeed * damping;
        push = Mathf.Max(push, 0f);

        // When the car rises above its normal height, the tyre holds on to the road.
        // Without this, a fast car takes off at the top of every hill. A jump needs the opposite.
        if (compression < travel && !car.LeavingRoad)
        {
            push -= roadHold * (1f - compression / travel);
        }

        body.AddForceAtPosition(up * push, springTop);
    }

    // A ray goes down from the top of the spring, as far as the wheel can reach.
    private bool FindRoad(out RaycastHit hit)
    {
        Vector3 springTop = body.transform.TransformPoint(restPosition + Vector3.up * travel);
        return Physics.Raycast(springTop, -body.transform.up, out hit, 2f * travel + radius, groundLayers);
    }

    private void Update()
    {
        // Rolling: in one full turn a wheel covers its own circumference. The handbrake locks the rear wheels.
        bool locked = car.Handbrake && steerAngle == 0f;
        if (!locked)
        {
            spinAngle += car.ForwardSpeed / radius * Mathf.Rad2Deg * Time.deltaTime;
        }

        // The bottom of the tyre always stands on the road, also on a hard landing. In the air the wheel hangs down.
        ModelHeight = FindRoad(out RaycastHit hit) ? travel + radius - hit.distance : -travel;
        transform.localPosition = restPosition + Vector3.up * ModelHeight;
        transform.localRotation = Quaternion.Euler(spinAngle, car.Steer * steerAngle, 0f);
    }
}
