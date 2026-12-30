using UnityEngine;

// A boost pad pushes the car for a moment without spending any nitro.
// Sits on the Pad_Boost prefab, next to its trigger box. Unity calls OnTriggerEnter when a car drives over it.
public class BoostPad : MonoBehaviour
{
    [SerializeField] private float duration = 1.3f;

    private void OnTriggerEnter(Collider other)
    {
        CarController car = other.GetComponentInParent<CarController>();
        if (car != null)
        {
            car.StartPadBoost(duration);
        }
    }
}
