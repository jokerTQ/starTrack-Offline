using System;
using TitanUtil;
using UnityEngine;

[AddComponentMenu("UJComponent/interaction/Custom Scroll View")]
[ExecuteInEditMode]
[RequireComponent(typeof(UIPanel))]
public class UICustomScrollView : MonoBehaviour
{
	public enum Movement
	{
		Horizontal,
		Vertical,
		Unrestricted,
		Custom
	}

	public enum DragEffect
	{
		None,
		Momentum,
		MomentumAndSpring
	}

	public enum ShowCondition
	{
		Always,
		OnlyIfNeeded,
		WhenDragging
	}

	public delegate void OnDragNotification();

	public delegate void OnItemUpdate(Transform obj, int index);

	public delegate void OnItemUpdate<T>(T obj, int index) where T : Component;

	public static BetterList<UICustomScrollView> list = new BetterList<UICustomScrollView>();

	public Movement movement;

	public DragEffect dragEffect = DragEffect.MomentumAndSpring;

	public bool restrictWithinPanel = true;

	public bool disableDragIfFits;

	public bool smoothDragStart = true;

	public bool iOSDragEmulation = true;

	public float scrollWheelFactor = 0.25f;

	public float momentumAmount = 35f;

	public UIProgressBar horizontalScrollBar;

	public UIProgressBar verticalScrollBar;

	public ShowCondition showScrollBars = ShowCondition.OnlyIfNeeded;

	public Vector2 customMovement = new Vector2(1f, 0f);

	public UIWidget.Pivot contentPivot;

	public OnDragNotification onDragStarted;

	public OnDragNotification onDragFinished;

	public OnDragNotification onMomentumMove;

	public OnDragNotification onStoppedMoving;

	public bool UseMaxPerLine;

	[HideInInspector]
	[SerializeField]
	private Vector3 scale = new Vector3(1f, 0f, 0f);

	[HideInInspector]
	[SerializeField]
	private Vector2 relativePositionOnReset = Vector2.zero;

	private Transform mTrans;

	private UIPanel mPanel;

	private SpringPanel mSp;

	private Plane mPlane;

	private Vector3 mLastPos;

	private bool mPressed;

	private Vector3 mMomentum = Vector3.zero;

	private float mScroll;

	private Bounds mBounds;

	private bool mCalculatedBounds;

	private bool mShouldMove;

	private bool mIgnoreCallbacks;

	private int mDragID = -10;

	private Vector2 mDragStartOffset = Vector2.zero;

	private bool mDragStarted;

	private UICustomGrid _grid;

	private int _realItemNum;

	private Vector2 _defaultOffset = Vector2.zero;

	private Vector3 _leftTopPos = Vector3.zero;

	private bool mCalculateLeftTopPos;

	private float _horizontalScrollValue;

	private float _verticalScrollValue;

	protected OnItemUpdate onItemUpdate;

	private static float old_x;

	private static float old_y;

	[NonSerialized]
	private bool mStarted;

	private int previousItemNum;

	private bool vOnlyIfneeded;

	private bool hOnlyIfneeded;

	public UIPanel panel => mPanel;

	public bool isDragging => mPressed && mDragStarted;

	public virtual Bounds bounds
	{
		get
		{
			if (!mCalculatedBounds)
			{
				mCalculatedBounds = true;
				mTrans = base.transform;
				mBounds = NGUIMath.CalculateRelativeWidgetBounds(mTrans, mTrans);
			}
			if (!mCalculateLeftTopPos)
			{
				mCalculateLeftTopPos = true;
				_leftTopPos = new Vector3(mBounds.min.x, mBounds.max.y, 0f);
			}
			return mBounds;
		}
	}

	public bool canMoveHorizontally => movement == Movement.Horizontal || movement == Movement.Unrestricted || (movement == Movement.Custom && customMovement.x != 0f);

	public bool canMoveVertically => movement == Movement.Vertical || movement == Movement.Unrestricted || (movement == Movement.Custom && customMovement.y != 0f);

