using TitanUtil;
using UnityEngine;

[RequireComponent(typeof(UIPanel))]
[ExecuteInEditMode]
public class UIScrollViewCircle : MonoBehaviour
{
	public delegate void OnDragFinished();

	public OnDragFinished onDragFinished;

	private Transform mTrans;

	private UIPanel mPanel;

	private Plane mPlane;

	private Vector3 mLastPos;

	public float ActivableAngle = 10f;

	private bool DragStart;

	private float mLastGridAngle;

	public UIGridCircle _grid;

	public UIPanel panel => mPanel;

	private void Awake()
	{
		mTrans = base.transform;
		mPanel = GetComponent<UIPanel>();
		if (mPanel.clipping == UIDrawCall.Clipping.None)
		{
			mPanel.clipping = UIDrawCall.Clipping.ConstrainButDontClip;
		}
	}

	private void Start()
	{
		if (_grid == null)
		{
			Log.Warn("You have to set the parameter for Grid, the file name must be [UIGridCircle]");
		}
	}

	[ContextMenu("Reset Clipping Position")]
	public void ResetPosition()
	{
		if (!NGUITools.GetActive(this))
		{
		}
	}

	public void Press(bool pressed)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject))
		{
			if (pressed)
			{
				mLastPos = UICamera.lastHit.point;
				mLastGridAngle = GetGridAngle(mLastPos);
				mPlane = new Plane(mTrans.rotation * Vector3.back, mLastPos);
				DragStart = true;
			}
			else if (onDragFinished != null)
			{
				onDragFinished();
			}
		}
	}

	private float GetGridAngle(Vector3 pos)
	{
		if (_grid != null)
		{
			return Vector3.Angle(new Vector3(0f, 1f, 0f), pos - _grid.transform.position);
		}
		return 0f;
	}

	public void Drag()
	{
		if (!base.enabled || !NGUITools.GetActive(base.gameObject) || !(_grid != null))
		{
			return;
		}
		Ray ray = UICamera.currentCamera.ScreenPointToRay(UICamera.currentTouch.pos);
		float enter = 0f;
		if (!mPlane.Raycast(ray, out enter))
		{
			return;
		}
		Vector3 point = ray.GetPoint(enter);
		float gridAngle = GetGridAngle(point);
		float num = mLastGridAngle - gridAngle;
		if (DragStart)
		{
			if (num > ActivableAngle)
			{
				_grid.IndexAngleOffset -= 1f;
				DragStart = false;
			}
			else if (num < 0f - ActivableAngle)
			{
				_grid.IndexAngleOffset += 1f;
				DragStart = false;
			}
		}
		_grid.repositionNow = true;
	}
}
