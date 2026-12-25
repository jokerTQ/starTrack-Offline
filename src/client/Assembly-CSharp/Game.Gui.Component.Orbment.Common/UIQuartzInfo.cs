using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.Component.Common.Bar;
using Game.Player.Common;
using Game.Player.Orbment;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public sealed class UIQuartzInfo : MonoBehaviour
	{
		[Serializable]
		public sealed class XpInfo
		{
			[SerializeField]
			public UILabel currLabel;

			[SerializeField]
			public UILabel nextLabel;

			[SerializeField]
			public UIBar bar;
		}

		[Serializable]
		public sealed class AttrInfo
		{
			[SerializeField]
			public RoleAttribute attr;

			[SerializeField]
			public UILabel label;

			[SerializeField]
			public UIBar bar;

			[SerializeField]
			public int barMax;
		}

		[Serializable]
		public sealed class ElementInfo
		{
			[SerializeField]
			public ElementType type;

			[SerializeField]
			public UILabel label;
		}

		[Serializable]
		public sealed class StatusInfo
		{
			[SerializeField]
			public UILabel title;

			[SerializeField]
			public UILabel content;
		}

		[SerializeField]
		private UIQuartzBase _quartz;

		[SerializeField]
		private XpInfo _xp;

		[SerializeField]
		private AttrInfo[] _attrs = new AttrInfo[0];

		[SerializeField]
		private ElementInfo[] _elements = new ElementInfo[0];

		[SerializeField]
		private StatusInfo[] _statuses = new StatusInfo[0];

		[SerializeField]
		private UIQuartzHint _hint;

		[SerializeField]
		private UILabel _equiped;

		public Quartz Quartz => _quartz.Quartz;

		public void SetInfoQuartz(Quartz value, bool bForceUpdate = false)
		{
			if (value == null || _quartz.Quartz != value || bForceUpdate)
			{
				_quartz.Quartz = value;
				UpdateXp();
				UpdateAttrs();
				UpdateElements();
				UpdateStatuses();
				UpdateHint();
				UpdateEquiped();
			}
		}

		[MonoScriptCheckerWhiteList]
		private void UpdateXp()
		{
			int num = ((Quartz != null) ? Quartz.Xp : 0);
			int num2 = ((Quartz != null) ? Quartz.XpCap : 0);
			if (_xp.currLabel != null)
			{
				_xp.currLabel.text = num.ToString();
			}
			if (_xp.nextLabel != null)
			{
				_xp.nextLabel.text = (num2 - num).ToString();
			}
			if (_xp.bar != null)
			{
				_xp.bar.Max = num2;
				_xp.bar.Value = 0f;
				_xp.bar.UpdateToValue(num);
			}
		}

		private void UpdateAttrs()
		{
			Dictionary<RoleAttribute, Dictionary<Game.Player.Common.ValueType, int>> dictionary = null;
			if (Quartz != null)
			{
				dictionary = Quartz.Attrs;
			}
			for (int i = 0; i < _attrs.Length; i++)
			{
				AttrInfo attrInfo = _attrs[i];
				int num = 0;
				if (dictionary != null && dictionary.ContainsKey(attrInfo.attr))
				{
					num = (dictionary[attrInfo.attr].ContainsKey(Game.Player.Common.ValueType.Point) ? dictionary[attrInfo.attr][Game.Player.Common.ValueType.Point] : 0);
				}
				attrInfo.label.text = num.ToString();
				attrInfo.bar.Max = attrInfo.barMax;
				attrInfo.bar.Value = 0f;
				attrInfo.bar.UpdateToValue(num);
			}
		}

		private void UpdateElements()
		{
			Dictionary<int, int> dictionary = null;
			if (Quartz != null)
			{
				dictionary = Quartz.Elements;
			}
			for (int i = 0; i < _elements.Length; i++)
			{
				ElementInfo elementInfo = _elements[i];
				int num = ((dictionary != null && dictionary.ContainsKey((int)elementInfo.type)) ? dictionary[(int)elementInfo.type] : 0);
				elementInfo.label.text = num.ToString();
			}
		}

		private void UpdateStatuses()
		{
			for (int i = 0; i < _statuses.Length; i++)
			{
				_statuses[i].title.text = ((Quartz == null) ? string.Empty : Quartz.GetStatusDescOnTitle(i));
				_statuses[i].content.text = ((Quartz == null) ? string.Empty : Quartz.GetStatusDescOnContent(i));
			}
		}

		private void UpdateHint()
		{
			if (!(_hint == null))
			{
				if (_quartz != null)
				{
					_hint.Show(_quartz.Quartz);
				}
				else
				{
					_hint.Reset();
				}
			}
		}

		private void UpdateEquiped()
		{
			if (Quartz != null && !(_equiped == null))
			{
				List<Quartz> quartzsByType = OrbmentUtil.GetQuartzsByType(QuartzType.Master);
				_equiped.gameObject.SetActive(quartzsByType.Find((Quartz x) => x.Name.Contains(Quartz.Name)) == null);
			}
		}
	}
}
