using System;
using UnityEngine;

[Serializable]
public sealed class FFParam
{
	public FFParamType PType;

	public string PValue;

	public string Options;

	public static FFParam CachedFFParam;

	public static string[] CachedUnlockIds;

	public bool HasValue => false;

	public bool HasMultiOptionsAndRequiredValue { get; private set; }

	public void Init()
	{
	}

	public bool CompatibleWithType(FFParamType prmType)
	{
		return false;
	}

	public void ClearValue()
	{
	}

	public void Store(FFParamType pType, string pValue)
	{
	}

	public void StoreLocation(Vector3 pos, Vector3 eulers)
	{
	}

	public void StoreLocation(FFParamType locType, Vector3 pos, Vector3 eulers)
	{
	}

	public void StoreColor(Vector4 colorHSBG)
	{
	}

	public Vector4 RetrieveColor()
	{
		return default(Vector4);
	}

	public string[] ExtractMultipleValues()
	{
		return null;
	}

	public string[] ExtractUnlockIdsFromOptions(bool tryUseCache = false)
	{
		return null;
	}

	public static FFParam CreateNewFFParam(FFParamType pType, string pValue)
	{
		return null;
	}

	public static FFParam CreateNewFFParam(FFParam srcParam)
	{
		return null;
	}
}
