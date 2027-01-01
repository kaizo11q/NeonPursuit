using Unity.Cinemachine;
using UnityEngine;

// While the player drives back, the camera moves to the other side of the car and looks at the road behind it.
// Sits on Player1, Player2 and Chase_Player. Unity calls LateUpdate every frame.
public class ReverseCamera : MonoBehaviour
{
    [SerializeField] private PlayerCars cars;
    [SerializeField] private CinemachineFollow followCamera;
    [SerializeField] private LayerMask walls;               // houses, tunnels and rails: Obstacle
    [SerializeField] private float waitTime = 0.25f;        // so the view does not turn when the car only bounces off a wall
    [SerializeField] private float swingTime = 0.15f;       // smaller is faster
    [SerializeField] private float sideRoom = 4f;           // metres next to the car that the camera needs to pass it

    private CarController car;
    private Vector3 normalOffset;                           // where the camera sits while the car drives forward
    private float reverseTime;
    private bool lookBack;
    private float angle;                                    // 0 is behind the car, 180 is in front of it
    private float angleSpeed;
    private float side = 1f;

    private void Start()
    {
        car = cars.Current;
        normalOffset = followCamera.FollowOffset;
    }

    private void LateUpdate()
    {
        reverseTime = car.Reversing ? reverseTime + Time.deltaTime : 0f;
        if (!lookBack && reverseTime > waitTime && RoomInFront())
        {
            lookBack = true;
            // The camera goes around the side of the car that has no wall next to it.
            Vector3 roof = car.transform.position + Vector3.up * 2f;
            side = Physics.Linecast(roof, roof + car.transform.right * sideRoom, walls) ? -1f : 1f;
        }
        else if (lookBack && !car.Reversing && car.ForwardSpeed > -1f)
        {
            lookBack = false;
        }

        angle = Mathf.SmoothDamp(angle, lookBack ? 180f : 0f, ref angleSpeed, swingTime);
        float radians = angle * Mathf.Deg2Rad;
        followCamera.FollowOffset = new Vector3(
            side * sideRoom * Mathf.Sin(radians), normalOffset.y, normalOffset.z * Mathf.Cos(radians));
    }

    // After a hit on a house, the camera waits until the car has left the wall. Otherwise it would be inside the house.
    private bool RoomInFront()
    {
        Vector3 roof = car.transform.position + Vector3.up * 2f;
        Vector3 place = car.transform.TransformPoint(new Vector3(0f, normalOffset.y, -normalOffset.z + 1f));
        return !Physics.Linecast(roof, place, walls);
    }
}