	public virtual bool shouldMoveHorizontally
	{
		get
		{
			float num = GetCustomBounds().size.x;
			if (mPanel.clipping == UIDrawCall.Clipping.SoftClip)
			{
				num += mPanel.clipSoftness.x * 2f;
			}
			return Mathf.RoundToInt(num - mPanel.width) > 0;
		}
	}

	public virtual bool shouldMoveVertically
	{
		get
		{
			float num = GetCustomBounds().size.y;
			if (mPanel.clipping == UIDrawCall.Clipping.SoftClip)
			{
				num += mPanel.clipSoftness.y * 2f;
			}
			return Mathf.RoundToInt(num - mPanel.height) > 0;
		}
	}

	protected virtual bool shouldMove
	{
		get
		{
			if (!disableDragIfFits)
			{
				return true;
			}
			if (mPanel == null)
			{
				mPanel = GetComponent<UIPanel>();
			}
			Vector4 finalClipRegion = mPanel.finalClipRegion;
			Bounds customBounds = GetCustomBounds();
			float num = ((finalClipRegion.z != 0f) ? (finalClipRegion.z * 0.5f) : ((float)Screen.width));
			float num2 = ((finalClipRegion.w != 0f) ? (finalClipRegion.w * 0.5f) : ((float)Screen.height));
			if (canMoveHorizontally)
			{
				if (customBounds.min.x < finalClipRegion.x - num)
				{
					return true;
				}
				if (customBounds.max.x > finalClipRegion.x + num)
				{
					return true;
				}
			}
			if (canMoveVertically)
			{
				if (customBounds.min.y < finalClipRegion.y - num2)
				{
					return true;
				}
				if (customBounds.max.y > finalClipRegion.y + num2)
				{
					return true;
				}
			}
			return false;
		}
	}

	public Vector3 currentMomentum
	{
		get
		{
			return mMomentum;
		}
		set
		{
			mMomentum = value;
			mShouldMove = true;
		}
	}

	public int RealItemNum
	{
		get
		{
			return _realItemNum;
		}
		set
		{
			_realItemNum = value;
		}
	}

	public UICustomGrid Grid => _grid;

	public float HorizontalScrollValue => _horizontalScrollValue;

	public float VerticalScrollValue => _verticalScrollValue;

	public bool IsHorizontalMax => !canMoveHorizontally || HorizontalScrollValue >= 1f - 1f / (float)RealItemNum / 2f;

	public bool IsHorizontalMin => !canMoveHorizontally || HorizontalScrollValue <= 1f / (float)RealItemNum / 2f;

	public bool IsVerticalMax => !canMoveVertically || VerticalScrollValue >= 1f - 1f / (float)RealItemNum / 2f;

	public bool IsVerticalMin => !canMoveVertically || VerticalScrollValue <= 1f / (float)RealItemNum / 2f;

	public bool IsScrollEnd => (IsHorizontalMax && IsVerticalMax) || (IsHorizontalMin && IsVerticalMin);

	public Bounds GetCustomBounds()
	{
		if (_grid == null)
		{
			return bounds;
		}
		Bounds result = bounds;
		if (_realItemNum == 0)
		{
			mCalculatedBounds = false;
			return result;
		}
		int num = ((!UseMaxPerLine) ? _realItemNum : Mathf.CeilToInt((float)_realItemNum * 1f / (float)_grid.maxPerLine));
		float num2;
		float num3;
		if (movement == Movement.Horizontal)
		{
			num2 = _grid.cellWidth * (float)num;
			num3 = _grid.cellHeight;
		}
		else
		{
			if (movement != Movement.Vertical)
			{
				return bounds;
			}
			num2 = _grid.cellWidth;
			num3 = _grid.cellHeight * (float)num;
		}
		Vector3 center = new Vector3(_leftTopPos.x + num2 / 2f, _leftTopPos.y - num3 / 2f, 0f);
		Vector3 size = new Vector3(num2, num3, 0f);
		return new Bounds(center, size);
	}

