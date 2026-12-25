using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Design;
using Game.Design;
using Game.Gui.Component.Item;
using Game.Gui.Component.RewardReport;
using Game.Item;
using Game.Player.Referee;
using UnityEngine;

namespace Game.Gui.Panel.Tutor.Reward
{
	public class UIRewardBulletinBoard : MonoBehaviour
	{
		[SerializeField]
		private RewardType _type;

		[SerializeField]
		private UIItemHint _hint;

		[SerializeField]
		private UIRewardItem _rewardItemPrefab;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private UIScrollView _scrollView;

		private List<UIRewardItem> _items;

		private UIPanel _panel;

		private UIPanel Panel
		{
			get
			{
				if (!_panel)
				{
					_panel = GetComponent<UIPanel>();
				}
				return _panel;
			}
		}

		private int ReferralLv => int.Parse(SingletonBase<PlayerReferee>.Instance.referral.state);

		public void Show(RewardType type)
		{
			_type = type;
			Panel.alpha = 1f;
			Init();
			UpdateList();
		}

		public void Hide()
		{
			Panel.alpha = 0f;
			_hint.Hide();
		}

		private void Start()
		{
			Hide();
		}

		private void Init()
		{
			if (_items == null)
			{
				_items = new List<UIRewardItem>();
				for (int i = 0; i < RTDesignUtil.TutorForm.RowCount; i++)
				{
					UIRewardItem uIRewardItem = (UIRewardItem)Object.Instantiate(_rewardItemPrefab);
					uIRewardItem.OnHoverCB = OnHover;
					uIRewardItem.transform.SetParent(_grid.transform, worldPositionStays: false);
					uIRewardItem.name = i.ToString();
					_items.Add(uIRewardItem);
				}
				_grid.Reposition();
			}
		}

		private void UpdateList()
		{
			for (int i = 0; i < _items.Count; i++)
			{
				_items[i].gameObject.SetGoActive(bActive: false);
			}
			int num = 0;
			int num2 = 0;
			using (IEnumerator<IDesignRTRow> enumerator = (IEnumerator<IDesignRTRow>)(object)RTDesignUtil.TutorForm.Rows.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					R_DesignTutorRow r_DesignTutorRow = (R_DesignTutorRow)(object)enumerator.Current;
					num2 = ((_type != RewardType.Referral) ? r_DesignTutorRow.GRecruit : r_DesignTutorRow.GTutor);
					if (_type != RewardType.Referee || ReferralLv < r_DesignTutorRow.LV)
					{
						RRewardReport rRewardReport = RewardUtil.GetGiftBoxReward(num2)[0];
						_items[num].SetItem(r_DesignTutorRow.LV, new ItemStruct(rRewardReport.ID));
						_items[num].gameObject.SetGoActive(bActive: true);
						num++;
					}
				}
			}
			if ((bool)_scrollView)
			{
				_scrollView.ResetPosition();
			}
		}

		private void OnHover(UIRewardItem reward, bool value)
		{
			if (value)
			{
				_hint.Show(reward.Item);
			}
			else
			{
				_hint.Hide();
			}
		}
	}
}
