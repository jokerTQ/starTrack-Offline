using System;
using System.Collections.Generic;
using Game.Player.Orbment;
using UnityEngine;

namespace Game.Gui.Component.Common.LvExp
{
	public class UIQuartzLvExpData : UILvExpData
	{
		public UIQuartzLvExpData(Quartz quartz)
		{
			base.IsAutoLvUp = false;
			try
			{
				base.Lv = quartz.Rank;
				base.Exp = quartz.Xp;
				base.MaxLv = quartz.Rank;
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message + ex.StackTrace);
			}
			base.LvTable = new Dictionary<int, int>();
			try
			{
				base.LvTable.Add(base.Lv, quartz.XpCap);
			}
			catch (Exception ex2)
			{
				Debug.LogError(ex2.Message + ex2.StackTrace);
			}
		}
	}
}
