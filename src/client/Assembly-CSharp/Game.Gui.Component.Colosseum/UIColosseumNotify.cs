using System.Collections.Generic;
using System.Linq;
using Game.Gui.UIBasse;
using Game.Player.Arena;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIColosseumNotify : UICustomListBase
	{
		[SerializeField]
		private UILabel mTitle;

		[SerializeField]
		private UIButton mConfirm;

		private List<ArenaRewardItem> rewardList;

		private Queue<List<ArenaRewardItem>> rewardQueue;

		public List<ArenaRewardItem> RewradList
		{
			set
			{
				if (value != null)
				{
					if (rewardQueue == null)
					{
						rewardQueue = new Queue<List<ArenaRewardItem>>();
					}
					rewardQueue.Enqueue(value.ToList());
				}
			}
		}

		private void Awake()
		{
			UIEventListener.Get(mConfirm.gameObject).onClick = OnConfirmClicked;
		}

		protected override void OnDestroy()
		{
			rewardList = null;
			if (rewardQueue != null)
			{
				rewardQueue.Clear();
			}
			rewardQueue = null;
			base.OnDestroy();
		}

		public void OpenPanel()
		{
			if (rewardQueue != null)
			{
				init();
			}
		}

		private void init()
		{
			if (settingData())
			{
				hideSelf();
			}
			else
			{
				showSelf();
			}
		}

		private void showSelf()
		{
			ShowData(rewardList.Count, 12);
			base.gameObject.SetGoActive(bActive: true);
		}

		private void hideSelf()
		{
			rewardQueue = null;
			base.gameObject.SetGoActive(bActive: false);
		}

		private bool settingData()
		{
			bool result = false;
			rewardList = null;
			for (int i = 0; i < rewardQueue.Count; i++)
			{
				rewardList = rewardQueue.Dequeue();
				if (rewardList == null)
				{
					result = true;
					break;
				}
			}
			return result;
		}

		private void settingItem(ArenaRewardItem _reward, UIColosseumNotifyItem _item)
		{
			if (_reward == null)
			{
				Log.Error("Reward is Null");
			}
			if (_reward.count <= 0)
			{
				Log.Error($"Amount is {_reward.count}");
			}
			if (_reward.id <= 0)
			{
				Log.Error($"Item ID is {_reward.id}");
			}
			_item.SetInfo(_reward);
			_item.gameObject.SetGoActive(bActive: true);
		}

		private void OnConfirmClicked(GameObject go)
		{
			if (rewardList == null)
			{
				hideSelf();
			}
			else if (rewardQueue.Count > 0)
			{
				init();
			}
			else
			{
				hideSelf();
			}
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UIColosseumNotifyItem component = scrollViewItem.GetComponent<UIColosseumNotifyItem>();
			if (rewardList[idx] == null)
			{
				Log.Error("Reward is Null");
			}
			if (rewardList[idx].count <= 0)
			{
				Log.Error($"Amount is {rewardList[idx].count}");
			}
			if (rewardList[idx].id <= 0)
			{
				Log.Error($"Item ID is {rewardList[idx].id}");
			}
			component.SetInfo(rewardList[idx]);
			component.gameObject.SetGoActive(bActive: true);
		}
	}
}
