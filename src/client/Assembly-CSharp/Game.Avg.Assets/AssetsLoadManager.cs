using System;
using System.Collections.Generic;
using Game.Avg.Event;
using Game.Core.Event;
using Game.Core.Res;
using Game.Design;
using Game.Res;
using Game.Res.Audio;
using UnityEngine;

namespace Game.Avg.Assets
{
	public class AssetsLoadManager : IDisposable
	{
		private class CommonAsetsInfo
		{
			public IResSpec spec;
		}

		private const int _TYPE_WIRTER_SFX_KEY = 99999;

		private const int _NEXT_CLICK_SFX_KEY = 88888;

		internal const string C_SOUND_PROP_BGM = "BgmName";

		internal const string C_SOUND_PROP_SFX = "SfxName";

		internal const string C_SOUND_PROP_VOICE = "VoiceName";

		public EventDispatcher<AssetsLoadManagerEvent> Event = new EventDispatcher<AssetsLoadManagerEvent>();

		private int _assetCount;

		private int _assetLoadedCount;

		private AssetsLoadBase[] _preloadList;

		private ResAgent _resAgent;

		private Dictionary<int, CommonAsetsInfo> _commonAssetsPool;

		public AssetsLoadBg Bg { get; private set; }

		public AssetsLoadChar Char { get; private set; }

		public AssetsLoadAudio Bgm { get; private set; }

		public AssetsLoadAudio Sfx { get; private set; }

		public AssetsLoadAudio Voice { get; private set; }

		public AssetsLoadAudio TypingSfx { get; private set; }

		public AssetsLoadManager()
		{
			_commonAssetsPool = new Dictionary<int, CommonAsetsInfo>();
		}

		public AssetsLoadManager(AvgPlayData avgInfo)
		{
		}

		public void Dispose()
		{
			Event.Dispose();
			Bg.DoDispose();
			Char.DoDispose();
			Bgm.DoDispose();
			Sfx.DoDispose();
			Voice.DoDispose();
			TypingSfx.DoDispose();
			_resAgent.KillMyGameObj();
			_resAgent = null;
			if (_commonAssetsPool != null && _commonAssetsPool.Count > 0)
			{
				_commonAssetsPool.Clear();
			}
			_commonAssetsPool = null;
			_preloadList = null;
		}

		public void SetPlayData(AvgPlayData avgInfo)
		{
			PreloadData preloadData = avgInfo.GetPreloadData();
			if (_resAgent == null)
			{
				_resAgent = new GameObject("AvgResAgent").AddComponent<ResAgent>();
			}
			Char = new AssetsLoadChar(preloadData.chars, RTDesignUtil.AvgRoleForm, null, preloadData.expression, RTDesignUtil.AvgFaceForm, avgInfo.Template, _resAgent);
			Bg = new AssetsLoadBg(preloadData.backgrounds, RTDesignUtil.BackgroundForm, null, _resAgent);
			Bgm = new AssetsLoadAudio(preloadData.bgm, RTDesignUtil.BgmForm, "BgmName", Game.Res.Audio.AudioType.Bgm, _resAgent);
			Sfx = new AssetsLoadAudio(preloadData.sfx, RTDesignUtil.SfxForm, "SfxName", Game.Res.Audio.AudioType.Sfx, _resAgent);
			Voice = new AssetsLoadAudio(preloadData.voices, RTDesignUtil.VoiceForm, "VoiceName", Game.Res.Audio.AudioType.Voice, _resAgent);
			AddCommonAssets();
			_preloadList = new AssetsLoadBase[5] { Char, Bgm, Sfx, Voice, Bg };
		}

		public void PreloadAndPlay()
		{
			for (int i = 0; i < _preloadList.Length; i++)
			{
				if (_preloadList[i] != null && _preloadList[i].GetCount() != 0)
				{
					_assetCount += _preloadList[i].GetCount();
				}
			}
			if (_assetCount == 0)
			{
				OnAssetsLoadProgress(null);
				return;
			}
			for (int j = 0; j < _preloadList.Length; j++)
			{
				if (_preloadList[j] != null)
				{
					_preloadList[j].PreLoad();
				}
			}
			_resAgent.CallBack = OnPreloadDone;
			_resAgent.ResetProgress();
			_resAgent.ExecuteAllCmd(0f);
		}

		private void OnPreloadDone()
		{
			_assetCount = 0;
			_assetLoadedCount = 0;
			OnAssetsLoadProgress(null);
		}

		public void AddCommonAssets()
		{
			AudioResCmd audioResCmd = new AudioResCmd(RTDesignUtil.SfxForm.GetRow(40).SfxName, Game.Res.Audio.AudioType.Sfx);
			R_DesignSfxRow row = RTDesignUtil.SfxForm.GetRow(41);
			CommonAsetsInfo commonAsetsInfo = new CommonAsetsInfo();
			commonAsetsInfo.spec = audioResCmd.Spec;
			if (!_commonAssetsPool.ContainsKey(99999))
			{
				_commonAssetsPool.Add(99999, commonAsetsInfo);
				_resAgent.AddCommand(audioResCmd);
			}
			else if (!_resAgent.HasObject(audioResCmd.Spec))
			{
				_commonAssetsPool[99999] = commonAsetsInfo;
				_resAgent.AddCommand(audioResCmd);
			}
			audioResCmd = new AudioResCmd(row.SfxName, Game.Res.Audio.AudioType.Sfx);
			commonAsetsInfo = new CommonAsetsInfo();
			commonAsetsInfo.spec = audioResCmd.Spec;
			if (!_commonAssetsPool.ContainsKey(88888))
			{
				_commonAssetsPool.Add(88888, commonAsetsInfo);
				_resAgent.AddCommand(audioResCmd);
			}
			else if (!_resAgent.HasObject(audioResCmd.Spec))
			{
				_commonAssetsPool[88888] = commonAsetsInfo;
				_resAgent.AddCommand(audioResCmd);
			}
			_assetCount++;
		}

		public void ClearCommonAssets()
		{
			_commonAssetsPool.Clear();
		}

		public AudioRes GetCommonAudioAssets(int key)
		{
			return _resAgent.GetObject<AudioRes>(_commonAssetsPool[key].spec);
		}

		public void ReleaseAssets(bool isUnloadUnuseRes)
		{
			if (_resAgent != null)
			{
				_resAgent.ReleaseAllRes();
				UnityEngine.Object.Destroy(_resAgent.gameObject);
				_resAgent = null;
			}
			if (isUnloadUnuseRes)
			{
				ResManager.ResUnloadSetting resUnloadSetting = new ResManager.ResUnloadSetting();
				resUnloadSetting.gcEnabled = false;
				BR.GResMgr.UnloadUnusedResources(resUnloadSetting);
			}
		}

		private void OnAssetsLoadProgress(AssetsBaseEvent evt)
		{
			_assetLoadedCount++;
			for (int i = 0; i < _preloadList.Length; i++)
			{
				if (_preloadList[i] == null)
				{
				}
			}
			_assetCount = 0;
			_assetLoadedCount = 0;
			Event.Dispatch(1, new AssetsLoadManagerEvent());
		}
	}
}
