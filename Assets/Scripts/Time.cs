public interface ITimeSource
{
    float DeltaTime { get; }
}

public sealed class UnityTimeSource : ITimeSource
{
    public float DeltaTime => UnityEngine.Time.deltaTime;
}