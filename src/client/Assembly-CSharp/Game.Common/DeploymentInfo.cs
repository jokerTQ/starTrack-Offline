using Game.Battle.Board;
using Game.Battle.Board.Data;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Common
{
	[JsonObject(MemberSerialization.OptIn)]
	public class DeploymentInfo
	{
		[JsonProperty("position")]
		public Point Center;

		[JsonProperty("direction")]
		public BbDirection directionType;

		private Vector3 _direction = Vector3.up;

		public Vector3 Direction
		{
			get
			{
				if (_direction == Vector3.up)
				{
					_direction = DeploymentDefine.GetDirection(directionType);
				}
				return _direction;
			}
			private set
			{
				_direction = value;
			}
		}

		public EnDeploymentSize Size { get; private set; }

		public DeploymentInfo()
		{
		}

		public DeploymentInfo(BbRectData rectData)
		{
			Direction = DeploymentDefine.GetDirection(rectData.direction);
			Point center = null;
			if (rectData.rect.width == rectData.rect.height)
			{
				if (rectData.rect.width == 1)
				{
					Size = EnDeploymentSize.One;
					center = new Point(rectData.rect.x, rectData.rect.y);
				}
				else if (rectData.rect.width == 3)
				{
					Size = EnDeploymentSize.Three;
					center = new Point(rectData.rect.x + 1, rectData.rect.y + 1);
				}
			}
			Center = center;
		}
	}
}
