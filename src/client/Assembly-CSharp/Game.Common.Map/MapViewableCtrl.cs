using System.Collections.Generic;

namespace Game.Common.Map
{
	public abstract class MapViewableCtrl<T> where T : Tile
	{
		protected T[,] _tiles;

		protected MapComputeTool _computeTool;

		protected AlgorithmArgument DeploymentData { get; private set; }

		public MapViewableCtrl(Point mapSize, T[,] tiles, AlgorithmKind algorithmKind)
		{
			_tiles = tiles;
			Initialization(mapSize, algorithmKind);
		}

		~MapViewableCtrl()
		{
			_tiles = null;
			_computeTool = null;
			DeploymentData = null;
		}

		public T GetTile(Point p)
		{
			return _tiles[p.x, p.y];
		}

		public void ShowMoveRange(RoleDeployment deployment, float range)
		{
			OnShowMoveRange(deployment, range);
		}

		public abstract List<T> GetMoveRange(RoleDeployment deployment, float range);

		public void HideValidRange()
		{
			OnHideValidRange();
		}

		public bool IsValidSelection(Point selected)
		{
			return OnIsValidSelection(selected);
		}

		protected void Initialization(Point mapSize, AlgorithmKind algorithmKind)
		{
			MapComponent[,] nodeSettings = OnInitialization(mapSize);
			_computeTool = new MapComputeTool(mapSize.x, mapSize.y, nodeSettings);
			_computeTool.SetToolModule(algorithmKind);
		}

		protected abstract MapComponent[,] OnInitialization(Point mapSize);

		protected abstract void OnShowMoveRange(RoleDeployment deployment, float range);

		protected virtual void OnHideValidRange()
		{
		}

		protected virtual bool OnIsValidSelection(Point selected)
		{
			return true;
		}

		protected void SetDeplomentData(RoleDeployment deployment, float range)
		{
			SetDeplomentData(deployment, null, range);
		}

		protected void SetDeplomentData(RoleDeployment deployment, Point target, float range)
		{
			if (DeploymentData == null)
			{
				DeploymentData = new AlgorithmArgument();
			}
			DeploymentData.Deployment = deployment;
			DeploymentData.Target = target;
			DeploymentData.Range = range;
		}
	}
}
