public sealed class FixedTimeSource : ITimeSource
{
    private float dt;
    public FixedTimeSource(float dt) { this.dt = dt; }
    public float DeltaTime => dt;
    public void Set(float value) { dt = value; }
}