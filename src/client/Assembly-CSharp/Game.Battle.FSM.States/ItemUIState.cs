using Game.Battle.Skill;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Design;
using Game.Item;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Battle.FSM.States
{
	public class ItemUIState : BattleSimpleState
	{
		public ItemUIState(StateMachineBase machine)
			: base(machine)
		{
		}

		protected override void OnEnter()
		{
			_condParams.IsUISelect = false;
			_condParams.IsCancel = false;
			_panelBattle.ItemMenu.OnClickCB = OnClick;
			_panelBattle.ItemMenu.OnHoverCB = OnHover;
			_panelBattle.ItemMenu.OnCancel = OnCancel;
			_panelBattle.ItemMenu.gameObject.SetGoActive(bActive: true);
			_panelBattle.ItemMenu.Show();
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
			_panelBattle.ItemMenu.Hide();
			_panelBattle.ItemMenu.gameObject.SetGoActive(bActive: false);
			_condParams.IsUISelect = false;
			_condParams.IsCancel = false;
		}

		private void OnClick(ItemStruct item)
		{
			if (item != null)
			{
				ResetCb();
				_timeLineMng.GetFirst.CurrSelectItem = item;
				SkillInfo skillInfo = GetSkillInfo(item.Param1);
				skillInfo.IsItem = true;
				skillInfo.SetSkillInfoEffect(_timeLineMng.GetFirst.Property.Data.GetSkillInfoEffect());
				_timeLineMng.GetFirst.CurrSelectSkill = skillInfo;
				_condParams.IsUISelect = true;
				CheckCondition();
			}
		}

		private void OnHover(ItemStruct item, bool value)
		{
			if (item != null)
			{
				if (value)
				{
					_timeLineMng.PreView(GetTarry(item.Delay));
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
			_panelBattle.ItemMenu.OnClickCB = null;
			_panelBattle.ItemMenu.OnHoverCB = null;
			_panelBattle.ItemMenu.OnCancel = null;
			_timeLineMng.PreviewCancel();
		}

		private SkillInfo GetSkillInfo(int id)
		{
			return RTDesignUtil.SkillForm.GetSkillInfo(id, bClone: true);
		}

		protected float GetTarry(float costTarry)
		{
			return (!SingletonBase<PlayerBattle>.Instance.FirstATBonusData.IsNoDelay) ? costTarry : 0f;
		}
	}
}
