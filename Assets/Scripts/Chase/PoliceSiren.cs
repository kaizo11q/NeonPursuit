using UnityEngine;

// The blue and red light and the siren of a police car. They are on only while the police look for the player.
// It also hides the car while it is in the other time:
// the player cannot see 2087 from 2027, and the other way round.
// Sits on the root object of the police car, next to PoliceDriver. Unity calls LateUpdate every frame.
public class PoliceSiren : MonoBehaviour
{
    [SerializeField] private PolicePursuit pursuit;
    [SerializeField] private AudioSource siren;
    [SerializeField] private Transform viewer;              // the camera of the player
    [SerializeField] private float borderX = -368.75f;      // both time gates stand here
    [SerializeField] private Renderer redGlass;
    [SerializeField] private Renderer blueGlass;
    [SerializeField] private Light flashLight;
    [SerializeField] private float flashesPerSecond = 3f;
    [SerializeField, ColorUsage(false, true)] private Color red = new Color(6f, 0.1f, 0.1f);
    [SerializeField, ColorUsage(false, true)] private Color blue = new Color(0.1f, 0.4f, 8f);

    private static readonly int Emission = Shader.PropertyToID("_EmissionColor");

    private Renderer[] renderers;
    private AudioSource[] sounds;
    private bool visible = true;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        sounds = GetComponentsInChildren<AudioSource>(true);
    }

    private void LateUpdate()
    {
        bool sameTime = (transform.position.x < borderX) == (viewer.position.x < borderX);
        if (sameTime != visible)
        {
            Show(sameTime);
        }

        bool chasing = pursuit.Now != PolicePursuit.State.Patrol;
        if (chasing && !siren.isPlaying)
        {
            siren.Play();
        }
        else if (!chasing && siren.isPlaying)
        {
            siren.Stop();
        }

        // Red and blue take turns. In each turn the lamp goes on and off twice.
        float turn = Time.time * flashesPerSecond;
        bool redTurn = turn % 2f < 1f;
        bool on = chasing && turn % 0.5f < 0.3f;
        redGlass.material.SetColor(Emission, redTurn && on ? red : Color.black);
        blueGlass.material.SetColor(Emission, !redTurn && on ? blue : Color.black);
        flashLight.color = redTurn ? Color.red : Color.blue;
        flashLight.enabled = on && visible;
    }

    private void Show(bool show)
    {
        visible = show;
        foreach (Renderer part in renderers)
        {
            part.enabled = show;
        }
        foreach (AudioSource sound in sounds)
        {
            sound.mute = !show;
        }
    }
}
