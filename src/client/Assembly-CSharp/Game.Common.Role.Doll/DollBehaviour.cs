using UnityEngine;

namespace Game.Common.Role.Doll
{
	public abstract class DollBehaviour<T> : MonoBehaviour where T : DollBehaviourArgs
	{
		protected T Args { get; private set; }

		public void Execute(T args)
		{
			if (args != null)
			{
				Args = args;
				OnExecute();
			}
		}

		public void ForcedExcute(T args)
		{
			if (args != null)
			{
				Args = args;
			}
		}

		protected abstract void OnExecute();
	}
}
