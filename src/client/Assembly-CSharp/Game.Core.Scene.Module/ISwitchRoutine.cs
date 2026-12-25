using System.Collections.Generic;

namespace Game.Core.Scene.Module
{
	internal interface ISwitchRoutine
	{
		IEnumerator<float> Excute(SwitcherSetting setting);
	}
}
