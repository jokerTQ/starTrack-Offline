using System;
using System.Collections.Generic;
using Game.Gui.Panel.StarPlate;
using Game.Gui.UIBasse;
using Game.Player.StarStone;
using UnityEngine;

namespace Game.Gui.Panel.StarStone
{
	public class UIStarStoneSacrificeSlot : UIAutoCreateItemBase
	{
		[SerializeField]
		private GameObject _emptyEffect;

		[SerializeField]
		private UISprite _stoneSprite;

		[SerializeField]
		private UILabel _stoneNameLabel;

		private UIStarStoneSacrificeList _uIStarStoneSacrificeList;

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
			_uIStarStoneSacrificeList = uIStableListBase.GetComponent<UIStarStoneSacrificeList>();
			StarStoneData ownStarStoneSacrificeData = GetOwnStarStoneSacrificeData();
			if (ownStarStoneSacrificeData == null)
			{
				_emptyEffect.SetActive(value: true);
				_stoneSprite.gameObject.SetActive(value: false);
				_stoneNameLabel.gameObject.SetActive(value: false);
			}
			else
			{
				_emptyEffect.SetActive(value: false);
				_stoneSprite.gameObject.SetActive(value: true);
				_stoneNameLabel.gameObject.SetActive(value: true);
				_stoneSprite.spriteName = PlayerStarStoneDefine.GetStoneSpriteName(ownStarStoneSacrificeData.slotElementType);
				_stoneNameLabel.text = ownStarStoneSacrificeData.GetStoneNameWithLV();
			}
		}

		private UIStarStoneStrengthen GetUIStarStoneStrengthen()
		{
			return _uIStarStoneSacrificeList.GetUIStarStoneStrengthen();
		}

		private StarStoneData GetOwnStarStoneSacrificeData()
		{
			List<StarStoneData> sacrificeStarStoneList = GetUIStarStoneStrengthen().GetSacrificeStarStoneList();
			if (slotIndex < sacrificeStarStoneList.Count)
			{
				return sacrificeStarStoneList[slotIndex];
			}
			return null;
		}

		private void OnButtonClick(GameObject go)
		{
			GetUIStarStoneStrengthen().RemoveSacrificeStarStone(GetOwnStarStoneSacrificeData());
			StoneDetail(isShow: true);
		}

		private void OnButtonHover(GameObject go, bool state)
		{
			StoneDetail(state);
		}

		private void StoneDetail(bool isShow)
		{
			StarStoneData ownStarStoneSacrificeData = GetOwnStarStoneSacrificeData();
			PanelStarPlate.GetPanel().ShowStoneDetail(ownStarStoneSacrificeData, isShow);
		}
	}
}
