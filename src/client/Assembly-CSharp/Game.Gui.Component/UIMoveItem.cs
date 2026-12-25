using Game.Core.Event;
using Game.Core.Extension;
using Game.Gui.Event;
using UnityEngine;

namespace Game.Gui.Component
{
	public class UIMoveItem : MonoBehaviour
	{
		public enum Restriction
		{
			None,
			Horizontal,
			Vertical,
			PressAndHold
		}

		public Restriction restriction;

		public GameObject mGameObject;

		public EventDispatcher<MoveItemEvent> Event = new EventDispatcher<MoveItemEvent>();

		[HideInInspector]
		public float pressAndHoldDelay = 1f;

		[HideInInspector]
		public bool cloneOnDrag;

		protected Transform mTrans;

		protected Transform mParent;

		protected Collider mCollider;

		protected UIButton mButton;

		protected UIRoot mRoot;

		protected UIGrid mGrid;

		protected UITable mTable;

		protected int mTouchID = int.MinValue;

		protected float mPressTime;

		protected UIDragScrollView mDragScrollView;

		private Camera uiCamera;

		private float _longPressSec = 0.5f;

		private bool _isDecision;

		private bool _isDragging;

		private bool _isLongPress;

		protected UIMoveItem sourceUIMoveItem;

		protected virtual void Start()
		{
			mTrans = base.transform;
			mCollider = base.collider;
			mButton = GetComponent<UIButton>();
			mDragScrollView = GetComponent<UIDragScrollView>();
			if (uiCamera == null)
			{
				uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
			}
		}

		private void Update()
		{
			if (Input.GetMouseButtonUp(1) && cloneOnDrag)
			{
				Object.Destroy(base.gameObject);
			}
		}

		private void FixedUpdate()
		{
			if (_isDecision && RealTime.time >= mPressTime + _longPressSec)
			{
				_isLongPress = true;
				Event.Dispatch(MoveItemEvent.ITEM_ON_LONG_PRESS, new MoveItemEvent(base.gameObject, null));
				_isDragging = false;
				_isDecision = false;
			}
		}

		private void OnPress(bool isPressed)
		{
			if (isPressed)
			{
				LongPressDecision(execute: true);
				return;
			}
			LongPressDecision(execute: false);
			_isDragging = false;
		}

		private void OnDragStart()
		{
			if (!base.enabled || mTouchID != int.MinValue)
			{
				return;
			}
			LongPressDecision(execute: false);
			_isDragging = true;
			if (restriction != 0)
			{
				if (restriction == Restriction.Horizontal)
				{
					Vector2 totalDelta = UICamera.currentTouch.totalDelta;
					if (Mathf.Abs(totalDelta.x) < Mathf.Abs(totalDelta.y))
					{
						return;
					}
				}
				else if (restriction == Restriction.Vertical)
				{
					Vector2 totalDelta2 = UICamera.currentTouch.totalDelta;
					if (Mathf.Abs(totalDelta2.x) > Mathf.Abs(totalDelta2.y))
					{
						return;
					}
				}
				else if (restriction == Restriction.PressAndHold && mPressTime + pressAndHoldDelay > RealTime.time)
				{
					return;
				}
			}
			if (_isLongPress)
			{
				return;
			}
			if (mGameObject != null)
			{
				GameObject gameObject = base.transform.parent.gameObject.AddChild(mGameObject);
				GetMousePosition(gameObject.transform);
				gameObject.SetGoActive(bActive: true);
				gameObject.transform.localRotation = mGameObject.transform.localRotation;
				gameObject.transform.localScale = mGameObject.transform.localScale;
				UIButtonColor component = gameObject.GetComponent<UIButtonColor>();
				if (component != null)
				{
					component.defaultColor = GetComponent<UIButtonColor>().defaultColor;
				}
				UICamera.currentTouch.dragged = gameObject;
				UIMoveItem orAddComponent = gameObject.GetOrAddComponent<UIMoveItem>();
				orAddComponent.Start();
				orAddComponent.OnDragDropStart();
				orAddComponent.cloneOnDrag = true;
				orAddComponent.sourceUIMoveItem = this;
				Event.Dispatch(MoveItemEvent.ITEM_ON_DRAG, new MoveItemEvent(base.gameObject, orAddComponent.gameObject));
			}
			else
			{
				OnDragDropStart();
			}
		}

		private void OnDrag(Vector2 delta)
		{
			if (base.enabled && mTouchID == UICamera.currentTouchID)
			{
				OnDragDropMove((Vector3)delta * mRoot.pixelSizeAdjustment);
			}
		}

		private void OnDragEnd()
		{
			if (base.enabled && mTouchID == UICamera.currentTouchID)
			{
				OnDragDropRelease(UICamera.hoveredObject);
				_isLongPress = false;
			}
		}