	private void Awake()
	{
		mTrans = base.transform;
		mPanel = GetComponent<UIPanel>();
		_defaultOffset.x = mPanel.clipOffset.x;
		_defaultOffset.y = mPanel.clipOffset.y;
		mSp = GetComponent<SpringPanel>();
		if (mPanel.clipping == UIDrawCall.Clipping.None)
		{
			mPanel.clipping = UIDrawCall.Clipping.ConstrainButDontClip;
		}
		if (movement != Movement.Custom && scale.sqrMagnitude > 0.001f)
		{
			scale = Vector3.zero;
		}
		if (contentPivot == UIWidget.Pivot.TopLeft && relativePositionOnReset != Vector2.zero)
		{
			contentPivot = NGUIMath.GetPivot(new Vector2(relativePositionOnReset.x, 1f - relativePositionOnReset.y));
			relativePositionOnReset = Vector2.zero;
		}
		if (_grid == null)
		{
			_grid = GetComponentInChildren<UICustomGrid>();
			if (_grid == null)
			{
				Log.Warn(base.name + " Don't have UICustomGrid child.", this);
			}
		}
	}

	private void OnEnable()
	{
		list.Add(this);
		if (mStarted && Application.isPlaying)
		{
			CheckScrollbars();
		}
	}

	private void OnDisable()
	{
		list.Remove(this);
		mPressed = false;
	}

	protected virtual void Start()
	{
		mStarted = true;
		if (Application.isPlaying)
		{
			CheckScrollbars();
		}
	}

	private void CheckScrollbars()
	{
		if (horizontalScrollBar != null)
		{
			EventDelegate.Add(horizontalScrollBar.onChange, OnScrollBar);
			horizontalScrollBar.BroadcastMessage("CacheDefaultColor", SendMessageOptions.DontRequireReceiver);
			horizontalScrollBar.alpha = ((showScrollBars != 0 && !shouldMoveHorizontally) ? 0f : 1f);
		}
		if (verticalScrollBar != null)
		{
			EventDelegate.Add(verticalScrollBar.onChange, OnScrollBar);
			verticalScrollBar.BroadcastMessage("CacheDefaultColor", SendMessageOptions.DontRequireReceiver);
			verticalScrollBar.alpha = ((showScrollBars != 0 && !shouldMoveVertically) ? 0f : 1f);
		}
	}

	public bool RestrictWithinBounds(bool instant)
	{
		return RestrictWithinBounds(instant, horizontal: true, vertical: true);
	}

	public bool RestrictWithinBounds(bool instant, bool horizontal, bool vertical)
	{
		Bounds customBounds = GetCustomBounds();
		Vector3 vector = mPanel.CalculateConstrainOffset(customBounds.min, customBounds.max);
		if (!horizontal)
		{
			vector.x = 0f;
		}
		if (!vertical)
		{
			vector.y = 0f;
		}
		if (vector.sqrMagnitude > 0.1f)
		{
			if (!instant && dragEffect == DragEffect.MomentumAndSpring)
			{
				Vector3 pos = mTrans.localPosition + vector;
				pos.x = Mathf.Round(pos.x);
				pos.y = Mathf.Round(pos.y);
				mSp = SpringPanel.Begin(mPanel.gameObject, pos, 13f);
				mSp.strength = 8f;
			}
			else
			{
				MoveRelative(vector);
				if (Mathf.Abs(vector.x) > 0.01f)
				{
					mMomentum.x = 0f;
				}
				if (Mathf.Abs(vector.y) > 0.01f)
				{
					mMomentum.y = 0f;
				}
				if (Mathf.Abs(vector.z) > 0.01f)
				{
					mMomentum.z = 0f;
				}
				mScroll = 0f;
			}
			return true;
		}
		return false;
	}

	public void DisableSpring()
	{
		if (mSp != null)
		{
			mSp.enabled = false;
		}
	}

	public void UpdateScrollbars()
	{
		UpdateScrollValue(recalculateBounds: true, updateScrollbars: true);
	}

