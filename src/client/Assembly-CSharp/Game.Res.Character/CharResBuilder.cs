using System;
using Game.Core.Res;
using UnityEngine;

namespace Game.Res.Character
{
	public class CharResBuilder : SimpleModelResBuilder
	{
		public override UnityEngine.Object Build()
		{
			CharResSpec charResSpec = (CharResSpec)base.Spec;
			GameObject gameObject = (GameObject)base.Build();
			try
			{
				gameObject.name = $"{(ResType)charResSpec.Type}({charResSpec.PrefabUri.FileName},{((charResSpec.AnimCtrlUri == null) ? string.Empty : charResSpec.AnimCtrlUri.FileName)},{((charResSpec.WeaponUri == null) ? string.Empty : charResSpec.WeaponUri.FileName)})";
				if (charResSpec.WeaponUri != null)
				{
					GameObject gameObject2 = CloneAsset<GameObject>(charResSpec.WeaponUri);
					if ((bool)gameObject2)
					{
						CharDefaultWeapon component = gameObject2.GetComponent<CharDefaultWeapon>();
						if (!component)
						{
							CharWeaponUtil.CombineWeapon(gameObject, gameObject2);
						}
						UnityEngine.Object.Destroy(gameObject2);
					}
					else
					{
						Debug.LogWarning(charResSpec.WeaponUri.Uri + " clone asset failed !");
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message + ex.StackTrace);
			}
			return gameObject.AddComponent<CharRes>();
		}
	}
}
