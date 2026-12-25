using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Component.ToolTip;
using Game.Player.Currency;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelToolTip : PanelBase
	{
		[SerializeField]
		private Transform _toolTipObj;

		[SerializeField]
		private List<UIToolTipBoard> _boards = new List<UIToolTipBoard>();

		private readonly float _BUFFER_RANGE_X = 0.5f;

		private readonly float _BUFFER_RANGE_Y = 0.3f;

		private ToolTipData _data;

		private ToolTipAnchor _curAnchor;

		private Camera _posCam;

		protected override void OnPanelAwake()
		{
		}

		protected override void OnPanelStart()
		{
		}

		private void Update()
		{
			if (_data == null || !_data.UpdateCenterPosition)
			{
				return;
			}
			UpdateCenterPosition();
			ToolTipAnchor suitableAnchorByCursorPosition = GetSuitableAnchorByCursorPosition();
			if (suitableAnchorByCursorPosition != _curAnchor)
			{
				_curAnchor = suitableAnchorByCursorPosition;
				for (int i = 0; i < _boards.Count; i++)
				{
					CheckBoardAnchorAndReposition(_boards[i]);
				}
			}
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
			InactiveAllAnchorObjects();
		}

		protected override void OnPanelDisable()
		{
			InactiveAllAnchorObjects();
		}

		protected override void OnPanelDestroy()
		{
		}

		public void ShowContent(ToolTipData data)
		{
			_data = data;
			UpdateInfo();
		}

		private void InactiveAllAnchorObjects()
		{
			for (int i = 0; i < _boards.Count; i++)
			{
				_boards[i].gameObject.SetGoActive(bActive: false);
			}
		}

		private void UpdateInfo()
		{
			if (_data == null)
			{
				BR.GCorePanelMgr.ClosePanel("panel_tool_tip");
				return;
			}
			UpdateCenterPosition();
			_curAnchor = GetSuitableAnchor();
			for (int i = 0; i < _boards.Count; i++)
			{
				ShowLabelTitle(_boards[i].lbTitle, _data.Title);
				ShowLabelContent(_boards[i].lbContent, _data.Content);
				CheckBoardAnchorAndReposition(_boards[i]);
			}
		}

		private void UpdateCenterPosition()
		{
			if (_posCam == null)
			{
				_posCam = GetComponentInParent<Camera>();
			}
			if ((bool)_posCam)
			{
				_toolTipObj.position = _posCam.ScreenToWorldPoint(Input.mousePosition);
			}
			Vector3 localPosition = _toolTipObj.localPosition;
			_toolTipObj.localPosition = new Vector3((int)localPosition.x, (int)localPosition.y, (int)localPosition.z);
		}

		private void ShowLabelTitle(UILabel label, ToolTipTextSetting setting)
		{
			if (!(label == null))
			{
				if (setting.TypeSetting.Type == ToolTipTextType.None)
				{
					label.gameObject.SetGoActive(bActive: false);
					return;
				}
				label.gameObject.SetGoActive(bActive: true);
				label.text = GetTextByTextSetting(setting);
			}
		}

		private void ShowLabelContent(UILabel label, ToolTipTextSetting setting)
		{
			if (!(label == null))
			{
				label.text = GetTextByTextSetting(setting);
			}
		}

		private string GetTextByTextSetting(ToolTipTextSetting setting)
		{
			string result = string.Empty;
			if (setting.TypeSetting.Type != 0)
			{
				if (setting.TypeSetting.Type == ToolTipTextType.SysmsgID)
				{
					int result2 = 0;
					if (!int.TryParse(setting.TypeSetting.Value, out result2))
					{
						Log.Warn("Can not convert {0} to integer", setting.TypeSetting.Value);
						return string.Empty;
					}
					string text = CommonUtil.GetText(result2);
					object[] textParamObjects = GetTextParamObjects(setting);
					result = string.Format(text, textParamObjects);
				}
				else if (setting.TypeSetting.Type == ToolTipTextType.Customize)
				{
					string value = setting.TypeSetting.Value;
					object[] textParamObjects2 = GetTextParamObjects(setting);
					result = string.Format(value, textParamObjects2);
				}
			}
			return result;
		}

		private object[] GetTextParamObjects(ToolTipTextSetting setting)
		{
			if (setting.ParamSettings == null)
			{
				return new object[0];
			}
			object[] array = new object[setting.ParamSettings.Count];
			for (int i = 0; i < setting.ParamSettings.Count; i++)
			{
				if (setting.ParamSettings[i].Type == ToolTipTextParamType.None)
				{
					array[i] = string.Empty;
				}
				else if (setting.ParamSettings[i].Type == ToolTipTextParamType.SysmsgID)
				{
					int result = 0;
					if (!int.TryParse(setting.ParamSettings[i].Value, out result))
					{
						Log.Warn("Can not convert {0} to integer", setting.ParamSettings[i].Value);
					}
					array[i] = CommonUtil.GetText(result);
				}
				else if (setting.ParamSettings[i].Type == ToolTipTextParamType.CurrencyFree)
				{
					int result2 = 0;
					if (!int.TryParse(setting.ParamSettings[i].Value, out result2))
					{
						Log.Warn("Can not convert {0} to integer", setting.ParamSettings[i].Value);
					}
					array[i] = SingletonBase<PlayerCurrency>.Instance.AmountFree((CurrencyType)result2);
				}
				else if (setting.ParamSettings[i].Type == ToolTipTextParamType.CurrencyPurchased)
				{
					int result3 = 0;
					if (!int.TryParse(setting.ParamSettings[i].Value, out result3))
					{
						Log.Warn("Can not convert {0} to integer", setting.ParamSettings[i].Value);
					}
					array[i] = SingletonBase<PlayerCurrency>.Instance.AmountCash((CurrencyType)result3);
				}
				else if (setting.ParamSettings[i].Type == ToolTipTextParamType.Customize)
				{
					array[i] = setting.ParamSettings[i].Value;
				}
			}
			return array;
		}

		private void CheckBoardAnchorAndReposition(UIToolTipBoard board)
		{
			if (board.anchor != _curAnchor)
			{
				board.gameObject.SetGoActive(bActive: false);
				return;
			}
			board.gameObject.SetGoActive(bActive: true);
			board.uiTable.Reposition();
		}

		private ToolTipAnchor GetSuitableAnchor()
		{
			Camera componentInParent = GetComponentInParent<Camera>();
			Vector3 vector = componentInParent.ScreenToWorldPoint(Input.mousePosition);
			if (vector.x >= 0f && vector.y >= 0f)
			{
				return ToolTipAnchor.TopRight;
			}
			if (vector.x >= 0f && vector.y < 0f)
			{
				return ToolTipAnchor.BottomRight;
			}
			if (vector.x < 0f && vector.y >= 0f)
			{
				return ToolTipAnchor.TopLeft;
			}
			return ToolTipAnchor.BottomLeft;
		}

		private ToolTipAnchor GetSuitableAnchorByCursorPosition()
		{
			Vector3 position = _toolTipObj.position;
			ToolTipAnchor toolTipAnchor = _curAnchor;
			if (position.x > _BUFFER_RANGE_X)
			{
				toolTipAnchor = ChangeAnchorToRight(toolTipAnchor);
			}
			else if (position.x < 0f - _BUFFER_RANGE_X)
			{
				toolTipAnchor = ChangeAnchorToLeft(toolTipAnchor);
			}
			if (position.y > _BUFFER_RANGE_Y)
			{
				toolTipAnchor = ChangeAnchorToTop(toolTipAnchor);
			}
			else if (position.y < 0f - _BUFFER_RANGE_Y)
			{
				toolTipAnchor = ChangeAnchorToBottom(toolTipAnchor);
			}
			return toolTipAnchor;
		}

		private ToolTipAnchor ChangeAnchorToTop(ToolTipAnchor anchor)
		{
			switch (anchor)
			{
			case ToolTipAnchor.BottomLeft:
				return ToolTipAnchor.TopLeft;
			case ToolTipAnchor.BottomRight:
				return ToolTipAnchor.TopRight;
			default:
				return anchor;
			}
		}

		private ToolTipAnchor ChangeAnchorToBottom(ToolTipAnchor anchor)
		{
			switch (anchor)
			{
			case ToolTipAnchor.TopLeft:
				return ToolTipAnchor.BottomLeft;
			case ToolTipAnchor.TopRight:
				return ToolTipAnchor.BottomRight;
			default:
				return anchor;
			}
		}

		private ToolTipAnchor ChangeAnchorToLeft(ToolTipAnchor anchor)
		{
			switch (anchor)
			{
			case ToolTipAnchor.BottomRight:
				return ToolTipAnchor.BottomLeft;
			case ToolTipAnchor.TopRight:
				return ToolTipAnchor.TopLeft;
			default:
				return anchor;
			}
		}

		private ToolTipAnchor ChangeAnchorToRight(ToolTipAnchor anchor)
		{
			switch (anchor)
			{
			case ToolTipAnchor.TopLeft:
				return ToolTipAnchor.TopRight;
			case ToolTipAnchor.BottomLeft:
				return ToolTipAnchor.BottomRight;
			default:
				return anchor;
			}
		}
	}
}
