using Game.Battle.TimeLine;
using Game.Core.Common;
using Game.Core.Common.FSM;
using Game.Gui.Panel;
using Game.Player.Battle;

namespace Game.Battle.Perform.Command
{
	public class TimeLinePerformCmd : PerformCmdBase
	{
		private TimeLineManager _timeLineMng;

		private PanelBattle _panelBattle;

		private TimelineArgs _args;

		public TimeLinePerformCmd(StateUserData userData, TimelineArgs args)
		{
			_timeLineMng = userData.Get<TimeLineManager>("TimeLineManager");
			_panelBattle = userData.Get<PanelBattle>("PanelBattle");
			_args = args;
		}

		protected override void OnDataUpdate()
		{
			_timeLineMng.PreviewCancel();
			for (int i = 0; i < _args.ResurrectUnits.Count; i++)
			{
				_timeLineMng.Resurrect(_args.ResurrectUnits[i]);
			}
			if (_args.HasTarry)
			{
				ActionChange();
			}
			else
			{
				AffectedChange();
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

		private void ActionChange()
		{
			if (_args.AffectedDelay != 0)
			{
				_timeLineMng.CurrentDelay = _args.CurrentTarry;
				_timeLineMng.PreView(_args.AffectedUnits, _args.AffectedDelay);
			}
			else
			{
				_timeLineMng.PreView(_args.CurrentTarry);
			}
			_timeLineMng.AcceptPreView();
			_panelBattle.ATBonus.Next(SingletonBase<PlayerBattle>.Instance.LastATBonusData);
		}

		private void AffectedChange()
		{
			if (_args.AffectedDelay != 0)
			{
				_timeLineMng.AddUnitsAndUpdateTimeLine(_args.AffectedUnits);
				_timeLineMng.ChangeDelay(_args.AffectedUnits, _args.AffectedDelay);
			}
		}
	}
}
