using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.StarStone;
using UnityEngine;

namespace Game.Gui.Panel.StarStone
{
	public class UIStarStoneStrengthenEffect : MonoBehaviour
	{
		[SerializeField]
		private UILabel _stonelvResult;

		[SerializeField]
		private UIStarStoneStrengthenResultList uIStarStoneStrengthenResultList;

		[SerializeField]
		private UICompleteEffect uICompleteEffect;

		private bool _showXpup;

		private StarStoneData _strengthenStoneBefore;

		private StarStoneData _newStarStoneData;

		private void Awake()
		{
		}

		public void CheckShowEffect(StarStoneData newStarStoneData)
		{
			if (_showXpup)
			{
				_newStarStoneData = newStarStoneData;
				if (_strengthenStoneBefore.level.Lv != newStarStoneData.level.Lv)
				{
					_stonelvResult.text = string.Format(RTDesignUtil.TextForm.GetText(2001123), newStarStoneData.GetStoneNameWithLV());
					uICompleteEffect.ShowUpgradeDoneTween(isLvUp: true, this, ShowLvUpResult);
				}
				else
				{
					_stonelvResult.text = string.Format(RTDesignUtil.TextForm.GetText(2001122), newStarStoneData.GetStoneNameWithLV(), _strengthenStoneBefore.level.CalculateIncreasePercent(newStarStoneData.level.Xp));
					uICompleteEffect.ShowUpgradeDoneTween(isLvUp: true, this, null);
				}
				_showXpup = false;
			}
		}

		private void ShowLvUpResult()
		{
			uIStarStoneStrengthenResultList.ShowLvUpResult(_strengthenStoneBefore, _newStarStoneData);
		}

		public void SetXpupEffect(StarStoneData strengthenStoneBefore)
		{
			_strengthenStoneBefore = strengthenStoneBefore;
			_showXpup = true;
		}
	}
}
