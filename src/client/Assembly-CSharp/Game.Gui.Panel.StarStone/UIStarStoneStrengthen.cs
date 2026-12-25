using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.BracerGuild.Transmute;
using Game.Gui.Component.Common;
using Game.Player.Level;
using Game.Player.StarStone;
using UnityEngine;

namespace Game.Gui.Panel.StarStone
{
	public class UIStarStoneStrengthen : MonoBehaviour
	{
		[SerializeField]
		private UIStarStoneStrengthenList _uIStarStoneStrengthenList;

		[SerializeField]
		private UISprite _strengthenStoneSprite;

		[SerializeField]
		private UILabel _strengthenStoneNameLabel;

		[SerializeField]
		private UISprite _previewStrengthenStoneSprite;

		[SerializeField]
		private UILabel _previewStrengthenStoneNameLabel;

		[SerializeField]
		private UITransmuteCost _uiTransmuteCost;

		[SerializeField]
		private UIStarStoneStrengthenEffect _uIStarStoneStrengthenEffect;

		[SerializeField]
		private UIStarStoneSacrificeList _uIStarStoneSacrificeList;

		[SerializeField]
		private UIExpBar _expBar;

		[SerializeField]
		private UILabel _increaseRateLabel;

		[SerializeField]
		private GameObject _maxEffect;

		[SerializeField]
		private UIButton _strengthenBtn;

		[SerializeField]
		private UIStarStoneDetail _uIStarStoneDetail;

		private List<StarStoneData> _sacrificeStarStoneList = new List<StarStoneData>();

		private string _strengthenStoneUID;

		private StarStoneData _strengthenStone;

		[SerializeField]
		private GameObject _strengthenStoneObj;

		private bool _isleveUpProcessLvMax;

		private void Awake()
		{
			UIEventListener.Get(_strengthenBtn.gameObject).onClick = DoStrengthen;
			UIEventListener.Get(_strengthenStoneObj).onHover = OnStrengthenStonButtonHover;
		}

		private void OnEnable()
		{
			BR.GPanelMgr.PushReturnEvent(ClosePanel);
			PlayerStarStone instance = SingletonBase<PlayerStarStone>.Instance;
			instance.updatePanel = (Action)Delegate.Combine(instance.updatePanel, new Action(InitUI));
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				PlayerStarStone instance = SingletonBase<PlayerStarStone>.Instance;
				instance.updatePanel = (Action)Delegate.Remove(instance.updatePanel, new Action(InitUI));
			}
		}

		public void OpenPanel(string strengthenStoneUID)
		{
			base.gameObject.SetActive(value: true);
			_strengthenStoneUID = strengthenStoneUID;
			_uIStarStoneStrengthenEffect.gameObject.SetActive(value: false);
			InitUI();
		}

		private void InitUI()
		{
			_strengthenStone = SingletonBase<PlayerStarStone>.Instance.GetStarStoneData(_strengthenStoneUID);
			_sacrificeStarStoneList.Clear();
			_uIStarStoneStrengthenList.ShowListData(this);
			_uIStarStoneSacrificeList.ShowSacrificeList(this);
			_expBar.SetBaseLevel(_strengthenStone.level);
			_increaseRateLabel.text = string.Format("{0}", _strengthenStone.level.GetNowProcess().ToString("0.##%"));
			_previewStrengthenStoneNameLabel.gameObject.SetActive(value: false);
			_previewStrengthenStoneSprite.gameObject.SetActive(value: false);
			_strengthenStoneSprite.spriteName = PlayerStarStoneDefine.GetStoneSpriteName(_strengthenStone.slotElementType);
			_strengthenStoneNameLabel.text = _strengthenStone.GetStoneNameWithLV();
			_maxEffect.SetActive(_strengthenStone.level.IsLvXpMax());
			_uiTransmuteCost.HideCostInfo();
			_strengthenBtn.isEnabled = false;
			_uIStarStoneStrengthenEffect.CheckShowEffect(_strengthenStone);
			_isleveUpProcessLvMax = false;
		}

