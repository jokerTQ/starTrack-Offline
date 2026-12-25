using System;
using Game.Common;
using Game.Core.Extension;
using Game.Design;
using Game.Player.Common;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Avatar
{
	public class UIAvatarItem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btn;

		[SerializeField]
		private UISprite _spCharPortrait;

		[SerializeField]
		private UISprite _spElement;

		[SerializeField]
		private UILabel _lbName;

		[SerializeField]
		private UILabel _lbLevel;

		[SerializeField]
		private UILabel _lbClass;

		[SerializeField]
		private GameObject _goEquipping;

		[SerializeField]
		private GameObject _goLock;

		private int _roleID;

		private int _level;

		private int _avatarID;

		private int _equippingAvatarID;

		private Action<int> _onClickAction;

		private UIToggle _uiToggle;

		private void Awake()
		{
			_btn.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonOnClick;
			_uiToggle = base.gameObject.GetComponent<UIToggle>();
		}

		public void SetAvatarInfo(int roleID, int level, int equippingAvatarID)
		{
			_roleID = roleID;
			_level = level;
			_equippingAvatarID = equippingAvatarID;
			Refresh();
		}

		public void SetOnClickAction(Action<int> action)
		{
			_onClickAction = action;
		}

		public int GetAvatarID()
		{
			return _avatarID;
		}

		public void DoClick()
		{
			if (_uiToggle != null)
			{
				_uiToggle.Set(state: true);
			}
			ButtonOnClick(null);
		}

		private void Refresh()
		{
			if (!RTDesignUtil.RoleForm.HasRow(_roleID))
			{
				_avatarID = 0;
				return;
			}
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(_roleID);
			_avatarID = row.AvatarId;
			AtlasUtil.LoadAtlas(row.Portrait256, _spCharPortrait);
			CommonUtil.SetElementSprite(_spElement, (ElementType)row.Element);
			_lbName.text = $"{row.Name}";
			_lbLevel.text = ((_level <= 0) ? string.Empty : $"+{_level}");
			_lbClass.text = CommonUtil.GetRoleClassTextString((ClassType)row.Class);
			_goEquipping.SetGoActive(_avatarID == _equippingAvatarID);
			_goLock.SetGoActive(_level < 0);
			if (_uiToggle != null)
			{
				_uiToggle.Set(_avatarID == _equippingAvatarID);
			}
		}

		private void ButtonOnClick(GameObject go)
		{
			if (_onClickAction != null)
			{
				_onClickAction(_avatarID);
			}
		}
	}
}
