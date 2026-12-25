using Game.Core.Common;
using UnityEngine;

namespace Game.Gui.Component
{
	public class UIClickEventConf : MonoBehaviour
	{
		[EnumMaskField]
		[SerializeField]
		private ClickType _type = ClickType.Left;

		public ClickType Type => _type;
	}
}
