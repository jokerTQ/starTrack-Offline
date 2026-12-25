using UnityEngine;

namespace Game.Gui.Component.Battle.FloatingText
{
	public class UIFTColorConf : MonoBehaviour
	{
		private static UIFTColorConf Self;

		[SerializeField]
		private Color _gainHP = Color.white;

		[SerializeField]
		private Color _lostHP = Color.white;

		[SerializeField]
		private Color _criticalGainHP = Color.white;

		[SerializeField]
		private Color _criticalLostHP = Color.white;

		[SerializeField]
		private Color _gainEP = Color.white;

		[SerializeField]
		private Color _lostEP = Color.white;

		[SerializeField]
		private Color _criticalGainEP = Color.white;

		[SerializeField]
		private Color _criticalLostEP = Color.white;

		[SerializeField]
		private Color _gainCP = Color.white;

		[SerializeField]
		private Color _lostCP = Color.white;

		[SerializeField]
		private Color _criticalGainCP = Color.white;

		[SerializeField]
		private Color _criticalLostCP = Color.white;

		public static Color GainHP => Self._gainHP;

		public static Color LostHP => Self._lostHP;

		public static Color CriticalGainHP => Self._criticalGainHP;

		public static Color CriticalLostHP => Self._criticalLostHP;

		public static Color GainEP => Self._gainEP;

		public static Color LostEP => Self._lostEP;

		public static Color CriticalGainEP => Self._criticalGainEP;

		public static Color CriticalLostEP => Self._criticalLostEP;

		public static Color GainCP => Self._gainCP;

		public static Color LostCP => Self._lostCP;

		public static Color CriticalGainCP => Self._criticalGainCP;

		public static Color CriticalLostCP => Self._criticalLostCP;

		public static void ClearStaticRef()
		{
			Self = null;
		}

		private void Awake()
		{
			if (Self == null)
			{
				Self = this;
			}
		}
	}
}
