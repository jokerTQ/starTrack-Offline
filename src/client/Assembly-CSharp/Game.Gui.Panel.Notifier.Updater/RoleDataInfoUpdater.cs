using Game.Common;
using Game.Gui.Component.Common;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Panel.Notifier.Updater
{
	public class RoleDataInfoUpdater : NotifyUpdater
	{
		[SerializeField]
		private UILabel _nameLabel;

		[SerializeField]
		private UISprite _roleSprite;

		[SerializeField]
		private UISprite _summeryElementIcon;

		[SerializeField]
		private RarityComponent _rarity;

		public override void UpdateNotifier(object[] args)
		{
			if (args != null && args.Length >= 2 && args[1] is RoleData roleData)
			{
				if (_nameLabel != null)
				{
					string text = CommonUtil.GetText(59);
					_nameLabel.text = string.Format(text, roleData.Name);
				}
				if (_roleSprite != null)
				{
					AtlasUtil.LoadAtlas(roleData.Portrait110, _roleSprite);
				}
				if (_summeryElementIcon != null)
				{
					AtlasUtil.LoadAtlas((int)(300 + roleData.Element), _summeryElementIcon);
				}
				if (_rarity != null)
				{
					_rarity.SetRarity(roleData);
				}
			}
		}
	}
}
