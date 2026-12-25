using System;
using System.Collections.Generic;
using UnityEngine;

[AddComponentMenu("UJComponent/interaction/CustomGrid")]
public class UICustomGrid : UIWidgetContainer
{
	public enum Arrangement
	{
		Horizontal,
		Vertical
	}

	public enum Sorting
	{
		None,
		Alphabetic,
		Horizontal,
		Vertical,
		Custom
	}

	public delegate void OnReposition();

	public delegate bool OnDragItemChangeIndex(int idx, UICustomScrollViewItem item);

	public Arrangement arrangement;

	public Sorting sorting;

	public UIWidget.Pivot pivot;

	public int maxPerLine;

	public float cellWidth = 200f;

	public float cellHeight = 200f;

	public Vector2 padding = Vector2.zero;

	public bool animateSmoothly;

	public bool hideInactive = true;

	public bool keepWithinPanel;

	public OnReposition onReposition;

	public Comparison<UICustomScrollViewItem> onCustomSort;

	public int toDoNewpostionItemCount = 2;

	public OnDragItemChangeIndex onDragChangeItem;

	[SerializeField]
	[HideInInspector]
	private bool sorted;

	private bool mReposition;

	private UIPanel mPanel;

	private bool mInitDone;

	private bool _inBottom;

	private List<UICustomScrollViewItem> _itemList;

	private int _itemCount;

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

	private void OnDisable()
	{
	}