	public virtual void UpdateScrollValue(bool recalculateBounds, bool updateScrollbars)
	{
		if (mPanel == null)
		{
			return;
		}
		if (recalculateBounds)
		{
			mShouldMove = shouldMove;
		}
		Bounds customBounds = GetCustomBounds();
		Vector2 vector = customBounds.min;
		Vector2 vector2 = customBounds.max;
		if (canMoveHorizontally && vector2.x > vector.x)
		{
			Vector4 finalClipRegion = mPanel.finalClipRegion;
			int num = Mathf.RoundToInt(finalClipRegion.z);
			if (((uint)num & (true ? 1u : 0u)) != 0)
			{
				num--;
			}
			float f = (float)num * 0.5f;
			f = Mathf.Round(f);
			if (mPanel.clipping == UIDrawCall.Clipping.SoftClip)
			{
				f -= mPanel.clipSoftness.x;
			}
			float contentSize = vector2.x - vector.x;
			float viewSize = f * 2f;
			float x = vector.x;
			float x2 = vector2.x;
			float num2 = finalClipRegion.x - f;
			float num3 = finalClipRegion.x + f;
			x = num2 - x;
			x2 -= num3;
			if (updateScrollbars)
			{
				_horizontalScrollValue = UpdateScrollValue(horizontalScrollBar, x, x2, contentSize, viewSize, inverted: false);
			}
			else
			{
				_horizontalScrollValue = UpdateScrollValue(null, x, x2, contentSize, viewSize, inverted: false);
			}
		}
		if (canMoveVertically && vector2.y > vector.y)
		{
			Vector4 finalClipRegion2 = mPanel.finalClipRegion;
			int num4 = Mathf.RoundToInt(finalClipRegion2.w);
			if (((uint)num4 & (true ? 1u : 0u)) != 0)
			{
				num4--;
			}
			float f2 = (float)num4 * 0.5f;
			f2 = Mathf.Round(f2);
			if (mPanel.clipping == UIDrawCall.Clipping.SoftClip)
			{
				f2 -= mPanel.clipSoftness.y;
			}
			float contentSize2 = vector2.y - vector.y;
			float viewSize2 = f2 * 2f;
			float y = vector.y;
			float y2 = vector2.y;
			float num5 = finalClipRegion2.y - f2;
			float num6 = finalClipRegion2.y + f2;
			y = num5 - y;
			y2 -= num6;
			if (updateScrollbars)
			{
				_verticalScrollValue = UpdateScrollValue(verticalScrollBar, y, y2, contentSize2, viewSize2, inverted: true);
			}
			else
			{
				_verticalScrollValue = UpdateScrollValue(null, y, y2, contentSize2, viewSize2, inverted: true);
			}
		}
	}

	protected float UpdateScrollValue(UIProgressBar slider, float contentMin, float contentMax, float contentSize, float viewSize, bool inverted)
	{
		mIgnoreCallbacks = true;
		float num;
		float num2;
		if (viewSize < contentSize)
		{
			contentMin = Mathf.Clamp01(contentMin / contentSize);
			contentMax = Mathf.Clamp01(contentMax / contentSize);
			num = contentMin + contentMax;
			num2 = (inverted ? ((!(num > 0.001f)) ? 0f : (1f - contentMin / num)) : ((!(num > 0.001f)) ? 1f : (contentMin / num)));
		}
		else
		{
			contentMin = Mathf.Clamp01((0f - contentMin) / contentSize);
			contentMax = Mathf.Clamp01((0f - contentMax) / contentSize);
			num = contentMin + contentMax;
			num2 = (inverted ? ((!(num > 0.001f)) ? 0f : (1f - contentMin / num)) : ((!(num > 0.001f)) ? 1f : (contentMin / num)));
			if (contentSize > 0f)
			{
				contentMin = Mathf.Clamp01(contentMin / contentSize);
				contentMax = Mathf.Clamp01(contentMax / contentSize);
				num = contentMin + contentMax;
			}
		}
		if (slider != null)
		{
			slider.value = num2;
			UIScrollBar uIScrollBar = slider as UIScrollBar;
			if (uIScrollBar != null)
			{
				uIScrollBar.barSize = 1f - num;
			}
		}
		mIgnoreCallbacks = false;
		return num2;
	}

