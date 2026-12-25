using System.Collections.Generic;
using Game.Battle.Res.CharUI;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.Colosseum;
using Game.Player.Arena;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelArenaVS : PanelBase
	{
		[SerializeField]
		private UILabel mFieldInfo;

		[SerializeField]
		private UILabel mFieldName;

		[SerializeField]
		private UILabel mRank;

		[SerializeField]
		private UIButton mBtnLeave;

		[SerializeField]
		private GameObject mStartAnime;

		[SerializeField]
		private GameObject mEndAnime;

		[SerializeField]
		private UIArenaCompetitor[] uiArenaCompetitors;

		[SerializeField]
		private UIArenaResult[] uiArenaResults;

		private bool _flagStart;

		private int currentTweenID;

		private string[] pathRoles = new string[2];

		private R_DesignTextForm textTable;

		private readonly int TWEEN_BATTLE_START = 1;

		private readonly int TWEEN_BATTLE_RESULT_WON = 21;

		private readonly int TWEEN_BATTLE_RESULT_LOST = 22;

		private Dictionary<int, UIPlayTween> _uiTweens;

		protected override void OnPanelAwake()
		{
			InitUiTweens();
			EventDelegate.Add(mBtnLeave.onClick, onClick_Leave);
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		private void InitUiTweens()
		{
			_uiTweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = base.gameObject.GetComponentsInChildren<UIPlayTween>();
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					_uiTweens[uIPlayTween.tweenGroup] = uIPlayTween;
				}
				else
				{
					_uiTweens.Add(uIPlayTween.tweenGroup, uIPlayTween);
				}
			}
			AddEventDelegate(TWEEN_BATTLE_START, CB_LoadingFinish);
			AddEventDelegate(TWEEN_BATTLE_RESULT_WON, CB_BattleFinish);
			AddEventDelegate(TWEEN_BATTLE_RESULT_LOST, CB_BattleFinish);
		}

		private void AddEventDelegate(int id, EventDelegate.Callback callback)
		{
			EventDelegate.Add(_uiTweens[id].onFinished, callback, oneShot: false);
		}

		public void Init(bool isStart, ArenaPlayerInfo mine, ArenaPlayerInfo rival)
		{
			if (mine != null && rival != null)
			{
				_flagStart = isStart;
				if (_flagStart)
				{
					mStartAnime.SetGoActive(bActive: true);
					mEndAnime.SetGoActive(bActive: false);
					currentTweenID = TWEEN_BATTLE_START;
				}
				else
				{
					mStartAnime.SetGoActive(bActive: false);
					mEndAnime.SetGoActive(bActive: true);
				}
				InitTeamInfo(mine, rival);
				InitModel(mine, rival);
			}
		}

		public void InitBattlefield(int id, int info, int name)
		{
			if (textTable == null)
			{
				textTable = RTDesignUtil.TextForm;
			}
			mFieldInfo.text = textTable.GetText(info);
			mFieldName.text = textTable.GetText(name);
		}

		public void InitResult(int add, int before, int result, ArenaPlayerInfo mine)
		{
			if (result == 1)
			{
				currentTweenID = TWEEN_BATTLE_RESULT_WON;
				uiArenaResults[0].SettingResult(add);
			}
			else
			{
				currentTweenID = TWEEN_BATTLE_RESULT_LOST;
				uiArenaResults[1].SettingResult(add);
			}
		}

		private void animeStart()
		{
			_uiTweens[currentTweenID].resetOnPlay = true;
			_uiTweens[currentTweenID].Play(forward: true);
		}

		private void InitTeamInfo(ArenaPlayerInfo mine, ArenaPlayerInfo rival)
		{
			uiArenaCompetitors[0].Init(mine);
			uiArenaCompetitors[1].Init(rival);
		}

		public void InitModel(ArenaPlayerInfo mine, ArenaPlayerInfo rival)
		{
			SingletonBase<PlayerArena>.Instance.LoadingFinishFunc = onFinish_SetCharModel;
			SingletonBase<PlayerArena>.Instance.PreloadModel(mine, rival);
		}

		private void onFinish_SetCharModel()
		{
			pathRoles = SingletonBase<PlayerArena>.Instance.PathRoles;
			BattleCharUIRes role = SingletonBase<PlayerArena>.Instance.SafeGetUIRes(pathRoles[0]);
			BattleCharUIRes role2 = SingletonBase<PlayerArena>.Instance.SafeGetUIRes(pathRoles[1]);
			uiArenaCompetitors[0].SettingDetail(role);
			uiArenaCompetitors[1].SettingDetail(role2);
			animeStart();
		}

		private void CB_LoadingFinish()
		{
			_uiTweens[TWEEN_BATTLE_START].resetOnPlay = false;
			SingletonBase<PlayerArena>.Instance.RequestServerArenaFight();
		}

		private void CB_BattleFinish()
		{
			_uiTweens[TWEEN_BATTLE_RESULT_WON].resetOnPlay = false;
			_uiTweens[TWEEN_BATTLE_RESULT_LOST].resetOnPlay = false;
		}

		private void onClick_Leave()
		{
			SingletonBase<PlayerArena>.Instance.ReleaseModel();
			SingletonBase<PlayerArena>.Instance.RequestServerArenaDataSync();
			BR.GCorePanelMgr.ClosePanel("panel_arena_vs");
			PanelUtil.CheckToLaunchPanel("panel_colosseum", PanelAnchor.Center, OnLeaveLaunchedPanelColosseumDo, PanelControlOption.ActivePanel, -1);
		}

		private void OnLeaveLaunchedPanelColosseumDo()
		{
			BR.GCorePanelMgr.GetPanel<PanelColosseum>().InitWithCurrentMode();
		}
	}
}
