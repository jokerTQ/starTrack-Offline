using System;
using System.Collections.Generic;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component
{
	public abstract class UIPageViewBase<T> : MonoBehaviour
	{
		[SerializeField]
		private UILabel _lbPageValue;

		public List<T> datas = new List<T>();

		private int _paging = 1;

		private List<UIPageViewItemBase<T>> _views;

		public List<UIPageViewItemBase<T>> views
		{
			get
			{
				if (_views == null)
				{
					_views = new List<UIPageViewItemBase<T>>();
					UIItemBase[] componentsInChildren = GetComponentsInChildren<UIItemBase>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						_views.Add((UIPageViewItemBase<T>)componentsInChildren[i]);
					}
					OnInit();
				}
				return _views;
			}
		}

		public int Paging
		{
			get
			{
				return _paging;
			}
			protected set
			{
				if (_paging != value)
				{
					_paging = value;
					AfterPageChange.SafeInvoke();
				}
			}
		}

		protected Action OnNextPage { get; set; }

		protected Action OnPreviousPage { get; set; }

		public Action AfterPageChange { get; set; }

		protected virtual void OnInit()
		{
		}

		public void SetDatas(List<T> datas)
		{
			this.datas = datas;
			UpdateUIPagingNumber();
			UpdateDataList();
		}

		public void DatasSort(IComparer<T> sort)
		{
			datas.Sort(sort);
			UpdateDataList();
		}

		public virtual void UpdateDataList()
		{
			int num = (Paging - 1) * views.Count;
			for (int i = 0; i < views.Count; i++)
			{
				if (num < datas.Count)
				{
					views[i].SetData(datas[num]);
					num++;
				}
				else
				{
					views[i].OnCancelData();
					num++;
				}
			}
		}

		public void ClickNextPage()
		{
			if (datas != null && datas.Count >= 1)
			{
				Paging++;
				UpdateUIPagingNumber();
				OnNextPage.SafeInvoke();
				UpdateDataList();
			}
		}

		public void ClickPreviousPage()
		{
			if (datas != null && datas.Count >= 1)
			{
				Paging--;
				UpdateUIPagingNumber();
				OnPreviousPage.SafeInvoke();
				UpdateDataList();
			}
		}

		public void UpdateUIPagingNumber()
		{
			float num = (float)datas.Count / (float)views.Count;
			int num2 = (int)num;
			if (num > (float)num2)
			{
				num2++;
			}
			if (num2 == 0)
			{
				num2 = 1;
			}
			if (Paging < 1)
			{
				Paging = 1;
			}
			else if (Paging > num2)
			{
				Paging = num2;
			}
			if (_lbPageValue != null)
			{
				_lbPageValue.text = $"{Paging}/{num2}";
			}
		}
	}
}
