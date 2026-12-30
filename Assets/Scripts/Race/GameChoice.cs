using UnityEngine;

// What the players chose in the main menu.
// Static, so it survives the change from the menu scene to a track scene. It sits on no object.
// MainMenu writes it. PlayerCars and RaceManager read it.
public static class GameChoice
{
    public static bool MadeInMenu;                  // false when a track is started directly in the Editor
    public static bool VersusComputer;
    public static readonly int[] Cars = { 0, 2 };   // for Player1 and Player2

    // Unity calls this every time the game starts, so nothing is left over from the last run.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        MadeInMenu = false;
        VersusComputer = false;
    }
}
