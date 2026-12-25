using System;
using Game.Battle.Perform.Command;
using Game.Battle.Role.Doll;
using Game.Battle.Skill;
using Game.Core.Common.FSM;
using Game.Player.Battle;

namespace Game.Battle.TargetHandler.Handler
{
	public class PerformDataHandler : RPCBattleCmdBase
	{
		protected override int EventType => 0;

		protected override bool NeedDeath => true;

		protected override bool NeedAcceptPreview => false;

		public PerformDataHandler(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
		}

		public void AddPerformCmd(BattleCmd cmd)
		{
			AddCmd(cmd);
			AddTickCmd(cmd);
			AddStatusCmd(cmd);
		}

		protected override void OnSendRPC(HandlerRequest request)
		{
		}

		protected override void HandleCmd(BattleCmd cmd)
		{
		}

		private void AddCmd(BattleCmd cmd)
		{
			switch (cmd.eventType)
			{
			case 5:
			{
				SkillInfo skill = GetSkill(cmd.spellingInfo.skillId);
				CreateArea(skill, cmd);
				AddSpellPerformCmd(skill, cmd);
				break;
			}
			case 10:
			{
				for (int k = 0; k < cmd.battleAttackInfo.Count; k++)
				{
					AddAttackPerformCmd(cmd.battleAttackInfo[k]);
				}
				break;
			}
			case 3:
				AddMovePerformCmd(cmd);
				if (base.NowUnit.IsUseItem)
				{
					AddItemCmd(cmd);
				}
				else
				{
					AddAttackCmd(cmd);
				}
				break;
			case 16:
				AddChangePerformCmd(cmd);
				break;
			case 11:
			{
				for (int j = 0; j < cmd.battleAttackInfo.Count; j++)
				{
					AddAttackPerformCmd(cmd.battleAttackInfo[j]);
				}
				AddRestartPerformCmd();
				break;
			}
			case 4:
				break;
			case 0:
				break;
			case 6:
				AddMovePerformCmd(cmd);
				break;
			case 13:
				AddRunawayPerformCmd(cmd);
				break;
			case 7:
				break;
			case 15:
			{
				for (int i = 0; i < cmd.battleAttackInfo.Count; i++)
				{
					AddAttackPerformCmd(cmd.battleAttackInfo[i]);
				}
				break;
			}
			case 1:
			case 2:
			case 8:
			case 9:
			case 12:
			case 14:
				break;
			}
		}

		private void AddAttackCmd(BattleCmd cmd)
		{
			for (int i = 0; i < cmd.battleAttackInfo.Count; i++)
			{
				AttackData attackData = GetAttackData(cmd.battleAttackInfo[i]);
				AddTimelinePerformCmd(attackData, cmd.battleAttackInfo[i].isMainSkill);
				AddAttackPerformCmd(attackData);
				AddWatchPerformCmd(attackData);
			}
			AddUpdateStatusPerformCmd();
		}

		private void AddItemCmd(BattleCmd cmd)
		{
			for (int i = 0; i < cmd.battleAttackInfo.Count; i++)
			{
				AttackData attackData = GetAttackData(cmd.battleAttackInfo[i], BattleAttackInfoOption.Item(cmd.battleAttackInfo[i].isMainSkill));
				AddTimelinePerformCmd(attackData, cmd.battleAttackInfo[i].isMainSkill);
				AddAttackPerformCmd(attackData);
				AddWatchPerformCmd(attackData);
			}
			AddUpdateStatusPerformCmd();
		}

		private void AddTickCmd(BattleCmd cmd)
		{
			if (cmd.battleTickInfo != null)
			{
				ConvertBattleAttackInfos(cmd.battleTickInfo);
			}
		}

		private void AddStatusCmd(BattleCmd cmd)
		{
			if (NeedDeath)
			{
				PerformMng.AddCommand(new DeathPerformCmd(UserData, NeedAcceptPreview));
			}
			PerformMng.AddCommand(new CheckSbreakCmd(UserData));
			PerformMng.IsAddCmdFinish = true;
		}

		private void CreateArea(SkillInfo skill, BattleCmd cmd)
		{
			base.NowUnit.CurrSelectSkill = skill;
			SkillAreaSpec areaSpec = new SkillAreaSpec(base.NowUnit, _unitManager);
			_areaCtrl.CreateArea(UserData, areaSpec);
			_areaCtrl.CurrentArea.Mask = ((!skill.TargetInfo.CastEnemy) ? EnMask.BeSupport : EnMask.BeAttack);
			_areaCtrl.CurrentArea.StopMask();
			if (cmd.spellingInfo.targetPoint == null)
			{
				_areaCtrl.CurrentArea.Target = GetUnit(cmd.spellingInfo.targetBattleOrder);
			}
			else
			{
				_areaCtrl.CurrentArea.Target = _mapManager.GetTile(cmd.spellingInfo.targetPoint);
			}
			_areaCtrl.KeepArea();
			base.NowUnit.CurrSelectSkill = null;
		}
	}
}
