using System.Collections.Generic;
using Game.Common;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Utility;
using MovementEffects;
using UnityEngine;

namespace Game.Scene.Init.Initiator
{
	public sealed class ConfigInitiator : InitiatorBase
	{
		[SerializeField]
		private ScriptableObject[] _configs;

		public override E_InitErrLv ErrorLevel
		{
			get
			{
				if (base.Error != null)
				{
					return E_InitErrLv.RETRY;
				}
				return E_InitErrLv.PASS;
			}
		}

		protected override IEnumerator<float> OnExecute()
		{
			SingletonBase<ConfigManager>.Instance.LoadAllConfigs(_configs);
			yield return Timing.WaitForOneFrame;
			if (SingletonBase<ConfigManager>.Instance.Error != null)
			{
				throw SingletonBase<ConfigManager>.Instance.Error;
			}
			ApplySettings();
			InitLangSetting();
			InitSaveEnergySetting();
		}

		private void ApplySettings()
		{
			ConfigGeneral config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigGeneral>();
			Application.targetFrameRate = config.TargetFrameRate;
			BR.OnChangeTargetFPS(Application.targetFrameRate);
		}

		private void InitSaveEnergySetting()
		{
			bool saveEnergy = ClientPrefs.SAVE_ENERGY_SETTING.SaveEnergy;
			ClientPrefs.SAVE_ENERGY_SETTING.SetSaveEnergyMode(saveEnergy);
		}

		private void InitLangSetting()
		{
			ClientPrefs.LANG_SETTING.Reset();
			AssetIntUtil.EventListen(listener: true);
			Debug.Log($"初始化版本及語系設定: 版本 {BR.Edition}, 語系 {BR.Lang}, 切換 {ClientPrefs.LANG_SETTING.AllowModify()}");
		}
	}
}
