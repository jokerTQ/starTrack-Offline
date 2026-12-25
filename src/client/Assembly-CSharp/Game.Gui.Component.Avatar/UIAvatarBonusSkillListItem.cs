using System.Collections.Generic;
using Game.Design;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Avatar
{
	public class UIAvatarBonusSkillListItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel _nameLabel;

		[SerializeField]
		private UILabel _descLabel;

		[SerializeField]
		private List<UISprite> _icons;

		[SerializeField]
		private Color _kizunaActive = Color.green;

		[SerializeField]
		private Color _kizunaDeactivate = Color.white;

		[SerializeField]
		private Color _iconActive = Color.white;

		[SerializeField]
		private Color _iconDeactivate = Color.gray;

		private RoleData _role { get; set; }

		private R_DesignAvatarBonusRow _row { get; set; }

		public void SetRole(RoleData role, R_DesignAvatarBonusRow row)
		{
			_role = role;
			_row = row;
			base.gameObject.SetGoActive(bActive: true);
			UpdateAvatarBonus();
		}

		public void SetShow(bool show)
		{
			base.gameObject.SetGoActive(show);
		}

		private void UpdateAvatarBonus()
		{
			_nameLabel.text = _row.NameStr;
			_descLabel.text = _row.DescStr;
			bool flag = true;
			for (int i = 0; i < R_DesignAvatarBonusRow.MaxAvatarIDCount; i++)
			{
				if (_row.AvatarIDs.Count > i)
				{
					List<R_DesignRoleRow> avatarGroup = RTDesignUtil.RoleForm.GetAvatarGroup(_row.AvatarIDs[i]);
					if (avatarGroup.Count <= 0)
					{
						flag = false;
						_icons[i].gameObject.transform.parent.gameObject.SetGoActive(bActive: false);
						continue;
					}
					AtlasUtil.LoadAtlas(avatarGroup[0].Portrait110, _icons[i]);
					_icons[i].gameObject.transform.parent.gameObject.SetGoActive(bActive: true);
					if (_role.GetAvatarLevel(_row.AvatarIDs[i]) >= 0)
					{
						_icons[i].color = _iconActive;
						continue;
					}
					flag = false;
					_icons[i].color = _iconDeactivate;
				}
				else
				{
					_icons[i].gameObject.transform.parent.gameObject.SetGoActive(bActive: false);
				}
			}
			if (flag)
			{
				_nameLabel.color = _kizunaActive;
				_descLabel.color = _kizunaActive;
			}
			else
			{
				_nameLabel.color = _kizunaDeactivate;
				_descLabel.color = _kizunaDeactivate;
			}
		}
	}
}
