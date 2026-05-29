public class MovableSimpleTrafficItem : MovableBaseTrafficItem
{
	private bool mostlyDestroyed;

	private float fwdSpeed;

	private float velo;

	public override bool IsMostlyDestroyed
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public override float ForwardSpeed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public override float Velo
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}
}
