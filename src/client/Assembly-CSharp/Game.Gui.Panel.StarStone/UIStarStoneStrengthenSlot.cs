using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Gui.UIBasse;
using Game.Player.StarStone;
using UnityEngine;

namespace Game.Gui.Panel.StarStone
{
	public class UIStarStoneStrengthenSlot : UIAutoCreateItemBase
	{
		[SerializeField]
		private UISprite _stoneSprite;

		[SerializeField]
		private UILabel _stoneNameLabel;

		[SerializeField]
		private UISelectEffect _uISelectEffect;

		[SerializeField]
		private UIStarStoneDetail _uIStarStoneDetail;

		private UIStarStoneStrengthenList _starStoneStrengthenList;

		private bool _isSelect;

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
			_starStoneStrengthenList = uIStableListBase.GetComponent<UIStarStoneStrengthenList>();
			StarStoneData freeStarStoneDataByIndex = SingletonBase<PlayerStarStone>.Instance.GetFreeStarStoneDataByIndex(GetOwnDataIndex());
			if (freeStarStoneDataByIndex == null)
			{
				base.gameObject.SetActive(value: false);
				return;
			}
			base.gameObject.SetActive(value: true);
			_stoneSprite.spriteName = PlayerStarStoneDefine.GetStoneSpriteName(freeStarStoneDataByIndex.slotElementType);
			_stoneNameLabel.text = freeStarStoneDataByIndex.GetStoneNameWithLV();
			List<StarStoneData> sacrificeStarStoneList = GetUIStarStoneStrengthen().GetSacrificeStarStoneList();
			int num = sacrificeStarStoneList.IndexOf(freeStarStoneDataByIndex);
			if (num == -1)
			{
				_isSelect = false;
			}
			else
			{
				_isSelect = true;
			}
			_uISelectEffect.TurnEffect(_isSelect);
		}

		private int GetOwnDataIndex()
		{
			return _starStoneStrengthenList.uIPage.GetRealDataIndex(slotIndex);
		}

		private void OnButtonClick(GameObject go)
		{
			StarStoneData freeStarStoneDataByIndex = SingletonBase<PlayerStarStone>.Instance.GetFreeStarStoneDataByIndex(GetOwnDataIndex());
			_uIStarStoneDetail.ShowStoneDetail(freeStarStoneDataByIndex, hoverState: true);
			if (_isSelect || GetUIStarStoneStrengthen().GetSacrificeStarStoneList().Count < 5)
			{
				if (!_isSelect)
				{
					GetUIStarStoneStrengthen().AddSacrificeStarStone(freeStarStoneDataByIndex);
				}
				else
				{
					GetUIStarStoneStrengthen().RemoveSacrificeStarStone(freeStarStoneDataByIndex);
				}
			}
		}

		private void OnButtonHover(GameObject go, bool state)
		{
			StarStoneData freeStarStoneDataByIndex = SingletonBase<PlayerStarStone>.Instance.GetFreeStarStoneDataByIndex(GetOwnDataIndex());
			_uIStarStoneDetail.ShowStoneDetail(freeStarStoneDataByIndex, state);
		}

		private UIStarStoneStrengthen GetUIStarStoneStrengthen()
		{
			return _starStoneStrengthenList.GetUIStarStoneStrengthen();
		}
	}
}
