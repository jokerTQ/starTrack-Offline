using Game.Common;
using Game.Player.Orbment;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public sealed class UIMasterQuartz : UIQuartzBase
	{
		private const int MAX_RANK_TEXT = 200003711;

		[SerializeField]
		private GameObject _rankRoot;

		[SerializeField]
		private UILabel _rank;

		[SerializeField]
		private bool _hideRankIfUpgradable;

		[SerializeField]
		private GameObject _upgradableIndicator;

		public override Quartz Quartz
		{
			get
			{
				return base.Quartz;
			}
			set
			{
				base.Quartz = value;
				UpdateRank();
				UpdateIndicator();
			}
		}

		private void UpdateRank()
		{
			if (_rank != null)
			{
				string text = string.Empty;
				if (Quartz != null)
				{
					text = ((!HasNextRank()) ? CommonUtil.GetText(200003711) : Quartz.Rank.ToString());
				}
				_rank.text = text;
			}
			bool bActive = !_hideRankIfUpgradable || !IsUpgradable();
			if (_rankRoot != null)
			{
				_rankRoot.SetGoActive(bActive);
			}
			if (_rank != null)
			{
				_rank.gameObject.SetGoActive(bActive);
			}
		}

		private void UpdateIndicator()
		{
			if (_upgradableIndicator != null)
			{
				_upgradableIndicator.SetGoActive(IsUpgradable());
			}
		}

		private bool HasNextRank()
		{
			return Quartz != null && OrbmentUtil.HasNextRankQuartz(Quartz);
		}

		private bool IsUpgradable()
		{
			return Quartz != null && base.Quartz.IsUpgradable();
		}
	}
}
