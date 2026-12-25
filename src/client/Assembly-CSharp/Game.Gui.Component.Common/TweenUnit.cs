using Game.Common;

namespace Game.Gui.Component.Common
{
	public class TweenUnit : UISwitch, IElementUnit
	{
		public void Launch(UnitSetting setting)
		{
			EventDelegate.Add(_playIn.onFinished, base.InFinished, oneShot: true);
			EventDelegate.Add(_playOut.onFinished, base.OutFinished, oneShot: true);
			PlayIn();
		}

		public void Close(UnitSetting setting)
		{
			_playIn.gameObject.SetGoActive(bActive: false);
			_playOut.gameObject.SetGoActive(bActive: false);
		}

		public void Init(ElementCtrlHolder holder)
		{
			_playIn.resetIfDisabled = true;
			_playOut.resetIfDisabled = true;
		}

		protected override void OnEnter()
		{
		}
	}
}
