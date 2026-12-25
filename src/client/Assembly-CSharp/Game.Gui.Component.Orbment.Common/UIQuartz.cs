using Game.Player.Orbment;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public sealed class UIQuartz : UIQuartzBase
	{
		[SerializeField]
		private UIRankBar _rank;

		public override Quartz Quartz
		{
			get
			{
				return base.Quartz;
			}
			set
			{
				base.Quartz = value;
				if (base.Quartz != null && _rank != null)
				{
					_rank.Rank = Quartz.Rank;
				}
			}
		}
	}
}
