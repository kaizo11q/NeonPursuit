using Unity.Cinemachine;
using UnityEngine;

// The feeling of speed. The faster the car, the wider the view, the more wind lines pass the camera, and the more it shakes.
// Sits on Player1, Player2 and Chase_Player. Unity calls LateUpdate every frame.
public class SpeedEffect : MonoBehaviour
{
    [SerializeField] private PlayerCars cars;
    [SerializeField] private CinemachineCamera followCamera;
    [SerializeField] private CinemachineBasicMultiChannelPerlin shake;
    [SerializeField] private ParticleSystem windLines;

    [Header("Speed in metres per second (10 m/s = 36 km/h)")]
    [SerializeField] private float startSpeed = 15f;        // slower than this, nothing changes
    [SerializeField] private float fullSpeed = 60f;         // from here on, everything is at its strongest
    [SerializeField] private float smoothTime = 0.3f;       // so that a hit or a respawn does not jerk the view

    [Header("At full speed")]
    [SerializeField] private float widerView = 18f;         // degrees added to the field of view
    [SerializeField] private float shakeAmount = 0.6f;
    [SerializeField] private float linesPerSecond = 140f;

    private float normalView;
    private float strength;                                 // 0 is no effect, 1 is the full effect
    private float strengthChange;

    private void LateUpdate()
    {
        // ScreenLayout chooses the normal view in Start, so this reads it in the first frame after that.
        if (normalView == 0f)
        {
            normalView = followCamera.Lens.FieldOfView;
        }

        float wanted = Mathf.InverseLerp(startSpeed, fullSpeed, cars.Current.ForwardSpeed);
        strength = Mathf.SmoothDamp(strength, wanted, ref strengthChange, smoothTime);

        followCamera.Lens.FieldOfView = normalView + widerView * strength;

        // Squared: the lines and the shaking stay small for a long time and grow quickly near the top speed.
        shake.AmplitudeGain = shakeAmount * strength * strength;
        ParticleSystem.EmissionModule emission = windLines.emission;
        emission.rateOverTime = linesPerSecond * strength * strength;
    }
}