		private void OnApplicationFocus(bool focusStatus)
		{
			if (!focusStatus && cloneOnDrag)
			{
				Object.Destroy(base.gameObject);
			}
		}

		protected virtual void OnDragDropStart()
		{
			if (mDragScrollView != null)
			{
				mDragScrollView.enabled = false;
			}
			if (mButton != null)
			{
				mButton.isEnabled = false;
			}
			else if (mCollider != null)
			{
				mCollider.enabled = false;
			}
			mTouchID = UICamera.currentTouchID;
			mParent = mTrans.parent;
			mRoot = NGUITools.FindInParents<UIRoot>(mParent);
			mGrid = NGUITools.FindInParents<UIGrid>(mParent);
			mTable = NGUITools.FindInParents<UITable>(mParent);
			if (UIDragDropRoot.root != null)
			{
				mTrans.parent = UIDragDropRoot.root;
			}
			Vector3 localPosition = mTrans.localPosition;
			localPosition.z = 0f;
			mTrans.localPosition = localPosition;
			TweenPosition component = GetComponent<TweenPosition>();
			if (component != null)
			{
				component.enabled = false;
			}
			SpringPosition component2 = GetComponent<SpringPosition>();
			if (component2 != null)
			{
				component2.enabled = false;
			}
			NGUITools.MarkParentAsChanged(base.gameObject);
			if (mTable != null)
			{
				mTable.repositionNow = true;
			}
			if (mGrid != null)
			{
				mGrid.repositionNow = true;
			}
		}

		protected virtual void OnDragDropMove(Vector3 delta)
		{
			UIMoveItem uIMoveItem = ((!(sourceUIMoveItem != null)) ? this : sourceUIMoveItem);
			GetMousePosition(mTrans);
			uIMoveItem.Event.Dispatch(MoveItemEvent.ITEM_ON_MOVE, new MoveItemEvent(uIMoveItem.gameObject, base.gameObject));
		}

		protected virtual void OnDragDropRelease(GameObject surface)
		{
			UIDragDropContainer uIDragDropContainer = ((!surface) ? null : NGUITools.FindInParents<UIDragDropContainer>(surface));
			UIMoveItem uIMoveItem = ((!(sourceUIMoveItem != null)) ? this : sourceUIMoveItem);
			if (uIDragDropContainer != null)
			{
				uIMoveItem.Event.Dispatch(MoveItemEvent.ITEM_ON_DROP, new MoveItemEvent(uIMoveItem.gameObject, base.gameObject, uIDragDropContainer.gameObject));
			}
			else
			{
				uIMoveItem.Event.Dispatch(MoveItemEvent.ITEM_ON_DROP, new MoveItemEvent(uIMoveItem.gameObject, base.gameObject, null));
			}
			if (!cloneOnDrag)
			{
				mTouchID = int.MinValue;
				if (mButton != null)
				{
					mButton.isEnabled = true;
				}
				else if (mCollider != null)
				{
					mCollider.enabled = true;
				}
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
				mParent = mTrans.parent;
				mGrid = NGUITools.FindInParents<UIGrid>(mParent);
				mTable = NGUITools.FindInParents<UITable>(mParent);
				if (mDragScrollView != null)
				{
					mDragScrollView.enabled = true;
				}
				NGUITools.MarkParentAsChanged(base.gameObject);
				if (mTable != null)
				{
					mTable.repositionNow = true;
				}
				if (mGrid != null)
				{
					mGrid.repositionNow = true;
				}
			}
			else
			{
				cloneOnDrag = false;
				NGUITools.Destroy(base.gameObject);
			}
		}

		private void GetMousePosition(Transform trans)
		{
			Vector3 mousePosition = Input.mousePosition;
			if (uiCamera != null)
			{
				mousePosition.x = Mathf.Clamp01(mousePosition.x / (float)Screen.width);
				mousePosition.y = Mathf.Clamp01(mousePosition.y / (float)Screen.height);
				trans.position = uiCamera.ViewportToWorldPoint(mousePosition);
			}
			else
			{
				mousePosition.x -= (float)Screen.width * 0.5f;
				mousePosition.y -= (float)Screen.height * 0.5f;
				mousePosition.x = Mathf.Round(mousePosition.x);
				mousePosition.y = Mathf.Round(mousePosition.y);
				trans.localPosition = mousePosition;
			}
		}

		private void LongPressDecision(bool execute)
		{
			if (execute)
			{
				_isDecision = true;
				mPressTime = RealTime.time;
				_isLongPress = false;
			}
			else
			{
				_isDecision = false;
				mPressTime = 0f;
			}
		}
	}
}