		public void ClosePanel()
		{
			base.gameObject.SetActive(value: false);
			BR.GPanelMgr.RemoveReturnEvent(ClosePanel);
			if (SingletonBase<PlayerStarStone>.Instance.strengthenStoneUpdateDetail != null)
			{
				SingletonBase<PlayerStarStone>.Instance.strengthenStoneUpdateDetail();
			}
		}

		public void AddSacrificeStarStone(StarStoneData starStoneData)
		{
			if (!_strengthenStone.level.IsLvXpMax() && !_isleveUpProcessLvMax)
			{
				_sacrificeStarStoneList.Add(starStoneData);
				OnSacrificeStarStoneChange();
			}
		}

		public void RemoveSacrificeStarStone(StarStoneData starStoneData)
		{
			_sacrificeStarStoneList.Remove(starStoneData);
			OnSacrificeStarStoneChange();
		}

		public List<StarStoneData> GetSacrificeStarStoneList()
		{
			return _sacrificeStarStoneList;
		}

		public void DoStrengthen(GameObject go)
		{
			_uIStarStoneStrengthenEffect.SetXpupEffect(_strengthenStone);
			SingletonBase<PlayerStarStone>.Instance.StrengthenStarStone(_strengthenStone, _sacrificeStarStoneList);
		}

		private void OnSacrificeStarStoneChange()
		{
			_uIStarStoneStrengthenList.ShowListData(this);
			_uIStarStoneSacrificeList.ShowSacrificeList(this);
			int num = 0;
			for (int i = 0; i < _sacrificeStarStoneList.Count; i++)
			{
				StarStoneData starStoneData = _sacrificeStarStoneList[i];
				num += RTDesignUtil.ItemExpForm.SafeGetRow(starStoneData.expGroup, starStoneData.level.Lv).Exp;
			}
			Level level = _strengthenStone.level;
			LeveUpProcessData leveUpProcessData = level.TestLvUp(num);
			_isleveUpProcessLvMax = leveUpProcessData.finalLevel.IsLvXpMax();
			List<int> list = new List<int>();
			List<float> list2 = new List<float>();
			using (Dictionary<int, float>.Enumerator enumerator = leveUpProcessData.process.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					float value = enumerator.Current.Value;
					int item = key + _strengthenStone.upgradePrice;
					list.Add(item);
					list2.Add(value);
				}
			}
			_uiTransmuteCost.SetCostInfo(list, list2);
			_strengthenBtn.isEnabled = _uiTransmuteCost.IsResourceEnough();
			bool flag = leveUpProcessData.totalIncreaseRate != 0f;
			if (flag)
			{
				_increaseRateLabel.text = string.Format("{0}(+{1})", leveUpProcessData.finalLevel.GetNowProcess().ToString("0.##%"), leveUpProcessData.totalIncreaseRate.ToString("0.##%"));
				_previewStrengthenStoneNameLabel.text = _strengthenStone.GetStoneNameWithLV(leveUpProcessData.finalLevel.Lv);
			}
			else
			{
				_increaseRateLabel.text = string.Format("{0}", leveUpProcessData.finalLevel.GetNowProcess().ToString("0.##%"));
				_strengthenBtn.isEnabled = false;
			}
			_previewStrengthenStoneNameLabel.gameObject.SetActive(flag);
			_previewStrengthenStoneSprite.gameObject.SetActive(flag);
			_previewStrengthenStoneSprite.spriteName = PlayerStarStoneDefine.GetStoneSpriteName(_strengthenStone.slotElementType);
			_expBar.SetIncreasedExp(num);
			_maxEffect.SetActive(_strengthenStone.level.IsLvXpMax());
		}

		private void OnStrengthenStonButtonHover(GameObject go, bool state)
		{
			_uIStarStoneDetail.ShowStoneDetail(_strengthenStone, state);
		}
	}
}
