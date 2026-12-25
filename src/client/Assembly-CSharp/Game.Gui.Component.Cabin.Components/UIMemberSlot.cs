using System;
using Game.Common;
using Game.Gui.Component.Common;
using Game.Gui.Event;
using Game.Player.Role;
using Game.Res.Atlas;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Components
{
	public class UIMemberSlot : MonoBehaviour
	{
		public delegate void CBSetContent(UIMemberSlot uiMemberSlot);

		public delegate void OnClickSlotCB(UIMemberSlot memberSlot);

		private CBSetContent setContentCB;

		private OnClickSlotCB onClickSlot;

		private Action onDoubleClickSlot;

		private Action onDragSlotCB;

		[SerializeField]
		private UISprite chaSprite;

		[SerializeField]
		private UILabel levelLabel;

		[SerializeField]
		private UISprite addChaSprite;

		[SerializeField]
		private UISprite _element;

		[SerializeField]
		private RarityComponent _rarity;

		[SerializeField]
		protected UIMoveItem moveItem;

		private bool enableSetContentCB;

		private bool isHiding;

		private RoleData curRoleData;

		private GameObject myGameObj;

		public bool EnableSetContentCB
		{
			get
			{
				return enableSetContentCB;
			}
			set
			{
				enableSetContentCB = value;
			}
		}

		public RoleData Role => curRoleData;

		private GameObject MyGameObj
		{
			get
			{
				if (myGameObj == null)
				{
					myGameObj = base.gameObject;
				}
				return myGameObj;
			}
		}

		public void SetContent(RoleData roleData)
		{
			if (isHiding)
			{
				return;
			}
			curRoleData = roleData;
			if (enableSetContentCB && setContentCB != null)
			{
				setContentCB(this);
			}
			if (roleData == null)
			{
				chaSprite.enabled = false;
				levelLabel.text = string.Empty;
				addChaSprite.enabled = true;
				moveItem.enabled = false;
				curRoleData = null;
				return;
			}
			chaSprite.enabled = true;
			moveItem.enabled = true;
			addChaSprite.enabled = false;
			levelLabel.text = roleData.level.ToString();
			AtlasUtil.LoadAtlas(roleData.Portrait110, chaSprite);
			if ((bool)_element)
			{
				CommonUtil.SetElementSprite(_element, roleData.Element);
			}
			if ((bool)_rarity)
			{
				_rarity.SetRarity(roleData);
			}
		}

		public void AddOnClickSlotCB(OnClickSlotCB callback)
		{
			onClickSlot = (OnClickSlotCB)Delegate.Combine(onClickSlot, callback);
		}

		public void AddOnDoubleClickSlotCB(Action callback)
		{
			onDoubleClickSlot = (Action)Delegate.Combine(onDoubleClickSlot, callback);
		}

		public void AddSetContentCB(CBSetContent callback)
		{
			setContentCB = (CBSetContent)Delegate.Combine(setContentCB, callback);
		}

		public void AddOnDropCB(Action<MoveItemEvent> callback)
		{
			moveItem.Event.AddNotExistListener(MoveItemEvent.ITEM_ON_DROP, callback);
		}

		public void RemoveOnDropCB(Action<MoveItemEvent> callback)
		{
			moveItem.Event.RemoveExistListener(MoveItemEvent.ITEM_ON_DROP, callback);
		}

		public void AddOnDragCB(Action callback)
		{
			onDragSlotCB = (Action)Delegate.Combine(onDragSlotCB, callback);
		}

		public void ProcessDropFromOtherUIMemberSlot(UIMemberSlot otherMemberSlot)
		{
			if (otherMemberSlot == null)
			{
				Log.Warn("otherMemberSlot == null");
				return;
			}
			RoleData role = otherMemberSlot.Role;
			if (role == null)
			{
				Log.Warn("otherRoleData == null");
				return;
			}
			RoleData content = curRoleData;
			otherMemberSlot.SetContent(content);
			SetContent(role);
		}

		public void Hide()
		{
			if (!isHiding)
			{
				curRoleData = null;
				MyGameObj.SetGoActive(bActive: false);
				isHiding = true;
			}
		}

		public void Show()
		{
			if (isHiding)
			{
				curRoleData = null;
				MyGameObj.SetGoActive(bActive: true);
				isHiding = false;
			}
		}

		private void OnClick()
		{
			if (onClickSlot != null)
			{
				onClickSlot(this);
			}
		}

		private void OnDoubleClick()
		{
			if (onDoubleClickSlot != null)
			{
				onDoubleClickSlot();
			}
		}

		private void OnDragStart()
		{
			if (onDragSlotCB != null)
			{
				onDragSlotCB();
			}
		}
	}
}
