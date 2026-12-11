using UnityEngine;

public class GameParameters : MonoBehaviour
{
    // I expect this section to include
    // Ad spawn rate
    public static float AdMinSecondsToWait = 2f;
    public static float AdMaxSecondsToWait = 6f;
    //Bad Ad Spawn Rate
    public static float BadAdMinSecondsToWait = 4f;
    public static float BadAdMaxSecondsToWait = 8f;
    //Good ad Spawn Rate
    public static float GoodAdMinSecondsToWait = 5f;
    public static float GoodAdMaxSecondsToWait = 9f;
    // Virus speed
    public static float currentVirusSpeed = 5f;
    // Virus size?
    public static float currentVirusSize = 3f;
}
