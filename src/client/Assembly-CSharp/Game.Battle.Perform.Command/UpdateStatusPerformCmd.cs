using System.Collections.Generic;
using Game.Battle.Role;
using Game.Common.StatusFx;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Gui.Panel;
using Game.Player.Battle;
using Game.Player.Status;

namespace Game.Battle.Perform.Command
{
	public class UpdateStatusPerformCmd : PerformCmdBase
	{
		private BattleUnitManager UnitMng;

		private PanelBattle PanelBattle;

		private Dictionary<BattleUnit, List<StatusData>> UpdateStatus;

		private bool IsSafeUpdate => UpdateStatus != null;

		public UpdateStatusPerformCmd(StateUserData userData, Dictionary<BattleUnit, List<StatusData>> updateStatus)
		{
			UnitMng = userData.Get<BattleUnitManager>("UnitManager");
			PanelBattle = userData.Get<PanelBattle>("PanelBattle");
			UpdateStatus = updateStatus;
		}

		protected override void OnDataUpdate()
		{
			if (IsSafeUpdate)
			{
				SafeUpdateStatus();
			}
			else
			{
				UpdateAppearRoleStatus();
			}
		}

		protected override void OnExecute()
		{
			PlayEnd();
		}

		protected override void ToResult()
		{
			PlayEnd();
		}

		private void SafeUpdateStatus()
		{
			using (Dictionary<BattleUnit, List<StatusData>>.Enumerator enumerator = UpdateStatus.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					BattleUnit key = enumerator.Current.Key;
					StatusData statusData = null;
					for (int i = 0; i < enumerator.Current.Value.Count; i++)
					{
						statusData = enumerator.Current.Value[i];
						PanelBattle.IconCtrl.HandleStatus(key, statusData);
						if (statusData.status.HasFx())
						{
							if (statusData.Add)
							{
								key.Doll.AddStatusFx(StatusFxUtil.StatusFxConf.GetStatusFx(statusData.status.Fx));
							}
							else if (statusData.Remove)
							{
								key.Doll.RemoveStatusFx(StatusFxUtil.StatusFxConf.GetStatusFx(statusData.status.Fx));
							}
						}
					}
					PanelBattle.IconCtrl.UpdateBarVisiable(key);
				}
			}
		}

		private void UpdateAppearRoleStatus()
		{
			for (int i = 0; i < UnitMng.UnitsCount; i++)
			{
				BattleUnit unit = UnitMng.GetUnit(i);
				if (unit.Property.IsAppear && (bool)unit.Doll)
				{
					PanelBattle.IconCtrl.UpdateStatus(unit);
					UpdateRoleStatusFx(unit);
				}
				for (int j = 0; j < unit.Property.Skills.Count; j++)
				{
					unit.Property.Skills[j].SetSkillInfoEffect(unit.Property.Data.GetSkillInfoEffect());
				}
			}
		}

		private void UpdateRoleStatusFx(BattleUnit unit)
		{
			Dictionary<int, Status> roleStatusFxLookUp = GetRoleStatusFxLookUp(unit.Property.UId);
			List<int> statusFxIds = unit.Doll.GetStatusFxIds();
			int num = 0;
			for (int i = 0; i < statusFxIds.Count; i++)
			{
				num = statusFxIds[i];
				if (roleStatusFxLookUp.ContainsKey(num))
				{
					roleStatusFxLookUp.Remove(num);
				}
				else
				{
					unit.Doll.RemoveStatusFx(StatusFxUtil.StatusFxConf.GetStatusFx(num));
				}
			}
			using (Dictionary<int, Status>.KeyCollection.Enumerator enumerator = roleStatusFxLookUp.Keys.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					unit.Doll.AddStatusFx(StatusFxUtil.StatusFxConf.GetStatusFx(enumerator.Current));
				}
			}
		}

		private Dictionary<int, Status> GetRoleStatusFxLookUp(string uid)
		{
			List<Status> statuses = SingletonBase<PlayerStatus>.Instance.GetStatuses(uid, StatusContextFlag.ShowOnBattle);
			Dictionary<int, Status> dictionary = new Dictionary<int, Status>();
			int num = 0;
			for (int i = 0; i < statuses.Count; i++)
			{
				num = statuses[i].Fx;
				if (statuses[i].HasFx() && !dictionary.ContainsKey(num) && !StatusFxUtil.StatusFxConf.GetStatusFx(num).IsOneShot)
				{
					dictionary.Add(num, statuses[i]);
				}
			}
			return dictionary;
		}
	}
}
