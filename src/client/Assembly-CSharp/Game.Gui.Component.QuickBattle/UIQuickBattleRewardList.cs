using Game.Gui.Component.RewardReport;
using Game.Gui.UIBasse;

namespace Game.Gui.Component.QuickBattle
{
	public class UIQuickBattleRewardList : UICustomListBase
	{
		private const int REWARD_BEGIN = 2;

		private const int LIST_VIEW_MAX = 6;

		private QuickBattleData _quickBattleData;

		protected override void OnDestroy()
		{
			_quickBattleData = null;
			base.OnDestroy();
		}

		public void ShowListData(QuickBattleData quickBattleData)
		{
			_quickBattleData = quickBattleData;
			ShowData(_quickBattleData.RewardReportItemList.Count - 2, 6);
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UIRewardReportItem component = scrollViewItem.GetComponent<UIRewardReportItem>();
			RRewardReport rRewardReport = _quickBattleData.RewardReportItemList[idx + 2];
			component.SetInfo(rRewardReport.Type, rRewardReport.ID, rRewardReport.Amount, 1f);
		}
	}
}
