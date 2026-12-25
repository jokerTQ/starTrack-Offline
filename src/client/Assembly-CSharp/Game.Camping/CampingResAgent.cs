using System.Collections.Generic;
using Game.Core.Res;
using Game.Res;

namespace Game.Camping
{
	public class CampingResAgent : ResAgent
	{
		public bool LoadError { get; private set; }

		protected override void OnAwake()
		{
			LoadError = false;
		}

		protected override void OnUncomplete(List<ResAgentCmdBase> failureCmds)
		{
			LoadError = true;
		}
	}
}
