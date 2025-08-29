using UnityEngine;

public class LogMessage
{
    public static int logCount = 0;

    public static void LogInfo(string message)
    {
        logCount++;
        Debug.Log("<color=yellow>" + logCount + " :: INFO: " + message + "</color>");
    }

    public static void LogDebug(string message)
    {
        logCount++;
        Debug.Log("<color=white>" + logCount + " :: DEBUG: " + message + "</color>");
    }

    public static void LogError(string message)
    {
        logCount++;
        Debug.Log("<color=red>" + logCount + " :: ERROR: " + message + "</color>");
    }
}
