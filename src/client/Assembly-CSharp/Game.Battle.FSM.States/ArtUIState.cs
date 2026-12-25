using Game.Battle.Skill;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Battle.FSM.States
{
	public class ArtUIState : BattleSimpleState
	{
		public ArtUIState(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void OnEnter()
		{
			_condParams.IsUISelect = false;
			_condParams.IsCancel = false;
			_panelBattle.ArtMenu.OnClickCB = OnClick;
			_panelBattle.ArtMenu.OnHoverCB = OnHover;
			_panelBattle.ArtMenu.OnCancel = OnCancel;
			_panelBattle.ArtMenu.gameObject.SetGoActive(bActive: true);
			_panelBattle.ArtMenu.Show(_timeLineMng.GetFirst);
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
			_panelBattle.ArtMenu.Hide();
			_panelBattle.ArtMenu.gameObject.SetGoActive(bActive: false);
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
					_timeLineMng.PreView(GetTarry(info.SpellDelay));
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
			_panelBattle.ArtMenu.OnClickCB = null;
			_panelBattle.ArtMenu.OnHoverCB = null;
			_panelBattle.ArtMenu.OnCancel = null;
			_timeLineMng.PreviewCancel();
		}

		protected float GetTarry(float costTarry)
		{
			return (!SingletonBase<PlayerBattle>.Instance.FirstATBonusData.IsNoDelay) ? costTarry : 0f;
		}
	}
}
