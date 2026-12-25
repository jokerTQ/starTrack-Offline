using System;
using UnityEngine;

namespace Game.Common
{
	[Serializable]
	public class RoleDeployment
	{
		private static RoleDeployment _tempRole = new RoleDeployment(EnDeploymentSize.One);

		[SerializeField]
		private Point[] _bodyLocations;

		private Point[] _locals;

		public Point Center
		{
			get
			{
				return _bodyLocations[0];
			}
			set
			{
				Point b = Point.Minus(_bodyLocations[0], value);
				for (int i = 0; i < BodySize; i++)
				{
					_bodyLocations[i] = Point.Minus(_bodyLocations[i], b);
				}
			}
		}

		public Point[] LocalLoctions
		{
			get
			{
				if (_locals == null)
				{
					_locals = new Point[BodySize];
					for (int i = 0; i < BodySize; i++)
					{
						_locals[i] = Point.Minus(GetBodyLoc(i), Center);
					}
				}
				return _locals;
			}
		}

		public int BodySize => _bodyLocations.Length;

		public EnDeploymentSize SizeType { get; private set; }

		public RoleDeployment(EnDeploymentSize size)
		{
			_bodyLocations = DeploymentDefine.GetSize(size);
			SizeType = size;
			_locals = new Point[BodySize];
			for (int i = 0; i < BodySize; i++)
			{
				_locals[i] = Point.Minus(GetBodyLoc(i), Center);
			}
		}

		public static float GetDistance(RoleDeployment role1, RoleDeployment role2)
		{
			float num = float.MaxValue;
			for (int i = 0; i < role1.BodySize; i++)
			{
				for (int j = 0; j < role2.BodySize; j++)
				{
					Point bodyLoc = role1.GetBodyLoc(i);
					Point bodyLoc2 = role2.GetBodyLoc(j);
					num = Mathf.Min(num, Point.Distance(bodyLoc, bodyLoc2));
				}
			}
			return num;
		}

		public static float GetDistance(Point pos, RoleDeployment role)
		{
			_tempRole.Center = pos;
			return GetDistance(_tempRole, role);
		}

		public static float GetDistance(RoleDeployment role, Point pos)
		{
			return GetDistance(pos, role);
		}

		public Point GetBodyLoc(int index)
		{
			return _bodyLocations[index];
		}

		public bool IsBody(Point p)
		{
			for (int i = 0; i < BodySize; i++)
			{
				if (Point.Same(GetBodyLoc(i), p))
				{
					return true;
				}
			}
			return false;
		}

		public override string ToString()
		{
			return $"Center : {Center.ToString()}\nBody : {_bodyLocations.ToString()}";
		}
	}
}
