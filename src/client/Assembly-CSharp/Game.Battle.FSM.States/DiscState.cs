using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Gui.Component.Battle.Disc;
using Game.Player.Battle;
using Game.Player.Role;

namespace Game.Battle.FSM.States
{
	public class DiscState : BattleSimpleState
	{
		private BattleUnit _sbreakTarget;

		private bool _discStart;

		public DiscState(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void OnEnter()
		{
			if (!SingletonBase<PlayerBattle>.FInstanced || !SingletonBase<PlayerBattle>.FInstanced.IsBattleFinish)
			{
				HandleDiscLock();
				_cameraCtrl.ChangeToRightCenter();
				_cameraCtrl.UpdateCenterPosition();
				_timeLineMng.GetFirst.Doll.Selected = true;
				_timeLineMng.GetFirst.PlayCheerUp();
				_panelBattle.BattleDisc.Event.AddNotExistListener(BattleDiscEvent.ATTACK_BUTTON, OnAttackBtnClick);
				_panelBattle.BattleDisc.Event.AddNotExistListener(BattleDiscEvent.CRAFT_BUTTON, OnCraftBtnClick);
				_panelBattle.BattleDisc.Event.AddNotExistListener(BattleDiscEvent.ITEM_BUTTON, OnItemBtnClick);
				_panelBattle.BattleDisc.Event.AddNotExistListener(BattleDiscEvent.FLEE_BUTTON, OnFleeBtnClick);
				_panelBattle.BattleDisc.Event.AddNotExistListener(BattleDiscEvent.MOVE_BUTTON, OnMoveBtnClick);
				_panelBattle.BattleDisc.Event.AddNotExistListener(BattleDiscEvent.ART_BUTTON, OnArtBtnClick);
				_panelBattle.BattleDisc.Event.AddNotExistListener(BattleDiscEvent.STANDBY_BUTTON, OnStandbyBtnClick);
				_panelBattle.BattleDisc.Event.AddNotExistListener(BattleDiscEvent.CHANGE_BUTTON, OnChangeBtnClick);
				_panelBattle.BattleDisc.Event.AddNotExistListener(BattleDiscEvent.WATCH_BUTTON, OnWatchBtnClick);
				_panelBattle.BattleDisc.Event.AddNotExistListener(BattleDiscEvent.SBREAK_BUTTON, OnSBreakBtnClick);
				_panelBattle.BattleDisc.OnPlayEnd = OnDiscPlayEnd;
				_panelBattle.BattleDisc.Play();
				_panelBattle.EntrustAI.DelayShow();
			}
		}

		protected override void OnUpdate()
		{
			if (SingletonBase<PlayerBattle>.Instance.Cmds.Count > 0)
			{
				_condParams.IsPerform = true;
				CheckCondition();
			}
			if (_discStart && SingletonBase<PlayerBattle>.Instance.IsEntrustAI)
			{
				_discStart = false;
				_condParams.IsAI = true;
				CheckCondition();
			}
		}

		protected override void OnLeave()
		{
			_discStart = false;
			_panelBattle.BattleDisc.OnPlayEnd = null;
			_panelBattle.BattleDisc.Event.RemoveExistListener(BattleDiscEvent.ATTACK_BUTTON, OnAttackBtnClick);
			_panelBattle.BattleDisc.Event.RemoveExistListener(BattleDiscEvent.CRAFT_BUTTON, OnCraftBtnClick);
			_panelBattle.BattleDisc.Event.RemoveExistListener(BattleDiscEvent.ITEM_BUTTON, OnItemBtnClick);
			_panelBattle.BattleDisc.Event.RemoveExistListener(BattleDiscEvent.FLEE_BUTTON, OnFleeBtnClick);
			_panelBattle.BattleDisc.Event.RemoveExistListener(BattleDiscEvent.MOVE_BUTTON, OnMoveBtnClick);
			_panelBattle.BattleDisc.Event.RemoveExistListener(BattleDiscEvent.ART_BUTTON, OnArtBtnClick);
			_panelBattle.BattleDisc.Event.RemoveExistListener(BattleDiscEvent.STANDBY_BUTTON, OnStandbyBtnClick);
			_panelBattle.BattleDisc.Event.RemoveExistListener(BattleDiscEvent.CHANGE_BUTTON, OnChangeBtnClick);
			_panelBattle.BattleDisc.Event.RemoveExistListener(BattleDiscEvent.WATCH_BUTTON, OnWatchBtnClick);
			_panelBattle.BattleDisc.Event.RemoveExistListener(BattleDiscEvent.SBREAK_BUTTON, OnSBreakBtnClick);
			_panelBattle.BattleDisc.Hide();
			_panelBattle.EntrustAI.Hide();
			_condParams.BtnRest();
			_panelBattle.SBreak.OnSbreakingCB = null;
			_condParams.IsSBreakUI = false;
			_condParams.IsAI = false;
			_condParams.IsPerform = false;
		}

		private void HandleDiscLock()
		{
			_panelBattle.BattleDisc.UnLockAll();
			if (SingletonBase<PlayerBattle>.Instance.RetreatRate == 0)
			{
				_panelBattle.BattleDisc.Lock(EnBattleBtn.Flee);
			}
			if (_timeLineMng.GetFirst.HasStatusFlag(RoleStatusFlag.BanCrafts))
			{
				_panelBattle.BattleDisc.Lock(EnBattleBtn.Attack);
				_panelBattle.BattleDisc.Lock(EnBattleBtn.Combat);
			}
			if (_timeLineMng.GetFirst.HasStatusFlag(RoleStatusFlag.BanArts))
			{
				_panelBattle.BattleDisc.Lock(EnBattleBtn.Magic);
			}
			if (_timeLineMng.GetFirst.HasStatusFlag(RoleStatusFlag.BanItem))
			{
				_panelBattle.BattleDisc.Lock(EnBattleBtn.Item);
			}
			if (!_panelBattle.ChangeRole.HasSubstitute || !SingletonBase<PlayerBattle>.Instance.CanChange)
			{
				_panelBattle.BattleDisc.Lock(EnBattleBtn.Change);
			}
		}

		private void OnDiscPlayEnd()
		{
			_discStart = true;
			if (_panelBattle.SBreak.IsOrder)
			{
				OnSbreakClick();
			}
			else
			{
				_panelBattle.SBreak.OnSbreakingCB = OnSbreakClick;
			}
		}

		private void OnSbreakClick()
		{
			_timeLineMng.GetFirst.Doll.Selected = false;
			_panelBattle.BattleDisc.Hide();
			_panelBattle.EntrustAI.Hide();
			_condParams.IsSBreakUI = true;
			CheckCondition();
		}

		private void OnAttackBtnClick(BattleDiscEvent e)
		{
			if (e.EventArg != null && (bool)e.EventArg)
			{
				_condParams.IsCraftBtn = true;
				CheckCondition();
			}
			else
			{
				_condParams.IsAttackBtn = true;
				CheckCondition();
			}
		}

		private void OnCraftBtnClick(BattleDiscEvent e)
		{
			_condParams.IsCraftBtn = true;
			CheckCondition();
			if (e.EventArg != null && (bool)e.EventArg)
			{
				_panelBattle.CraftMenu.SwitchSubMenu(EnSubType.SCraft);
			}
			else
			{
				_panelBattle.CraftMenu.SwitchSubMenu(EnSubType.Craft);
			}
		}

		private void OnItemBtnClick(BattleDiscEvent e)
		{
			_condParams.IsItemBtn = true;
			CheckCondition();
		}

		private void OnFleeBtnClick(BattleDiscEvent e)
		{
			_condParams.IsFleeBtn = true;
			CheckCondition();
		}

		private void OnMoveBtnClick(BattleDiscEvent e)
		{
			_condParams.IsMoveBtn = true;
			CheckCondition();
		}

		private void OnArtBtnClick(BattleDiscEvent e)
		{
			_condParams.IsArtBtn = true;
			CheckCondition();
			if (e.EventArg != null && (bool)e.EventArg)
			{
				_panelBattle.ArtMenu.SwitchSubMenu(EnSubType.SupportArt);
			}
			else
			{
				_panelBattle.ArtMenu.SwitchSubMenu(EnSubType.Art);
			}
		}

		private void OnStandbyBtnClick(BattleDiscEvent e)
		{
			_condParams.IsStandbyBtn = true;
			CheckCondition();
		}

		private void OnWatchBtnClick(BattleDiscEvent e)
		{
			_condParams.IsWatchBtn = true;
			CheckCondition();
		}

		private void OnChangeBtnClick(BattleDiscEvent e)
		{
			_condParams.IsChangeBtn = true;
			CheckCondition();
		}

		private void OnSBreakBtnClick(BattleDiscEvent e)
		{
			OnSbreakClick();
		}
	}
}
