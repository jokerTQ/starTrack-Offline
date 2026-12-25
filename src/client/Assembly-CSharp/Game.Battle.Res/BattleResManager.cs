using System;
using System.Collections.Generic;
using Game.Battle.Board.Data;
using Game.Battle.Board.Util;
using Game.Battle.Mouse.Cursor;
using Game.Battle.Res.CharUI;
using Game.Battle.Role.Doll;
using Game.Battle.Skill;
using Game.Battle.Skill.Cinematic;
using Game.Common.StatusFx;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Battle;
using Game.Res;
using Game.Res.Audio;
using Game.Res.Cutin;
using Game.Res.Json;
using Game.Res.Scene;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Res
{
	public class BattleResManager : SingletonBase<BattleResManager>
	{
		private const float _BAT_BOARD_POS_Y = -0.02f;

		private BattleResAgent _oneBattleResAgent;

		private BatItemLibrary _itemLibrary;

		private ResAgent _commResAgent;

		private BattleCharResAgent _battlePlrChrAgent;

		private Action _mActAfterArtBd;

		private Dictionary<UnityEngine.Object, UnityEngine.Object> _extraCloneList;

		private BattleResAgent CurrResAgent
		{
			get
			{
				return _oneBattleResAgent;
			}
			set
			{
				if (_oneBattleResAgent != value)
				{
					_oneBattleResAgent.KillMyGameObj(bUseImmediate: true);
					_oneBattleResAgent = value;
				}
			}
		}

		private BatItemLibrary ItemLibrary
		{
			get
			{
				if (_itemLibrary == null)
				{
					_itemLibrary = GetResObject<BatItemLibrary>(ResType.Item, "bat_library");
				}
				return _itemLibrary;
			}
		}

		public bool IsCompleteLoad
		{
			get
			{
				if ((bool)_commResAgent && _commResAgent.LoadingStatus != ResAgent.LoadingState.Complete)
				{
					return false;
				}
				if ((bool)_battlePlrChrAgent && _battlePlrChrAgent.LoadingStatus != ResAgent.LoadingState.Complete)
				{
					return false;
				}
				if (!CurrResAgent)
				{
					return false;
				}
				return CurrResAgent.LoadingStatus == ResAgent.LoadingState.Complete;
			}
		}

		private Action<float> _actProgressHandle { get; set; }

		public GameObject MapPlanePrf => ItemLibrary.GetElement("map_plane");

		public GameObject MapRange => ManagedClonePrefab(ItemLibrary.GetElement("map_range"));

		public GameObject BatSelectFrame => ManagedClonePrefab(ItemLibrary.GetElement("map_range2"));

		public FxSpellCtrl FxSpell
		{
			get
			{
				GameObject gameObject = ManagedClonePrefab(GetResObject<GameObject>(ResType.Fx, "fx_spell"));
				return gameObject ? gameObject.GetComponent<FxSpellCtrl>() : null;
			}
		}

		public BatCursorCtrl Cursor
		{
			get
			{
				GameObject gameObject = ManagedClonePrefab(ItemLibrary.GetElement("bat_cursor"));
				gameObject.name = "BatCursor";
				return gameObject.GetComponent<BatCursorCtrl>();
			}
		}

		public GameObject BatCamera
		{
			get
			{
				GameObject resClone = GetResClone<GameObject>(ResType.Camera, "batca_00");
				resClone.name = "CameraCtrl";
				resClone.SetGoActive(bActive: true);
				return resClone;
			}
		}

		public GameObject AreaRngPrf => ItemLibrary.GetElement("area_rng");

		public GameObject AreaCirclePrf => ItemLibrary.GetElement("area_circle");

		public GameObject AreaRectanglePrf => ItemLibrary.GetElement("area_rectangle");

		public PanelBattle BattlePanel
		{
			get
			{
				BR.GCorePanelMgr.LaunchPanel("panel_battle", PanelAnchor.Center, PanelControlOption.ActivePanel);
				return BR.GCorePanelMgr.GetPanel<PanelBattle>("panel_battle");
			}
		}

		public BbData BoardData
		{
			get
			{
				TextAsset resObject = GetResObject<TextAsset>(ResType.Json, SingletonBase<PlayerBattle>.Instance.BattleSceneID);
				return BbSerializationUtil.Deserialize(resObject.text);
			}
		}

		public AudioRes WinAudioRes
		{
			get
			{
				string audioPath = ((!RTDesignUtil.BattleSceneForm.HasRow(SingletonBase<PlayerBattle>.Instance.BattleSceneID)) ? string.Empty : RTDesignUtil.BattleSceneForm.GetWinBgm(SingletonBase<PlayerBattle>.Instance.BattleSceneID));
				return GetAudioRes(audioPath);
			}
		}

		public AudioRes LoseAudioRes
		{
			get
			{
				string audioPath = ((!RTDesignUtil.BattleSceneForm.HasRow(SingletonBase<PlayerBattle>.Instance.BattleSceneID)) ? string.Empty : RTDesignUtil.BattleSceneForm.GetLoseBgm(SingletonBase<PlayerBattle>.Instance.BattleSceneID));
				return GetAudioRes(audioPath);
			}
		}

		public AudioRes FleeSfxAudioRes
		{
			get
			{
				string audioPath = ((!RTDesignUtil.SfxForm.HasRow(37)) ? string.Empty : RTDesignUtil.SfxForm.GetRow(37).SfxName);
				return GetAudioRes(audioPath);
			}
		}

		public static void Create()
		{
			SingletonBase<BattleResManager>.Touch();
			SingletonBase<BattleResManager>.FInstanced.OnCreateOrders();
		}

		public void PrepareBattle(Action<float> prgsHnd)
		{
			BR.gLogRuntime("BattleResManager.PrepareBattle()");
			Debug.Log("BattleResManager:Init: Start Loading Battle Resources");
			_actProgressHandle = prgsHnd;
			PanelMainCharDemo panel = BR.GCorePanelMgr.GetPanel<PanelMainCharDemo>("panel_main_chardemo");
			if ((bool)panel)
			{
				CurrResAgent.RegisterShareAgent(panel.CutInResAgent);
			}
			InitOrderAll();
		}

		private void OnArtBdDo()
		{
			_mActAfterArtBd.SafeInvoke();
			_mActAfterArtBd = null;
			CurrResAgent.CallBack = null;
		}

		public void AppendArtBoard(int id, Action callback)
		{
			OrderScene(id);
			_mActAfterArtBd = callback;
			CurrResAgent.CallBack = OnArtBdDo;
			CurrResAgent.ResetProgress();
			CurrResAgent.ExecuteAllCmd(0f);
		}

		public void LogInfo(bool preloadDone, float subSceneProgress)
		{
			Debug.LogWarning($"BattleResManager:LogInfo: BattleResAgentProgress : {CurrResAgent.Progress}, IsPreloadDone : {preloadDone}, subSceneProgress : {subSceneProgress}");
		}

		private void OnDestroy()
		{
			_itemLibrary = null;
			StatusFxUtil.Unload(_commResAgent);
			_commResAgent.ReleaseAllRes();
			_commResAgent = null;
			if (CurrResAgent != null)
			{
				CurrResAgent.ReleaseAllRes();
				CurrResAgent = null;
			}
		}

		private void OnCreateOrders()
		{
			CurrResAgent = base.transform.GetComponentInChildren<BattleResAgent>();
			if (!CurrResAgent)
			{
				GameObject gameObject = new GameObject("BattleResAgent");
				base.transform.AddChild(gameObject.transform, resetLocal: true);
				CurrResAgent = gameObject.AddComponent<BattleResAgent>();
			}
			_battlePlrChrAgent = BattleCharResAgent.GetInstance();
			if ((bool)_battlePlrChrAgent)
			{
				base.transform.AddChild(_battlePlrChrAgent.transform);
				CurrResAgent.RegisterShareAgent(_battlePlrChrAgent);
			}
			_commResAgent = CurrResAgent.gameObject.AddComponent<ResAgent>();
			CurrResAgent.RegisterShareAgent(_commResAgent);
			StatusFxUtil.Load(_commResAgent, OnStatusFxLoaded);
			BattleResUtil.OrderItemsLibrary(_commResAgent);
			BattleResUtil.OrderSpellFx(_commResAgent);
			BattleResUtil.OrderCamera(_commResAgent);
			BattleResUtil.OrderSfx(_commResAgent, 37);
			BattleResUtil.OrderBattleCommonSkill(_commResAgent);
			_commResAgent.ExecuteAllCmd(0f);
		}

		private void OnStatusFxLoaded()
		{
			StatusFxUtil.StatusFxConf.transform.parent = base.transform;
		}

		internal void RemoveBattlePanel()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				BR.GCorePanelMgr.RemovePanel("panel_battle");
				if ((bool)CurrResAgent)
				{
					CurrResAgent.ReleaseRes(ResType.Panel, "panel_battle");
				}
			}
		}

		internal void ReleaseOneBattleRes()
		{
			ReleaseManagedClone();
			RemoveBattlePanel();
			if ((bool)CurrResAgent)
			{
				CurrResAgent.ReleaseAllRes();
			}
		}

		private void InitOrderAll()
		{
			if (CurrResAgent.IsAgentExecuting)
			{
				CurrResAgent.Stop();
			}
			BattleResUtil.OrderPanel(CurrResAgent);
			OrderScene(SingletonBase<PlayerBattle>.Instance.BattleSceneID);
			OrderBoard(SingletonBase<PlayerBattle>.Instance.BattleSceneID);
			OrderBGM(SingletonBase<PlayerBattle>.Instance.BattleSceneID);
			BattleResUtil.OrderHumans(CurrResAgent, SingletonBase<PlayerBattle>.Instance.PreLoadHumans, 0f);
			BattleResUtil.OrderMobs(CurrResAgent);
			CurrResAgent.ExecuteAllBattleCmd(_actProgressHandle, 0.01f);
		}

		private void OrderScene(int id)
		{
			string ground = RTDesignUtil.BattleSceneForm.GetGround(id);
			CurrResAgent.AddCommand(ResType.Scene, id, new SceneResCmd(ground));
		}

		private void OrderBoard(int id)
		{
			string path = RTDesignUtil.BattleSceneForm.GetPath(id);
			CurrResAgent.AddCommand(ResType.Json, id, new JsonResCmd(path));
		}

		private void OrderBGM(int id)
		{
			if (RTDesignUtil.BattleSceneForm.GetWinBgm(id) != string.Empty)
			{
				AudioResCmd cmd = new AudioResCmd(RTDesignUtil.BattleSceneForm.GetWinBgm(id), Game.Res.Audio.AudioType.Bgm);
				CurrResAgent.AddCommand(ResType.Audio, RTDesignUtil.BattleSceneForm.GetWinBgm(id), cmd);
			}
			if (RTDesignUtil.BattleSceneForm.GetLoseBgm(id) != string.Empty)
			{
				AudioResCmd cmd2 = new AudioResCmd(RTDesignUtil.BattleSceneForm.GetLoseBgm(id), Game.Res.Audio.AudioType.Bgm);
				CurrResAgent.AddCommand(ResType.Audio, RTDesignUtil.BattleSceneForm.GetLoseBgm(id), cmd2);
			}
			Dictionary<int, SceneSet> sceneSetTable = RTDesignUtil.BattleSceneForm.GetSceneSetTable(id);
			using (Dictionary<int, SceneSet>.Enumerator enumerator = sceneSetTable.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value.AudioPath != string.Empty)
					{
						AudioResCmd cmd3 = new AudioResCmd(enumerator.Current.Value.AudioPath, Game.Res.Audio.AudioType.Bgm);
						CurrResAgent.AddCommand(ResType.Audio, enumerator.Current.Value.AudioPath, cmd3);
					}
				}
			}
		}

		private T GetResClone<T>(ResType type, object name) where T : UnityEngine.Object
		{
			T clone = CurrResAgent.GetClone<T>(type, name);
			if (typeof(T) == typeof(GameObject))
			{
				AddToCloneManaged(clone, clone);
			}
			return clone;
		}

		private T GetResObject<T>(ResType type, object name) where T : UnityEngine.Object
		{
			return CurrResAgent.GetObject<T>(type, name);
		}

		private string GetDesignAtlas(int id)
		{
			return (!RTDesignUtil.SpriteForm.HasRow(id)) ? string.Empty : RTDesignUtil.SpriteForm.GetRow(id).Atlas;
		}

		private void ReleaseManagedClone()
		{
			if (_extraCloneList == null || _extraCloneList.Count <= 0)
			{
				return;
			}
			foreach (UnityEngine.Object value in _extraCloneList.Values)
			{
				UnityEngine.Object.Destroy(value);
			}
			_extraCloneList.Clear();
		}

		private void AddToCloneManaged(UnityEngine.Object oProto, UnityEngine.Object oClone)
		{
			if ((bool)oProto && (bool)oClone)
			{
				if (_extraCloneList == null)
				{
					_extraCloneList = new Dictionary<UnityEngine.Object, UnityEngine.Object>();
				}
				_extraCloneList[oProto] = oClone;
			}
		}

		private GameObject ManagedClonePrefab(GameObject objProto)
		{
			if (!objProto)
			{
				return null;
			}
			GameObject gameObject = null;
			if (_extraCloneList != null && _extraCloneList.Count > 0)
			{
				UnityEngine.Object value = null;
				if (_extraCloneList.TryGetValue(objProto, out value))
				{
					gameObject = (GameObject)value;
				}
			}
			if (!gameObject)
			{
				gameObject = (GameObject)UnityEngine.Object.Instantiate(objProto);
				AddToCloneManaged(objProto, gameObject);
			}
			return gameObject;
		}

		public UIAtlas GetAtlas(int cutIn)
		{
			CutInRes resObject = GetResObject<CutInRes>(ResType.CutIn, cutIn);
			if ((bool)resObject)
			{
				return resObject.Atlas;
			}
			return null;
		}

		public BattleCharUIRes GetCharUI(int cutIn)
		{
			CutInRes resObject = GetResObject<CutInRes>(ResType.CutIn, cutIn);
			if ((bool)resObject)
			{
				BattleCharUIRes battleCharUIClone = resObject.GetBattleCharUIClone();
				AddToCloneManaged(battleCharUIClone, battleCharUIClone);
				return battleCharUIClone;
			}
			return null;
		}

		public GameObject GetBscCutIn(int cutIn)
		{
			CutInRes resObject = GetResObject<CutInRes>(ResType.CutIn, cutIn);
			if ((bool)resObject)
			{
				GameObject bscCutIn = resObject.BscCutIn;
				bscCutIn = ManagedClonePrefab(bscCutIn);
				bscCutIn.SetGoActive(bActive: false);
				return bscCutIn;
			}
			return null;
		}

		public GameObject GetCloneBatBoard(int id)
		{
			SceneRes resObject = GetResObject<SceneRes>(ResType.Scene, id);
			if (resObject == null)
			{
				Log.Error("BattleSceneID({0}) is not same with preload ID", id);
				return null;
			}
			resObject.transform.position = new Vector3(0f, -0.02f, 0f);
			resObject.gameObject.SetGoActive(bActive: true);
			resObject.Apply();
			return resObject.gameObject;
		}

		public BattleDoll GetBattleDoll(string modelName)
		{
			GameObject gameObject = GetResClone<GameObject>(ResType.Char, modelName);
			if (gameObject == null)
			{
				gameObject = new GameObject(modelName);
			}
			return gameObject.AddComponent<BattleDoll>();
		}

		public BscDirector GetSkillDirector(string skillName, bool bInit = true)
		{
			BscDirector resObject = GetResObject<BscDirector>(ResType.BscDirector, skillName);
			if ((bool)resObject && bInit)
			{
				resObject.RunTimeLoad();
			}
			return resObject;
		}

		public AudioRes GetAudioRes(string audioPath)
		{
			return GetResObject<AudioRes>(ResType.Audio, audioPath);
		}

		public void OnBscDirectorLoadFinish(BscDirector dir)
		{
			dir.DoDisposeLoader();
		}

		public void OnBscDirectorPlayStoped(BscDirector dir)
		{
			dir.DoDisposePlayer();
		}
	}
}
