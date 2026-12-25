using Game.Battle.Board;
using UnityEngine;

namespace Game.Common
{
	public class DeploymentDefine
	{
		public static Point[] GetSize(EnDeploymentSize size)
		{
			switch (size)
			{
			case EnDeploymentSize.One:
				return new Point[1]
				{
					new Point(0, 0)
				};
			case EnDeploymentSize.Three:
				return new Point[9]
				{
					new Point(1, 1),
					new Point(0, 0),
					new Point(0, 1),
					new Point(0, 2),
					new Point(1, 0),
					new Point(1, 2),
					new Point(2, 0),
					new Point(2, 1),
					new Point(2, 2)
				};
			default:
				return new Point[1]
				{
					new Point(0, 0)
				};
			}
		}

		public static Vector3 GetDirection(BbDirection direction)
		{
			switch (direction)
			{
			case BbDirection.Front:
				return new Vector3(0f, 0f, 0f);
			case BbDirection.FrontLeft:
				return new Vector3(0f, -45f, 0f);
			case BbDirection.FrontRight:
				return new Vector3(0f, 45f, 0f);
			case BbDirection.Left:
				return new Vector3(0f, -90f, 0f);
			case BbDirection.Right:
				return new Vector3(0f, 90f, 0f);
			case BbDirection.Back:
				return new Vector3(0f, 180f, 0f);
			case BbDirection.BackLeft:
				return new Vector3(0f, -135f, 0f);
			case BbDirection.BackRight:
				return new Vector3(0f, 135f, 0f);
			default:
				return new Vector3(0f, 0f, 0f);
			}
		}
	}
}
