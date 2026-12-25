using System.Collections.Generic;
using Game.Design;
using Game.Gui.Component.Common.Dropdown;
using Game.Gui.UIBasse;
using UnityEngine;

namespace Game.Gui.Component
{
	public class UIAreaMenu : UICustomListBase
	{
		public enum DefaultType
		{
			None,
			All
		}

		public delegate void EventHandler();

		private const int c_grid_per_page = 10;

		public UIDropdown dropdown;

		public DefaultType defaultType;

		private List<int> _areaIDList = new List<int>();

		private int _miMaxGrid = -1;

		private int _areaID;

		[SerializeField]
		private UILabel _areaLabel;

		public EventHandler areaItemEvent;

		public int AreaID
		{
			get
			{
				return _areaID;
			}
			set
			{
				_areaID = value;
				_areaLabel.text = RTDesignUtil.TextForm.GetText(200010501 + _areaID);
				dropdown.HideMenu();
			}
		}

		private void Awake()
		{
			InitMaxAreaGridCount();
			ShowData(_miMaxGrid, 10);
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UIAreaItem component = scrollViewItem.GetComponent<UIAreaItem>();
			if (idx >= _areaIDList.Count)
			{
				Debug.LogError($"滑動的idx 大於列表的範圍 areaIDList.Count = {_areaIDList.Count}, idx = {idx}");
				return;
			}
			int num = _areaIDList[idx];
			component.SetAreaItem(num, RTDesignUtil.TextForm.GetText(200010501 + num));
		}

		private void InitMaxAreaGridCount()
		{
			_areaIDList.Clear();
			if (!BR.GRTDesignMgr)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < 99; i++)
			{
				if (i != 1 || defaultType != 0)
				{
					int num2 = 200010501 + i;
					if (!RTDesignUtil.TextForm.HasRow(num2))
					{
						break;
					}
					string text = RTDesignUtil.TextForm.GetText(num2);
					if (!string.IsNullOrEmpty(text))
					{
						num++;
						_areaIDList.Add(i);
					}
				}
			}
			_miMaxGrid = num;
		}
	}
}
