using System.Collections.Generic;

namespace Game.Common
{
	public interface IAlgorithm<T>
	{
		IList<T> ComputingStart(IAlgorithmArgument<T> algorithmArgs, params object[] args);

		void SetMap(MapBase mapModule);
	}
}
