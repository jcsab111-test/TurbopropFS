using UnityEngine;

public abstract class PersonMechanicalInteract : PersonInteraction
{
	[Space(8f)]
	[Range(0.7f, 1f)]
	public float DoorsOpenAtten;

	[Range(0.7f, 1f)]
	public float InteriorAtten;

	[Range(0.7f, 1f)]
	public float CockpitAtten;

	[Space(6f)]
	public Interior Interior;

	public Cockpit Cockpit;

	public bool CockpitHasOuterDoors;

	public byte[] CockpitOuterDoorIndices;

	[Space(4f)]
	public Useful.Area InteriorArea;

	public Useful.Area CockpitArea;

	protected PhysSystem physSystem;

	protected override void Start()
	{
	}

	protected override void Update()
	{
	}

	protected abstract void SpecificUpdateOfSelectedItem();

	private void SetInteraction(bool isSeated = false)
	{
	}

	protected abstract bool SpecificInteractionWithNewItem();

	protected void SetSeatInteraction(bool isSeatedNow, params string[] otherLabelsAndFunctions)
	{
	}

	private void EndInteraction(bool forceHideCockpit = false)
	{
	}

	protected void ShowCockpit(bool show)
	{
	}

	protected virtual bool CheckInsideInteriorArea(Vector3 camPos)
	{
		return false;
	}

	protected virtual bool CheckInsideCockpitArea(Vector3 camPos)
	{
		return false;
	}

	protected override void DetectArea(Vector3 camPos, bool reset = false)
	{
	}

	private float GetLerpInsideCockpit()
	{
		return 0f;
	}

	public void SetSoundAttenForSearchCam()
	{
	}

	public virtual void LeaveSeat(bool resetPersonPosNearSeat)
	{
	}

	protected void OnSeatDown()
	{
	}

	protected void OnDoorOpen()
	{
	}

	protected void OnDoorOpenAlt()
	{
	}

	private void OnInteriorChanged(int cam1Doors2)
	{
	}

	public override void OnApplyDamageEffect(Damageable.DamageData dmgData)
	{
	}
}
