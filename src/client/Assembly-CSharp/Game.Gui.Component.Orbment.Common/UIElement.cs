using Game.Player.Common;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public sealed class UIElement : MonoBehaviour
	{
		[SerializeField]
		private ElementType _type;

		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private UILabel _label;

		public ElementType Type
		{
			get
			{
				return _type;
			}
			set
			{
				_type = value;
			}
		}

		public UISprite Icon => _icon;

		public UILabel Label => _label;
	}
}
