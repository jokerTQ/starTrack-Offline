using System;
using System.Collections.Generic;

namespace Game.Gui.Component.RewardReport
{
	public class CReportData
	{
		public ReportType Type;

		public string OverWriteSubTitle;

		public List<RRewardReport> ItemList;

		public Action ConfirmCallback;

		public int id;

		public CReportData()
		{
			OverWriteSubTitle = null;
			ItemList = new List<RRewardReport>();
			ConfirmCallback = null;
			id = 0;
		}

		~CReportData()
		{
			ItemList.Clear();
			ItemList = null;
			OverWriteSubTitle = null;
			ConfirmCallback = null;
			id = 0;
		}
	}
}
