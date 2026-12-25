using UnityEngine;

public class UIDragScrollViewCircle : MonoBehaviour
{
	public UIScrollViewCircle scrollView;

	[SerializeField]
	[HideInInspector]
	private UIScrollViewCircle draggablePanel;

	private Transform mTrans;

	private UIScrollViewCircle mScroll;

	private bool mAutoFind;

	private void OnEnable()
	{
		mTrans = base.transform;
		if (scrollView == null && draggablePanel != null)
		{
			scrollView = draggablePanel;
			draggablePanel = null;
		}
		FindScrollView();
	}

	private void FindScrollView()
	{
		UIScrollViewCircle uIScrollViewCircle = NGUITools.FindInParents<UIScrollViewCircle>(mTrans);
		if (scrollView == null)
		{
			scrollView = uIScrollViewCircle;
			mAutoFind = true;
		}
		else if (scrollView == uIScrollViewCircle)
		{
			mAutoFind = true;
		}
		mScroll = scrollView;
	}

	private void Start()
	{
		FindScrollView();
	}

	private void OnPress(bool pressed)
	{
		if (mAutoFind && mScroll != scrollView)
		{
			mScroll = scrollView;
			mAutoFind = false;
		}
		if ((bool)scrollView && base.enabled && NGUITools.GetActive(base.gameObject))
		{
			scrollView.Press(pressed);
			if (!pressed && mAutoFind)
			{
				scrollView = NGUITools.FindInParents<UIScrollViewCircle>(mTrans);
				mScroll = scrollView;
			}
		}
	}

	private void OnDrag(Vector2 delta)
	{
		if ((bool)scrollView)
		{
			scrollView.Drag();
		}
	}
}
