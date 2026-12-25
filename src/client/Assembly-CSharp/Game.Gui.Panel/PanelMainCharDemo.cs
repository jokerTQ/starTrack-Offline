using System.Collections.Generic;
using Game.Battle.Res.CharUI;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Common;
using Game.Player.Role;
using Game.Res;
using Game.Res.Cutin;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelMainCharDemo : PanelBase
	{
		private struct RoleDemoData
		{
			public int ID;

			public int InitRarity;

			public int Rarity;

			public int Level;

			public int Score;

			public int MaxHp;

			public int Str;

			public int Portrait;

			public string Name;

			public ClassType Class;

			public ElementType Element;
		}

		[SerializeField]
		private UIPlayTween _ptCutIn;

		[SerializeField]
		private UIPlayTween _ptDetail;

		[SerializeField]
		private UIButton _btnDetail;

		[SerializeField]
		private RarityComponent _rarity;

		[SerializeField]
		private UILabel _lbClass;

		[SerializeField]
		private UILabel _lbName;

		[SerializeField]
		private UILabel _lbLevel;

		[SerializeField]
		private UILabel _lbScore;

		[SerializeField]
		private UISprite _spElement;

		[SerializeField]
		private Transform _tfCutinParent;

		[SerializeField]
		private GameObject _snow;

		[SerializeField]
		private GameObject _sakura;

		[SerializeField]
		private GameObject _ribbon;

		[SerializeField]
		private GameObject _rain;

		[SerializeField]
		private GameObject _bat;

		[SerializeField]
		private GameObject _micey;

		[SerializeField]
		private GameObject _balloon;

		private int _teamIndex;

		private List<string> _teamRoleUIDs;

		private Dictionary<string, RoleDemoData> _demoInfo = new Dictionary<string, RoleDemoData>();

		private ResAgent _resAgent;

		public float loopTime;

		public ResAgent CutInResAgent => _resAgent;

		protected override void OnPanelAwake()
		{
			_btnDetail.gameObject.GetOrAddComponent<UIEventListener>().onHover = DetailButtonOnHover;
			InitResAgent();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			ReloadResAgentData();
			AddPlayerEvent();
			InitFestivalFX();
			BR.GSwipeMgr.RegisterSwipeObject(base.gameObject, collideWithChild: true);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Right, PreviousRole);
			BR.GSwipeMgr.SetSwipeEvent(base.gameObject, DragGuesture.Left, NextRole);
		}

		protected override void OnPanelDisable()
		{
			CleanCutInObjects();
			RemoveAllDemoData();
			CancelInvoke();
			RemovePlayerEvent();
			BR.GSwipeMgr.UnRegisterSwipeObject(base.gameObject);
		}

		protected override void OnPanelDestroy()
		{
			RemoveResAgentData();
		}

		private void DetailButtonOnHover(GameObject go, bool hoverStatus)
		{
			_ptDetail.Play(hoverStatus);
		}

		private void EditTeamReceived(RoleEvent evt)
		{
			RemoveAllDemoData();
			ReloadResAgentData();
		}

		private void AvatarChangingReceived(RoleEvent evt)
		{
			RemoveAllDemoData();
			ReloadResAgentData();
		}

		private void RoleReceived(RoleEvent evt)
		{
			RemoveAllDemoData();
			ReloadResAgentData();
		}

		private void InitResAgent()
		{
			if (_resAgent == null)
			{
				_resAgent = new GameObject("PanelMainCharDemoResAgent").AddComponent<ResAgent>();
				_resAgent.transform.SetParent(base.transform, worldPositionStays: false);
				_resAgent.CallBack = ResAgentCutInLoadingCallBack;
			}
		}

		private void RemoveResAgentData()
		{
			_resAgent.ReleaseAllRes();
			Object.Destroy(_resAgent.gameObject);
			_resAgent = null;
		}

		private void ReloadResAgentData()
		{
			CancelInvoke();
			List<string> currentTeamRoleUIDs = GetCurrentTeamRoleUIDs();
			if (_teamRoleUIDs != null)
			{
				for (int i = 0; i < _teamRoleUIDs.Count; i++)
				{
					string text = _teamRoleUIDs[i];
					if (!currentTeamRoleUIDs.Contains(text))
					{
						int portrait = _demoInfo[text].Portrait;
						_resAgent.ReleaseRes(ResType.CutIn, portrait);
						RemoveDemoData(text);
					}
				}
			}
			for (int j = 0; j < currentTeamRoleUIDs.Count; j++)
			{
				RoleData role = SingletonBase<PlayerRole>.Instance.GetRole(currentTeamRoleUIDs[j]);
				if (!_demoInfo.ContainsKey(currentTeamRoleUIDs[j]))
				{
					AddOrReplaceDemoData(role);
					int portrait2 = _demoInfo[currentTeamRoleUIDs[j]].Portrait;
					_resAgent.AddCommand(ResType.CutIn, portrait2, new CutInResCmd(portrait2, 10, acceptFailure: true));
					continue;
				}
				int battlePortrait = role.BattlePortrait;
				int portrait3 = _demoInfo[currentTeamRoleUIDs[j]].Portrait;
				AddOrReplaceDemoData(role);
				if (battlePortrait != portrait3)
				{
					_resAgent.ReleaseRes(ResType.CutIn, portrait3);
					_resAgent.AddCommand(ResType.CutIn, battlePortrait, new CutInResCmd(battlePortrait, 10, acceptFailure: true));
				}
			}
			_teamRoleUIDs = currentTeamRoleUIDs;
			_resAgent.Progress = 0f;
			_resAgent.ExecuteAllCmd(0f);
		}

		private void ResAgentCutInLoadingCallBack()
		{
			_teamIndex = -1;
			InvokeRepeating("HideCutIn", 0f, loopTime);
		}

		private void OnHideCutInFinishDo()
		{
			Invoke("HideCutInOnFinished", 0.1f);
		}

		private void HideCutIn()
		{
			EventDelegate.Add(_ptCutIn.onFinished, OnHideCutInFinishDo, oneShot: true);
			_ptCutIn.Play(forward: false);
		}

		private void ChangeCutIn(int change)
		{
			CleanCutInObjects();
			_teamIndex += change;
			if (_teamIndex < 0)
			{
				_teamIndex = _teamRoleUIDs.Count - 1;
			}
			else if (_teamIndex >= _teamRoleUIDs.Count)
			{
				_teamIndex = 0;
			}
			RoleDemoData roleDemoData = _demoInfo[_teamRoleUIDs[_teamIndex]];
			SetRoleCutIn(roleDemoData);
			SetRoleInfo(roleDemoData);
			_ptCutIn.Play(forward: true);
		}

		private void HideCutInOnFinished()
		{
			ChangeCutIn(1);
		}

		private void PreviousRole()
		{
			ChangeCutIn(-1);
			CancelInvoke("HideCutIn");
			InvokeRepeating("HideCutIn", loopTime, loopTime);
		}

		private void NextRole()
		{
			ChangeCutIn(1);
			CancelInvoke("HideCutIn");
			InvokeRepeating("HideCutIn", loopTime, loopTime);
		}

		private void SetRoleCutIn(RoleDemoData demoData)
		{
			BattleCharUIRes charUI = GetCharUI(demoData);
			if (!(charUI == null))
			{
				charUI.gameObject.SetGoActive(bActive: true);
				charUI.CutIn.gameObject.SetGoActive(bActive: true);
				charUI.SBreak.gameObject.SetGoActive(bActive: false);
				charUI.transform.SetParent(_tfCutinParent, worldPositionStays: false);
			}
		}

		private void SetRoleInfo(RoleDemoData demoData)
		{
			_rarity.SetRarity(demoData.InitRarity, demoData.Rarity);
			_lbClass.text = CommonUtil.GetRoleClassTextString(demoData.Class);
			_lbName.text = demoData.Name;
			_lbLevel.text = demoData.Level.ToString();
			_lbScore.text = demoData.Score.ToString();
			CommonUtil.SetElementSprite(_spElement, demoData.Element);
		}

		private List<string> GetCurrentTeamRoleUIDs()
		{
			string[] teamStarters = SingletonBase<PlayerRole>.Instance.GetTeamStarters();
			List<string> list = new List<string>();
			for (int i = 0; i < teamStarters.Length; i++)
			{
				if (!string.IsNullOrEmpty(teamStarters[i]))
				{
					list.Add(teamStarters[i]);
				}
			}
			return list;
		}

		private BattleCharUIRes GetCharUI(RoleDemoData demoData)
		{
			CutInRes @object = _resAgent.GetObject<CutInRes>(ResType.CutIn, demoData.Portrait);
			if (@object == null)
			{
				Log.Error("Role id {0} cut-in loading failed", demoData.ID);
				return null;
			}
			return @object.GetBattleCharUIClone();
		}

		private void CleanCutInObjects()
		{
			List<Transform> list = new List<Transform>();
			for (int i = 0; i < _tfCutinParent.childCount; i++)
			{
				list.Add(_tfCutinParent.GetChild(i));
			}
			for (int j = 0; j < list.Count; j++)
			{
				Object.Destroy(list[j].gameObject);
			}
			list = null;
		}

		private void AddOrReplaceDemoData(RoleData role)
		{
			RoleDemoData value = default(RoleDemoData);
			value.ID = role.id;
			value.InitRarity = role.InitialRarity;
			value.Rarity = role.Rarity;
			value.Level = role.level;
			value.Score = role.GetDummyRoleScroe();
			value.MaxHp = role.MaxHp;
			value.Str = role.Str;
			value.Portrait = role.BattlePortrait;
			value.Name = role.Name;
			value.Class = role.Class;
			value.Element = role.Element;
			_demoInfo[role.uid] = value;
		}

		private void RemoveDemoData(string roleUID)
		{
			if (!_demoInfo.ContainsKey(roleUID))
			{
				Log.Warn("Invalid role UID {0} in demo data", roleUID);
			}
			else
			{
				_demoInfo.Remove(roleUID);
			}
		}

		private void RemoveAllDemoData()
		{
			_demoInfo.Clear();
			_teamRoleUIDs.Clear();
		}

		private void AddPlayerEvent()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(4, EditTeamReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(19, AvatarChangingReceived);
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(2, RoleReceived);
		}

		private void RemovePlayerEvent()
		{
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(4, EditTeamReceived);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(19, AvatarChangingReceived);
			SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(2, RoleReceived);
		}

		private void InitFestivalFX()
		{
			if (RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("Festival"))
			{
				switch (RTDesignUtil.SystemSwitcherForm.GetRow(49).Params[0].ToString())
				{
				case "0":
					break;
				case "1":
					_snow.SetGoActive(bActive: true);
					break;
				case "2":
					break;
				case "3":
					_sakura.SetGoActive(bActive: true);
					break;
				case "4":
					_rain.SetGoActive(bActive: true);
					break;
				case "5":
					break;
				case "6":
					break;
				case "7":
					_bat.SetGoActive(bActive: true);
					break;
				case "8":
					_balloon.SetGoActive(bActive: true);
					break;
				case "51":
					_snow.SetGoActive(bActive: true);
					break;
				case "52":
					_ribbon.SetGoActive(bActive: true);
					break;
				case "53":
					_rain.SetGoActive(bActive: true);
					break;
				case "54":
					_bat.SetGoActive(bActive: true);
					break;
				case "55":
					_micey.SetGoActive(bActive: true);
					break;
				case "56":
					_balloon.SetGoActive(bActive: true);
					break;
				case "57":
					_sakura.SetGoActive(bActive: true);
					break;
				}
			}
		}
	}
}
