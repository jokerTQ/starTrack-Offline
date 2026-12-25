using Game.Gui.Component.Orbment.Common;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Dashboard
{
	public sealed class UIDashboardEpInfo : MonoBehaviour
	{
		[SerializeField]
		private UILabel _label;

		private ConditionalColorLabelHelper<int> _labelHelper;

		public int OriginalValue
		{
			get
			{
				return LabelHelper.OriginalValue;
			}
			set
			{
				LabelHelper.OriginalValue = value;
			}
		}

		public int Value
		{
			get
			{
				return LabelHelper.Value;
			}
			set
			{
				LabelHelper.Value = value;
			}
		}

		private ConditionalColorLabelHelper<int> LabelHelper
		{
			get
			{
				if (_labelHelper == null)
				{
					_labelHelper = new ConditionalColorLabelHelper<int>(_label);
					_labelHelper.AddConditionalColor(CompareSmall, Color.green);
					_labelHelper.AddConditionalColor(CompareLarge, Color.red);
					_labelHelper.AddConditionalColor(CompareEqual, Color.white);
				}
				return _labelHelper;
			}
		}

		private static bool CompareSmall(int oldValue, int newValue)
		{
			return oldValue < newValue;
		}

		private static bool CompareLarge(int oldValue, int newValue)
		{
			return oldValue > newValue;
		}

		private static bool CompareEqual(int oldValue, int newValue)
		{
			return oldValue == newValue;
		}
	}
}