	public List<UICustomScrollViewItem> GetChildList()
	{
		if (_itemList == null)
		{
			_itemList = new List<UICustomScrollViewItem>();
		}
		_itemCount = 0;
		Transform transform = base.transform;
		if (mReposition || _itemList.Count == 0)
		{
			_itemList.Clear();
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (!hideInactive || ((bool)child && NGUITools.GetActive(child.gameObject)))
				{
					UICustomScrollViewItem component = child.GetComponent<UICustomScrollViewItem>();
					if (component != null)
					{
						_itemList.Add(component);
						_itemCount++;
					}
				}
			}
		}
		if (sorting != 0)
		{
			if (sorting == Sorting.Alphabetic)
			{
				_itemList.Sort(SortByName);
			}
			else if (sorting == Sorting.Horizontal)
			{
				_itemList.Sort(SortHorizontal);
			}
			else if (sorting == Sorting.Vertical)
			{
				_itemList.Sort(SortVertical);
			}
			else if (onCustomSort != null)
			{
				_itemList.Sort(onCustomSort);
			}
			else
			{
				Sort(_itemList);
			}
		}
		return _itemList;
	}

	public UICustomScrollViewItem GetChild(int index)
	{
		for (int i = 0; i < _itemList.Count; i++)
		{
			UICustomScrollViewItem uICustomScrollViewItem = _itemList[i];
			if (uICustomScrollViewItem.Index == index)
			{
				return uICustomScrollViewItem;
			}
		}
		return null;
	}

	public int GetIndex(UICustomScrollViewItem item)
	{
		return (!_itemList.Contains(item) || !NGUITools.GetActive(item.gameObject)) ? (-1) : item.Index;
	}

	public int GetItemCount()
	{
		if (_itemList == null)
		{
			GetChildList();
		}
		return _itemCount;
	}

	protected virtual void Init()
	{
		mInitDone = true;
		_itemList = new List<UICustomScrollViewItem>();
		mPanel = NGUITools.FindInParents<UIPanel>(base.gameObject);
	}

	protected virtual void Start()
	{
		if (!mInitDone)
		{
			Init();
		}
		bool flag = animateSmoothly;
		animateSmoothly = false;
		Reposition();
		animateSmoothly = flag;
	}

	protected virtual void Update()
	{
		if (mReposition)
		{
			Reposition();
		}
	}

	protected void OnEnable()
	{
		_inBottom = false;
	}

	public static int SortByName(UICustomScrollViewItem a, UICustomScrollViewItem b)
	{
		return string.Compare(a.name, b.name);
	}

	public static int SortHorizontal(UICustomScrollViewItem a, UICustomScrollViewItem b)
	{
		return a.transform.localPosition.x.CompareTo(b.transform.localPosition.x);
	}

	public static int SortVertical(UICustomScrollViewItem a, UICustomScrollViewItem b)
	{
		return b.transform.localPosition.y.CompareTo(a.transform.localPosition.y);
	}

	protected virtual void Sort(List<UICustomScrollViewItem> list)
	{
	}

	[ContextMenu("Execute")]
	public virtual void ExecuteReposition()
	{
		mReposition = true;
	}

	public virtual void Reposition()
	{
		if (Application.isPlaying && !mInitDone && NGUITools.GetActive(base.gameObject))
		{
			Init();
		}
		if (sorted)
		{
			sorted = false;
			if (sorting == Sorting.None)
			{
				sorting = Sorting.Alphabetic;
			}
			NGUITools.SetDirty(this);
		}
		if (!mInitDone)
		{
			Init();
		}
		mReposition = true;
		_inBottom = false;
		List<UICustomScrollViewItem> childList = GetChildList();
		ResetPosition(childList);
		if (keepWithinPanel)
		{
			ConstrainWithinPanel();
		}
		if (onReposition != null)
		{
			onReposition();
		}
	}

	public void ConstrainWithinPanel()
	{
		if (mPanel != null)
		{
			mPanel.ConstrainTargetToBounds(base.transform, immediate: true);
		}
	}

	public void PutAllItemDown(int length)
	{
		int num = length % _itemList.Count;
		for (int i = 0; i < _itemList.Count; i++)
		{
			UICustomScrollViewItem uICustomScrollViewItem = _itemList[i];
			int num2 = uICustomScrollViewItem.Index + 1;
			int num3 = num2 % _itemList.Count;
			num2 = ((num3 > num) ? (length - (_itemList.Count - num3 + num) - 1) : (length - (num - num3) - 1));
			if (onDragChangeItem != null && onDragChangeItem(num2, uICustomScrollViewItem))
			{
				uICustomScrollViewItem.Index = num2;
				SetItemNewPosition(uICustomScrollViewItem);
				continue;
			}
			break;
		}
		_itemList.Sort(delegate(UICustomScrollViewItem x, UICustomScrollViewItem y)
		{
			if (x.Index > y.Index)
			{
				return 1;
			}
			return (y.Index > x.Index) ? (-1) : 0;
		});
		_inBottom = true;
	}

	public void ShowItemByIndex(int StartIndex)
	{
		for (int i = 0; i < _itemList.Count; i++)
		{
			if (_itemList[i].Index != StartIndex + i)
			{
				if (onDragChangeItem != null && onDragChangeItem(StartIndex + i, _itemList[i]))
				{
					_itemList[i].Index = StartIndex + i;
					SetItemNewPosition(_itemList[i]);
					_inBottom = false;
				}
				else
				{
					_inBottom = true;
				}
			}
		}
	}

	public void CalculateShouldShowItem(Vector3 relative)
	{
		if (_itemList == null || !(mPanel != null) || _itemList.Count <= 0)
		{
			return;
		}
		List<UICustomScrollViewItem> list = new List<UICustomScrollViewItem>();
		if (relative.x < 0f || relative.y > 0f)
		{
			if (_inBottom)
			{
				return;
			}
			list = CollectHideItem(reverse: false);
			int index = _itemList.Count - 1;
			UICustomScrollViewItem uICustomScrollViewItem = _itemList[index];
			if (!NeedChangeItemOrNot(list.Count))
			{
				return;
			}
			int num = ((maxPerLine <= 0) ? 1 : maxPerLine);
			for (int i = 0; i < list.Count && i < num; i++)
			{
				UICustomScrollViewItem uICustomScrollViewItem2 = list[i];
				int num2 = uICustomScrollViewItem.Index + i + 1;
				if (onDragChangeItem != null && onDragChangeItem(num2, uICustomScrollViewItem2))
				{
					uICustomScrollViewItem2.Index = num2;
					_itemList.Remove(uICustomScrollViewItem2);
					_itemList.Add(uICustomScrollViewItem2);
					SetItemNewPosition(uICustomScrollViewItem2);
					_inBottom = false;
					continue;
				}
				_inBottom = true;
				break;
			}
		}
		else
		{
			if (!(relative.x > 0f) && !(relative.y < 0f))
			{
				return;
			}
			UICustomScrollViewItem uICustomScrollViewItem3 = _itemList[0];
			if (uICustomScrollViewItem3.Index == 0)
			{
				return;
			}
			list = CollectHideItem(reverse: true);
			if (!NeedChangeItemOrNot(list.Count))
			{
				return;
			}
			int num3 = ((maxPerLine <= 0) ? 1 : maxPerLine);
			for (int j = 0; j < list.Count; j++)
			{
				if (uICustomScrollViewItem3.Index == 0)
				{
					break;
				}
				if (j >= num3)
				{
					break;
				}
				UICustomScrollViewItem uICustomScrollViewItem4 = list[j];
				int num4 = Mathf.Max(0, uICustomScrollViewItem3.Index - 1);
				if (onDragChangeItem != null && onDragChangeItem(num4, uICustomScrollViewItem4))
				{
					uICustomScrollViewItem4.Index = num4;
					_itemList.Remove(uICustomScrollViewItem4);
					_itemList.Insert(0, uICustomScrollViewItem4);
					SetItemNewPosition(uICustomScrollViewItem4);
					uICustomScrollViewItem3 = _itemList[0];
					_inBottom = false;
					continue;
				}
				_inBottom = true;
				break;
			}
		}
	}

	public bool Integration(int index)
	{
		int num = index;
		bool result = false;
		for (int i = 0; i < _itemList.Count; i++)
		{
			UICustomScrollViewItem uICustomScrollViewItem = _itemList[i];
			if (uICustomScrollViewItem.Index < index)
			{
				continue;
			}
			if (onDragChangeItem != null && onDragChangeItem(num, uICustomScrollViewItem))
			{
				uICustomScrollViewItem.Index = num;
				_inBottom = false;
				num++;
				continue;
			}
			num = _itemList[0].Index - 1;
			if (onDragChangeItem(num, uICustomScrollViewItem))
			{
				uICustomScrollViewItem.Index = num;
				_itemList.Remove(uICustomScrollViewItem);
				_itemList.Insert(0, uICustomScrollViewItem);
				SetItemNewPosition(uICustomScrollViewItem);
				_inBottom = false;
			}
			else
			{
				uICustomScrollViewItem.gameObject.SetGoActive(bActive: false);
				_inBottom = true;
			}
			result = true;
			break;
		}
		return result;
	}

	private bool NeedChangeItemOrNot(int hideItemListCount)
	{
		if (toDoNewpostionItemCount <= 0)
		{
			return false;
		}
		int num = ((maxPerLine <= 0) ? 1 : maxPerLine);
		int num2 = hideItemListCount % num;
		int num3 = hideItemListCount / num;
		if (num2 != 0)
		{
			num3++;
		}
		if (num3 < toDoNewpostionItemCount)
		{
			return false;
		}
		return true;
	}

	private List<UICustomScrollViewItem> CollectHideItem(bool reverse)
	{
		List<UICustomScrollViewItem> list = new List<UICustomScrollViewItem>();
		for (int i = 0; i < _itemList.Count; i++)
		{
			int index = (reverse ? (_itemList.Count - (1 + i)) : i);
			UICustomScrollViewItem uICustomScrollViewItem = _itemList[index];
			if (!NGUITools.GetActive(uICustomScrollViewItem.gameObject))
			{
				continue;
			}
			bool flag = false;
			if (flag | mPanel.IsVisible(uICustomScrollViewItem.transform.position))
			{
				break;
			}
			bool flag2 = false;
			UIWidget component = uICustomScrollViewItem.GetComponent<UIWidget>();
			if (component != null)
			{
				flag2 |= mPanel.IsVisible(component);
			}
			if (flag2)
			{
				break;
			}
			UIWidget[] componentsInChildren = uICustomScrollViewItem.GetComponentsInChildren<UIWidget>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				flag2 |= mPanel.IsVisible(componentsInChildren[j]);
				if (flag2)
				{
					break;
				}
			}
			if (flag2)
			{
				break;
			}
			list.Add(_itemList[index]);
		}
		return list;
	}

	private void SetItemNewPosition(UICustomScrollViewItem item)
	{
		int num = 0;
		int num2 = 0;
		int a = 0;
		int a2 = 0;
		Transform transform = base.transform;
		if (maxPerLine > 0)
		{
			num = item.Index % maxPerLine;
			num2 = item.Index / maxPerLine;
		}
		else
		{
			num = item.Index;
		}
		float z = item.transform.localPosition.z;
		Vector3 vector = ((arrangement != 0) ? new Vector3(cellWidth * (float)num2, (0f - cellHeight) * (float)num, z) : new Vector3(cellWidth * (float)num, (0f - cellHeight) * (float)num2, z));
		if (animateSmoothly && Application.isPlaying)
		{
			SpringPosition springPosition = SpringPosition.Begin(item.gameObject, vector, 15f);
			springPosition.updateScrollView = true;
			springPosition.ignoreTimeScale = true;
		}
		else
		{
			item.transform.localPosition = vector;
		}
		a = Mathf.Max(a, num);
		a2 = Mathf.Max(a2, num2);
		if (pivot == UIWidget.Pivot.TopLeft)
		{
			return;
		}
		Vector2 pivotOffset = NGUIMath.GetPivotOffset(pivot);
		float num3;
		float num4;
		if (arrangement == Arrangement.Horizontal)
		{
			num3 = Mathf.Lerp(0f, (float)a * cellWidth, pivotOffset.x);
			num4 = Mathf.Lerp((float)(-a2) * cellHeight, 0f, pivotOffset.y);
		}
		else
		{
			num3 = Mathf.Lerp(0f, (float)a2 * cellWidth, pivotOffset.x);
			num4 = Mathf.Lerp((float)(-a) * cellHeight, 0f, pivotOffset.y);
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			SpringPosition component = child.GetComponent<SpringPosition>();
			if (component != null)
			{
				component.target.x -= num3;
				component.target.y -= num4;
				continue;
			}
			Vector3 localPosition = child.localPosition;
			localPosition.x -= num3;
			localPosition.y -= num4;
			child.localPosition = localPosition;
		}
	}

	private void ResetPosition(List<UICustomScrollViewItem> list)
	{
		mReposition = false;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		Transform transform = base.transform;
		int i = 0;
		for (int count = list.Count; i < count; i++)
		{
			UICustomScrollViewItem uICustomScrollViewItem = list[i];
			Transform transform2 = uICustomScrollViewItem.transform;
			uICustomScrollViewItem.Index = i;
			if (maxPerLine > 0)
			{
				num = uICustomScrollViewItem.Index % maxPerLine;
				num2 = uICustomScrollViewItem.Index / maxPerLine;
			}
			else
			{
				num = uICustomScrollViewItem.Index;
			}
			float z = transform2.localPosition.z;
			Vector3 vector = ((arrangement != 0) ? new Vector3(cellWidth * (float)num2, (0f - cellHeight) * (float)num, z) : new Vector3(cellWidth * (float)num, (0f - cellHeight) * (float)num2, z));
			if (animateSmoothly && Application.isPlaying)
			{
				SpringPosition springPosition = SpringPosition.Begin(transform2.gameObject, vector, 15f);
				springPosition.updateScrollView = true;
				springPosition.ignoreTimeScale = true;
			}
			else
			{
				transform2.localPosition = vector;
			}
			num3 = Mathf.Max(num3, num);
			num4 = Mathf.Max(num4, num2);
			if (++num >= maxPerLine && maxPerLine > 0)
			{
				num = 0;
				num2++;
			}
		}
		if (pivot == UIWidget.Pivot.TopLeft)
		{
			return;
		}
		Vector2 pivotOffset = NGUIMath.GetPivotOffset(pivot);
		float num5;
		float num6;
		if (arrangement == Arrangement.Horizontal)
		{
			num5 = Mathf.Lerp(0f, (float)num3 * cellWidth, pivotOffset.x);
			num6 = Mathf.Lerp((float)(-num4) * cellHeight, 0f, pivotOffset.y);
		}
		else
		{
			num5 = Mathf.Lerp(0f, (float)num4 * cellWidth, pivotOffset.x);
			num6 = Mathf.Lerp((float)(-num3) * cellHeight, 0f, pivotOffset.y);
		}
		for (int j = 0; j < transform.childCount; j++)
		{
			Transform child = transform.GetChild(j);
			SpringPosition component = child.GetComponent<SpringPosition>();
			if (component != null)
			{
				component.target.x -= num5;
				component.target.y -= num6;
				continue;
			}
			Vector3 localPosition = child.localPosition;
			localPosition.x -= num5;
			localPosition.y -= num6;
			child.localPosition = localPosition;
		}
	}

	public UICustomScrollViewItem[] AutoCreateSlot(GameObject slotBase, UICustomScrollView scrollView, int slotCount)
	{
		UICustomScrollViewItem[] array = new UICustomScrollViewItem[slotCount];
		for (int i = 0; i < slotCount; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(slotBase.gameObject) as GameObject;
			gameObject.transform.parent = base.transform;
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.localEulerAngles = Vector3.zero;
			gameObject.name = GetSlotObjName(slotBase, i);
			gameObject.SetActive(value: true);
			UICustomScrollViewItem uICustomScrollViewItem = gameObject.GetComponent<UICustomScrollViewItem>();
			if (uICustomScrollViewItem == null)
			{
				uICustomScrollViewItem = gameObject.gameObject.AddComponent<UICustomScrollViewItem>();
				if (Application.isPlaying)
				{
					uICustomScrollViewItem.SetIsRuntimeCloned();
				}
			}
			uICustomScrollViewItem.scrollView = scrollView;
			array[i] = uICustomScrollViewItem;
		}
		slotBase.gameObject.SetActive(value: false);
		return array;
	}

	private string GetSlotObjName(GameObject slotBase, int slotIndex)
	{
		string[] array = slotBase.name.Split('_');
		return $"{array[0]}_{slotIndex}";
	}
}
