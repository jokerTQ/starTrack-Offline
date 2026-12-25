using System.Collections.Generic;
using Game.Battle.Skill;
using Game.Design;
using Game.Gui.Component.Battle.SelectMenu;
using Game.Gui.Component.Common.SelectMenu;
using Game.Player.Orbment;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public class UIOrbmentArts : UISelectMenuBase
	{
		[SerializeField]
		private UIGroupButton[] _groups;

		[SerializeField]
		private UIOrbmentArtsLink _link;

		[SerializeField]
		private UICustomGrid _grid;

		[SerializeField]
		private UICustomScrollView _scrollView;

		[SerializeField]
		private UICustomScrollViewItem[] _items;

		private Game.Player.Orbment.Orbment _orbment;

		private Dictionary<int, SkillInfo> _usableArtLookup = new Dictionary<int, SkillInfo>();

		private Dictionary<EnSubType, List<SkillInfo>> _artLookup;

		private UIGroupButton _currGroup;

		public int _selectIndex = -1;

		public Game.Player.Orbment.Orbment Orbment
		{
			get
			{
				return _orbment;
			}
			set
			{
				_orbment = value;
				if (_orbment != null)
				{
					UpdateUsableArts(null);
				}
			}
		}

		private Dictionary<EnSubType, List<SkillInfo>> ArtLookup
		{
			get
			{
				if (_artLookup == null)
				{
					_artLookup = new Dictionary<EnSubType, List<SkillInfo>>(EnSubTypeComparer.CommInst);
					for (int i = 0; i < _groups.Length; i++)
					{
						_artLookup[_groups[i].SubGroup] = new List<SkillInfo>();
					}
					for (int j = 0; j < RTDesignUtil.SkillForm.Arts.Count; j++)
					{
						int id = RTDesignUtil.SkillForm.Arts[j];
						SkillInfo skillInfo = RTDesignUtil.SkillForm.GetSkillInfo(id);
						if (skillInfo != null && _artLookup.ContainsKey(skillInfo.SubType))
						{
							_artLookup[skillInfo.SubType].Add(skillInfo);
						}
					}
				}
				return _artLookup;
			}
		}

		public void Init()
		{
			if (_currGroup == null || _currGroup != _groups[0])
			{
				_currGroup = _groups[0];
				for (int i = 0; i < _groups.Length; i++)
				{
					_groups[i].SetMain(isMain: false);
				}
				_currGroup.SetMain(isMain: true);
				UpdateArts();
				_link.gameObject.SetGoActive(bActive: false);
			}
		}

		public void SetOrbmentArtsList()
		{
			_selectIndex = -1;
			for (int i = 0; i < _items.Length; i++)
			{
				_items[i].gameObject.SetGoActive(bActive: false);
				ItemDataBind(i, _items[i]);
			}
			_scrollView.RealItemNum = ArtLookup[_currGroup.SubGroup].Count;
			_scrollView.ResetPosition();
			_grid.Reposition();
		}

		private bool ItemDataBind(int itemIdx, UICustomScrollViewItem scrollViewItem)
		{
			if (scrollViewItem == null || ArtLookup[_currGroup.SubGroup] == null)
			{
				return false;
			}
			bool flag = itemIdx >= 0 && itemIdx < ArtLookup[_currGroup.SubGroup].Count;
			if (flag)
			{
				UIOrbmentArtsItem component = scrollViewItem.GetComponent<UIOrbmentArtsItem>();
				SkillInfo skillInfo2 = (component.Info = ArtLookup[_currGroup.SubGroup][itemIdx]);
				component.Dimmed = !_usableArtLookup.ContainsKey(skillInfo2.ID);
				if (_selectIndex == itemIdx)
				{
					component._hightlight.alpha = 1f;
				}
				else
				{
					component._hightlight.alpha = 0f;
				}
				UISelectButton component2 = scrollViewItem.GetComponent<UISelectButton>();
				component2.OnClickCB = OnClick;
			}
			scrollViewItem.gameObject.SetGoActive(flag);
			return flag;
		}

		private bool OnGridDragChange(int itemIdx, UICustomScrollViewItem scrollViewItem)
		{
			if (itemIdx < 0 || itemIdx >= ArtLookup[_currGroup.SubGroup].Count)
			{
				return false;
			}
			ItemDataBind(itemIdx, scrollViewItem);
			return true;
		}

		protected override void OnShow(object obj)
		{
			if (_link != null)
			{
				_link.gameObject.SetGoActive(bActive: false);
			}
			UpdateArts();
		}

		protected override void OnHide()
		{
		}

		protected override void OnAwake()
		{
			_grid.onDragChangeItem = OnGridDragChange;
			for (int i = 0; i < _groups.Length; i++)
			{
				_groups[i].OnClickCB = OnGroupButtonClicked;
			}
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnClick(UISelectButton btn)
		{
			_selectIndex = btn.GetComponent<UICustomScrollViewItem>().Index;
			UIOrbmentArtsItem uIOrbmentArtsItem = (UIOrbmentArtsItem)btn;
			_msg.text = $"{uIOrbmentArtsItem.Info.Note1}\n{uIOrbmentArtsItem.Info.Note2}";
			if (_link != null)
			{
				_link.Orbment = Orbment;
				_link.UpdateMostSuitableLink(uIOrbmentArtsItem.Info);
				_link.gameObject.SetGoActive(bActive: true);
			}
		}

		protected override void OnHover(UISelectButton btn, bool isOver)
		{
			UIOrbmentArtsItem uIOrbmentArtsItem = (UIOrbmentArtsItem)btn;
			_msg.text = ((!isOver) ? string.Empty : $"{uIOrbmentArtsItem.Info.Note1}\n{uIOrbmentArtsItem.Info.Note2}");
			if (_link != null)
			{
				if (isOver)
				{
					_link.Orbment = Orbment;
					_link.UpdateMostSuitableLink(uIOrbmentArtsItem.Info);
					_link.gameObject.SetGoActive(bActive: true);
				}
				else
				{
					_link.gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private void OnGroupButtonClicked(UIGroupButton btn)
		{
			_currGroup = btn;
			for (int i = 0; i < _groups.Length; i++)
			{
				_groups[i].SetMain(isMain: false);
			}
			_currGroup.SetMain(isMain: true);
			UpdateArts();
		}

		public void UpdateUsableArts(List<int> previewArts)
		{
			_usableArtLookup.Clear();
			List<int> list = null;
			list = ((previewArts == null) ? Orbment.GetSkills() : previewArts);
			for (int i = 0; i < list.Count; i++)
			{
				int num = list[i];
				if (RTDesignUtil.SkillForm.HasRow(num))
				{
					_usableArtLookup[num] = RTDesignUtil.SkillForm.GetSkillInfo(num);
				}
			}
		}

		private void UpdateArts()
		{
			if (!(_currGroup == null))
			{
				_msg.text = string.Empty;
				SetOrbmentArtsList();
			}
		}
	}
}
