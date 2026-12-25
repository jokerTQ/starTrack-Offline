using System;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class EditDeploymentRoleIcon : MonoBehaviour
	{
		public enum IconType
		{
			Attack = 1,
			Support,
			Deploy
		}

		[SerializeField]
		private BoxCollider _boxCollider;

		[SerializeField]
		private UIMoveItem _moveItem;

		[SerializeField]
		private UISprite _spRoleIcon;

		[SerializeField]
		private UISprite _spHelper;

		[SerializeField]
		private UISprite _spFrame;

		[SerializeField]
		private UISprite _spIndex;

		[SerializeField]
		private UILabel _lbIndex;

		private int _slotIndex;

		private IconType _type;

		private RoleData _role;

		private Action<EditDeploymentRoleIcon, bool> _onHoverAction;

		public IconType Type => _type;

		public RoleData Role => _role;

		public int SlotIndex => _slotIndex;

		private void Start()
		{
			UIEventListener.Get(_boxCollider.gameObject).onHover = RoleIconOnHover;
		}

		public void SetIconType(IconType type)
		{
			_type = type;
		}

		public void SetRole(RoleData role)
		{
			_role = role;
			SetRoleIcon();
			SetHelperIcon();
			ActivateUIMoveItem();
		}

		public void SetRoleIconOnHoverAction(Action<EditDeploymentRoleIcon, bool> action)
		{
			_onHoverAction = action;
		}

		public void SetSlotIndex(int slotIndex)
		{
			_slotIndex = slotIndex;
			SetSlotIndexLabel();
		}

		private void RoleIconOnHover(GameObject go, bool hoverState)
		{
			if (_onHoverAction != null)
			{
				_onHoverAction(this, hoverState);
			}
		}

		private void SetRoleIcon()
		{
			if (_role == null)
			{
				_spRoleIcon.gameObject.SetGoActive(bActive: false);
				_spRoleIcon.spriteName = string.Empty;
			}
			else
			{
				_spRoleIcon.gameObject.SetGoActive(bActive: true);
				AtlasUtil.LoadAtlas(_role.Portrait110, _spRoleIcon);
			}
		}

		private void SetHelperIcon()
		{
			_spHelper.gameObject.SetGoActive(_role != null && (_role.isSupporter || _role.IsHelper));
		}

		private void ActivateUIMoveItem()
		{
			_moveItem.enabled = _role != null;
		}

		private void SetSlotIndexLabel()
		{
			if (_type == IconType.Attack || _type == IconType.Support)
			{
				_spFrame.gameObject.SetGoActive(bActive: true);
				_spIndex.gameObject.SetGoActive(bActive: true);
				_lbIndex.text = (_slotIndex + 1).ToString();
			}
		}
	}
}
