
public class AudioSourcePlayClip : AudioSourceBase
{
    public override void Execute()
    {
        base.Execute();
        audioSource.Play();
    }
}
