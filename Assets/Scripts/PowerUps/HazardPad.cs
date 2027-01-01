using UnityEngine;

// A pad that makes the car worse for a moment: burn, sticky or ice. The effect is chosen in the Inspector.
// Sits on the Pad_Burn, Pad_Sticky and Pad_Slippery prefabs, next to the trigger box.
// Unity calls OnTriggerEnter when a car drives over it. A car that jumps over the pad is safe.
public class HazardPad : MonoBehaviour
{
    public enum Kind { Burn, Sticky, Ice }

    [SerializeField] private Kind effect;

    private void OnTriggerEnter(Collider other)
    {
        CarController car = other.GetComponentInParent<CarController>();
        if (car != null && car.Grounded)
        {
            car.HitPad(effect);
        }
    }
}
