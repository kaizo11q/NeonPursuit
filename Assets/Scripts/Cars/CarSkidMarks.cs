using UnityEngine;

// One on each rear wheel. Both wheels leave their marks in the same particle system.
// Run after CarController so the wheel has already checked the road this step.
[DefaultExecutionOrder(10)]
public class CarSkidMarks : MonoBehaviour
{
    [SerializeField] private ParticleSystem marks;
    [SerializeField] private float tyreWidth = 0.3f;
    [SerializeField] private float startSlip = 2.1f;  // sideways speed in m/s
    [SerializeField] private float stopSlip = 1.45f;

    private CarController car;
    private CarWheel wheel;
    private Rigidbody body;
    private bool sliding;
    private Vector3 lastPoint;

    // CarAudio plays the tyre sound while this is true.
    public bool Sliding => sliding;

    private void Awake()
    {
        car = GetComponentInParent<CarController>();
        wheel = GetComponent<CarWheel>();
        body = GetComponentInParent<Rigidbody>();
    }

    private void OnDisable()
    {
        sliding = false;
    }

    private void FixedUpdate()
    {
        RaycastHit hit = wheel.GroundHit;
        if (!wheel.IsGrounded || hit.normal.y < 0.7f)
        {
            sliding = false;
            return;
        }

        // Turning moves a rear tyre sideways even if the centre of the car slides less.
        Vector3 velocity = body.GetPointVelocity(hit.point);
        float slip = Mathf.Abs(Vector3.Dot(velocity, body.transform.right));
        // A wheel locked by the handbrake also leaves a mark when it slides straight on.
        bool locked = car.Handbrake && Mathf.Abs(car.ForwardSpeed) > 3f;
        // Two thresholds keep a small change in grip from breaking up the line.
        if (!locked && slip < (sliding ? stopSlip : startSlip))
        {
            sliding = false;
            return;
        }

        Vector3 point = hit.point + hit.normal * 0.015f;
        Vector3 step = point - lastPoint;
        float length = step.magnitude;

        // Join consecutive contacts only. Never draw a line across a respawn.
        if (sliding && length > 0.01f && length < 2f)
        {
            ParticleSystem.EmitParams mark = new ParticleSystem.EmitParams();
            mark.position = (lastPoint + point) * 0.5f;
            mark.rotation3D = Quaternion.LookRotation(hit.normal, step).eulerAngles;
            mark.startSize3D = new Vector3(tyreWidth, length + 0.02f, 1f);
            marks.Emit(mark, 1);
        }

        lastPoint = point;
        sliding = true;
    }
}
