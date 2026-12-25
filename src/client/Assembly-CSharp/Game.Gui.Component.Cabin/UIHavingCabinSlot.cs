using Game.AirshipSimulation;
using Game.Core.Common;
using Game.Gui.UIBasse;
using Game.Player.Airship;
using UnityEngine;

namespace Game.Gui.Component.Cabin
{
	public class UIHavingCabinSlot : UIAutoCreateItemBase
	{
		[SerializeField]
		private GameObject _withdrawBtn;

		[SerializeField]
		private UILabel _cabinName;

		private UIHavingCabinList _uiHavingCabinList;

		private CabinDataInfo _cabinDataInfo;

		private void Awake()
		{
			UIEventListener.Get(_withdrawBtn).onClick = WithdrawCabin;
			UIEventListener.Get(base.gameObject).onClick = GotoCabin;
		}

		protected override void ShowData(bool isUpdate)
		{
			_uiHavingCabinList = uIStableListBase.GetComponent<UIHavingCabinList>();
			_cabinDataInfo = _uiHavingCabinList.GetCabinDataInfo(GetOwnDataIndex());
			if (_cabinDataInfo == null)
			{
				base.gameObject.SetGoActive(bActive: false);
				return;
			}
			base.gameObject.SetGoActive(bActive: true);
			_cabinName.text = _cabinDataInfo.Row.CabinNameString;
		}

		private int GetOwnDataIndex()
		{
			return _uiHavingCabinList.uiPage.GetRealDataIndex(slotIndex);
		}

		private void GotoCabin(GameObject go)
		{
			_uiHavingCabinList.HideList();
			SingletonBase<PlayerAirship>.Instance.currentAirship.BuildMode = AirshipBuildMode.Not;
			SingletonBase<PlayerAirship>.Instance.currentAirship.MyCabinCtrl.GetCabin(_cabinDataInfo.SlotID).OnClick();
		}

		private void WithdrawCabin(GameObject go)
		{
			SingletonBase<PlayerAirship>.Instance.currentAirship.BuildMode = AirshipBuildMode.CabinOut;
			SingletonBase<PlayerAirship>.Instance.currentAirship.MyCabinCtrl.GetCabin(_cabinDataInfo.SlotID).OnClick();
		}
	}
}
