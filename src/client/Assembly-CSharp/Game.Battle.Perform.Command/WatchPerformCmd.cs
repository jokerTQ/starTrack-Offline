using Game.Core.Common.FSM;
using Game.Gui.Panel;

namespace Game.Battle.Perform.Command
{
	public class WatchPerformCmd : PerformCmdBase
	{
		private PanelBattle _panelBattle;

		private DamageArgs _data;

		public WatchPerformCmd(StateUserData userData, DamageArgs data)
		{
			_panelBattle = userData.Get<PanelBattle>("PanelBattle");
			_data = data;
		}

		protected override void OnDataUpdate()
		{
		}

		protected override void OnExecute()
		{
			_panelBattle.Watch.CallBack = OnClose;
			_panelBattle.Watch.Show(_data.Defender, visible: true);
		}

		protected override void ToResult()
		{
			if (_panelBattle.Watch.WatchIsShow)
			{
				_panelBattle.Watch.Hide();
			}
		}

		private void OnClose()
		{
			_panelBattle.Watch.CallBack = null;
			PlayEnd();
		}
	}
}
