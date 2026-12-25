using System.Collections.Generic;
using Game.Battle.Role;
using Game.Battle.Skill;
using Game.Core.Common;
using Game.Gui.Component.Battle.Timeline;
using Game.Item;
using Game.Player.Battle;

namespace Game.Battle.TimeLine
{
	public class TimeLineManager
	{
		public static bool IsLog;

		private TimeLineCtrl _tlModel;

		private UITimeLine _tlView;

		public BattleUnit GetFirst => _tlModel.GetFirst;

		public float CurrentDelay
		{
			get
			{
				return _tlModel.CurrentTarry;
			}
			set
			{
				_tlModel.CurrentTarry = value;
			}
		}

		public TimeLineManager()
		{
			_tlModel = new TimeLineCtrl();
		}

		public void PreView(float currTarry)
		{
			_tlModel.CurrentTarry = currTarry;
			PreView(null, 0f);
		}

		public void PreView(List<BattleUnit> targets, float delay)
		{
			TimeLinePreData preData = _tlModel.PreView(targets, (int)delay);
			_tlView.PreView(preData);
		}

		public void ShowAttackPreview(List<BattleUnit> targets, SkillInfo skill, bool canHit, float requestDelay)
		{
			if (canHit)
			{
				float tarry = GetTarry(requestDelay);
				if (skill.AffectedDelay != 0)
				{
					CurrentDelay = tarry;
					PreView(targets, skill.AffectedDelay);
				}
				else
				{
					PreView(tarry);
				}
			}
			else
			{
				PreView(GetTarry(20f));
			}
		}

		public void ShowMovePreview(AttackData data)
		{
			if (data.CanHit)
			{
				PreView(GetTarry(20f));
			}
			else
			{
				PreviewCancel();
			}
		}

		public void ShowSkillPreview(List<BattleUnit> targets, SkillInfo skill)
		{
			float tarry = GetTarry(skill.SpellDelay);
			if (skill.AffectedDelay != 0)
			{
				CurrentDelay = tarry;
				PreView(targets, skill.AffectedDelay);
			}
			else
			{
				PreView(tarry);
			}
		}

		public void ShowCraftPreview(List<BattleUnit> targets, SkillInfo Craft)
		{
			float tarry = GetTarry(Craft.Delay);
			if (Craft.AffectedDelay != 0)
			{
				CurrentDelay = tarry;
				PreView(targets, Craft.AffectedDelay);
			}
			else
			{
				PreView(tarry);
			}
		}

		public void ShowItemPreview(ItemStruct item)
		{
			float tarry = GetTarry(item.Delay);
			PreView(tarry);
		}

		public void ShowFleePreview()
		{
			PreView(GetTarry(20f));
		}

		public void AcceptPreView()
		{
			_tlModel.Accept();
			_tlView.AcceptPreView();
		}

		public void PreviewCancel()
		{
			_tlModel.PreviewCancel();
			_tlView.PreviewCancel();
		}

		public void RemoveUnit(BattleUnit unit)
		{
			TimeLineData data = _tlModel.UnitIsDead(unit);
			_tlView.RemoveUICard(data);
		}

		public void SBreak(BattleUnit unit)
		{
			_tlModel.SBreak(unit);
			_tlView.SBreak();
		}

		public void ChangeFirst(BattleUnit unit)
		{
			_tlModel.ChangeFirst(unit);
			_tlView.ChangeUpdate(_tlModel.GetMainQueue);
		}

		public void ChangeRole(BattleUnit current, BattleUnit target)
		{
			_tlModel.ChangeRole(current, target);
			_tlView.ChangeUpdate(_tlModel.GetMainQueue);
		}

		public void LastUpdate()
		{
			_tlModel.SortAndPush("LastUpdate");
			_tlView.RefreshMainQueue();
		}

		public void RefreshMainQueue()
		{
			_tlView.RefreshMainQueue();
		}

		public void Sync(List<BattleUnit> units)
		{
			if (_tlModel.CheckNeedSync(units))
			{
				Restart(units);
				_tlModel.LogOnSyncFinish();
			}
		}

		public void Restart(List<BattleUnit> units)
		{
			_tlModel.Clear();
			_tlView.Clear();
			for (int i = 0; i < units.Count; i++)
			{
				if (units[i].Property.IsAppear && !units[i].IsDeath)
				{
					AddUnit(units[i]);
				}
			}
			InitTimeLine();
			List<TimeLineData> getMainQueue = _tlModel.GetMainQueue;
			for (int j = 0; j < getMainQueue.Count; j++)
			{
				_tlView.CreateUICard(getMainQueue[j]);
			}
		}

		public void Resurrect(BattleUnit unit)
		{
			TimeLineData data = _tlModel.Resurrect(unit);
			_tlView.Resurrect(data);
		}

		public void ChangeDelay(List<BattleUnit> targets, float delay)
		{
			_tlModel.ChangeDelay(targets, (int)delay);
			_tlView.RefreshMainQueue();
		}

		public void AddUnit(BattleUnit unit)
		{
			_tlModel.AddUnit(unit);
		}

		public void AddUnitsAndUpdateTimeLine(List<BattleUnit> units)
		{
			for (int i = 0; i < units.Count; i++)
			{
				_tlModel.AddUnit(units[i]);
			}
			InitTimeLine();
			List<TimeLineData> getMainQueue = _tlModel.GetMainQueue;
			_tlView.Clear();
			for (int j = 0; j < getMainQueue.Count; j++)
			{
				_tlView.CreateUICard(getMainQueue[j]);
			}
		}

		public void InitTimeLine()
		{
			_tlModel.Sort("Init");
		}

		public void ResetUI()
		{
			List<TimeLineData> getMainQueue = _tlModel.GetMainQueue;
			for (int i = 0; i < getMainQueue.Count; i++)
			{
				_tlView.RemoveUICard(getMainQueue[i]);
			}
			_tlView = null;
		}

		public void SetView(UITimeLine UI)
		{
			_tlView = UI;
			List<TimeLineData> getMainQueue = _tlModel.GetMainQueue;
			for (int i = 0; i < getMainQueue.Count; i++)
			{
				_tlView.CreateUICard(getMainQueue[i]);
			}
		}

		private float GetTarry(float costTarry)
		{
			return (!SingletonBase<PlayerBattle>.Instance.FirstATBonusData.IsNoDelay) ? costTarry : 0f;
		}
	}
}
