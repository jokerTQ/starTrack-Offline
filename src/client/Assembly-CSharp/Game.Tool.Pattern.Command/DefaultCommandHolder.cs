using System.Collections;
using System.Collections.Generic;
using MovementEffects;

namespace Game.Tool.Pattern.Command
{
	public class DefaultCommandHolder : ICommandHolder
	{
		protected ArrayList cmdList = new ArrayList();

		public bool IsWorking { get; protected set; }

		public DefaultCommandHolder()
		{
			IsWorking = false;
		}

		public virtual void AddCommand(ICommand cmd)
		{
			cmdList.Add(cmd);
		}

		public IEnumerator<float> Run()
		{
			if (!IsWorking)
			{
				IsWorking = true;
				while (cmdList.Count > 0)
				{
					ICommand cmd = (ICommand)cmdList[0];
					cmdList.RemoveAt(0);
					cmd.Execute();
					yield return Timing.WaitForOneFrame;
				}
				IsWorking = false;
			}
		}
	}
}
