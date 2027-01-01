using UnityEngine;

// The chase city has no checkpoints. This script remembers the last place where the car stood well on the street,
// so that CarRespawn can bring it back there after a fall or a roll.
// Sits on the chase player, next to CarRespawn. Unity calls FixedUpdate before every physics step.
public class LastSafePlace : MonoBehaviour
{
    [SerializeField] private PlayerCars cars;
    [SerializeField] private CarRespawn respawn;
    [SerializeField] private float secondsBetweenPlaces = 1f;

    [Header("The gap in both bridges")]
    [SerializeField] private float gapX = -368.75f;
    [SerializeField] private float runUp = 55f;            // a car needs this much road before the gap

    private float timeLeft;

    private void OnEnable()
    {
        timeLeft = secondsBetweenPlaces;
    }

    private void FixedUpdate()
    {
        timeLeft -= Time.fixedDeltaTime;
        if (timeLeft > 0f || !StandsWell())
        {
            return;
        }

        // Close to the gap a car could not reach the speed for the jump, so it would fall again and again.
        Transform car = cars.Current.transform;
        if (Mathf.Abs(car.position.x - gapX) < runUp)
        {
            return;
        }

        timeLeft = secondsBetweenPlaces;
        Quaternion flat = Quaternion.Euler(0f, car.eulerAngles.y, 0f);
        respawn.SaveCheckpoint(car.position + Vector3.up * 0.5f, flat);
    }

    // The car is upright and all four wheels touch the street. With one wheel in the air it may be on an edge.
    private bool StandsWell()
    {
        foreach (CarWheel wheel in cars.Current.GetComponentsInChildren<CarWheel>())
        {
            if (!wheel.IsGrounded)
            {
                return false;
            }
        }

        return cars.Current.transform.up.y > 0.9f;
    }
}
