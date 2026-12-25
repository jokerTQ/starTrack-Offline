using System;
using System.Collections.Generic;
using Game.Battle.Perform.Command;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Design;
using Game.Player.Battle;
using TitanUtil;

namespace Game.Battle.TargetHandler.Handler
{
	public abstract class RPCBattleCmdBase : RPCBase
	{
		protected abstract bool NeedDeath { get; }

		protected virtual bool NeedAcceptPreview => true;

		public RPCBattleCmdBase(Action OnEvent, StateUserData userData)
			: base(OnEvent, userData)
		{
		}

		protected sealed override void OnRPCReceive(BattleEvent e)
		{
		}

		protected abstract void HandleCmd(BattleCmd cmd);

		protected BattleUnit GetUnit(int order)
		{
			for (int i = 0; i < _unitManager.UnitsCount; i++)
			{
				if (_unitManager.GetUnit(i).Property.Order == order)
				{
					return _unitManager.GetUnit(i);
				}
			}
			Log.Error("Find Unit Fail!");
			return null;
		}

		protected SkillInfo GetSkill(int id)
		{
			return RTDesignUtil.SkillForm.GetSkillInfo(id, bClone: true);
		}

		protected void ConvertBattleAttackInfos(List<BattleAttackInfo> battleAttacks)
		{
			for (int i = 0; i < battleAttacks.Count; i++)
			{
				AddAttackPerformCmd(battleAttacks[i]);
			}
		}

