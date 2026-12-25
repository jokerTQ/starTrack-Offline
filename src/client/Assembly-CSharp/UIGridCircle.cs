using System.Collections.Generic;
using UnityEngine;

public class UIGridCircle : UIWidgetContainer
{
	public delegate void OnReposition();

	public float shrinkRate = 0.3f;

	public float cellSize = 15f;

	public float CellDistanct = 460f;

	public OnReposition onReposition;

	private bool mReposition;

	private bool mInitDone;

	public float DisplayStartAngle;

	public float DisplayAngleNum = 60f;

	private float DisplayAngleNumMax = 60f;

	private float DisplayAngleNumMin = 30f;

	public float IndexAngleOffset;

	private float IndexAngleOffsetSmooth;

	public float HideItemPosX;

	public float HideItemPosY;

	public bool repositionNow
	{
		set
		{
			if (value)
			{
				mReposition = true;
				base.enabled = true;
			}
		}
	}

	private void Init()
	{
		mInitDone = true;
	}

	private void Start()
	{
		if (!mInitDone)
		{
			Init();
		}
		Reposition();
		base.enabled = false;
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		IndexAngleOffsetSmooth = NGUIMath.SpringLerp(IndexAngleOffsetSmooth, IndexAngleOffset, 15f, deltaTime);
		if (Mathf.Abs(IndexAngleOffset - IndexAngleOffsetSmooth) <= 0.0001f)
		{
			IndexAngleOffsetSmooth = IndexAngleOffset;
		}
		mReposition = true;
		if (mReposition)
		{
			Reposition();
		}
	}

	public static int SortByName(Transform a, Transform b)
	{
		return string.Compare(a.name, b.name);
	}

	[ContextMenu("Execute")]
	public void Reposition()
	{
		if (Application.isPlaying && !mInitDone && NGUITools.GetActive(this))
		{
			mReposition = true;
		}
		else
		{
			if (cellSize == 0f)
			{
				return;
			}
			if (!mInitDone)
			{
				Init();
			}
			mReposition = false;
			Transform transform = base.transform;
			List<Transform> list = new List<Transform>();
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child != null)
				{
					list.Add(child);
				}
			}
			list.Sort(SortByName);
			DisplayAngleNum = Mathf.Abs(DisplayAngleNum);
			if (DisplayAngleNum >= DisplayAngleNumMax)
			{
				DisplayAngleNum = DisplayAngleNumMax;
			}
			if (DisplayAngleNum <= DisplayAngleNumMin)
			{
				DisplayAngleNum = DisplayAngleNumMin;
			}
			int count = list.Count;
			int num = Mathf.CeilToInt(DisplayAngleNum / cellSize);
			if (num < 2)
			{
				num = 2;
			}
			if (num > count / 2)
			{
				num = Mathf.FloorToInt(count / 2);
				cellSize = DisplayAngleNum / (float)(list.Count / 2);
			}
			if ((float)num * cellSize > 180f)
			{
				cellSize = 180 / num;
			}
			float num2 = IndexAngleOffsetSmooth % (float)count;
			if (num2 < 0f)
			{
				num2 = (float)count - Mathf.Abs(num2);
			}
			for (int i = 0; i < count; i++)
			{
				Transform transform2 = list[i];
				int num3 = CheckToShow(i, num, num2, count);
				float z = transform2.localPosition.z;
				Vector3 vector = new Vector3(0f, 0f, 0f);
				Quaternion quaternion = Quaternion.identity;
				float num4 = 0f;
				if (num3 == 1)
				{
					quaternion = Quaternion.AngleAxis(DisplayStartAngle - (num2 - (float)(i - count)) * cellSize, new Vector3(0f, 0f, -1f));
					num4 = Mathf.Abs(num2 - (float)(i - count));
				}
				if (num3 == 2)
				{
					quaternion = Quaternion.AngleAxis(DisplayStartAngle - (num2 - (float)(i + count)) * cellSize, new Vector3(0f, 0f, -1f));
					num4 = Mathf.Abs(num2 - (float)(i + count));
				}
				if (num3 == 3)
				{
					quaternion = Quaternion.AngleAxis(DisplayStartAngle - (num2 - (float)i) * cellSize, new Vector3(0f, 0f, -1f));
					num4 = Mathf.Abs(num2 - (float)i);
				}
				if (num4 >= 3f)
				{
					num4 = 3f;
				}
				Vector3 localPosition = vector + quaternion * (new Vector3(1f, 0f, 0f) * CellDistanct);
				localPosition.z = z;
				transform2.localPosition = localPosition;
				transform2.localScale = new Vector3(1f - shrinkRate * num4, 1f - shrinkRate * num4, 1f);
				if (num3 == 4)
				{
					transform2.localPosition = new Vector3(HideItemPosX, HideItemPosY, 0f);
				}
			}
			if (onReposition != null)
			{
				onReposition();
			}
		}
	}

	public int CheckToShow(int i, int viewobjnum, float viewstartindex, int listmax)
	{
		if (viewstartindex - (float)viewobjnum < 0f && (float)(i - listmax) >= viewstartindex - (float)viewobjnum)
		{
			return 1;
		}
		if (viewstartindex + (float)viewobjnum >= (float)listmax && (float)(i + listmax) <= viewstartindex + (float)viewobjnum)
		{
			return 2;
		}
		if ((float)i >= viewstartindex - (float)viewobjnum && (float)i <= viewstartindex + (float)viewobjnum)
		{
			return 3;
		}
		return 4;
	}
}
