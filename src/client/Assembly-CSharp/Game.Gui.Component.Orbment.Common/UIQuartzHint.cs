using System.Collections.Generic;
using System.Linq;
using Game.Common;
using Game.Player.Common;
using Game.Player.Orbment;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public sealed class UIQuartzHint : MonoBehaviour
	{
		[SerializeField]
		private UIElementSetting[] _elementSettings = new UIElementSetting[0];

		[SerializeField]
		private UIElement _elementType;

		[SerializeField]
		private UIElementTable _elementTable;

		[SerializeField]
		private UILabel[] _hints = new UILabel[0];

		private Dictionary<ElementType, UIElementSetting> _elementSettingLookup;

		private UITable _uitable;

		private Dictionary<ElementType, UIElementSetting> ElementSettingLookup
		{
			get
			{
				if (_elementSettingLookup == null)
				{
					_elementSettingLookup = _elementSettings.ToDictionary((UIElementSetting item) => item.type);
				}
				return _elementSettingLookup;
			}
		}

		public void Show(Quartz quartz)
		{
			UpdateElementType(quartz);
			UpdateElementTable(quartz);
			UpdateHints(quartz);
			base.gameObject.SetGoActive(bActive: true);
			UpdateUITable();
		}

		public void Reset()
		{
			base.gameObject.SetGoActive(bActive: false);
		}

		private void UpdateElementType(Quartz quartz)
		{
			if (!(_elementTable == null) && quartz != null)
			{
				UIElementSetting uIElementSetting = null;
				if (ElementSettingLookup.ContainsKey(quartz.ElementType))
				{
					uIElementSetting = ElementSettingLookup[quartz.ElementType];
				}
				if (uIElementSetting != null)
				{
					base.enabled = true;
					_elementType.Type = uIElementSetting.type;
					AtlasUtil.LoadAtlas(uIElementSetting.iconId, _elementType.Icon, LoadAtlasOptions.MakePixelPerfect);
					_elementType.Label.text = $"{CommonUtil.GetText(uIElementSetting.textId)}：";
				}
			}
		}

		private void UpdateElementTable(Quartz quartz)
		{
			if (!(_elementTable == null) && quartz != null)
			{
				_elementTable.Elements = quartz.Elements;
			}
		}

		private void UpdateHints(Quartz quartz)
		{
			if (quartz != null)
			{
				List<string> list = new List<string>();
				list.Add(quartz.Item.Note1);
				list.Add(quartz.Item.Note2);
				string item = string.Empty;
				if (quartz.Lv != 0)
				{
					item = string.Format(CommonUtil.GetText(2001001), quartz.Lv);
				}
				list.Add(item);
				for (int i = 0; i < _hints.Length; i++)
				{
					_hints[i].text = ((i >= list.Count) ? string.Empty : list[i]);
				}
			}
		}

		private void UpdateUITable()
		{
			if (!_uitable)
			{
				_uitable = _elementTable.GetComponent<UITable>();
			}
			if ((bool)_uitable)
			{
				_uitable.Reposition();
			}
		}
	}
}
