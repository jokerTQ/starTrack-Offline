using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Kizuna
{
	public class UIKizunaSkill : MonoBehaviour
	{
		[SerializeField]
		private UILabel _nameLabel;

		[SerializeField]
		private UILabel _descLabel;

		[SerializeField]
		private List<UIKizunaIcon> _icons;

		[SerializeField]
		private Color _kizunaActive = Color.green;

		[SerializeField]
		private Color _kizunaDeactivate = Color.white;

		[SerializeField]
		private Color _iconActive = Color.white;

		[SerializeField]
		private Color _iconDeactivate = Color.gray;

		private RoleData Role { get; set; }

		private KizunaInfo Info { get; set; }

		private List<UIKizunaIcon> Icons => _icons;

		public void SetRole(RoleData role, KizunaInfo info)
		{
			Role = role;
			Info = info;
			base.gameObject.SetGoActive(bActive: true);
			Updatekizuna();
			UpdatePortrait();
		}

		public void Hide()
		{
			base.gameObject.SetGoActive(bActive: false);
		}

		private void Updatekizuna()
		{
			_nameLabel.text = Info.Name;
			_descLabel.text = Info.Desc;
			List<KizunaInfo> activeKizuna = SingletonBase<PlayerRole>.Instance.GetActiveKizuna(Role);
			for (int i = 0; i < activeKizuna.Count; i++)
			{
				if (Info.KizunaID == activeKizuna[i].KizunaID)
				{
					_nameLabel.color = _kizunaActive;
					_descLabel.color = _kizunaActive;
					return;
				}
			}
			_nameLabel.color = _kizunaDeactivate;
			_descLabel.color = _kizunaDeactivate;
		}

		private void UpdatePortrait()
		{
			Info.SortKizunzMemberToFrist(Role);
			for (int i = 0; i < Icons.Count; i++)
			{
				if (i < Info.KizunaMembers.Count)
				{
					RoleData kizunaMember = GetKizunaMember(Role, Info.KizunaMembers[i]);
					if (kizunaMember != null)
					{
						Icons[i].Color = _iconActive;
						if (kizunaMember == Role)
						{
							Icons[i].Show(Info.KizunaMembers[i]);
						}
						else
						{
							Icons[i].Show(Info.KizunaMembers[i], kizunaMember);
						}
					}
					else
					{
						Icons[i].Color = _iconDeactivate;
						Icons[i].Show(Info.KizunaMembers[i], Info.KizunaMembers[i]);
					}
				}
				else
				{
					Icons[i].Hide();
				}
			}
		}

		private RoleData GetKizunaMember(RoleData role, RoleData target)
		{
			if (role.RoleGroup == target.RoleGroup)
			{
				return role;
			}
			List<RoleData> kizunaMembers = SingletonBase<PlayerRole>.Instance.GetKizunaMembers(role);
			for (int i = 0; i < kizunaMembers.Count; i++)
			{
				if (kizunaMembers[i].RoleGroup == target.RoleGroup)
				{
					return kizunaMembers[i];
				}
			}
			return null;
		}
	}
}
