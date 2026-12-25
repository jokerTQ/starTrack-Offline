using UnityEngine;

namespace Game.Gui.Component.RewardReport
{
	public class UIRewardReportBoard : MonoBehaviour
	{
		[SerializeField]
		public UIScrollView scrollView;

		[SerializeField]
		public UIGrid grid;

		[SerializeField]
		public UIRewardReportItem item;

		[SerializeField]
		public UILabel lbMainTitle;

		[SerializeField]
		public UILabel lbSubTitle;

		[SerializeField]
		public UILabel lbNote;
	}
}
