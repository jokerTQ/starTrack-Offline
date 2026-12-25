using System;
using Game.Core.Asset;
using Game.Core.Res;

namespace Game.Res
{
	public static class DefaultUris
	{
		public const string BattleAtlasIcon = "battle_char/default_01/default_01";

		private static AssetUri _atlas;

		private static AssetUri _audio;

		private static AssetUri _cutin;

		private static AssetUri _bsccameraprefab;

		private static AssetUri _bsccameraanimctrl;

		private static AssetUri _bscfx;

		private static AssetUri _charprefab;

		private static AssetUri _charweaponprefab;

		private static AssetUri _batcharanimator;

		private static AssetUri _duncharanimator;

		public static AssetUri Atlas => CheckNewDefault(ref _atlas, "ngui/atlases", "default_atlas", AssetType.PREFAB, string.Empty);

		public static AssetUri Audio => CheckNewDefault(ref _audio, "audio", "default_audio", AssetType.AUDIO_CLIP, string.Empty);

		public static AssetUri CutIn => CheckNewDefault(ref _cutin, "ngui/atlases/battle_char/default_01/default_01_cutin_pack", AssetType.PREFAB, string.Empty);

		public static AssetUri BscCameraPrefab => CheckNewDefault(ref _bsccameraprefab, "art/camera", "default_bsc_camera", "default_bsc_cam_pref", AssetType.PREFAB, string.Empty);

		public static AssetUri BscCameraAnimCtrl => CheckNewDefault(ref _bsccameraanimctrl, "art/camera", "default_bsc_camera", "default_bsc_cam_anim", AssetType.ANIMATOR_CONTROLLER, string.Empty);

		public static AssetUri BscFx => CheckNewDefault(ref _bscfx, "art/fx", "default_bsc_fx", AssetType.PREFAB, string.Empty);

		public static AssetUri CharPrefab => CheckNewDefault(ref _charprefab, "art/character", "default_01", "default_01", AssetType.PREFAB, string.Empty);

		public static AssetUri CharWeaponPrefab => CheckNewDefault(ref _charweaponprefab, "art/weapon", "default_wep_01", "default_wep_01", AssetType.PREFAB, string.Empty);

		public static AssetUri BatCharAnimator => CheckNewDefault(ref _batcharanimator, "art/character", "default_00", "default_controller_bat", AssetType.ANIMATOR_CONTROLLER, string.Empty);

		public static AssetUri DunCharAnimator => CheckNewDefault(ref _duncharanimator, "art/character", "default_00", "default_controller_adv", AssetType.ANIMATOR_CONTROLLER, string.Empty);

		private static AssetUri CheckNewDefault(ref AssetUri cRet, string root, string name, Type t, string ext = "")
		{
			if (cRet == null)
			{
				cRet = ResUtil.ToAssetUri(root, name, t, ext);
			}
			return cRet;
		}

		private static AssetUri CheckNewDefault(ref AssetUri cRet, string strPath, Type t, string ext = "")
		{
			if (cRet == null)
			{
				cRet = ResUtil.ToAssetUri(strPath, t, ext);
			}
			return cRet;
		}

		private static AssetUri CheckNewDefault(ref AssetUri cRet, string root, string folder, string name, Type t, string ext = "")
		{
			if (cRet == null)
			{
				cRet = ResUtil.ToAssetUri(root, folder, name, t, ext);
			}
			return cRet;
		}
	}
}
