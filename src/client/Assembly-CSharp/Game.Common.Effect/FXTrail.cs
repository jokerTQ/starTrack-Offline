using System.Collections.Generic;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Common.Effect
{
	public class FXTrail : MonoBehaviour
	{
		public enum TrailType
		{
			TypeNone,
			OnlyCountPosition,
			EasyInterpolated,
			Interpolated
		}

		private sealed class TrailSection
		{
			public Queue<Vector3> trailPointPosition = new Queue<Vector3>();

			public List<float> trailTime = new List<float>();

			public List<Vector2> trailUV = new List<Vector2>();

			public List<Color> trailColor = new List<Color>();

			public Stack<int> trianglesSequence = new Stack<int>();

			public int amount;

			public int trianglesGroupAmount;

			public int tangentAmount;

			public int tangentAmountM;

			public TrailSection()
			{
			}

			public TrailSection(int trailMeshTangent)
			{
				tangentAmount = trailMeshTangent + 2;
				tangentAmountM = tangentAmount - 1;
			}

			public void EstablishTrailData(Vector3 positionStart, Vector3 positionEnd, float width, Vector3 cancellationPosition, float lifetime)
			{
				Vector3 to = positionStart + (positionEnd - positionStart).normalized * width;
				for (int i = 0; i < tangentAmount; i++)
				{
					float t = (float)i / (float)tangentAmountM;
					trailPointPosition.Enqueue(Vector3.Lerp(positionStart, to, t) - cancellationPosition);
					trailUV.Add(new Vector2(1f, 1f));
					trailColor.Add(new Color(1f, 1f, 1f, 1f));
				}
				trailTime.Add(lifetime);
				amount++;
			}

			public void EstablishTrailData(Vector3 positionStart, Vector3 positionEnd, float width, Vector3 cancellationPosition, float lifetime, float color, float alpha)
			{
				Vector3 to = positionStart + (positionEnd - positionStart).normalized * width;
				for (int i = 0; i < tangentAmount; i++)
				{
					float t = (float)i / (float)tangentAmountM;
					trailPointPosition.Enqueue(Vector3.Lerp(positionStart, to, t) - cancellationPosition);
					trailUV.Add(new Vector2(1f, 1f));
					trailColor.Add(new Color(color, color, color, alpha));
				}
				trailTime.Add(lifetime);
				amount++;
			}

			public void InitialTrail()
			{
				trianglesSequence.Clear();
				trailPointPosition.Clear();
				trailColor.Clear();
				trailTime.Clear();
				trailUV.Clear();
				amount = 0;
				trianglesGroupAmount = 0;
			}
		}

		public TrailType trailPaintingMethods = TrailType.Interpolated;

		public bool generateTrail;

		public float width = 1f;

		public float lifetime = 0.3f;

		public int tangent = 1;

		public float spacing = 0.1f;

		public GameObject hardpointStart;

		public GameObject hardpointEnd;

		public UnityEngine.Material material;

		public Color color = new Color(1f, 1f, 1f, 1f);

		public float colorDecay;

		public float alphaDecay;

		public float decayDelayValue;

		public float useInterpolatedCorrectionValue = 0.3f;

		private Vector3 _positionA;

		private Vector3 _positionB;

		private Vector3 _pastPositionA;

		private Vector3 _pastPositionB;

		private Vector3 _past2PositionA;

		private Vector3 _past2PositionB;

		private float _newTime;

		private bool _pastGenerateTrail;

		private TrailSection c_TrailData;

		private Mesh _mesh;

		private MeshRenderer _meshRenderer;

		private float _width;

		private float _pastWidth;

		private void Start()
		{
			MeshFilter orAddComponent = base.gameObject.GetOrAddComponent<MeshFilter>();
			_mesh = orAddComponent.mesh;
			_meshRenderer = base.gameObject.GetOrAddComponent<MeshRenderer>();
			_meshRenderer.material = material;
			c_TrailData = new TrailSection(tangent);
		}

		private void LateUpdate()
		{
			if (_pastGenerateTrail != generateTrail)
			{
				_meshRenderer.material = material;
				_pastGenerateTrail = generateTrail;
			}
			if (generateTrail)
			{
				switch (trailPaintingMethods)
				{
				case TrailType.OnlyCountPosition:
					OnlyUsePositionTrail();
					break;
				case TrailType.EasyInterpolated:
					EasyInterpolatedTrail();
					break;
				case TrailType.Interpolated:
					InterpolatedTrail();
					break;
				}
			}
			UpDataTrail();
		}

		private void OnEnable()
		{
			if (_mesh != null)
			{
				_mesh.Clear();
				c_TrailData.InitialTrail();
			}
		}

		private void InterpolatedTrail()
		{
			InitialReferenceData();
			float magnitude = (_pastPositionA - _positionA).magnitude;
			float magnitude2 = (_pastPositionB - _positionB).magnitude;
			float num = ((!(magnitude >= magnitude2)) ? magnitude2 : magnitude);
			if (c_TrailData.amount == 0)
			{
				c_TrailData.EstablishTrailData(_positionA, _positionB, _width, base.transform.position, lifetime);
			}
			else if (spacing < num)
			{
				int num2 = (int)(num / spacing);
				float num3 = Time.deltaTime / (float)num2;
				float num4 = colorDecay / (float)num2;
				float num5 = alphaDecay / (float)num2;
				Vector3 p = CountsTrailSmoothPosition(_positionA, _pastPositionA, _past2PositionA, num, useInterpolatedCorrectionValue);
				Vector3 p2 = CountsTrailSmoothPosition(_positionB, _pastPositionB, _past2PositionB, num, useInterpolatedCorrectionValue);
				_past2PositionA = _pastPositionA;
				_past2PositionB = _pastPositionB;
				for (int i = 0; i < num2; i++)
				{
					float t = (float)(i + 1) / (float)num2;
					Vector3 positionStart = BezierCurves2(_pastPositionA, p, _positionA, t);
					Vector3 positionEnd = BezierCurves2(_pastPositionB, p2, _positionB, t);
					float num6 = lifetime - num3 * (float)(num2 - i);
					float num7 = 1f - (colorDecay - num4 * (float)i) + decayDelayValue;
					float alpha = 1f - (alphaDecay - num5 * (float)i) + decayDelayValue;
					float num8 = (float)(i + 1) / (float)(num2 + 1);
					float num9 = _pastWidth + (_width - _pastWidth) * num8;
					c_TrailData.EstablishTrailData(positionStart, positionEnd, num9, base.transform.position, num6, num7, alpha);
				}
			}
			RecordData();
			_pastWidth = _width;
		}

		private void EasyInterpolatedTrail()
		{
			InitialReferenceData();
			float magnitude = (_pastPositionA - _positionA).magnitude;
			if (c_TrailData.amount == 0)
			{
				c_TrailData.EstablishTrailData(_positionA, _positionB, _width, base.transform.position, lifetime + _newTime, 1f + decayDelayValue, 1f + decayDelayValue);
			}
			else if (spacing < magnitude)
			{
				int num = (int)(magnitude / spacing);
				float num2 = Time.deltaTime / (float)num;
				float num3 = colorDecay / (float)num;
				float num4 = alphaDecay / (float)num;
				for (int i = 0; i < num; i++)
				{
					float t = (float)(i + 1) / (float)num;
					Vector3 positionStart = Vector3.Lerp(_pastPositionA, _positionA, t);
					Vector3 positionEnd = Vector3.Lerp(_pastPositionB, _positionB, t);
					float num5 = lifetime - num2 * (float)(num - i);
					float num6 = 1f - (colorDecay - num3 * (float)i) + decayDelayValue;
					float alpha = 1f - (alphaDecay - num4 * (float)i) + decayDelayValue;
					float num7 = (float)(i + 1) / (float)(num + 1);
					float num8 = _pastWidth + (_width - _pastWidth) * num7;
					c_TrailData.EstablishTrailData(positionStart, positionEnd, num8, base.transform.position, num5, num6, alpha);
				}
			}
			RecordData();
			_pastWidth = _width;
		}

		private void OnlyUsePositionTrail()
		{
			InitialReferenceData();
			float num = (_positionB - _positionA).magnitude * width;
			if (c_TrailData.amount == 0 || (_pastPositionA - _positionA).sqrMagnitude > spacing)
			{
				c_TrailData.EstablishTrailData(_positionA, _positionB, num, base.transform.position, lifetime + _newTime);
			}
			RecordData();
		}

		private void UpDataTrail()
		{
			_mesh.Clear();
			TrailWhetherNeedExist();
			if (c_TrailData.amount >= 2)
			{
				ColorUvChange();
				TrianglesSequenceGenerate();
				_mesh.vertices = c_TrailData.trailPointPosition.ToArray();
				_mesh.colors = c_TrailData.trailColor.ToArray();
				_mesh.uv = c_TrailData.trailUV.ToArray();
				_mesh.triangles = c_TrailData.trianglesSequence.ToArray();
				_mesh.RecalculateNormals();
			}
		}

		private void InitialReferenceData()
		{
			_positionA = hardpointStart.transform.position;
			_positionB = hardpointEnd.transform.position;
			_newTime = Time.deltaTime;
			_width = (_positionB - _positionA).magnitude * width;
		}

		private Vector3 CountsTrailSmoothPosition(Vector3 position, Vector3 pastPosition, Vector3 past2Position, float variableInfluence, float influence)
		{
			Vector3 vector = (pastPosition - past2Position).normalized * variableInfluence;
			Vector3 vector2 = (position - pastPosition).normalized * variableInfluence;
			return Vector3.Lerp(pastPosition, position, 0.5f) + (vector - vector2) * influence;
		}

		private void RecordData()
		{
			_pastPositionA = _positionA;
			_pastPositionB = _positionB;
		}

		private static Vector3 BezierCurves2(Vector3 p0, Vector3 p1, Vector3 p2, float t)
		{
			float num = 1f - t;
			return num * num * p0 + 2f * t * num * p1 + t * t * p2;
		}

		private void TrailWhetherNeedExist()
		{
			if (c_TrailData.amount <= 0)
			{
				return;
			}
			if (!generateTrail)
			{
				int index = c_TrailData.trailColor.Count - 1;
				if ((c_TrailData.trailColor[index].r <= 0f && c_TrailData.trailColor[index].g <= 0f && c_TrailData.trailColor[index].b <= 0f) || c_TrailData.trailColor[index].a <= 0f)
				{
					c_TrailData.InitialTrail();
					return;
				}
			}
			while (0f >= c_TrailData.trailTime[0])
			{
				c_TrailData.trailTime.RemoveAt(0);
				for (int i = 0; i < c_TrailData.tangentAmount; i++)
				{
					c_TrailData.trailPointPosition.Dequeue();
					c_TrailData.trailUV.RemoveAt(0);
					c_TrailData.trailColor.RemoveAt(0);
				}
				c_TrailData.amount--;
				if (c_TrailData.trianglesGroupAmount > 0)
				{
					for (int j = 0; j < c_TrailData.tangentAmountM * 6; j++)
					{
						c_TrailData.trianglesSequence.Pop();
					}
					c_TrailData.trianglesGroupAmount--;
				}
				if (c_TrailData.trailTime.Count <= 0)
				{
					break;
				}
			}
		}

		private void ColorUvChange()
		{
			int num = c_TrailData.amount - 1;
			for (int i = 0; i < c_TrailData.amount; i++)
			{
				float x = 1f;
				if (i != 0)
				{
					x = Mathf.Clamp01((float)(num - i) / (float)num);
				}
				float num2 = 0f;
				float num3 = 0f;
				if (decayDelayValue <= lifetime - c_TrailData.trailTime[i])
				{
					float num4 = 1f - (c_TrailData.trailTime[i] + decayDelayValue) / lifetime;
					num2 = colorDecay * num4;
					num3 = alphaDecay * num4;
				}
				int num5 = i * c_TrailData.tangentAmount;
				for (int j = 0; j < c_TrailData.tangentAmount; j++)
				{
					float y = (float)j / (float)c_TrailData.tangentAmountM;
					c_TrailData.trailUV[num5 + j] = new Vector2(x, y);
					c_TrailData.trailColor[num5 + j] = new Color(color.r - num2, color.g - num2, color.b - num2, color.a - num3);
				}
				List<float> trailTime;
				List<float> list = (trailTime = c_TrailData.trailTime);
				int index;
				int index2 = (index = i);
				float num6 = trailTime[index];
				list[index2] = num6 - _newTime;
			}
		}

		private void TrianglesSequenceGenerate()
		{
			while (c_TrailData.trianglesGroupAmount < c_TrailData.amount - 1)
			{
				for (int i = 0; i < c_TrailData.tangentAmountM; i++)
				{
					int num = c_TrailData.trianglesGroupAmount * c_TrailData.tangentAmount + i;
					c_TrailData.trianglesSequence.Push(num);
					c_TrailData.trianglesSequence.Push(num + 1);
					c_TrailData.trianglesSequence.Push(num + c_TrailData.tangentAmount);
					c_TrailData.trianglesSequence.Push(num + c_TrailData.tangentAmount);
					c_TrailData.trianglesSequence.Push(num + 1);
					c_TrailData.trianglesSequence.Push(num + c_TrailData.tangentAmount + 1);
				}
				c_TrailData.trianglesGroupAmount++;
			}
		}
	}
}
