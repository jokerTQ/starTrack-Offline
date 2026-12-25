using Game.Battle.Mouse;
using Game.Battle.Skill;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Battle.FSM.States
{
	public class CraftUIState : BattleSimpleState
	{
		public CraftUIState(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void OnEnter()
		{
			_condParams.IsUISelect = false;
			_condParams.IsCancel = false;
			_mouseInput.MouseStatus = EnMouseStatus.Off;
			_panelBattle.CraftMenu.OnClickCB = OnClick;
			_panelBattle.CraftMenu.OnCancel = OnCancel;
			_panelBattle.CraftMenu.OnHoverCB = OnHover;
			_panelBattle.CraftMenu.gameObject.SetGoActive(bActive: true);
			_panelBattle.CraftMenu.Show(_timeLineMng.GetFirst);
		}

		protected override void OnUpdate()
		{
			if (Input.GetMouseButtonDown(1))
			{
				OnCancel();
			}
		}

		protected override void OnLeave()
		{
			ResetCb();
			_panelBattle.CraftMenu.Hide();
			_panelBattle.CraftMenu.gameObject.SetGoActive(bActive: false);
			_condParams.IsUISelect = false;
			_condParams.IsCancel = false;
		}

		private void OnClick(SkillInfo info)
		{
			if (info != null)
			{
				ResetCb();
				_timeLineMng.GetFirst.CurrSelectSkill = info;
				_condParams.IsUISelect = true;
				CheckCondition();
			}
		}

		private void OnHover(SkillInfo info, bool value)
		{
			if (info != null)
			{
				if (value)
				{
					_timeLineMng.PreView(GetTarry(info.Delay));
				}
				else
				{
					_timeLineMng.PreviewCancel();
				}
			}
		}

		private void OnCancel()
		{
			_condParams.IsCancel = true;
			CheckCondition();
		}

		private void ResetCb()
		{
			_panelBattle.CraftMenu.OnClickCB = null;
			_panelBattle.CraftMenu.OnHoverCB = null;
			_panelBattle.CraftMenu.OnCancel = null;
			_timeLineMng.PreviewCancel();
		}

		protected float GetTarry(float costTarry)
		{
			return (!SingletonBase<PlayerBattle>.Instance.FirstATBonusData.IsNoDelay) ? costTarry : 0f;
		}
	}
}
