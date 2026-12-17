public class VisualEffectStop : VisualEffectBase
{
    public override void Execute()
    {
        base.Execute();
        vfxToModify.Stop();
    }
}
