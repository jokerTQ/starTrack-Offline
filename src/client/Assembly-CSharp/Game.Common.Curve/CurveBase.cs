using System.Collections.Generic;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Common.Curve
{
	public abstract class CurveBase
	{
		public enum CurveType
		{
			Linear,
			Spline
		}

		private Vector4[] _nodes;

		private List<int> _order;

		private List<float> _distances;

		public int NumNodes => _nodes.Length;

		public bool HasConstantSpeed { get; private set; }

		public float Distance => ConvertToDistance(1f);

		public Vector3 Offset { get; set; }

		public Vector3 Angle { get; set; }

		protected CurveBase(IList<Vector3> nodes)
		{
			InitCurve(CurveUtil.ToVector4Nodes(nodes), constantSpeed: true);
		}

		protected CurveBase(IList<Vector4> nodes, bool constantSpeed)
		{
			InitCurve(nodes, constantSpeed);
		}

		public Vector3 GetNode(int i, bool worldPosition = false)
		{
			Vector3 vector = _nodes[i];
			return (!worldPosition) ? vector : CurveLocalPositionToWorldPosition(vector);
		}

		public Vector3 GetOrderedNode(int i, bool worldPosition = false)
		{
			return GetNode(_order[i], worldPosition);
		}

		public Vector3 Eval(float t)
		{
			Vector3 pos;
			if (_nodes.Length == 0)
			{
				pos = Vector3.zero;
			}
			else
			{
				t = Mathf.Clamp01(t);
				float num = ConvertToDistance(t);
				int num2 = _distances.BinarySearch(num);
				if (num2 < 0)
				{
					num2 = ~num2;
					if (num2 == _distances.Count)
					{
						pos = _nodes[_order[num2 - 1]];
					}
					else
					{
						t = (num - _distances[num2 - 1]) / (_distances[num2] - _distances[num2 - 1]);
						pos = InterpToNextNode(num2 - 1, t);
					}
				}
				else
				{
					pos = _nodes[_order[num2]];
				}
			}
			return CurveLocalPositionToWorldPosition(pos);
		}

		public Vector3 WorldPositionToCurveLocalPosition(Vector3 pos)
		{
			pos -= Offset;
			Vector3 pivot = _nodes[_order[0]];
			return pos.RotateAroundPivot(pivot, Quaternion.Inverse(Quaternion.Euler(Angle)).eulerAngles);
		}

		public Vector3 CurveLocalPositionToWorldPosition(Vector3 pos)
		{
			Vector3 pivot = _nodes[_order[0]];
			return pos.RotateAroundPivot(pivot, Angle) + Offset;
		}

		protected virtual void OnCreate()
		{
		}

		protected abstract Vector3 InterpToNextNode(int from, float t);

		protected abstract float DistanceToNextNode(int from);

		private void InitCurve(IList<Vector4> nodes, bool constantSpeed)
		{
			_nodes = nodes.ToArray();
			HasConstantSpeed = constantSpeed;
			Offset = Vector3.zero;
			Angle = Vector3.zero;
			InitOrder();
			OnCreate();
			InitDistance();
		}

		private void InitOrder()
		{
			if (HasConstantSpeed)
			{
				InitOrderFromConstantSpeed();
			}
			else
			{
				InitOrderFromNonConstantSpeed();
			}
		}

		private void InitOrderFromConstantSpeed()
		{
			_order = new List<int>();
			for (int i = 0; i < _nodes.Length; i++)
			{
				_order.Add(i);
			}
		}

		private void InitOrderFromNonConstantSpeed()
		{
			_order = new List<int>();
			SortedDictionary<float, List<int>> sortedDictionary = new SortedDictionary<float, List<int>>();
			for (int i = 0; i < _nodes.Length; i++)
			{
				float w = _nodes[i].w;
				if (!sortedDictionary.ContainsKey(w))
				{
					sortedDictionary[w] = new List<int>();
				}
				sortedDictionary[w].Add(i);
			}
			using (SortedDictionary<float, List<int>>.Enumerator enumerator = sortedDictionary.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					for (int j = 0; j < enumerator.Current.Value.Count; j++)
					{
						_order.Add(enumerator.Current.Value[j]);
					}
				}
			}
		}

		private void InitDistance()
		{
			if (HasConstantSpeed)
			{
				InitDistanceFromConstantSpeed();
			}
			else
			{
				InitDistanceFromNonConstantSpeed();
			}
		}

		private void InitDistanceFromConstantSpeed()
		{
			_distances = new List<float>();
			float num = 0f;
			if (_nodes.Length != 0)
			{
				_distances.Add(num);
			}
			for (int i = 1; i < _nodes.Length; i++)
			{
				num += DistanceToNextNode(i - 1);
				_distances.Add(num);
			}
		}

		private void InitDistanceFromNonConstantSpeed()
		{
			_distances = new List<float>();
			float num = float.NegativeInfinity;
			float num2 = float.PositiveInfinity;
			for (int i = 0; i < _order.Count; i++)
			{
				float w = _nodes[_order[i]].w;
				if (w > num)
				{
					num = w;
				}
				if (w < num2)
				{
					num2 = w;
				}
			}
			float num3 = num - num2;
			for (int j = 0; j < _order.Count; j++)
			{
				float item = ((num3 == 0f) ? 0f : ((_nodes[_order[j]].w - num2) / num3));
				_distances.Add(item);
			}
		}

		private float ConvertToDistance(float t)
		{
			return (NumNodes <= 1) ? 0f : (t * _distances[_distances.Count - 1]);
		}
	}
}
