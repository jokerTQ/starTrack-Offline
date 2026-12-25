using System.Collections.Generic;
using Game.Gui.Component.RewardReport;
using Game.Gui.Panel.Tutor.Reward;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleReturnReward : MonoBehaviour
	{
		[SerializeField]
		private UIRewardReportItem _rewardItemPrefab;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private TweenAlpha _tweenOpenReward;

		[SerializeField]
		private TweenAlpha _tweenCloseReward;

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

		public void Show()
		{
			_tweenOpenReward.gameObject.SetGoActive(bActive: true);
			_tweenOpenReward.ResetToBeginning();
			_tweenOpenReward.Play();
		}

		public void Hide()
		{
			_tweenCloseReward.ResetToBeginning();
			_tweenCloseReward.Play();
		}

		private void Awake()
		{
		}

		public void UpdateList(List<UIRoleReturn.RewardItem> rewards)
		{
			List<Transform> childList = _grid.GetChildList();
			int count = childList.Count;
			int count2 = rewards.Count;
			int num = Mathf.Max(count, count2);
			for (int i = 0; i < num; i++)
			{
				UIRewardReportItem uIRewardReportItem;
				if (i < count)
				{
					uIRewardReportItem = childList[i].GetComponent<UIRewardReportItem>();
				}
				else
				{
					uIRewardReportItem = (UIRewardReportItem)Object.Instantiate(_rewardItemPrefab);
					uIRewardReportItem.transform.SetParent(_grid.transform, worldPositionStays: false);
					uIRewardReportItem.name = i.ToString();
				}
				if (i < count2)
				{
					UIRoleReturn.RewardItem rewardItem = rewards[i];
					uIRewardReportItem.SetInfo(rewardItem.RType, rewardItem.ID, rewardItem.Amount, 1f);
					uIRewardReportItem.gameObject.SetGoActive(bActive: true);
				}
				else
				{
					uIRewardReportItem.gameObject.SetGoActive(bActive: false);
				}
			}
			_grid.Reposition();
			_scrollView.ResetPosition();
		}

		public void OnTweenCloseFinish()
		{
			_tweenOpenReward.gameObject.SetGoActive(bActive: false);
		}
	}
}
