using UnityEngine;
using UnityEngine.UI;

// The sea is the border between two times: Times Square is in 2027, the neon city is in 2087.
// The car jumps through the time gate over the gap of a bridge. When the camera passes the gate, the city, the sky,
// the light and the car of the player change at once.
// Sits on the City Time object of the Chase scene. Unity calls Update every frame.
public class CityTime : MonoBehaviour
{
    // Everything that makes one time look different from the other.
    [System.Serializable]
    private class Look
    {
        public string title;
        public Material sky;
        public Color skyLight;              // the soft light that comes from above, from the sides and from below
        public Color sideLight;
        public Color groundLight;
        public Color fogColor;
        public float fogDensity;
        public Color sunColor;
        public float sunStrength;
        public Vector3 sunAngles;
        public float fillStrength;
        public GameObject city;             // everything you see only in this time
    }

    [SerializeField] private Transform viewer;      // the camera of the player
    [SerializeField] private float borderX = -368.75f; // both time gates stand here
    [SerializeField] private Light sun;
    [SerializeField] private Light fillLight;
    [SerializeField] private Look timesSquare;
    [SerializeField] private Look neonCity;
    [SerializeField] private CarChange carChange;   // the car of the player changes too

    [Header("The jump")]
    [SerializeField] private Image flash;
    [SerializeField] private float flashSeconds = 0.15f;
    [SerializeField] private Text titleText;
    [SerializeField] private float titleSeconds = 1.5f;
    [SerializeField] private AudioSource sound;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip returnSound;

    private bool inFuture;
    private float flashLeft;
    private float titleLeft;

    private void Start()
    {
        flashLeft = 0f;
        ShowTime(viewer.position.x < borderX);
        if (inFuture)
        {
            carChange.ShowCarOf(true);
        }
    }

    // LateUpdate, because the camera also moves in LateUpdate.
    private void LateUpdate()
    {
        bool nowInFuture = viewer.position.x < borderX;
        if (nowInFuture != inFuture)
        {
            ShowTime(nowInFuture);
            carChange.ShowCarOf(nowInFuture);
            flashLeft = flashSeconds;
            AudioClip clip = jumpSound;
            if (!nowInFuture && returnSound != null)
            {
                clip = returnSound;
            }
            sound.PlayOneShot(clip, 0.62f);
        }

        // The white flash and the title fade away.
        flashLeft = Mathf.Max(0f, flashLeft - Time.deltaTime);
        titleLeft = Mathf.Max(0f, titleLeft - Time.deltaTime);
        SetAlpha(flash, flashLeft / flashSeconds);
        SetAlpha(titleText, Mathf.Clamp01(titleLeft));
    }

    private void ShowTime(bool future)
    {
        inFuture = future;

        // Each city exists only in its own time. The streets you drive on are in "Collision", which always stays on.
        timesSquare.city.SetActive(!future);
        neonCity.city.SetActive(future);

        Look look = future ? neonCity : timesSquare;
        RenderSettings.skybox = look.sky;
        RenderSettings.ambientSkyColor = look.skyLight;
        RenderSettings.ambientEquatorColor = look.sideLight;
        RenderSettings.ambientGroundColor = look.groundLight;
        RenderSettings.fogColor = look.fogColor;
        RenderSettings.fogDensity = look.fogDensity;

        sun.color = look.sunColor;
        sun.intensity = look.sunStrength;
        sun.transform.rotation = Quaternion.Euler(look.sunAngles);
        fillLight.intensity = look.fillStrength;

        // The reflections on the cars come from the sky, so Unity has to make them again.
        DynamicGI.UpdateEnvironment();

        titleText.text = look.title;
        titleLeft = titleSeconds;
    }

    private static void SetAlpha(Graphic graphic, float alpha)
    {
        Color color = graphic.color;
        color.a = alpha;
        graphic.color = color;
    }
}
