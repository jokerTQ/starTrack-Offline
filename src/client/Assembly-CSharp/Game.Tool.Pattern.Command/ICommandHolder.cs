using System.Collections.Generic;

namespace Game.Tool.Pattern.Command
{
	public interface ICommandHolder
	{
		bool IsWorking { get; }

		void AddCommand(ICommand cmd);

		IEnumerator<float> Run();
	}
}
