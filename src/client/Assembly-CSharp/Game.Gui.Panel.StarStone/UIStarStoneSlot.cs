using System;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Gui.Panel.StarPlate;
using Game.Player.StarPlate;
using Game.Player.StarStone;
using UnityEngine;

namespace Game.Gui.Panel.StarStone
{
	public class UIStarStoneSlot : MonoBehaviour
	{
		[SerializeField]
		private UISprite _stoneSprite;

		[SerializeField]
		private UILabel _stoneNameLabel;

		[SerializeField]
		private UISelectEffect _selectEffect;

		private UIStarStoneList _starStoneList;

		private bool _canInset;

		private int _index;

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

		public void ShowData(int idx, UIStarStoneList starStoneList)
		{
			_index = idx;
			_starStoneList = starStoneList;
			StarStoneData freeStarStoneDataByIndex = SingletonBase<PlayerStarStone>.Instance.GetFreeStarStoneDataByIndex(_index);
			if (freeStarStoneDataByIndex == null)
			{
				base.gameObject.SetActive(value: false);
				return;
			}
			base.gameObject.SetActive(value: true);
			_canInset = PanelStarPlate.GetPanel().GetNowStarPlateData().CheckStoneInsert(_starStoneList.nowSelectSocketNum, freeStarStoneDataByIndex);
			ChangeButtonEffect(_canInset);
			_stoneSprite.spriteName = PlayerStarStoneDefine.GetStoneSpriteName(freeStarStoneDataByIndex.slotElementType);
			if (_canInset)
			{
				_stoneNameLabel.text = freeStarStoneDataByIndex.GetStoneNameWithLV();
			}
			else
			{
				_stoneNameLabel.text = NGUIText.StripSymbols(freeStarStoneDataByIndex.GetStoneNameWithLV());
			}
		}

		private void OnButtonClick(GameObject go)
		{
			StarStoneData freeStarStoneDataByIndex = SingletonBase<PlayerStarStone>.Instance.GetFreeStarStoneDataByIndex(_index);
			if (freeStarStoneDataByIndex == null)
			{
				Debug.LogError("starStoneData == nul, _index  =  " + _index);
				return;
			}
			_starStoneList.SetNowSelectStarStone(freeStarStoneDataByIndex, _canInset);
			StoneDetail(isShow: true);
			_selectEffect.TurnEffect(isOn: true);
		}

		private void InsertStarStone()
		{
			StarStoneData freeStarStoneDataByIndex = SingletonBase<PlayerStarStone>.Instance.GetFreeStarStoneDataByIndex(_index);
			StarPlateData nowStarPlateData = PanelStarPlate.GetPanel().GetNowStarPlateData();
			string socketStoneUID = nowStarPlateData.GetSocketStoneUID(_starStoneList.nowSelectSocketNum);
			if (!string.IsNullOrEmpty(socketStoneUID))
			{
				SingletonBase<PlayerStarStone>.Instance.TakeOutStarStone(_starStoneList.nowSelectSocketNum, socketStoneUID);
			}
			SingletonBase<PlayerStarStone>.Instance.InsertStarStone(nowStarPlateData.roleGroupID, nowStarPlateData.roleUID, _starStoneList.nowSelectSocketNum, freeStarStoneDataByIndex.starStoneUid);
		}

		private void OnButtonHover(GameObject go, bool state)
		{
			StoneDetail(state);
		}

		private void StoneDetail(bool isShow)
		{
			StarStoneData freeStarStoneDataByIndex = SingletonBase<PlayerStarStone>.Instance.GetFreeStarStoneDataByIndex(_index);
			PanelStarPlate.GetPanel().ShowStoneDetail(freeStarStoneDataByIndex, isShow);
			PanelStarPlate.GetPanel().ShowStoneChangeRoleAttrPreview(freeStarStoneDataByIndex.starStoneUid, _starStoneList.nowSelectSocketNum, isShow);
		}

		private void ChangeButtonEffect(bool active)
		{
			_stoneNameLabel.color = ((!active) ? Color.gray : Color.white);
		}
	}
}
