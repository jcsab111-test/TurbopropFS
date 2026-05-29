public enum PhysTypeSystem : byte
{
	None = 0,
	Aircraft = 1,
	Vehicle = 2,
	Person = 4,
	Ship = 8,
	Trailer = 16,
	Missile = 32,
	MiscItem = 64,
	CargoItem = 128,
	AllMechanical = 43,
	AllExcPersShipTrlrCarg = 99,
	AllExcPersShipTrlr = 227,
	AllExcPersShip = 243,
	All = byte.MaxValue
}
