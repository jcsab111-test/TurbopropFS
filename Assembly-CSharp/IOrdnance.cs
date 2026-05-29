using UnityEngine;

public interface IOrdnance
{
	void Store(Transform launchRack, WeaponsConfig.TrackingQuality trackingQuality = WeaponsConfig.TrackingQuality.Num);

	void Prep(Rigidbody launcherRigid, bool abort = false);

	WeaponsConfig.FiringState Launch(TargetedUnit targetedUnit);

	void Explode(Rigidbody impactedRigid = null);
}
