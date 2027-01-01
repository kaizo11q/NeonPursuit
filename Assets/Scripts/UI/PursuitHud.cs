using UnityEngine;
using UnityEngine.UI;

// Tells the player what the police are doing: a pursuit, out of sight, escaped or busted, with a bar under the words.
// Sits on the Pursuit object in the HUD of Chase_Player. Unity calls Update every frame.
public class PursuitHud : MonoBehaviour
{
    [SerializeField] private PolicePursuit pursuit;
    [SerializeField] private Text message;
    [SerializeField] private Slider bar;
    [SerializeField] private Image barFill;
    [SerializeField] private Color policeColour = new Color(1f, 0.25f, 0.3f);
    [SerializeField] private Color freeColour = new Color(0.2f, 0.95f, 1f);
    [SerializeField] private float escapedSeconds = 3f;     // how long the word ESCAPED stays

    [Header("Sounds")]
    [SerializeField] private AudioSource sounds;
    [SerializeField] private AudioClip escapedSound;
    [SerializeField] private AudioClip bustedSound;

    private PolicePursuit.State lastState = PolicePursuit.State.Patrol;
    private float escapedLeft;

    private void Update()
    {
        PolicePursuit.State state = pursuit.Now;
        if (state != lastState)
        {
            if (state == PolicePursuit.State.Patrol)
            {
                escapedLeft = escapedSeconds;
                sounds.PlayOneShot(escapedSound);
            }
            else if (state == PolicePursuit.State.Busted)
            {
                sounds.PlayOneShot(bustedSound);
            }
            lastState = state;
        }
        escapedLeft -= Time.deltaTime;

        switch (state)
        {
            case PolicePursuit.State.Pursuit:
                // The bar fills while the police hold the player. Full means busted.
                Show("POLICE PURSUIT", policeColour, pursuit.BustShare);
                break;
            case PolicePursuit.State.Search:
                // The bar fills while nobody sees the player. Full means escaped.
                Show("OUT OF SIGHT", freeColour, pursuit.EscapeShare);
                break;
            case PolicePursuit.State.Busted:
                Show("BUSTED!", policeColour, 0f);
                break;
            default:
                Show(escapedLeft > 0f ? "ESCAPED!" : "", freeColour, 0f);
                break;
        }
    }

    private void Show(string words, Color colour, float share)
    {
        message.text = words;
        message.color = colour;
        barFill.color = colour;
        bar.value = share;
        bar.gameObject.SetActive(share > 0f);
    }
}