		protected AttackData GetAttackData(BattleAttackInfo info, params BattleAttackInfoOption[] options)
		{
			AttackData attackData = new AttackData(value: true);
			attackData.IsItem = BattleAttackInfoOption.FindOption<bool>(options, "item");
			attackData.Attacker = GetUnit(info.caster[0]);
			attackData.Skill = GetSkill(info.skill);
			attackData.Skill.SetSkillInfoEffect(attackData.Attacker.Property.Data.GetSkillInfoEffect());
			attackData.Target = info.target;
			attackData.IsMapCenter = info.isOpening;
			attackData.Aimpoint = _mapManager.GetTilePosition(info.target);
			attackData.ChallengeScore = info.totalDamage;
			using (Dictionary<int, AttackeeInfo>.Enumerator enumerator = info.attackeeInfo.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					attackData.AddDamages(GetDamage(enumerator.Current.Key, enumerator.Current.Value));
				}
			}
			using (Dictionary<int, List<StatusData>>.Enumerator enumerator2 = info.extraStatus.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					attackData.AddUpdateStatus(GetUnit(enumerator2.Current.Key), enumerator2.Current.Value);
				}
			}
			attackData.RoleCostUpdateData = info.costUpdate;
			attackData.RoleUpdateData = info.roleDataUpdate;
			return attackData;
		}

		protected void AddAttackPerformCmd(BattleAttackInfo info, params BattleAttackInfoOption[] options)
		{
			AttackData attackData = GetAttackData(info, options);
			AddAttackPerformCmd(attackData);
			PerformMng.IsAddCmdFinish = true;
		}

		protected void AddAttackPerformCmd(AttackData data)
		{
			PerformMng.AddCommand(new AttackPerformCmd(UserData, data));
			PerformMng.AddCommand(new UpdateStatusPerformCmd(UserData, data.UpdateStatus));
			PerformMng.IsAddCmdFinish = true;
		}

		protected void AddUpdateStatusPerformCmd()
		{
			PerformMng.AddCommand(new UpdateStatusPerformCmd(UserData, null));
			PerformMng.IsAddCmdFinish = true;
		}

		protected void AddTimelinePerformCmd(AttackData data, bool hasCurrentTarry)
		{
			if (!hasCurrentTarry && data.Skill.AffectedDelay == 0)
			{
				return;
			}
			TimelineArgs timelineArgs = new TimelineArgs();
			if (hasCurrentTarry)
			{
				timelineArgs.HasTarry = true;
				timelineArgs.CurrentTarry = GetTarry((!data.IsItem) ? data.Skill.Delay : ((float)data.Attacker.CurrSelectItem.Delay));
			}
			timelineArgs.AffectedDelay = data.Skill.AffectedDelay;
			for (int i = 0; i < data.Damages.Count; i++)
			{
				if (data.Skill.AffectedDelay != 0 && data.Damages[i].IsAffectedDelay)
				{
					timelineArgs.AffectedUnits.Add(data.Damages[i].Defender);
				}
				if (data.Damages[i].IsResurrect)
				{
					timelineArgs.ResurrectUnits.Add(data.Damages[i].Defender);
				}
			}
			PerformMng.AddCommand(new TimeLinePerformCmd(UserData, timelineArgs));
			PerformMng.IsAddCmdFinish = true;
		}

		protected void AddWatchPerformCmd(AttackData data)
		{
			for (int i = 0; i < data.Damages.Count; i++)
			{
				if (data.Damages[i].IsWatch)
				{
					PerformMng.AddCommand(new WatchPerformCmd(UserData, data.Damages[i]));
					PerformMng.IsAddCmdFinish = true;
					break;
				}
			}
		}

		protected void AddChangePerformCmd(BattleCmd cmd)
		{
			ChangeData changeData = new ChangeData();
			changeData.Current = base.Request.AttackData.Attacker;
			changeData.Target = base.Request.CastTargets[0];
			changeData.Skill = GetSkill(cmd.skillId);
			PerformMng.AddCommand(new ChangePerformCmd(UserData, changeData));
			PerformMng.IsAddCmdFinish = true;
			AddUpdateStatusPerformCmd();
		}

		protected void AddRunawayPerformCmd(BattleCmd cmd)
		{
			AttackData attackData = new AttackData(value: true);
			attackData.Attacker = base.NowUnit;
			attackData.Skill = GetSkill(cmd.skillId);
			PerformMng.AddCommand(new RunawayPerformCmd(UserData, attackData));
			PerformMng.IsAddCmdFinish = true;
		}

		protected void AddMovePerformCmd(BattleCmd cmd)
		{
			AttackData movePath = _mapManager.GetMovePath(base.NowUnit, cmd.movePosition);
			movePath.Attacker = base.NowUnit;
			PerformMng.AddCommand(new MovePerformCmd(UserData, movePath));
			PerformMng.IsAddCmdFinish = true;
		}

		protected void AddRestartPerformCmd()
		{
			PerformMng.AddCommand(new RestartPerformCmd(UserData));
			PerformMng.IsAddCmdFinish = true;
			AddUpdateStatusPerformCmd();
		}

		protected void AddSpellPerformCmd(SkillInfo skill, BattleCmd cmd)
		{
			AttackData attackData = null;
			if (skill.TargetInfo.SelectMap)
			{
				attackData = _mapManager.GetAttackPath(base.NowUnit, cmd.spellingInfo.targetPoint, skill.Rng);
				attackData.Target = cmd.spellingInfo.targetPoint;
			}
			else
			{
				BattleUnit unit = GetUnit(cmd.spellingInfo.targetBattleOrder);
				attackData = _mapManager.GetAttackPath(base.NowUnit, unit, skill.Rng);
				attackData.Target = unit.Deployment.Center;
			}
			attackData.Attacker = base.NowUnit;
			attackData.Skill = skill;
			attackData.Aimpoint = _mapManager.GetTilePosition(attackData.Target);
			PerformMng.AddCommand(new SpellPerformCmd(_unitManager, attackData));
			PerformMng.IsAddCmdFinish = true;
		}

		protected DamageArgs GetDamage(int orderID, AttackeeInfo info)
		{
			return new DamageArgs(GetUnit(orderID), info);
		}

		protected float GetTarry(float costTarry)
		{
			return (!SingletonBase<PlayerBattle>.Instance.FirstATBonusData.IsNoDelay) ? costTarry : 0f;
		}
	}
}
