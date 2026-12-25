using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Dungeon;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel.Dungeon.Select
{
	public class NewSectionNotifier : MonoBehaviour, IElementUnit
	{
		[SerializeField]
		private UIButton _btn;

		[SerializeField]
		private GameObject _notifier;

		private int _explorationType;

		public void Launch(UnitSetting setting)
		{
			PlayerDungeon.AddListener(6, OnListUpdate);
			UnitSettingOption unitSettingOption = UnitSettingOption.FindOption(setting.args, "int_param");
			if (unitSettingOption == null)
			{
				_explorationType = 0;
				Log.Warn("find no int param in [NewSectionNotifier] component");
			}
			else
			{
				_explorationType = ((ParamUnitSettingOption<int>)unitSettingOption).paramLists[0];
			}
			CheckEnableButton();
			CheckNewSectionEnable();
		}

		public void Init(ElementCtrlHolder holder)
		{
			_notifier.SetActive(value: false);
		}

		public void Close(UnitSetting setting)
		{
			PlayerDungeon.RemoveListener(6, OnListUpdate);
		}

		private void OnListUpdate(PlayerDungeonEvent obj)
		{
			CheckEnableButton();
			CheckNewSectionEnable();
		}

		private void CheckEnableButton()
		{
			List<InstanceListData> sections = SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.GetSections();
			int i = 0;
			R_DesignDgnSectionForm binForm = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignDgnSectionForm>();
			int num = 0;
			for (; i < sections.Count; i++)
			{
				InstanceListData instanceListData = sections[i];
				if (instanceListData.Enable)
				{
					R_DesignDgnSectionRow row = binForm.GetRow(instanceListData.SectionId);
					if (_explorationType == row.ExplorationType)
					{
						num++;
					}
				}
			}
			_btn.isEnabled = num > 0;
		}

		private void CheckNewSectionEnable()
		{
			List<InstanceListData> sections = SingletonBase<PlayerDungeon>.Instance.InstanceListHolder.GetSections();
			int i = 0;
			R_DesignDgnSectionForm binForm = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignDgnSectionForm>();
			for (; i < sections.Count; i++)
			{
				InstanceListData instanceListData = sections[i];
				if (instanceListData.Enable)
				{
					R_DesignDgnSectionRow row = binForm.GetRow(instanceListData.SectionId);
					if (_explorationType == row.ExplorationType && instanceListData.IsNew)
					{
						_notifier.SetActive(value: true);
						return;
					}
				}
			}
			_notifier.SetActive(value: false);
		}
	}
}
