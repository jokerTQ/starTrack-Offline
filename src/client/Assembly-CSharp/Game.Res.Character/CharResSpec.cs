using System.Collections.Generic;
using System.IO;
using Game.Common;
using Game.Core.Asset;
using Game.Core.Res;
using Game.Utility;
using UnityEngine;

namespace Game.Res.Character
{
	public class CharResSpec : SimpleModelResSpecBase
	{
		public override string SpecName => base.PrefabUri.ToString();

		public AssetUri WeaponUri { get; protected set; }

		public override int Type => 6;

		public CharResSpec()
		{
			WeaponUri = null;
		}

		public void SetPrefabToLoad(string path)
		{
			SetPrefabToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetPrefabToLoad(string folder, string name)
		{
			base.PrefabUri = ResUtil.ToAssetUri("art/character", folder, name, AssetType.PREFAB, string.Empty);
			if (ClientPrefs.QUALITY_SETTING.QualityUseHighModel() && AssetUtil.CheckSystemSwitchHighModel())
			{
				AssetUri assetUri = ResUtil.ToAssetUri("art/character_high", folder, name, AssetType.PREFAB, string.Empty);
				if (AssetUtil.CheckAssetDownlad(assetUri))
				{
					base.PrefabUri = assetUri;
				}
				else if (BR.GDeveLog)
				{
					Debug.Log("[CharRes]角色模型沒有高模轉低模:" + name);
				}
			}
		}

		public void SetAnimCtrlToLoad(string path)
		{
			SetAnimCtrlToLoad(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path));
		}

		public void SetAnimCtrlToLoad(string folder, string name)
		{
			base.AnimCtrlUri = ResUtil.ToAssetUri("art/character", folder, name, AssetType.ANIMATOR_CONTROLLER, string.Empty);
			if (ClientPrefs.QUALITY_SETTING.QualityUseHighModel() && AssetUtil.CheckSystemSwitchHighModel())
			{
				AssetUri assetUri = ResUtil.ToAssetUri("art/character_high", folder, name, AssetType.ANIMATOR_CONTROLLER, string.Empty);
				if (AssetUtil.CheckAssetDownlad(assetUri))
				{
					base.AnimCtrlUri = assetUri;
				}
				else if (BR.GDeveLog)
				{
					Debug.Log("[CharAnimRes]角色動畫沒有高模轉低模:" + name);
				}
			}
		}

		public void SetWeaponToLoad(string path)
		{
			path = GlobalFunc.FixPathSlash(path);
			string directoryName = Path.GetDirectoryName(path);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
			WeaponUri = ResUtil.ToAssetUri("art/weapon", directoryName, fileNameWithoutExtension, AssetType.PREFAB, string.Empty);
		}

		public override IList<AssetUri> GetUris()
		{
			IList<AssetUri> uris = base.GetUris();
			if (WeaponUri != null)
			{
				WeaponUri.Default = DefaultUris.CharWeaponPrefab;
				uris.Add(WeaponUri);
			}
			return uris;
		}

		public override ResBuilderBase GetBuilder()
		{
			return new CharResBuilder();
		}
	}
}
