#define LOG_DEBUG
using TitanUtil;
using UnityEngine;

namespace Game.Res.Character
{
	public static class CharWeaponUtil
	{
		public static void CombineWeapon(GameObject role, GameObject weapon)
		{
			if (!role || !weapon)
			{
				return;
			}
			CharPartConf charPartConf = GetCharPartConf(weapon);
			CharPartConf[] componentsInChildren = role.GetComponentsInChildren<CharPartConf>(includeInactive: true);
			if (!charPartConf || componentsInChildren.Length < 1)
			{
				return;
			}
			bool flag = true;
			CharPartConf charPartConf2 = null;
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				charPartConf2 = componentsInChildren[i];
				if (charPartConf2.PartType == charPartConf.PartType)
				{
					charPartConf2.gameObject.SetGoActive(flag);
					if (flag)
					{
						flag = false;
						AssignSkinnedMesh(charPartConf2.GetComponent<SkinnedMeshRenderer>(), charPartConf.GetComponent<SkinnedMeshRenderer>());
						AssignConf(charPartConf2.GetComponent<CharMaterialConf>(), charPartConf.GetComponent<CharMaterialConf>());
					}
				}
			}
			Log.Debug("Combine weapon success!");
		}

		private static CharPartConf GetCharPartConf(GameObject go)
		{
			CharPartConf[] componentsInChildren = go.GetComponentsInChildren<CharPartConf>(includeInactive: true);
			if (componentsInChildren.Length > 0)
			{
				return componentsInChildren[0];
			}
			Log.Error("{0} CharPartConf missing!", go.name);
			return null;
		}

		private static void AssignSkinnedMesh(SkinnedMeshRenderer original, SkinnedMeshRenderer target)
		{
			if ((bool)original && (bool)target)
			{
				original.sharedMesh = target.sharedMesh;
				original.materials = target.materials;
			}
		}

		private static void AssignConf(CharMaterialConf original, CharMaterialConf target)
		{
			if ((bool)original && (bool)target)
			{
				original.Materials = target.Materials;
			}
		}
	}
}
