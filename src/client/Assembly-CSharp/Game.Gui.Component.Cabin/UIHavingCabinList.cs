using System.Collections.Generic;
using Game.AirshipSimulation;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Gui.UIBasse;
using Game.Player.Airship;
using UnityEngine;

namespace Game.Gui.Component.Cabin
{
	public class UIHavingCabinList : UIAutoCreateListBase
	{
		private const int EACH_PAGE_COUNT = 5;

		private const int SPRITE_ROTATAION_Z = 180;

		[SerializeField]
		private GameObject _arrowBtn;

		[SerializeField]
		private GameObject _mask;

		[SerializeField]
		private UIPlayTween _showListTween;

		[SerializeField]
		private TweenPosition _tweenPosition;

		public UIPage uiPage;

		private bool _isShowlist = true;

		private bool _isSetTweenPostion;

		protected override void OnListAwake()
		{
			UIEventListener.Get(_arrowBtn).onClick = OnArrowBtnClick;
			_isShowlist = true;
			_mask.SetGoActive(bActive: false);
			_arrowBtn.transform.rotation = Quaternion.Euler(0f, 0f, 180f);
			SingletonBase<PlayerAirship>.Instance.currentAirship.arrowlBtnEnable = ArrowBtnEnable;
			SingletonBase<PlayerAirship>.Instance.moveCabinToStorageCB = HandleMoveCabinToStorageCB;
		}

		private void ArrowBtnEnable(bool enable)
		{
			_arrowBtn.SetGoActive(enable);
		}

		private void OnArrowBtnClick(GameObject go)
		{
			if (!_isSetTweenPostion)
			{
				_isSetTweenPostion = true;
				_tweenPosition.from.x = base.transform.localPosition.x;
			}
			if (_isShowlist)
			{
				ShowList();
			}
			else
			{
				HideList();
			}
		}

		private void ShowList()
		{
			_isShowlist = false;
			_mask.SetGoActive(bActive: true);
			_arrowBtn.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
			BR.GPanelMgr.PushReturnEvent(HideList);
			uiPage.Init(5, SingletonBase<PlayerAirship>.Instance.CabinList.Count, OnChangePage);
			ShowData(5);
			_showListTween.Play(forward: true);
		}

		public void HideList()
		{
			_isShowlist = true;
			_mask.SetGoActive(bActive: false);
			_arrowBtn.transform.rotation = Quaternion.Euler(0f, 0f, 180f);
			BR.GPanelMgr.RemoveReturnEvent(HideList);
			_showListTween.Play(forward: false);
		}

		private void OnChangePage()
		{
			ShowData(5);
		}

		public CabinDataInfo GetCabinDataInfo(int index)
		{
			if (index >= SingletonBase<PlayerAirship>.Instance.CabinList.Count)
			{
				return null;
			}
			int num = 0;
			foreach (KeyValuePair<int, CabinDataInfo> cabin in SingletonBase<PlayerAirship>.Instance.CabinList)
			{
				CabinDataInfo value = cabin.Value;
				if (num == index)
				{
					return value;
				}
				num++;
			}
			return SingletonBase<PlayerAirship>.Instance.CabinList[index];
		}

		private void HandleMoveCabinToStorageCB()
		{
			uiPage.Init(5, SingletonBase<PlayerAirship>.Instance.CabinList.Count, OnChangePage);
			ShowData(5);
		}
	}
}
