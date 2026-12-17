public class AudioSourceStopClip : AudioSourceBase
{
    public override void Execute()
    {
        base.Execute();
        audioSource.Stop();
    }
}
