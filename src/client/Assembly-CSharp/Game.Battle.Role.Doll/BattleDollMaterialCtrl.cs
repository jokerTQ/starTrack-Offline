using System.Collections.Generic;
using Game.Common.Material;
using UnityEngine;

namespace Game.Battle.Role.Doll
{
	public class BattleDollMaterialCtrl : MonoBehaviour
	{
		private static class ColorData
		{
			private static Dictionary<EnMask, OutlineDataSet> Pool;

			public static OutlineDataSet GetData(EnMask enMask)
			{
				if (Pool == null)
				{
					Pool = new Dictionary<EnMask, OutlineDataSet>(EnMaskComparer.CommInst);
					AddData(enMask);
				}
				return Pool[enMask];
			}

			private static void AddData(EnMask enMask)
			{
				Pool.Add(EnMask.None, None());
				Pool.Add(EnMask.Current, Current());
				Pool.Add(EnMask.BeAttack, BeAttack());
				Pool.Add(EnMask.BeSupport, BeSupport());
				Pool.Add(EnMask.BeGray, BeGray());
				Pool.Add(EnMask.Poison, Poison());
			}

			private static OutlineDataSet None()
			{
				OutlineDataSet outlineDataSet = new OutlineDataSet();
				outlineDataSet.Color = new Color(1f, 1f, 1f, 0f);
				outlineDataSet.InkColor = new Color(0.5f, 0.5f, 0.5f, 1f);
				outlineDataSet.InkSize = 1.3f;
				return outlineDataSet;
			}

			private static OutlineDataSet Current()
			{
				OutlineDataSet outlineDataSet = new OutlineDataSet();
				outlineDataSet.Color = new Color(1f, 1f, 1f, 1f);
				outlineDataSet.InkColor = new Color(0.69f, 0.69f, 1f, 0f);
				outlineDataSet.InkSize = 1.5f;
				return outlineDataSet;
			}

			private static OutlineDataSet BeAttack()
			{
				OutlineDataSet outlineDataSet = new OutlineDataSet();
				outlineDataSet.Color = new Color(1f, 0.39f, 0.39f, 0.1f);
				outlineDataSet.InkColor = new Color(0.9f, 0f, 0f, 0f);
				outlineDataSet.InkSize = 2f;
				return outlineDataSet;
			}

			private static OutlineDataSet BeSupport()
			{
				OutlineDataSet outlineDataSet = new OutlineDataSet();
				outlineDataSet.Color = new Color(0.76f, 0.88f, 1f, 0.39f);
				outlineDataSet.InkColor = new Color(0.51f, 0.78f, 1f, 0f);
				outlineDataSet.InkSize = 2f;
				return outlineDataSet;
			}

			private static OutlineDataSet BeGray()
			{
				OutlineDataSet outlineDataSet = new OutlineDataSet();
				outlineDataSet.Color = new Color(0.59f, 0.59f, 0.59f, 0f);
				outlineDataSet.InkColor = new Color(0.59f, 0.59f, 0.59f, 0.51f);
				outlineDataSet.InkSize = 2f;
				return outlineDataSet;
			}

			private static OutlineDataSet Poison()
			{
				OutlineDataSet outlineDataSet = new OutlineDataSet();
				outlineDataSet.Color = new Color(0.67f, 1f, 0.67f, 0.24f);
				outlineDataSet.InkColor = new Color(0f, 0.9f, 0f, 0f);
				outlineDataSet.InkSize = 2f;
				return outlineDataSet;
			}
		}

		private List<OutlineColorHelper> OutlineColors { get; set; }

		private List<Material> _materials { get; set; }

		private List<EnMask> Reals { get; set; }

		private List<EnMask> Colors { get; set; }

		private List<EnMask> Inks { get; set; }

		private OutlineDataSet Set { get; set; }

		public List<Material> Materials => _materials;

		public void UnSelect()
		{
		}

		public void BeSelect()
		{
		}

		public void AddMask(EnMask mask)
		{
			if (!Reals.Contains(mask))
			{
				Reals.Add(mask);
				Colors.Add(mask);
				if (Colors[0] != EnMask.Current && Colors.Contains(EnMask.Current))
				{
					Colors.Remove(EnMask.Current);
					Colors.Insert(0, EnMask.Current);
				}
				Inks.Add(mask);
				if (Inks[Inks.Count - 1] != EnMask.Current && Inks.Contains(EnMask.Current))
				{
					Inks.Remove(EnMask.Current);
					Inks.Add(EnMask.Current);
				}
				UpdateMaterials();
			}
		}

		public void RemoveLastMask()
		{
			if (Reals.Count > 1)
			{
				EnMask mask = Reals[Reals.Count - 1];
				RemoveMask(mask);
			}
		}

		public void RemoveMask(EnMask mask)
		{
			if (Reals.Contains(mask))
			{
				Reals.Remove(mask);
				Colors.Remove(mask);
				Inks.Remove(mask);
				UpdateMaterials();
			}
		}

		private void Awake()
		{
			OutlineColors = new List<OutlineColorHelper>();
			OutlineColors.Add(new OutlineColorHelper());
			OutlineColors.Add(new OutlineColorBack());
			List<Renderer> renders = new List<Renderer>(GetComponentsInChildren<Renderer>());
			_materials = GetMaterial(renders, OutlineColors);
			Set = new OutlineDataSet();
			Reals = new List<EnMask>();
			Colors = new List<EnMask>();
			Inks = new List<EnMask>();
			Reals.Add(EnMask.None);
			Colors.Add(EnMask.None);
			Inks.Add(EnMask.None);
			UpdateData();
		}

		private static List<Material> GetMaterial(List<Renderer> renders, List<OutlineColorHelper> outlines)
		{
			if (renders == null)
			{
				return null;
			}
			List<Material> list = new List<Material>();
			for (int i = 0; i < outlines.Count; i++)
			{
				GetMaterial(list, renders, outlines[i].ExpectedShaderName);
			}
			return list;
		}

		private static void GetMaterial(List<Material> materials, List<Renderer> renders, string shaderName)
		{
			for (int i = 0; i < renders.Count; i++)
			{
				if (!materials.Contains(renders[i].material) && renders[i].material.shader.name == shaderName)
				{
					materials.Add(renders[i].material);
				}
			}
		}

		private void UpdateData()
		{
			Set.Color = ColorData.GetData(Colors[Colors.Count - 1]).Color;
			Set.InkColor = ColorData.GetData(Inks[Inks.Count - 1]).InkColor;
			Set.InkSize = ColorData.GetData(Inks[Inks.Count - 1]).InkSize;
		}

		private void UpdateMaterials()
		{
			UpdateData();
			for (int i = 0; i < _materials.Count; i++)
			{
				UpdateMaterial(_materials[i], Set);
			}
		}

		private void UpdateMaterial(Material material, OutlineDataSet set)
		{
			if (!material)
			{
				return;
			}
			for (int i = 0; i < OutlineColors.Count; i++)
			{
				if (OutlineColors[i].ExpectedShaderName == material.shader.name)
				{
					OutlineColors[i].Material = material;
					OutlineColors[i].Color = set.Color;
					OutlineColors[i].InkColor = set.InkColor;
					OutlineColors[i].InkSize = set.InkSize;
				}
			}
		}
	}
}
