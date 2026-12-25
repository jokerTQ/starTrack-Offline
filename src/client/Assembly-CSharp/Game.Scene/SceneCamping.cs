using System.Collections.Generic;
using Game.Camping;
using Game.Core.Common;
using Game.Core.Res;
using Game.Core.Scene;
using Game.Core.Util;
using Game.Design;
using Game.Player.Battle;
using Game.Player.Exploration;
using Game.Player.Role;
using Game.Res;
using Game.Res.Audio;
using TitanUtil;
using UnityEngine;

namespace Game.Scene
{
	public class SceneCamping : SubSceneBase
	{
		public bool isPreload;

		private CampingManager _camping;

		private ResAgent _resAgent;

		private IResSpec _bgmSpec;

		public bool PreloadDone { get; private set; }

		public string CampingSceneID { get; set; }

		public override string SceneName => "camping";

		protected override void OnSceneCreate()
		{
		}

		protected override void OnSceneAwake()
		{
		}

		protected override void OnSceneStart()
		{
		}

		protected override void OnSceneUpdate()
		{
		}

		protected override void OnSceneEnabled()
		{
			BR.GCorePanelMgr.ClosePanel("panel_district_map");
			base.ProgressRecoder.Progress = 1f;
			PlayCampingBgm();
		}

		protected override void OnSceneDisabled()
		{
			if (_camping != null)
			{
				_camping.EndCamping();
				DoSceneDestroy(notfromdgn: true);
			}
			if (_resAgent != null)
			{
				_resAgent.ReleaseAllRes();
				Object.Destroy(_resAgent.gameObject);
				_resAgent = null;
			}
		}

		protected override void OnSceneDestroy()
		{
			DoSceneDestroy(notfromdgn: false);
		}

		protected override void OnScenePreload()
		{
			DoCampingPreload();
		}

		protected override void OnSceneSwitched()
		{
			_camping.StartCamping();
		}

		private void OnUpdatePreloadProgress(float progress)
		{
			base.ProgressRecoder.Progress = progress;
		}

		private void DoSceneDestroy(bool notfromdgn)
		{
			if (_camping != null)
			{
				_camping.DestroyCamping();
				if (notfromdgn)
				{
					Object.Destroy(_camping.gameObject);
				}
				_camping = null;
			}
			PreloadDone = false;
		}

		private string GetCurrentSceneID()
		{
			int battleSceneID = SingletonBase<PlayerBattle>.Instance.BattleSceneID;
			string ground = RTDesignUtil.BattleSceneForm.GetGround(battleSceneID);
			return ground.Substring(ground.Length - 2);
		}

		private string[] GetTeamMember(ref RoleData[] teamMemberData)
		{
			List<RoleData>[] teamRoles = SingletonBase<PlayerRole>.Instance.GetTeamRoles();
			List<string> list = new List<string>();
			List<RoleData> list2 = new List<RoleData>();
			for (int i = 0; i < teamRoles.Length; i++)
			{
				for (int j = 0; j < teamRoles[i].Count; j++)
				{
					RoleData roleData = teamRoles[i][j];
					string text = roleData.BattleModel.Split('/')[0];
					if (!(text == "oc001_01"))
					{
						list.Add(text);
						list2.Add(roleData);
					}
				}
			}
			teamMemberData = list2.ToArray();
			return list.ToArray();
		}

		private void DoCampingPreload()
		{
			if (_camping != null)
			{
				Log.Error("Camping init redudantly!");
				return;
			}
			RoleData[] teamMemberData = null;
			string[] teamMember = GetTeamMember(ref teamMemberData);
			_camping = new GameObject("CampingManager").AddComponent<CampingManager>();
			_camping.CampingInit(CampingSceneID, teamMember, teamMemberData, OnUpdatePreloadProgress);
			PreloadDone = true;
		}

		private void PlayCampingBgm()
		{
			int campingBGM = RTDesignUtil.ExplorationCityForm.CityLookup[SingletonBase<PlayerExploration>.Instance.LastCityID].CampingBGM;
			if (campingBGM == 0)
			{
				return;
			}
			if (!RTDesignUtil.BgmForm.HasRow(campingBGM))
			{
				Log.Warn("Invalid bgm ID {0} detected, abort camping bgm playing", campingBGM);
				return;
			}
			AudioResCmd audioResCmd = new AudioResCmd(RTDesignUtil.BgmForm.GetRow(campingBGM).BgmName, Game.Res.Audio.AudioType.Bgm);
			_bgmSpec = audioResCmd.Spec;
			if (_resAgent == null)
			{
				_resAgent = GameObjectUtil.CreateAndAddComponent<ResAgent>("SceneCampingResObj");
			}
			_resAgent.AddCommand(audioResCmd);
			_resAgent.Progress = 0f;
			_resAgent.CallBack = CampingBGMLoaded;
			_resAgent.ExecuteAllCmd(0f);
		}

		private void CampingBGMLoaded()
		{
			AudioRes @object = _resAgent.GetObject<AudioRes>(_bgmSpec);
			@object.PlayCtrl.Loop = true;
			@object.PlayCtrl.Play();
			_resAgent.CallBack = null;
		}
	}
}
