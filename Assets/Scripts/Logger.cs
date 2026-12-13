public interface ILogger
{
    void Log(string message);
}

public sealed class UnityLogger : ILogger
{
    public void Log(string message) => UnityEngine.Debug.Log(message);
}