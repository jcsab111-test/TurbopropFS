public enum LimitedControl : byte
{
	Unlimited = 0,
	NoRoll = 1,
	NoPitch = 2,
	NoYaw = 4,
	RollOnly = 6,
	ForcePitchUp = 8,
	ForcePitchDown = 16,
	ForceStopByCargo = 32,
	ForceStopByFuelReceive = 64,
	ForceStopByFuelSupply = 128,
	ForceStop = 224
}
