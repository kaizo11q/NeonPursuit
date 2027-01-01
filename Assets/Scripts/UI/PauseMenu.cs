using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Esc stops the race or the chase and shows the pause screen.
// Sits on the Race Screens canvas of the tracks and on the Chase Screens canvas. Unity calls Update every frame. The buttons call Resume, Restart and OpenMainMenu.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private RaceManager race;      // empty in the chase
    [SerializeField] private GameObject panel;
    [SerializeField] private GameObject firstButton;

    private void Start()
    {
        SetPaused(false);
    }

    private void Update()
    {
        // Update still runs while the time stands still, so Esc can also close the screen.
        bool pressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool raceIsOver = race != null && race.Winner != null;
        if (pressed && !raceIsOver)
        {
            SetPaused(!panel.activeSelf);
        }
    }

    public void Resume()
    {
        SetPaused(false);
    }

    public void Restart()
    {
        SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OpenMainMenu()
    {
        SetPaused(false);
        SceneManager.LoadScene("MainMenu");
    }

    private void SetPaused(bool paused)
    {
        panel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;

        // The selected button can be used with the arrow keys and Enter.
        EventSystem.current.SetSelectedGameObject(paused ? firstButton : null);
    }
}
