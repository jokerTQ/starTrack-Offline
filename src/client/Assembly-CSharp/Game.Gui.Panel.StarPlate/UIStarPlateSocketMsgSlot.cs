using System;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.StarPlate;
using Game.Player.StarStone;
using UnityEngine;

namespace Game.Gui.Panel.StarPlate
{
	public class UIStarPlateSocketMsgSlot : MonoBehaviour
	{
		public int ownSocketNum;

		[SerializeField]
		private UISprite _socketSprite;

		[SerializeField]
		private UISprite _stoneSprite;

		[SerializeField]
		private GameObject _noStarStonePrompt;

		[SerializeField]
		private UISprite _stoneTextSprite;

		[SerializeField]
		private GameObject _hasStoneEffect;

		[SerializeField]
		private UILabel _stoneName;

		[SerializeField]
		private UISelectEffect _selectEffect;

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

		public void ShowData(int idx)
		{
			ownSocketNum = idx + 1;
			SetStoneUI();
			SetSocketUI();
		}

		private void SetSocketUI()
		{
			RoleGroupStarPlateData nowRoleGroupStarPlateData = GetNowRoleGroupStarPlateData();
			int elementType = nowRoleGroupStarPlateData.GetElementType(ownSocketNum);
			_socketSprite.spriteName = PlayerStarPlateDefine.GetSocketSpriteName(elementType);
			_socketSprite.gameObject.SetActive(value: true);
		}

		private void SetStoneUI()
		{
			StarPlateData nowStarPlateData = GetNowStarPlateData();
			string socketStoneUID = nowStarPlateData.GetSocketStoneUID(ownSocketNum);
			if (string.IsNullOrEmpty(socketStoneUID))
			{
				_stoneSprite.gameObject.SetActive(value: false);
				_noStarStonePrompt.SetActive(value: true);
				_hasStoneEffect.SetActive(value: false);
				_stoneName.text = string.Empty;
			}
			else
			{
				_stoneSprite.gameObject.SetActive(value: true);
				_noStarStonePrompt.SetActive(value: false);
				StarStoneData starStoneData = SingletonBase<PlayerStarStone>.Instance.GetStarStoneData(socketStoneUID);
				_stoneSprite.spriteName = PlayerStarStoneDefine.GetStoneSpriteName(starStoneData.slotElementType);
				_hasStoneEffect.SetActive(value: true);
				_stoneName.text = starStoneData.GetStoneNameWithLV();
			}
			RoleGroupStarPlateData nowRoleGroupStarPlateData = GetNowRoleGroupStarPlateData();
			int elementType = nowRoleGroupStarPlateData.GetElementType(ownSocketNum);
			if (elementType == 0)
			{
				_stoneTextSprite.gameObject.SetActive(value: false);
				return;
			}
			_stoneTextSprite.gameObject.SetActive(value: true);
			_stoneTextSprite.spriteName = PlayerStarStoneDefine.GetStoneTextSpriteName(elementType);
		}

		private StarPlateData GetNowStarPlateData()
		{
			return PanelStarPlate.GetPanel().GetNowStarPlateData();
		}

		private RoleGroupStarPlateData GetNowRoleGroupStarPlateData()
		{
			return PanelStarPlate.GetPanel().GetNowRoleGroupStarPlateData();
		}

		private void OnButtonClick(GameObject go)
		{
			PanelStarPlate.GetPanel().OpenStarStoneListPanel(ownSocketNum);
			StoneDetail(isShow: true);
		}

		private void OnButtonHover(GameObject go, bool state)
		{
			StoneDetail(state);
		}

		private void StoneDetail(bool isShow)
		{
			string socketStoneUID = GetNowStarPlateData().GetSocketStoneUID(ownSocketNum);
			if (!string.IsNullOrEmpty(socketStoneUID))
			{
				StarStoneData starStoneData = SingletonBase<PlayerStarStone>.Instance.GetStarStoneData(socketStoneUID);
				PanelStarPlate.GetPanel().ShowStoneDetail(starStoneData, isShow);
				SingletonBase<PlayerStarStone>.Instance.strengthenStoneUpdateDetail = UpdateDetail;
			}
		}

		private void UpdateDetail()
		{
			StoneDetail(isShow: true);
		}

		public void ShowSelectEffect()
		{
			_selectEffect.TurnEffect(isOn: true);
		}
	}
}
