using Game.Battle.Map;
using Game.Battle.Role;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Gui.Panel;
using Game.Player.Battle;

namespace Game.Battle.Perform.Command
{
	public class AttackPerformCmd : PerformCmdBase
	{
		private BattleUnitManager UnitMng;

		private MapManager MapManager;

		private PanelBattle PanelBattle;

		private AttackData Data;

		public AttackPerformCmd(StateUserData userData, AttackData data)
		{
			UnitMng = userData.Get<BattleUnitManager>("UnitManager");
			MapManager = userData.Get<MapManager>("MapManager");
			PanelBattle = userData.Get<PanelBattle>("PanelBattle");
			Data = data;
		}

		protected override void OnDataUpdate()
		{
			SingletonBase<PlayerBattle>.Instance.UpdateRoleData(Data.RoleCostUpdateData);
			PanelBattle.UIBattleInfo.Refresh();
			SingletonBase<PlayerBattle>.Instance.UpdateRoleData(Data.RoleUpdateData);
			for (int i = 0; i < Data.Damages.Count; i++)
			{
				DamageArgs damageArgs = Data.Damages[i];
				for (int j = 0; j < damageArgs.Defender.Property.Skills.Count; j++)
				{
					damageArgs.Defender.Property.Skills[j].SetSkillInfoEffect(damageArgs.Defender.Property.Data.GetSkillInfoEffect());
				}
				if (damageArgs.KnockbackPoint != null)
				{
					MapManager.MoveUnit(damageArgs.Defender, damageArgs.KnockbackPoint);
				}
				if (damageArgs.Defender.Property.Hp <= 0f && !damageArgs.Defender.IsDeath)
				{
					damageArgs.Defender.IsDeath = true;
					UnitMng.Deaths.Add(damageArgs.Defender);
				}
			}
		}

		protected override void OnExecute()
		{
			if (!Data.CanHit)
			{
				PlayEnd();
			}
			else
			{
				UnitMng.PlayAttack(Data, base.PlayEnd, base.IsNeedQuick);
			}
		}

		protected override void ToResult()
		{
			UnitMng.ForcedEndAttack(Data);
			PlayEnd();
		}
	}
}
