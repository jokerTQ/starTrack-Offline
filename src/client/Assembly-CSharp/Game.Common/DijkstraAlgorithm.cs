using System;
using System.Collections.Generic;

namespace Game.Common
{
	public class DijkstraAlgorithm : IAlgorithm<int>
	{
		public class ShortPathFinder
		{
			public int shortDist;

			public int start;

			public int end;

			public int[] _shortPath;

			public List<int> GetPath(MapNodeDecorator[,] mapNodes, int n, int MaxSize)
			{
				bool[] array = new bool[n];
				int[] array2 = new int[n];
				int[] array3 = new int[n];
				for (int i = 0; i < n; i++)
				{
					int weight = mapNodes[start, i].GetMapComponent<DijkstraNodeSetting>().Weight;
					array[i] = false;
					array2[i] = weight;
					if (array2[i] > MaxSize)
					{
						array3[i] = -1;
					}
					else
					{
						array3[i] = start;
					}
				}
				array[start] = true;
				array3[start] = 0;
				for (int j = 0; j < n; j++)
				{
					int num = -1;
					int num2 = MaxSize;
					for (int k = 0; k < n; k++)
					{
						if (!array[k] && array2[k] < num2)
						{
							num = k;
							num2 = array2[k];
						}
					}
					array[num] = true;
					if (end == num)
					{
						break;
					}
					for (int l = 0; l < n; l++)
					{
						int weight2 = mapNodes[num, l].GetMapComponent<DijkstraNodeSetting>().Weight;
						if (!array[l] && weight2 < MaxSize && num2 + weight2 < array2[l])
						{
							array2[l] = num2 + weight2;
							array3[l] = num;
						}
					}
				}
				int num3 = end;
				int num4 = 0;
				int[] array4 = new int[n];
				array4[0] = end;
				while (num3 != start)
				{
					num4++;
					array4[num4] = array3[num3];
					num3 = array3[num3];
				}
				for (int num5 = num4; num5 > num4 / 2; num5--)
				{
					int num6 = array4[num4 - num5];
					array4[num4 - num5] = array4[num5];
					array4[num5] = num6;
				}
				_shortPath = new int[num4 + 1];
				for (int m = 0; m <= num4; m++)
				{
					_shortPath[m] = array4[m];
				}
				shortDist = array2[end];
				return new List<int>(_shortPath);
			}
		}

		private MapBase _mapObj;

		private ShortPathFinder _fsp = new ShortPathFinder();

		public IList<int> ComputingStart(IAlgorithmArgument<int> algorithmArgs, params object[] args)
		{
			SimpleAlgorithmArgument<int> simpleAlgorithmArgument = (SimpleAlgorithmArgument<int>)algorithmArgs;
			int length = _mapObj.NodeMap.Length;
			int n = (int)Math.Sqrt(length);
			int maxSize = 1000;
			_fsp.start = simpleAlgorithmArgument.Start;
			_fsp.end = simpleAlgorithmArgument.Target;
			return _fsp.GetPath(_mapObj.NodeMap, n, maxSize);
		}

		public void SetMap(MapBase mapModule)
		{
			_mapObj = mapModule;
		}
	}
}
