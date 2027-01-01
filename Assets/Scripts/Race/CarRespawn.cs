using Unity.Cinemachine;
using UnityEngine;

// Remembers the last checkpoint of one car, and brings the car back when it falls off the road
// or stays on its side or roof.
// Sits on Player1 and Player2. PlayerProgress calls SaveCheckpoint, SaveStart and GoToStart.
// Unity calls FixedUpdate before every physics step.
public class CarRespawn : MonoBehaviour
{
    [SerializeField] private PlayerCars cars;
    [SerializeField] private CinemachineCamera followCamera;
    [SerializeField] private float fallLimit = 6f;          // metres below the last checkpoint
    [SerializeField] private float overturnedLimit = 2f;    // seconds on the side or roof
    [SerializeField] private AudioSource sound;
    [SerializeField] private AudioClip respawnSound;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private Vector3 checkpointPosition;
    private Quaternion checkpointRotation;
    private float overturnedTime;

    private void Start()
    {
        // Until the first checkpoint, the car comes back to where it started.
        startPosition = cars.Current.transform.position;
        startRotation = cars.Current.transform.rotation;
        SaveStart();
        overturnedTime = 0f;
    }

    public void SaveCheckpoint(Vector3 position, Quaternion rotation)
    {
        checkpointPosition = position;
        checkpointRotation = rotation;
    }

    public void RetryFromCheckpoint()
    {
        MoveCar(0f);
        sound.PlayOneShot(respawnSound, 0.5f);
    }

    // From now until the next checkpoint, the car comes back to the start.
    public void SaveStart()
    {
        SaveCheckpoint(startPosition, startRotation);
    }

    // For a road that does not come back to its start. The car keeps its speed, so the next lap begins at once.
    public void GoToStart()
    {
        SaveStart();
        MoveCar(cars.Current.ForwardSpeed);
    }

    private void FixedUpdate()
    {
        Transform car = cars.Current.transform;
        bool fell = car.position.y < checkpointPosition.y - fallLimit;

        // The up direction of a car on its side or roof does not point to the sky any more.
        bool overturned = car.up.y < 0.3f;
        overturnedTime = overturned ? overturnedTime + Time.fixedDeltaTime : 0f;

        if (fell || overturnedTime > overturnedLimit)
        {
            RetryFromCheckpoint();
        }
    }

    private void MoveCar(float speed)
    {
        cars.Current.Teleport(checkpointPosition, checkpointRotation, speed);
        overturnedTime = 0f;

        // The camera jumps to the new place. Otherwise it would fly there through the city.
        followCamera.PreviousStateIsValid = false;
    }
}
