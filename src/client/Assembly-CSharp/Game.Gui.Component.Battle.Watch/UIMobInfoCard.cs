using System.Collections.Generic;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public class UIMobInfoCard : UINameCard
	{
		[SerializeField]
		protected UILabel _intro;

		private List<UIRoleAttributeLabel> _attributeLabels;

		private List<UIRoleAttributeLabel> AttributeLabels
		{
			get
			{
				if (_attributeLabels == null)
				{
					_attributeLabels = new List<UIRoleAttributeLabel>(GetComponentsInChildren<UIRoleAttributeLabel>());
				}
				return _attributeLabels;
			}
		}

		protected override void OnAwake()
		{
			base.OnAwake();
		}

		protected override void OnStart()
		{
			base.OnStart();
		}

		protected override void OnUpdate()
		{
			base.OnUpdate();
		}

		protected override void OnDataUpdate()
		{
			_elementSprite.spriteName = _elementSpriteMap.GetElementSpriteName(base.Role.Element);
			_nameLabel.text = base.Role.Name;
			_lvLabel.text = base.Role.level.ToString();
			_hpLabel.text = $"{base.TextMaxHP}";
			_intro.text = string.Empty;
			_expLabel.text = base.Role.ProvideExp.ToString();
			for (int i = 0; i < AttributeLabels.Count; i++)
			{
				if (base.Visible)
				{
					AttributeLabels[i].SetLabel(base.Role);
				}
				else
				{
					AttributeLabels[i].SetLabel(base.UnknownString);
				}
			}
		}
	}
}
