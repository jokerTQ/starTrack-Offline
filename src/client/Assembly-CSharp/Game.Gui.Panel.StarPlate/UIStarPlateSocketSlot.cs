using System;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Panel.StarStone;
using Game.Gui.UIBasse;
using Game.Player.StarPlate;
using Game.Player.StarStone;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UIStarPlateSocketSlot : UIAutoCreateItemBase
	{
		public int ownSocketNum;

		[SerializeField]
		protected UISprite _socketSprite;

		[SerializeField]
		protected UISprite _stoneSprite;

		[SerializeField]
		protected UISelectEffect _selectEffect;

		private UIStarPlateSocketList _uIStarPlateSocketList;

		[SerializeField]
		private UIStarStoneDetail _uIStarStoneDetail;

		private void OnEnable()
		{
			UIEventListener uIEventListener = UIEventListener.Get(base.gameObject);
			uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(OnButtonClick));
			UIEventListener uIEventListener2 = UIEventListener.Get(base.gameObject);
			uIEventListener2.onHover = (UIEventListener.BoolDelegate)Delegate.Combine(uIEventListener2.onHover, new UIEventListener.BoolDelegate(OnButtonHover));
		}

		private void OnDisable()
		{
			UIEventListener uIEventListener = UIEventListener.Get(base.gameObject);
			uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uIEventListener.onClick, new UIEventListener.VoidDelegate(OnButtonClick));
			UIEventListener uIEventListener2 = UIEventListener.Get(base.gameObject);
			uIEventListener2.onHover = (UIEventListener.BoolDelegate)Delegate.Remove(uIEventListener2.onHover, new UIEventListener.BoolDelegate(OnButtonHover));
		}

		protected override void ShowData(bool isUpdate)
		{
			_uIStarPlateSocketList = uIStableListBase.GetComponent<UIStarPlateSocketList>();
			ownSocketNum = slotIndex + 1;
			SetStoneUI();
			SetSocketUI();
		}

		private void SetStoneUI()
		{
			StarPlateData nowStarPlateData = GetNowStarPlateData();
			int stoneElementType = nowStarPlateData.GetStoneElementType(ownSocketNum);
			if (stoneElementType == -1)
			{
				_stoneSprite.gameObject.SetGoActive(bActive: false);
				return;
			}
			_stoneSprite.gameObject.SetGoActive(bActive: true);
			_stoneSprite.spriteName = PlayerStarStoneDefine.GetStoneSpriteName(nowStarPlateData.GetStoneElementType(ownSocketNum));
		}

		protected void SetSocketUI()
		{
			RoleGroupStarPlateData nowRoleGroupStarPlateData = GetNowRoleGroupStarPlateData();
			int elementType = nowRoleGroupStarPlateData.GetElementType(ownSocketNum);
			_socketSprite.spriteName = PlayerStarPlateDefine.GetSocketSpriteName(elementType);
			_socketSprite.gameObject.SetActive(value: true);
		}

		protected virtual StarPlateData GetNowStarPlateData()
		{
			return _uIStarPlateSocketList.GetSubPanelStarPlateSocket().GetNowStarPlateData();
		}

		protected virtual RoleGroupStarPlateData GetNowRoleGroupStarPlateData()
		{
			return _uIStarPlateSocketList.GetSubPanelStarPlateSocket().GetNowRoleGroupStarPlateData();
		}

		protected virtual void OnButtonClick(GameObject go)
		{
			if (_uIStarPlateSocketList.GetSubPanelStarPlateSocket().canChangeSocket)
			{
				PanelStarPlate.GetPanel().OpenStarStoneListPanel(ownSocketNum);
			}
		}

		public void ShowSelectEffect()
		{
			_selectEffect.TurnEffect(isOn: true);
		}

		private void OnButtonHover(GameObject go, bool state)
		{
			if (!(_uIStarStoneDetail == null))
			{
				string socketStoneUID = GetNowStarPlateData().GetSocketStoneUID(ownSocketNum);
				if (!string.IsNullOrEmpty(socketStoneUID))
				{
					StarStoneData starStoneData = SingletonBase<PlayerStarStone>.Instance.GetStarStoneData(socketStoneUID);
					_uIStarStoneDetail.ShowStoneDetail(starStoneData, state);
				}
			}
		}
	}
}
