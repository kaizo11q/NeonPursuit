using UnityEngine;

// Each time has its own cars. When the player jumps to 2087, the chosen car becomes its neon version, which is faster.
// Back in 2027 it is the chosen car again. All the cars are already in the scene: this only switches them on and off.
// Sits on Chase_Player. CityTime calls ShowCarOf when the camera passes a time gate, behind the white flash.
public class CarChange : MonoBehaviour
{
    [SerializeField] private PlayerCars cars;
    [SerializeField] private int[] neonCars;            // for each car of PlayerCars: the number of its neon version
    [SerializeField] private float neonSpeed = 1.12f;   // in 2087 the top speed is this many times higher
    [SerializeField] private ParticleSystem effect;     // one burst of light around the new car
    [SerializeField] private GameObject neonGlow;       // child of the effect: coloured light on the road under the car

    public void ShowCarOf(bool future)
    {
        int chosen = cars.ChosenCar;
        cars.ChangeTo(future ? neonCars[chosen] : chosen);
        cars.Current.SpeedFactor = future ? neonSpeed : 1f;

        effect.transform.SetParent(cars.Current.transform, false);
        effect.Play();
        neonGlow.SetActive(future);
    }
}
