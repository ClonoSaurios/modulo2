public class VisualEffectPlay : VisualEffectBase
{
    public override void Execute()
    {
        base.Execute();
        vfxToModify.Stop();
        vfxToModify.Play();
    }
}
