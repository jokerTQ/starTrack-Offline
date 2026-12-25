using System;
using UnityEngine;

namespace Game.Gui.Component.RewardReport
{
	[Serializable]
	public class ReportTypeSetting
	{
		[SerializeField]
		public ReportType type;

		[SerializeField]
		public UIRewardReportBoard board;

		[SerializeField]
		public int mainTitleTextID;

		[SerializeField]
		public int subTitleTextID;

		[SerializeField]
		public int noteTextID;
	}
}
