using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[AddComponentMenu("UJComponent/interaction/Custom Scroll View Item")]
public class UICustomScrollViewItem : MonoBehaviour
{
	public UICustomScrollView scrollView;

	[HideInInspector]
	[SerializeField]
	private UICustomScrollView draggablePanel;

	private Transform mTrans;

	private UICustomScrollView mScroll;

	private bool mAutoFind;

	private bool mStarted;

	private bool _mIsRuntimeCloned;

	[SerializeField]
	private int _itemIndex = -1;

	public int Index
	{
		get
		{
			return _itemIndex;
		}
		set
		{
			_itemIndex = ((value < 0) ? (-1) : value);
		}
	}

	public void SetIsRuntimeCloned()
	{
		_mIsRuntimeCloned = true;
	}

	public bool GetIsRuntimeCloned()
	{
		return _mIsRuntimeCloned;
	}

	private void OnEnable()
	{
		mTrans = base.transform;
		if (scrollView == null && draggablePanel != null)
		{
			scrollView = draggablePanel;
			draggablePanel = null;
		}
		if (mStarted && (mAutoFind || mScroll == null))
		{
			FindScrollView();
		}
	}

	private void Start()
	{
		mStarted = true;
		FindScrollView();
	}

	private void FindScrollView()
	{
		UICustomScrollView uICustomScrollView = NGUITools.FindInParents<UICustomScrollView>(mTrans);
		if (scrollView == null)
		{
			scrollView = uICustomScrollView;
			mAutoFind = true;
		}
		else if (scrollView == uICustomScrollView)
		{
			mAutoFind = true;
		}
		mScroll = scrollView;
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
				scrollView = NGUITools.FindInParents<UICustomScrollView>(mTrans);
				mScroll = scrollView;
			}
		}
	}

	private void OnDrag(Vector2 delta)
	{
		if ((bool)scrollView && NGUITools.GetActive(this))
		{
			scrollView.Drag();
		}
	}

	private void OnScroll(float delta)
	{
		if ((bool)scrollView && NGUITools.GetActive(this))
		{
			scrollView.Scroll(delta);
		}
	}
}
