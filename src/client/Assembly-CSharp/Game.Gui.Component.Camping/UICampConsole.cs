using System;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Player.Camping;
using UnityEngine;

namespace Game.Gui.Component.Camping
{
	public class UICampConsole : MonoBehaviour
	{
		[SerializeField]
		private UILabel _lbCampingAP;

		[SerializeField]
		private UIButton _btnGift;

		[SerializeField]
		private UIButton _btnTent;

		[SerializeField]
		private UIButton _btnBGM;

		[SerializeField]
		private UIButton _btnFishing;

		private Action _giftBtnOnClickAction;

		private Action _tentBtnOnClickAction;

		private Action _bgmBtnOnClickAction;

		private Action _fishingBtnOnClickAction;

		private void Awake()
		{
			_btnGift.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonGiftOnClick;
			_btnTent.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonTentOnClick;
			_btnBGM.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonBGMOnClick;
			_btnFishing.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonFishingOnClick;
		}

		private void OnEnable()
		{
			RefreshCampingAp();
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(1, OnCampingSynced);
		}

		private void OnDisable()
		{
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(1, OnCampingSynced);
		}

		public void SetGiftButtonOnClickAction(Action action)
		{
			_giftBtnOnClickAction = action;
		}

		public void SetTentButtonOnClickAction(Action action)
		{
			_tentBtnOnClickAction = action;
		}

		public void SetBGMButtonOnClickAction(Action action)
		{
			_bgmBtnOnClickAction = action;
		}

		public void SetFishingButtonOnClickAction(Action action)
		{
			_fishingBtnOnClickAction = action;
		}

		private void OnCampingSynced(CampingEvent evt)
		{
			RefreshCampingAp();
		}

		private void ButtonGiftOnClick(GameObject go)
		{
			if (_giftBtnOnClickAction != null)
			{
				_giftBtnOnClickAction();
			}
		}

		private void ButtonTentOnClick(GameObject go)
		{
			if (_tentBtnOnClickAction != null)
			{
				_tentBtnOnClickAction();
			}
		}

		private void ButtonBGMOnClick(GameObject go)
		{
			if (_bgmBtnOnClickAction != null)
			{
				_bgmBtnOnClickAction();
			}
		}

		private void ButtonFishingOnClick(GameObject go)
		{
			if (_fishingBtnOnClickAction != null)
			{
				_fishingBtnOnClickAction();
			}
		}

		private void RefreshCampingAp()
		{
			_lbCampingAP.text = $"{GetCampingAP()}";
		}

		private int GetCampingAP()
		{
			return (int)SingletonBase<PlayerCamping>.Instance.CampingUsedData["AP"];
		}
	}
}
