using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public class UILabelDimmer : UIDimmerBase
	{
		private class DimState
		{
			public string prevText;

			public string lastText;

			public Color prevColor;

			public Color lastColor;
		}

		[SerializeField]
		private Color _dimColor;

		[SerializeField]
		private UILabel[] _dimLabels = new UILabel[0];

		private Dictionary<UILabel, DimState> _states = new Dictionary<UILabel, DimState>();

		protected override void OnDimmed(bool dimmed)
		{
			if (dimmed)
			{
				Dim();
			}
			else
			{
				Revert();
			}
		}

		private void LateUpdate()
		{
			if (!base.Dimmed)
			{
				return;
			}
			for (int i = 0; i < _dimLabels.Length; i++)
			{
				UILabel uILabel = _dimLabels[i];
				if (_states.TryGetValue(uILabel, out var value))
				{
					DimText(uILabel, value);
					DimColor(uILabel, value);
				}
			}
		}

		private void Dim()
		{
			_states.Clear();
			for (int i = 0; i < _dimLabels.Length; i++)
			{
				UILabel uILabel = _dimLabels[i];
				DimState dimState = new DimState();
				DimText(uILabel, dimState);
				DimColor(uILabel, dimState);
				_states[uILabel] = dimState;
			}
		}

		private void DimText(UILabel label, DimState state)
		{
			if (!(state.lastText == label.text))
			{
				state.prevText = label.text;
				label.text = NGUIText.StripSymbols(label.text);
				state.lastText = label.text;
			}
		}

		private void DimColor(UILabel label, DimState state)
		{
			if (!(state.lastColor == label.color))
			{
				state.prevColor = label.color;
				label.color = _dimColor;
				state.lastColor = label.color;
			}
		}

		private void Revert()
		{
			for (int i = 0; i < _dimLabels.Length; i++)
			{
				UILabel uILabel = _dimLabels[i];
				if (_states.TryGetValue(uILabel, out var value))
				{
					RevertText(uILabel, value);
					RevertColor(uILabel, value);
				}
			}
		}

		private void RevertText(UILabel label, DimState states)
		{
			if (!(states.lastText != label.text))
			{
				label.text = _states[label].prevText;
			}
		}

		private void RevertColor(UILabel label, DimState state)
		{
			if (!(state.lastColor != label.color))
			{
				label.color = _states[label].prevColor;
			}
		}
	}
}
