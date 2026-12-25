using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public class UINameCard : UICardBase
	{
		[SerializeField]
		protected UISprite _elementSprite;

		[SerializeField]
		protected UIElementSpriteMap _elementSpriteMap;

		[SerializeField]
		protected UILabel _nameLabel;

		[SerializeField]
		protected UILabel _lvLabel;

		[SerializeField]
		protected UILabel _hpLabel;

		[SerializeField]
		protected UILabel _expLabel;

		protected string TextHP
		{
			get
			{
				if (base.Role.MaxHp > 999999)
				{
					return "??????";
				}
				return base.Role.Hp.ToString();
			}
		}

		protected string TextMaxHP
		{
			get
			{
				if (base.Role.MaxHp > 999999)
				{
					return "??????";
				}
				return base.Role.MaxHp.ToString();
			}
		}

		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnDataUpdate()
		{
			_elementSprite.spriteName = _elementSpriteMap.GetElementSpriteName(base.Role.Element);
			_nameLabel.text = base.Role.Name;
			_lvLabel.text = $"{base.Role.level}";
			_hpLabel.text = $"{TextHP} / {TextMaxHP}";
			_expLabel.text = base.Role.ProvideExp.ToString();
		}
	}
}
