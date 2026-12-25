using System;
using System.Collections.Generic;
using Game.Gui.Component.Orbment.Common;
using Game.Player.Common;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Dashboard
{
	public sealed class UIDashboardSlot : UISlot
	{
		[Serializable]
		public sealed class SlotElementSprite
		{
			[SerializeField]
			public ElementType elementType;

			[SerializeField]
			public int sprite;
		}

		[SerializeField]
		private UILabel _desc;

		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private Color[] _backgroundColors = new Color[0];

		[SerializeField]
		private UISprite _element;

		[SerializeField]
		private SlotElementSprite[] _elementSprites = new SlotElementSprite[0];

		[SerializeField]
		private UISprite _upgradeIndicator;

		private Dictionary<int, int> _elementSpriteLookup;

		public string Desc
		{
			get
			{
				return (!(_desc != null)) ? string.Empty : _desc.text;
			}
			set
			{
				if (_desc != null)
				{
					_desc.text = value;
				}
			}
		}

		public override int Link
		{
			get
			{
				return base.Link;
			}
			set
			{
				base.Link = value;
				_background.color = _backgroundColors[base.Link];
			}
		}

		public override ElementType ElementType
		{
			get
			{
				return base.ElementType;
			}
			set
			{
				base.ElementType = value;
				if (ElementSpriteLookup.ContainsKey((int)base.ElementType))
				{
					AtlasUtil.LoadAtlas(ElementSpriteLookup[(int)base.ElementType], _element, LoadAtlasOptions.MakePixelPerfect);
					_element.gameObject.SetGoActive(bActive: true);
				}
				else
				{
					_element.gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private Dictionary<int, int> ElementSpriteLookup
		{
			get
			{
				if (_elementSpriteLookup == null)
				{
					_elementSpriteLookup = new Dictionary<int, int>();
					for (int i = 0; i < _elementSprites.Length; i++)
					{
						SlotElementSprite slotElementSprite = _elementSprites[i];
						_elementSpriteLookup[(int)slotElementSprite.elementType] = slotElementSprite.sprite;
					}
				}
				return _elementSpriteLookup;
			}
		}

		public void SetUpgradeIndicatorActive(bool v)
		{
			if (!(_upgradeIndicator == null))
			{
				_upgradeIndicator.gameObject.SetGoActive(v);
			}
		}

		public void ResetToggleState()
		{
			UIToggle component = GetComponent<UIToggle>();
			if (component != null)
			{
				component.Set(state: false);
			}
		}
	}
}
