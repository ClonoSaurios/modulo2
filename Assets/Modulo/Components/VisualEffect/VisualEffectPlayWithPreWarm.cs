public class VisualEffectPlayWithPreWarm : VisualEffectBase
{
    public override void Execute()
    {
        base.Execute();
        vfxToModify.gameObject.SetActive(true);
        vfxToModify.Play();
    }
}