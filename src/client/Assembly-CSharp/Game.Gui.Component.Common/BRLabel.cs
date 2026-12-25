using Game.Core.Common;
using Game.Design;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	[RequireComponent(typeof(UILabel))]
	public class BRLabel : MonoBehaviour
	{
		private const int c_redo_max = 10;

		private const int c_set_complete_val = -1;

		private const float c_redo_interval = 1f;

		public UILabel uiLabel;

		public int textID;

		private int _miCompleteSet;

		private TypewriterEffect _mcEff;

		private void Awake()
		{
			_mcEff = base.gameObject.GetComponent<TypewriterEffect>();
			if (textID > 0 && (bool)_mcEff && _mcEff.enabled)
			{
				_mcEff.enabled = false;
			}
		}

		private void Start()
		{
			if (!GameRuntime.IsDevelopmentMode && textID != 0)
			{
				HandleSetLabelText();
			}
		}

		private void OnDisable()
		{
			if (IsInvoking("HandleSetLabelText"))
			{
				CancelInvoke("HandleSetLabelText");
			}
		}

		public void HandleSetLabelText()
		{
			try
			{
				if (RTDesignUtil.TextForm == null)
				{
					return;
				}
				if (uiLabel == null)
				{
					uiLabel = GetComponent<UILabel>();
				}
				if (uiLabel != null)
				{
					uiLabel.text = RTDesignUtil.TextForm.GetText(textID);
					_miCompleteSet = -1;
					if ((bool)_mcEff)
					{
						_mcEff.enabled = true;
						_mcEff.ResetToBeginning();
					}
				}
			}
			finally
			{
				OnEndSet();
			}
		}

		private void OnEndSet()
		{
			if (_miCompleteSet != -1)
			{
				_miCompleteSet++;
				if (_miCompleteSet <= 10 && IsInvoking("HandleSetLabelText"))
				{
					CancelInvoke("HandleSetLabelText");
					Invoke("HandleSetLabelText", 1f);
				}
			}
		}
	}
}