	public virtual void SetDragAmount(float x, float y, bool updateScrollbars)
	{
		if (mPanel == null)
		{
			mPanel = GetComponent<UIPanel>();
		}
		DisableSpring();
		Bounds customBounds = GetCustomBounds();
		if (customBounds.min.x == customBounds.max.x || customBounds.min.y == customBounds.max.y)
		{
			return;
		}
		Vector4 finalClipRegion = mPanel.finalClipRegion;
		float num = finalClipRegion.z * 0.5f;
		float num2 = finalClipRegion.w * 0.5f;
		float num3 = customBounds.min.x + num;
		float num4 = customBounds.max.x - num;
		float num5 = customBounds.min.y + num2;
		float num6 = customBounds.max.y - num2;
		if (mPanel.clipping == UIDrawCall.Clipping.SoftClip)
		{
			num3 -= mPanel.clipSoftness.x;
			num4 += mPanel.clipSoftness.x;
			num5 -= mPanel.clipSoftness.y;
			num6 += mPanel.clipSoftness.y;
		}
		float num7 = Mathf.Lerp(num3, num4, x);
		float num8 = Mathf.Lerp(num6, num5, y);
		Vector3 localPosition = mTrans.localPosition;
		if (canMoveHorizontally)
		{
			localPosition.x += finalClipRegion.x - num7;
		}
		if (canMoveVertically)
		{
			localPosition.y += finalClipRegion.y - num8;
		}
		mTrans.localPosition = localPosition;
		if (canMoveHorizontally)
		{
			finalClipRegion.x = num7;
		}
		if (canMoveVertically)
		{
			finalClipRegion.y = num8;
		}
		Vector4 baseClipRegion = mPanel.baseClipRegion;
		mPanel.clipOffset = new Vector2(finalClipRegion.x - baseClipRegion.x, finalClipRegion.y - baseClipRegion.y);
		UpdateScrollValue(mDragID == -10, updateScrollbars);
		if (!(_grid != null) || _realItemNum <= _grid.GetItemCount())
		{
			return;
		}
		int num9 = 0;
		int itemCount = _grid.GetItemCount();
		bool flag = false;
		if (movement == Movement.Horizontal)
		{
			float num10 = (int)Mathf.Floor(x * (float)_realItemNum);
			num9 = (int)Mathf.Ceil(num10 - (float)(itemCount / 2));
			flag = true;
		}
		else if (movement == Movement.Vertical)
		{
			float num10 = (int)Mathf.Floor(y * (float)_realItemNum);
			num9 = (int)Mathf.Ceil(num10 - (float)(itemCount / 2));
			flag = true;
		}
		if (flag)
		{
			if (num9 < 0)
			{
				num9 = 0;
			}
			else if (num9 + itemCount >= _realItemNum)
			{
				num9 = _realItemNum - _grid.GetItemCount();
			}
			_grid.ShowItemByIndex(num9);
		}
	}

	public void InvalidateBounds()
	{
		mCalculatedBounds = false;
	}

	[ContextMenu("Reset Clipping Position")]
	public void ResetPosition()
	{
		if (NGUITools.GetActive(this))
		{
			if (_grid != null)
			{
				_grid.Reposition();
			}
			mCalculatedBounds = false;
			mCalculateLeftTopPos = false;
			Vector2 pivotOffset = NGUIMath.GetPivotOffset(contentPivot);
			SetDragAmount(pivotOffset.x, 1f - pivotOffset.y, updateScrollbars: false);
			SetDragAmount(pivotOffset.x, 1f - pivotOffset.y, updateScrollbars: true);
		}
	}

	public void UpdatePosition()
	{
		if (!mIgnoreCallbacks && (horizontalScrollBar != null || verticalScrollBar != null))
		{
			mIgnoreCallbacks = true;
			mCalculatedBounds = false;
			Vector2 pivotOffset = NGUIMath.GetPivotOffset(contentPivot);
			float x = ((!(horizontalScrollBar != null)) ? pivotOffset.x : horizontalScrollBar.value);
			float y = ((!(verticalScrollBar != null)) ? (1f - pivotOffset.y) : verticalScrollBar.value);
			SetDragAmount(x, y, updateScrollbars: false);
			UpdateScrollValue(recalculateBounds: true, updateScrollbars: true);
			mIgnoreCallbacks = false;
		}
	}

