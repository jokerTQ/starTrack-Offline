using System;
using Game.Battle.Skill;
using Game.Gui.Component.Battle.SelectMenu.Skill;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public class UIArtsInfoItem : UISkillButton
	{
		public enum ArtsStatus
		{
			Normal,
			Gain,
			Loss
		}

		[Serializable]
		public sealed class ArtsStatusIndicator
		{
			public ArtsStatus status;

			public GameObject indicator;
		}

		[SerializeField]
		private ArtsStatusIndicator[] _indicators = new ArtsStatusIndicator[0];

		private ArtsStatus _status;

		public SkillInfo Info
		{
			get
			{
				return base.SkillInfo;
			}
			set
			{
				if (value != null)
				{
					SetSkillInfo(value);
				}
			}
		}

		public ArtsStatus Status
		{
			get
			{
				return _status;
			}
			set
			{
				_status = value;
				UpdateStatus();
			}
		}

		private void UpdateStatus()
		{
			for (int i = 0; i < _indicators.Length; i++)
			{
				ArtsStatusIndicator artsStatusIndicator = _indicators[i];
				if (!(artsStatusIndicator.indicator == null))
				{
					bool bActive = artsStatusIndicator.status == Status;
					artsStatusIndicator.indicator.SetGoActive(bActive);
				}
			}
		}
	}
}
