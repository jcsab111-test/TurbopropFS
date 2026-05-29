using System.Collections.Generic;
using UnityEngine;

public sealed class WarManager : MonoBehaviour
{
	public List<EnemyUnit> EnemyUnits;

	[Space(10f)]
	public EnemiesConfig EnemiesConfig;

	[Space(5f)]
	public WeaponsConfig WeaponsConfig;

	[HideInInspector]
	public ArrayR<MissilePhysics> Missiles;

	public int DebugNumMissiles;

	private void Awake()
	{
	}

	public void Clear()
	{
	}

	private void LateUpdate()
	{
	}

	public void RegisterEnemyUnit(EnemyUnit enemyUnit)
	{
	}

	public bool UnregisterEnemyUnit(EnemyUnit enemyUnit)
	{
		return false;
	}

	public Mission.MsObj SpawnWeapon(WeaponsConfig.Kind weaponKind, Vector3 posWS, Vector3 eulers)
	{
		return null;
	}

	public MissilePhysics SpawnMissile(WeaponsConfig.Kind missileKind, Vector3 posWS, Vector3 eulers)
	{
		return null;
	}

	public void DespawnWeapon(MonoBehaviour monoBehaviour)
	{
	}

	public void DespawnMissile(MissilePhysics missile)
	{
	}
}
