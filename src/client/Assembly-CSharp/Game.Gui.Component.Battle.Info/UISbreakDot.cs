using UnityEngine;

namespace Game.Gui.Component.Battle.Info
{
	public class UISbreakDot : MonoBehaviour
	{
		private enum CpType
		{
			NotEnough,
			Enough,
			Full
		}

		[SerializeField]
		private GameObject _cp100;

		[SerializeField]
		private GameObject _cp200;

		private CpType _cpType;

		private CpType CP
		{
			get
			{
				return _cpType;
			}
			set
			{
				if (_cpType != value)
				{
					_cpType = value;
					if (_cpType == CpType.NotEnough)
					{
						_cp100.SetGoActive(bActive: false);
						_cp200.SetGoActive(bActive: false);
					}
					if (_cpType == CpType.Enough)
					{
						_cp100.SetGoActive(bActive: true);
						_cp200.SetGoActive(bActive: false);
					}
					if (_cpType == CpType.Full)
					{
						_cp100.SetGoActive(bActive: false);
						_cp200.SetGoActive(bActive: true);
					}
				}
			}
		}

		public void NotEnough()
		{
			CP = CpType.NotEnough;
		}

		public void CP100()
		{
			CP = CpType.Enough;
		}

		public void CP200()
		{
			CP = CpType.Full;
		}
	}
}
