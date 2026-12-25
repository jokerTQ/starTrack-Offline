using Game.Battle.Skill;
using Game.Gui.Component.Battle.SelectMenu.Skill;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public sealed class UIOrbmentArtsItem : UISkillButton
	{
		[SerializeField]
		private UIElementTable _elementTable;

		[SerializeField]
		private UIOrbmentArtsItemDimmer _dimmer;

		private bool _dimmed;

		public UISprite _hightlight;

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
					UpdateElementTable();
				}
			}
		}

		public bool Dimmed
		{
			get
			{
				return _dimmed;
			}
			set
			{
				_dimmed = value;
				if (_dimmer != null)
				{
					_dimmer.Dimmed = _dimmed;
				}
			}
		}

		private void UpdateElementTable()
		{
			if (!(_elementTable == null))
			{
				_elementTable.Elements = base.SkillInfo.ElementsNeed2;
			}
		}
	}
}
