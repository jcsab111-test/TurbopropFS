public class DamagedPartEx : DamagedPart
{
	public int IdxDamagedEffect;

	public int IdxSecDamagedEffect;

	private float timePermitRemove;

	public override void TriggerDamagedEffects()
	{
	}

	private void TriggerDamagedEffect(ref int idxDmgEffect)
	{
	}

	public override int RefreshStatus(float dt, float minY)
	{
		return 0;
	}
}
