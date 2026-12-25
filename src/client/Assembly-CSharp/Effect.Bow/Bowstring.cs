using UnityEngine;

namespace Effect.Bow
{
	[ExecuteInEditMode]
	public class Bowstring : MonoBehaviour
	{
		[SerializeField]
		public GameObject BowstringPoint;

		[SerializeField]
		public float radius = 2f;

		private int Num = 3;

		public LineRenderer line;

		public GameObject[] NewPoint = new GameObject[2];

		private bool once = true;

		private void Reset()
		{
			base.gameObject.AddComponent<LineRenderer>();
			for (int i = 0; i < 2; i++)
			{
				NewPoint[i] = new GameObject("BowStringPoint_" + (i + 1));
				NewPoint[i].transform.parent = base.transform;
				if (i == 0)
				{
					NewPoint[0].transform.localPosition = new Vector3(0f, radius, 0f);
				}
				else
				{
					NewPoint[1].transform.localPosition = new Vector3(0f, 0f - radius, 0f);
				}
			}
			setLineRenderer();
		}

		private void Awake()
		{
			BowstringPoint = BowPoint.BPObject;
		}

		private void OnEnable()
		{
			if (once || BowstringPoint == null)
			{
				BowstringPoint = BowPoint.BPObject;
				once = false;
			}
		}

		private void Disable()
		{
			once = true;
		}

		private void Start()
		{
			OnEnable();
			line = GetComponent<LineRenderer>();
			line.SetVertexCount(Num);
		}

		private void LateUpdate()
		{
			setLineRenderer();
		}

		private void setLineRenderer()
		{
			line.SetPosition(0, NewPoint[0].transform.position);
			if (BowstringPoint != null)
			{
				line.SetPosition(1, BowstringPoint.transform.position);
			}
			else
			{
				line.SetPosition(1, base.transform.position);
			}
			line.SetPosition(2, NewPoint[1].transform.position);
		}
	}
}
