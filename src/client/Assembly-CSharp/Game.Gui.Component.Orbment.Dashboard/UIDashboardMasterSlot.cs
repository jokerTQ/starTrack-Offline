using Game.Gui.Component.Orbment.Common;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Dashboard
{
	public sealed class UIDashboardMasterSlot : UIMasterSlot
	{
		[SerializeField]
		private UILabel _desc;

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
	}
}
