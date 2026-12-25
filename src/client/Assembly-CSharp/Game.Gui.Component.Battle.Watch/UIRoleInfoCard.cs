using System.Collections.Generic;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public class UIRoleInfoCard : UINameCard
	{
		[SerializeField]
		protected RarityComponent _rarity;

		[SerializeField]
		protected UILabel _classLabel;

		[SerializeField]
		protected UIClassStringMap _classStringMap;

		[SerializeField]
		protected UILabel _roleScoreLabel;

		[SerializeField]
		protected GameObject _goRoleScore;

		[SerializeField]
		protected GameObject _goRoleState;

		private List<UIRoleAttributeLabel> _attributeLabels;

		private List<UIRoleAttributeLabel> AttributeLabels
		{
			get
			{
				if (_attributeLabels == null)
				{
					_attributeLabels = new List<UIRoleAttributeLabel>(_goRoleState.GetComponentsInChildren<UIRoleAttributeLabel>());
					UIRoleAttributeLabel[] componentsInChildren = GetComponentsInChildren<UIRoleAttributeLabel>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						_attributeLabels.Add(componentsInChildren[i]);
					}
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
			_hpLabel.text = $"{base.Role.Hp} / {base.Role.MaxHp}";
			_rarity.SetRarity(base.Role);
			_classLabel.text = _classStringMap.GetClassString(base.Role.Class);
			_goRoleScore.SetGoActive(!base.IsConquering);
			_roleScoreLabel.text = base.Role.GetRoleScore().ToString();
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
