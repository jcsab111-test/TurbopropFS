using System;
using System.Collections.Generic;
using UnityEngine;

public class CommonMatManager : MonoBehaviour
{
	[Serializable]
	public sealed class Livery
	{
		public Material Mat;

		public Livery(Material mat)
		{
		}
	}

	public List<Livery> LiveriesMaterials;

	[Space(5f)]
	public List<Material> ColoredMaterials;

	[Space(5f)]
	public List<Material> OccludedMaterials;

	public static int PropertyIdOccVector;

	public static readonly string[] LiveriesFlavours;

	public static readonly string AlternativeLiveryFlavour;

	public static readonly string Alternative1LiveryFlavour;

	public static readonly string Alternative2LiveryFlavour;

	private void Awake()
	{
	}

	public void Clear()
	{
	}

	public Material LoadMaterialFromResources(string nameMaterial)
	{
		return null;
	}

	public static string GetLiveryName(int idxLivery, int numLiveries)
	{
		return null;
	}

	public Material GetLiveryMaterial(string nameLivery)
	{
		return null;
	}

	public Material GetColoredMaterial(Material templateMat, float[] hsbg)
	{
		return null;
	}

	public Material GetOccludedMaterial(Material templateMat, float lightOcc, float ambientOcc, bool create)
	{
		return null;
	}

	public static void SetMaterialOcclusion(Material occMat, Material templateMat, float lightOcc, float ambientOcc)
	{
	}
}
