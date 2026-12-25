using System.Collections.Generic;
using Game.Common.Effect.ImageEffects;
using Game.Console;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Utility;
using MovementEffects;
using TitanConsole;

namespace Game.Scene.Init.Initiator
{
	public sealed class ConsoleInitiator : InitiatorBase
	{
		private const int c_titan_console_child_idx = 1;

		private PanelBase _console;

		public override E_InitErrLv ErrorLevel => E_InitErrLv.PASS;

		protected override IEnumerator<float> OnExecute()
		{
			if (_console == null)
			{
				BR.GCorePanelMgr.LaunchPanel("ConsoleManager", PanelControlOption.ActivePanel);
				while (!_console)
				{
					_console = BR.GCorePanelMgr.GetPanel("ConsoleManager");
					yield return Timing.WaitForOneFrame;
				}
				while (!IFXNGUIBlurManager.Instance || !IFXNGUIBlurManager.Instance.TopNGUICamObj)
				{
					yield return Timing.WaitForOneFrame;
				}
				_console.transform.parent = IFXNGUIBlurManager.Instance.TopNGUICamObj.transform;
				TitanConsole.Console.instance = _console.transform.GetChild(1).GetComponent<TitanConsole.Console>();
				SingletonBase<ConsoleManager>.Instance.CheckIsDeveloping();
			}
			GlobalFunc.SetGOActive(_console, bActive: true);
		}
	}
}
