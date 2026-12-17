public class VFXStopWithPreWarm : VisualEffectBase
{
    public override void Execute()
    {
        base.Execute();
        vfxToModify.Stop();
        vfxToModify.gameObject.SetActive(false);
    }
}