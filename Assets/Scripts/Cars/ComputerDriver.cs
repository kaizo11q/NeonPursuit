using UnityEngine;

// Drives the second car when one player races against the computer.
// Sits on Player2, next to PlayerCarInput. RaceManager switches on one of the two.
// It uses the same SetInput and the same nitro as a player, so it has no extra speed.
// Unity calls FixedUpdate before every physics step.
public class ComputerDriver : MonoBehaviour
{
    [SerializeField] private PlayerCars cars;
    [SerializeField] private CarRespawn respawn;
    [SerializeField] private RacePath path;
    [SerializeField] private RaceManager race;

    [Header("Driving")]
    [SerializeField] private float lookAheadTime = 0.45f;   // seconds
    [SerializeField] private float fullSteerAngle = 12f;    // degrees to the target for full steering
    [SerializeField] private float brakeAngle = 16f;        // brakes when the target is further to the side
    [SerializeField, Range(0f, 1f)] private float throttleInFront = 0.92f;  // waits a little for the player
    [SerializeField] private float stuckSeconds = 2.5f;

    [Header("Jumping over the low blocks")]
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float jumpTime = 0.4f;         // jumps this many seconds before the block
    [SerializeField] private float jumpSpeed = 6f;          // the same as PlayerCarInput

    private const float PointDistance = 10f;                // metres between two points of the path
    private const float CarFront = 2.5f;                    // metres from the middle of a car to its front

    private CarController car;
    private PlayerProgress progress;
    private float stuckTime;

    private void Awake()
    {
        car = cars.Current;
        progress = GetComponent<PlayerProgress>();
    }

    private void OnEnable()
    {
        stuckTime = 0f;
    }

    private void OnDisable()
    {
        car.SetInput(0f, 0f);
        car.Nitro.Stop();
    }

    private void FixedUpdate()
    {
        // Aim at a point in front of the car. The faster the car, the further away the point.
        float lookAhead = Mathf.Clamp(car.ForwardSpeed * lookAheadTime, 8f, 24f);
        int next = Mathf.RoundToInt(path.Progress(progress)) + Mathf.CeilToInt(lookAhead / PointDistance);
        Vector3 target = car.transform.InverseTransformPoint(path.GetPoint(next));
        float angle = Mathf.Atan2(target.x, target.z) * Mathf.Rad2Deg;

        bool inFront = race.GetPlace(progress) == 1;
        float throttle = inFront ? throttleInFront : 1f;
        if (Mathf.Abs(angle) > brakeAngle && car.ForwardSpeed > 20f)
        {
            throttle = -1f;
        }
        car.SetInput(throttle, Mathf.Clamp(angle / fullSteerAngle, -1f, 1f));

        // The computer saves its nitro until it is behind, and uses it only on a straight road.
        if (!inFront && Mathf.Abs(angle) < 4f)
        {
            car.Nitro.Use();
        }
        else
        {
            car.Nitro.Stop();
        }

        // A low block in front of the car: jump, like a player with the jump key.
        // The ray starts in the middle of the car, so it needs the length of the front as well.
        Vector3 middle = car.transform.position + Vector3.up * 0.3f;
        float distance = CarFront + car.ForwardSpeed * jumpTime;
        bool seesObstacle = Physics.Raycast(middle, car.transform.forward, out RaycastHit hit, distance, obstacleLayer);
        if (seesObstacle && hit.collider.CompareTag("LowBlock"))
        {
            car.Jump(jumpSpeed);
        }

        // A player who is stuck can drive back. The computer returns to its last checkpoint.
        stuckTime = Mathf.Abs(car.ForwardSpeed) < 1f ? stuckTime + Time.fixedDeltaTime : 0f;
        if (stuckTime > stuckSeconds)
        {
            respawn.RetryFromCheckpoint();
            stuckTime = 0f;
        }
    }
}