	public void OnScrollBar()
	{
		if (!mIgnoreCallbacks)
		{
			mIgnoreCallbacks = true;
			float x = ((!(horizontalScrollBar != null)) ? 0f : horizontalScrollBar.value);
			float y = ((!(verticalScrollBar != null)) ? 0f : verticalScrollBar.value);
			SetDragAmount(x, y, updateScrollbars: false);
			mIgnoreCallbacks = false;
		}
	}

	public virtual void MoveRelative(Vector3 relative)
	{
		mTrans.localPosition += relative;
		if (_grid != null)
		{
			_grid.CalculateShouldShowItem(relative);
		}
		Vector2 clipOffset = mPanel.clipOffset;
		clipOffset.x -= relative.x;
		clipOffset.y -= relative.y;
		mPanel.clipOffset = clipOffset;
		UpdateScrollValue(recalculateBounds: false, updateScrollbars: true);
	}

	public void MoveAbsolute(Vector3 absolute)
	{
		Vector3 vector = mTrans.InverseTransformPoint(absolute);
		Vector3 vector2 = mTrans.InverseTransformPoint(Vector3.zero);
		MoveRelative(vector - vector2);
	}

	public void ResetBounds()
	{
		mCalculatedBounds = false;
	}

	public void Press(bool pressed)
	{
		if (smoothDragStart && pressed)
		{
			mDragStarted = false;
			mDragStartOffset = Vector2.zero;
		}
		if (!base.enabled || !NGUITools.GetActive(base.gameObject))
		{
			return;
		}
		if (!pressed && mDragID == UICamera.currentTouchID)
		{
			mDragID = -10;
		}
		mCalculatedBounds = false;
		mShouldMove = shouldMove;
		if (!mShouldMove)
		{
			return;
		}
		mPressed = pressed;
		if (pressed)
		{
			mMomentum = Vector3.zero;
			mScroll = 0f;
			DisableSpring();
			mLastPos = UICamera.lastWorldPosition;
			mPlane = new Plane(mTrans.rotation * Vector3.back, mLastPos);
			Vector2 clipOffset = mPanel.clipOffset;
			clipOffset.x = Mathf.Round(clipOffset.x);
			clipOffset.y = Mathf.Round(clipOffset.y);
			mPanel.clipOffset = clipOffset;
			Vector3 localPosition = mTrans.localPosition;
			localPosition.x = Mathf.Round(localPosition.x);
			localPosition.y = Mathf.Round(localPosition.y);
			mTrans.localPosition = localPosition;
		}
		else
		{
			if (restrictWithinPanel && mPanel.clipping != 0)
			{
				RestrictWithinBounds(dragEffect == DragEffect.None, canMoveHorizontally, canMoveVertically);
			}
			if (onDragFinished != null)
			{
				onDragFinished();
			}
			if (!mShouldMove && onStoppedMoving != null)
			{
				onStoppedMoving();
			}
		}
	}

	public void Drag()
	{
		if (!base.enabled || !NGUITools.GetActive(base.gameObject) || !mShouldMove)
		{
			return;
		}
		if (mDragID == -10)
		{
			mDragID = UICamera.currentTouchID;
		}
		UICamera.currentTouch.clickNotification = UICamera.ClickNotification.BasedOnDelta;
		if (smoothDragStart && !mDragStarted)
		{
			mDragStarted = true;
			mDragStartOffset = UICamera.currentTouch.totalDelta;
			if (onDragStarted != null)
			{
				onDragStarted();
			}
		}
		Ray ray = ((!smoothDragStart) ? UICamera.currentCamera.ScreenPointToRay(UICamera.currentTouch.pos) : UICamera.currentCamera.ScreenPointToRay(UICamera.currentTouch.pos - mDragStartOffset));
		float enter = 0f;
		if (!mPlane.Raycast(ray, out enter))
		{
			return;
		}
		Vector3 point = ray.GetPoint(enter);
		Vector3 vector = point - mLastPos;
		mLastPos = point;
		if (vector.x != 0f || vector.y != 0f || vector.z != 0f)
		{
			vector = mTrans.InverseTransformDirection(vector);
			if (movement == Movement.Horizontal)
			{
				vector.y = 0f;
				vector.z = 0f;
			}
			else if (movement == Movement.Vertical)
			{
				vector.x = 0f;
				vector.z = 0f;
			}
			else if (movement == Movement.Unrestricted)
			{
				vector.z = 0f;
			}
			else
			{
				vector.Scale(customMovement);
			}
			vector = mTrans.TransformDirection(vector);
		}
		if (dragEffect == DragEffect.None)
		{
			mMomentum = Vector3.zero;
		}
		else
		{
			mMomentum = Vector3.Lerp(mMomentum, mMomentum + vector * (0.01f * momentumAmount), 0.67f);
		}
		if (!iOSDragEmulation || dragEffect != DragEffect.MomentumAndSpring)
		{
			MoveAbsolute(vector);
		}
		else if (mPanel.CalculateConstrainOffset(bounds.min, bounds.max).magnitude > 1f)
		{
			MoveAbsolute(vector * 0.5f);
			mMomentum *= 0.5f;
		}
		else
		{
			MoveAbsolute(vector);
		}
		if (restrictWithinPanel && mPanel.clipping != 0 && dragEffect != DragEffect.MomentumAndSpring)
		{
			RestrictWithinBounds(instant: true, canMoveHorizontally, canMoveVertically);
		}
	}

