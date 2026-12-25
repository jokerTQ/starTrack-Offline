using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Player.Currency;
using Game.Player.Dungeon;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Complete
{
	public class UIDungeonCompleteLottery : MonoBehaviour
	{
		public const int GIFT = 1;

		public const int EXPLORE_SKILL = 2;

		public const int RARE_EXPLORE_SKILL = 3;

		public const int EVT_LV_BUFFER = 4;

		private RewardHolder _resultHolder;

		private bool _uesEnd;

		[SerializeField]
		private UIPlayTween _playGoIn;

		[SerializeField]
		private UIPlayTween _bonusReward;

		[SerializeField]
		private GameObject _cards1;

		[SerializeField]
		private GameObject _cards2;

		[SerializeField]
		private GameObject _cards3;

		[SerializeField]
		private GameObject _button1;

		[SerializeField]
		private GameObject _button2;

		[SerializeField]
		private GameObject _button3;

		[SerializeField]
		private UILabel _rewardLabel;

		[SerializeField]
		private UIPlayTween _theFlop;

		[SerializeField]
		private UISprite _theFlopFacade;

		[SerializeField]
		private UIObjectControlSize[] _spriteSize;

		public RewardHolder ResultHolder
		{
			get
			{
				return _resultHolder;
			}
			set
			{
				_resultHolder = value;
				InitLottery();
			}
		}

		public bool DungeonCompleteEnd => _uesEnd;

		public void PlayGoIn()
		{
			_playGoIn.gameObject.SetActive(value: true);
			_playGoIn.Play(forward: true);
		}

		public void PlayBonusReward()
		{
			_bonusReward.gameObject.SetActive(value: true);
			_bonusReward.Play(forward: true);
		}

		public void PlayTheFlop()
		{
			_theFlop.gameObject.SetActive(value: true);
			_theFlop.Play(forward: true);
		}

		public void HideCards()
		{
			_cards1.gameObject.SetActive(value: false);
			_cards2.gameObject.SetActive(value: false);
			_cards3.gameObject.SetActive(value: false);
		}

		public void HideButton()
		{
			_button1.gameObject.SetActive(value: false);
			_button2.gameObject.SetActive(value: false);
			_button3.gameObject.SetActive(value: false);
		}

		public void ShowButton1()
		{
			_button1.SetActive(value: true);
		}

		public void ShowButton2()
		{
			_button2.SetActive(value: true);
		}

		public void ShowButton3()
		{
			_button3.SetActive(value: true);
		}

		public void TriggerUesEnd()
		{
			_uesEnd = true;
		}

		private void InitLottery()
		{
			R_DesignDgnResultRow row = RTDesignUtil.DgnResultForm.GetRow(ResultHolder.ResultId);
			_uesEnd = false;
			int resultPrizeType = ResultHolder.ResultPrizeType;
			if (resultPrizeType == 1)
			{
				SetRewardLabel(InitGift(ResultHolder.GiftBoxResultInfo));
				SetTheFlopFacadeSprite(row.GiftCardName);
			}
			for (int i = 0; i < _spriteSize.Length; i++)
			{
				if (_spriteSize[i] != null)
				{
					_spriteSize[i].UpdateSize();
				}
			}
		}

		private void SetRewardLabel(string text)
		{
			_rewardLabel.text = text;
		}

		private void SetTheFlopFacadeSprite(string spriteName)
		{
			_theFlopFacade.spriteName = spriteName;
		}

		private string InitGift(GiftBoxResultInfo info)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (Dictionary<int, int>.Enumerator enumerator = info.Currencies.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value > 0)
					{
						stringBuilder.AppendLine($"{CurrencyUtil.GetCurrencyName((CurrencyType)enumerator.Current.Key)}  [FCD97A]X{enumerator.Current.Value}[-]");
					}
				}
			}
			R_DesignItemForm itemForm = RTDesignUtil.ItemForm;
			using (Dictionary<int, int>.Enumerator enumerator2 = info.Items.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (enumerator2.Current.Value > 0)
					{
						if (!itemForm.HasRow(enumerator2.Current.Key))
						{
							Log.Error("Has no item id:{0}", enumerator2.Current.Key);
						}
						else
						{
							stringBuilder.AppendLine($"{itemForm.GetRow(enumerator2.Current.Key).ItemName} [FCD97A]X{enumerator2.Current.Value}[-]");
						}
					}
				}
			}
			R_DesignRoleForm roleForm = RTDesignUtil.RoleForm;
			using (Dictionary<int, int>.Enumerator enumerator3 = info.Roles.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					if (enumerator3.Current.Value > 0)
					{
						if (!roleForm.HasRow(enumerator3.Current.Key))
						{
							Log.Error("Has no role id:{0}", enumerator3.Current.Key);
						}
						else
						{
							stringBuilder.AppendLine($"{roleForm.GetRow(enumerator3.Current.Key).Name} [FCD97A]X{enumerator3.Current.Value}[-]");
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		private string InitExploreSkill(int id)
		{
			return CommonUtil.GetText(RTDesignUtil.ExploratorySkillForm.GetRow(id).Name);
		}

		private string InitEvtLvBuffer(int id)
		{
			string arg = string.Format(CommonUtil.GetText(699995), id);
			return $"{arg}\n";
		}

		private void Awake()
		{
			_playGoIn.gameObject.SetActive(value: false);
			_bonusReward.gameObject.SetActive(value: false);
			_button1.SetActive(value: false);
			_button2.SetActive(value: false);
			_button3.SetActive(value: false);
		}
	}
}
