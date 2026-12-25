#define LOG_DEBUG
using Game.Core.Common;
using Game.Gui.Component.ToolTip;
using Game.Player.Arena;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIColosseumAntagonist : MonoBehaviour
	{
		[SerializeField]
		private GameObject _prefabItem;

		[SerializeField]
		private UIGrid _uiGrid;

		[SerializeField]
		private UILabel mTxtDayCount;

		[SerializeField]
		private UIButton mBtnRefresh;

		[SerializeField]
		private UIButton mBtnRefreshFree;

		[SerializeField]
		private UIToolTipNotifier mToolTip;

		[SerializeField]
		private UIColosseumAntagonistItem[] mOpponentArray;

		public void Init()
		{
			reset();
			if (SingletonBase<PlayerArena>.Instance.Antagonists == null)
			{
				Log.Debug("Player Arena Antagonist is NULL !!!");
				return;
			}
			int num = 0;
			int num2 = 0;
			foreach (ArenaPlayerInfo value in SingletonBase<PlayerArena>.Instance.Antagonists.Values)
			{
				if (value != null)
				{
					mOpponentArray[num].SetInfo(value);
					mOpponentArray[num].gameObject.SetGoActive(bActive: true);
					if (!mOpponentArray[num].GetStatus())
					{
						num2++;
					}
					num++;
				}
			}
			_uiGrid.Reposition();
			bool flag = num2 == SingletonBase<PlayerArena>.Instance.Antagonists.Count;
			mBtnRefresh.gameObject.SetGoActive(!flag);
			mBtnRefreshFree.gameObject.SetGoActive(flag);
		}

		private void reset()
		{
			for (int i = 0; i < mOpponentArray.Length; i++)
			{
				if (mOpponentArray[i] == null)
				{
					GameObject gameObject = (GameObject)Object.Instantiate(_prefabItem);
					gameObject.transform.SetParent(_uiGrid.transform, worldPositionStays: false);
					mOpponentArray[i] = gameObject.GetComponent<UIColosseumAntagonistItem>();
				}
				mOpponentArray[i].gameObject.SetGoActive(bActive: false);
			}
		}

		private void onClick_Refresh()
		{
			SingletonBase<PlayerArena>.Instance.RequestServerRefreshEnemy();
		}

		private void onClick_RefreshFree()
		{
			SingletonBase<PlayerArena>.Instance.RequestServerRefreshEnemy();
		}

		private void Awake()
		{
			EventDelegate.Add(mBtnRefresh.onClick, onClick_Refresh);
			EventDelegate.Add(mBtnRefreshFree.onClick, onClick_RefreshFree);
		}
	}
}