	public void Scroll(float delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && scrollWheelFactor != 0f)
		{
			DisableSpring();
			mShouldMove = shouldMove;
			if (Mathf.Sign(mScroll) != Mathf.Sign(delta))
			{
				mScroll = 0f;
			}
			mScroll += delta * scrollWheelFactor;
		}
	}

	private void LateUpdate()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		float deltaTime = RealTime.deltaTime;
		if (showScrollBars != 0 && ((bool)verticalScrollBar || (bool)horizontalScrollBar))
		{
			bool flag = false;
			bool flag2 = false;
			if (RealItemNum != previousItemNum)
			{
				previousItemNum = RealItemNum;
				vOnlyIfneeded = shouldMoveVertically;
				hOnlyIfneeded = shouldMoveHorizontally;
			}
			if (showScrollBars != ShowCondition.WhenDragging)
			{
				flag = vOnlyIfneeded;
				flag2 = hOnlyIfneeded;
			}
			if (mDragID != -10 || mMomentum.magnitude > 0.01f)
			{
				flag = shouldMoveVertically;
				flag2 = shouldMoveHorizontally;
			}
			if ((bool)verticalScrollBar)
			{
				float alpha = verticalScrollBar.alpha;
				alpha += ((!flag) ? ((0f - deltaTime) * 3f) : (deltaTime * 6f));
				alpha = Mathf.Clamp01(alpha);
				if (verticalScrollBar.alpha != alpha)
				{
					verticalScrollBar.alpha = alpha;
				}
			}
			if ((bool)horizontalScrollBar)
			{
				float alpha2 = horizontalScrollBar.alpha;
				alpha2 += ((!flag2) ? ((0f - deltaTime) * 3f) : (deltaTime * 6f));
				alpha2 = Mathf.Clamp01(alpha2);
				if (horizontalScrollBar.alpha != alpha2)
				{
					horizontalScrollBar.alpha = alpha2;
				}
			}
		}
		if (!mShouldMove)
		{
			return;
		}
		if (!mPressed)
		{
			if (mMomentum.magnitude > 0.0001f || mScroll != 0f)
			{
				if (movement == Movement.Horizontal)
				{
					mMomentum -= mTrans.TransformDirection(new Vector3(mScroll * 0.05f, 0f, 0f));
				}
				else if (movement == Movement.Vertical)
				{
					mMomentum -= mTrans.TransformDirection(new Vector3(0f, mScroll * 0.05f, 0f));
				}
				else if (movement == Movement.Unrestricted)
				{
					mMomentum -= mTrans.TransformDirection(new Vector3(mScroll * 0.05f, mScroll * 0.05f, 0f));
				}
				else
				{
					mMomentum -= mTrans.TransformDirection(new Vector3(mScroll * customMovement.x * 0.05f, mScroll * customMovement.y * 0.05f, 0f));
				}
				mScroll = NGUIMath.SpringLerp(mScroll, 0f, 20f, deltaTime);
				Vector3 absolute = NGUIMath.SpringDampen(ref mMomentum, 9f, deltaTime);
				MoveAbsolute(absolute);
				if (restrictWithinPanel && mPanel.clipping != 0)
				{
					RestrictWithinBounds(instant: false, canMoveHorizontally, canMoveVertically);
				}
				if (onMomentumMove != null)
				{
					onMomentumMove();
				}
				return;
			}
			mScroll = 0f;
			mMomentum = Vector3.zero;
			if (!(mSp != null) || !mSp.enabled)
			{
				mShouldMove = false;
				if (onStoppedMoving != null)
				{
					onStoppedMoving();
				}
			}
		}
		else
		{
			mScroll = 0f;
			NGUIMath.SpringDampen(ref mMomentum, 9f, deltaTime);
		}
	}

	public void RemoveItem(int index, UICustomGrid grid)
	{
		if (grid.Integration(index) && shouldMove)
		{
			AutoScroll(-0.01f);
		}
	}

	private void AutoScroll(float delta)
	{
		if (movement == Movement.Horizontal)
		{
			if (horizontalScrollBar != null)
			{
				horizontalScrollBar.value = 1f;
			}
		}
		else if (movement == Movement.Horizontal && verticalScrollBar != null)
		{
			verticalScrollBar.value = 1f;
		}
		if (base.enabled && NGUITools.GetActive(base.gameObject) && scrollWheelFactor != 0f)
		{
			DisableSpring();
			mShouldMove = shouldMove;
			if (Mathf.Sign(mScroll) != Mathf.Sign(delta))
			{
				mScroll = 0f;
			}
			mScroll += delta * scrollWheelFactor;
		}
	}

	private int CalculateRequireLineNum()
	{
		if (movement == Movement.Horizontal)
		{
			float x = panel.GetViewSize().x;
			float num = Mathf.Abs(_grid.cellWidth);
			return Mathf.FloorToInt(x / num) + 2;
		}
		if (movement == Movement.Vertical)
		{
			float y = panel.GetViewSize().y;
			float num2 = Mathf.Abs(_grid.cellHeight);
			return Mathf.FloorToInt(y / num2) + 2;
		}
		return 0;
	}

	public void CreateContentList<T>(int count, GameObject cloneTarget, OnItemUpdate<T> updater) where T : Component
	{
		CreateContentList(count, cloneTarget, (OnItemUpdate)delegate(Transform obj, int idx)
		{
			updater(obj.GetComponent<T>(), idx);
		});
	}

	public void CreateContentList(int count, GameObject cloneTarget, OnItemUpdate updater = null)
	{
		if (cloneTarget == null)
		{
			return;
		}
		if (_grid == null)
		{
			_grid = GetComponentInChildren<UICustomGrid>();
		}
		int num = CalculateRequireLineNum();
		int max = ((!UseMaxPerLine) ? num : (num * _grid.maxPerLine));
		int num2 = Mathf.Clamp(count, 0, max);
		int num3 = _grid.transform.childCount - 1;
		if (num3 <= num2)
		{
			for (int i = 0; i < num2; i++)
			{
				Transform child;
				if (i >= num3)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(cloneTarget) as GameObject;
					gameObject.transform.SetParent(_grid.transform);
					gameObject.transform.localScale = Vector3.one;
					if (!gameObject.activeSelf)
					{
						gameObject.SetActive(value: true);
					}
					child = gameObject.transform;
				}
				else
				{
					child = _grid.transform.GetChild(i + 1);
				}
				updater?.Invoke(child, i);
			}
			if (cloneTarget.activeSelf)
			{
				cloneTarget.SetActive(value: false);
			}
		}
		else if (num3 > num2)
		{
			for (int j = 0; j < num3; j++)
			{
				Transform child2 = _grid.transform.GetChild(j + 1);
				if (j < num2)
				{
					Transform child = child2;
					updater?.Invoke(child, j);
				}
				else
				{
					UnityEngine.Object.Destroy(child2.gameObject);
				}
			}
		}
		RealItemNum = count;
		ResetPosition();
	}
}
