using System.Collections.Generic;

namespace Game.Common
{
	public class MapComputeTool
	{
		private IAlgorithm<Point> _algorithmModule;

		private CommonMapBase _mapModule;

		private AlgorithmKind _algorKind;

		private AlgorithmArgument _argument;

		private MapComponent[,] _tempData;

		private int _tempWidth;

		private int _tempHeight;

		public MapComputeTool()
		{
		}

		public MapComputeTool(int width, int height, MapComponent[,] nodeSettings)
		{
			SetMapData(width, height, nodeSettings);
		}

		public void SetToolModule(AlgorithmKind kind)
		{
			_algorKind = kind;
			switch (kind)
			{
			case AlgorithmKind.AStarNearGoal:
				_algorithmModule = new AStarAlgorithm(AStarAlgorithm.SortType.SortByCostToGoal, bevelThrough: false);
				break;
			case AlgorithmKind.AStarShortestPath:
				_algorithmModule = new AStarAlgorithm(AStarAlgorithm.SortType.SortByTotalCost, bevelThrough: true);
				break;
			case AlgorithmKind.SpreadFromCenter:
				_algorithmModule = new SpreadAlgorithm(SpreadAlgorithm.SpreadType.SpreadFromCenter, isFullArea: false);
				break;
			case AlgorithmKind.SpreadFromBorder:
				_algorithmModule = new SpreadAlgorithm(SpreadAlgorithm.SpreadType.SpreadFromBorder, isFullArea: true);
				break;
			}
			SetupAlgorithm();
		}

		public void SetMapData(int width, int height, MapComponent[,] nodeSettings)
		{
			_tempData = nodeSettings;
			_tempWidth = width;
			_tempHeight = height;
			SetupAlgorithm();
		}

		public AlgorithmKind GetAlgorithmKind()
		{
			return _algorKind;
		}

		public IAlgorithm<Point> GetAlgorithmModule()
		{
			return _algorithmModule;
		}

		public IList<Point> ComputingStart(AlgorithmArgument algorithmArgs)
		{
			return _algorithmModule.ComputingStart(algorithmArgs);
		}

		public IList<Point> ComputingStart(RoleDeployment deployment, Point target, float range)
		{
			SetArgument(deployment, target, range);
			return _algorithmModule.ComputingStart(_argument);
		}

		private void SetupAlgorithm()
		{
			if (_tempData != null)
			{
				switch (_algorKind)
				{
				case AlgorithmKind.AStarNearGoal:
				case AlgorithmKind.AStarShortestPath:
					_mapModule = new AStarMap(_tempWidth, _tempHeight, _tempData);
					break;
				case AlgorithmKind.SpreadFromCenter:
				case AlgorithmKind.SpreadFromBorder:
					_mapModule = new SpreadMap(_tempWidth, _tempHeight, _tempData);
					break;
				case AlgorithmKind.None:
					return;
				}
				_algorithmModule.SetMap(_mapModule);
			}
		}

		private void SetArgument(RoleDeployment deployment, Point target, float range)
		{
			if (_argument == null)
			{
				_argument = new AlgorithmArgument();
			}
			_argument.Deployment = deployment;
			_argument.Target = target;
			_argument.Range = range;
		}
	}
}
