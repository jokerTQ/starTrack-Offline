namespace Game.Common
{
	public class AlgorithmArgument : IAlgorithmArgument<Point>
	{
		private RoleDeployment _deployment;

		private Point _target;

		private float _range;

		public RoleDeployment Deployment
		{
			get
			{
				return _deployment;
			}
			set
			{
				_deployment = value;
			}
		}

		public Point Target
		{
			get
			{
				return _target;
			}
			set
			{
				_target = value;
			}
		}

		public float Range
		{
			get
			{
				return _range;
			}
			set
			{
				_range = value;
			}
		}
	}
}
