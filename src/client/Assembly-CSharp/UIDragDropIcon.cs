using System;
using TitanUtil;
using UnityEngine;

public class UIDragDropIcon : UIDragDropItem
{
	public enum PositionAfterRelease
	{
		Original,
		Target
	}

	public delegate void OnRelease(GameObject go, GameObject surface);

	public OnRelease onRelease;

	public Transform startTransform;

	public PositionAfterRelease positionAfterRelease;

	protected override void OnDragDropRelease(GameObject surface)
	{
		if (positionAfterRelease == PositionAfterRelease.Target)
		{
			UIDragDropContainer uIDragDropContainer = ((!surface) ? null : NGUITools.FindInParents<UIDragDropContainer>(surface));
			if (uIDragDropContainer != null)
			{
				mTrans.parent = ((!(uIDragDropContainer.reparentTarget != null)) ? uIDragDropContainer.transform : uIDragDropContainer.reparentTarget);
				Vector3 localPosition = mTrans.localPosition;
				localPosition.z = 0f;
				mTrans.localPosition = localPosition;
			}
			else
			{
				mTrans.parent = mParent;
			}
		}
		else
		{
			mTrans.parent = mParent;
			mTrans.localPosition = startTransform.localPosition;
		}
		if (onRelease != null)
		{
			try
			{
				onRelease(base.gameObject, surface);
			}
			catch (Exception ex)
			{
				Log.Error($"Failed to invoke user callback: {ex.ToString()}");
			}
		}
	}
}
