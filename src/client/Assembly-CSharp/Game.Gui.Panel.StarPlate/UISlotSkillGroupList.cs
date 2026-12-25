using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Scene;
using Game.Design;
using Game.Gui.UIBasse;
using Game.Item;
using Game.Player.Common;
using Game.Player.StarPlate;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UISlotSkillGroupList : UICustomListBase
	{
		[SerializeField]
		private GameObject _setButton;

		[SerializeField]
		private UILabel _setButtonLabel;

		[SerializeField]
		private UILevelSkilList _uiLevelSkillDataList;

		private List<int> slotSkillGroupIDTempList = new List<int>();

		private UISlotSkillGroupPanel _uiSlotSkillGroupPanel;

		private int _previewSlotSkillGroupID;

		private List<LevelSkillData> _nowSelectLevelSkillDataList = new List<LevelSkillData>();

		private void Awake()
		{
			UIEventListener.Get(_setButton).onClick = OnSetButtonClick;
		}

		public void Init(UISlotSkillGroupPanel uiSlotSkillGroupPanel, bool canChangeSlotSkillGroup)
		{
			_setButton.SetActive(canChangeSlotSkillGroup);
			_uiSlotSkillGroupPanel = uiSlotSkillGroupPanel;
			StarPlateData nowStarPlateData = GetUISlotSkillGroupPanel().GetNowStarPlateData();
			_previewSlotSkillGroupID = nowStarPlateData.chooseSlotSkillGroupID;
			_uiLevelSkillDataList.gameObject.SetActive(_previewSlotSkillGroupID != 0);
			RoleGroupStarPlateData nowRoleGroupStarPlateData = GetUISlotSkillGroupPanel().GetNowRoleGroupStarPlateData();
			slotSkillGroupIDTempList.Clear();
			slotSkillGroupIDTempList.AddRange(nowRoleGroupStarPlateData.GetSlotSkillGroupDataList().Keys);
			bool isOpne = CheckPriviewSlotSkillGroupOpen();
			ChangeSetButtonState(isOpne);
		}

		public void SetPreviewSlotSkillGroupID(int newSelectSlotSkillGroupID)
		{
			_uiLevelSkillDataList.gameObject.SetActive(newSelectSlotSkillGroupID != 0);
			_previewSlotSkillGroupID = newSelectSlotSkillGroupID;
			_uiLevelSkillDataList.Init(this);
			List<LevelSkillData> nowSelectLevelSkillDataList = GetNowSelectLevelSkillDataList(doReset: true);
			_uiLevelSkillDataList.ShowData(nowSelectLevelSkillDataList.Count, 12);
			GetUISlotSkillGroupPanel().ShowStarPlateConnect(GetPreviewSlotSkillGroupID());
			GetUISlotSkillGroupPanel().ShowElementEnough(null, GetPreviewSlotSkillGroupID());
			bool isOpne = CheckPriviewSlotSkillGroupOpen();
			ChangeSetButtonState(isOpne);
		}

		public int GetPreviewSlotSkillGroupID()
		{
			return _previewSlotSkillGroupID;
		}

		public List<LevelSkillData> GetNowSelectLevelSkillDataList(bool doReset = false)
		{
			if (doReset)
			{
				_nowSelectLevelSkillDataList.Clear();
				SlotSkillGroupData nowSelectSlotSkillGroupData = GetNowSelectSlotSkillGroupData();
				Dictionary<int, SkillGroupData> roleHasSkillGroupList = nowSelectSlotSkillGroupData.GetRoleHasSkillGroupList(GetUISlotSkillGroupPanel().GetCurrentRole().crafts);
				foreach (KeyValuePair<int, SkillGroupData> item in roleHasSkillGroupList)
				{
					SkillGroupData value = item.Value;
					_nowSelectLevelSkillDataList.AddRange(value.levelSkillList.Values);
				}
			}
			return _nowSelectLevelSkillDataList;
		}

		public SlotSkillGroupData GetNowSelectSlotSkillGroupData()
		{
			RoleGroupStarPlateData nowRoleGroupStarPlateData = GetUISlotSkillGroupPanel().GetNowRoleGroupStarPlateData();
			return nowRoleGroupStarPlateData.GetSlotSkillGroupData(_previewSlotSkillGroupID);
		}

		public UISlotSkillGroupPanel GetUISlotSkillGroupPanel()
		{
			return _uiSlotSkillGroupPanel;
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			scrollViewItem.GetComponent<UISlotSkillGroupSlot>().ShowData(this, slotSkillGroupIDTempList[idx]);
		}

		private void OnSetButtonClick(GameObject go)
		{
			if (CheckPriviewSlotSkillGroupOpen())
			{
				SingletonBase<PlayerStarPlate>.Instance.ChangeChooseSlotSkillGroupID(GetUISlotSkillGroupPanel().GetNowStarPlateData().roleUID, _previewSlotSkillGroupID);
				return;
			}
			SlotSkillGroupData nowSelectSlotSkillGroupData = GetNowSelectSlotSkillGroupData();
			Dictionary<int, int> costItems = SingletonBase<CostHandler>.Instance.GetCostItems(nowSelectSlotSkillGroupData.openSlotCostId);
			string text = string.Empty;
			using (Dictionary<int, int>.Enumerator enumerator = costItems.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					int value = enumerator.Current.Value;
					ItemStruct itemStruct = RTDesignUtil.ItemForm.GetItemStruct(key);
					text = ((!(text == string.Empty)) ? $"{text}、{itemStruct.ItemName}x{value}" : $"{itemStruct.ItemName}x{value}");
				}
			}
			List<string> list = new List<string>();
			list.Add(text);
			SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(2002003, OnConfirmButtonClick, OnCancelClick, UnitSettingOption.TextFormatParam(list.ToArray()));
		}

		private void OnConfirmButtonClick(UnitSettingOption[] param)
		{
			SlotSkillGroupData nowSelectSlotSkillGroupData = GetNowSelectSlotSkillGroupData();
			if (!SingletonBase<CostHandler>.Instance.IsResourceEnough(nowSelectSlotSkillGroupData.openSlotCostId))
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(2002029, OnCancelClick);
				return;
			}
			SingletonBase<PlayerStarPlate>.Instance.OpenSlotSkillGroup(GetUISlotSkillGroupPanel().GetNowStarPlateData().roleUID, _previewSlotSkillGroupID);
			SingletonBase<PlayerStarPlate>.Instance.ChangeChooseSlotSkillGroupID(GetUISlotSkillGroupPanel().GetNowStarPlateData().roleUID, _previewSlotSkillGroupID);
		}

		private void OnCancelClick(UnitSettingOption[] param)
		{
		}

		private bool CheckPriviewSlotSkillGroupOpen()
		{
			return GetUISlotSkillGroupPanel().GetNowStarPlateData().CheckSlotSkillGroupOpen(GetPreviewSlotSkillGroupID());
		}

		private void ChangeSetButtonState(bool isOpne)
		{
			if (isOpne)
			{
				_setButtonLabel.text = RTDesignUtil.TextForm.GetText(2002001);
			}
			else
			{
				_setButtonLabel.text = RTDesignUtil.TextForm.GetText(2002002);
			}
			StarPlateData nowStarPlateData = GetUISlotSkillGroupPanel().GetNowStarPlateData();
			_setButton.GetComponent<UIButton>().isEnabled = _previewSlotSkillGroupID != nowStarPlateData.chooseSlotSkillGroupID;
		}
	}
}
