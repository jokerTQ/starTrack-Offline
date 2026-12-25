using System;
using System.Collections.Generic;
using Game.Gui.Component.Common;
using Game.Gui.Component.PanelFormation;
using Game.Gui.Event;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Cabin.Manage.EditCrew
{
	[RequireComponent(typeof(FormationRoleIcon))]
	public class UIMemberItem : UIPageItemBase
	{
		[SerializeField]
		protected FormationRoleIcon formationRoleIcon;

		[SerializeField]
		protected UIMoveItem moveItem;

		private List<Action<MoveItemEvent>> onDropEventList = new List<Action<MoveItemEvent>>();

		private List<Action<MoveItemEvent>> onLongPressEventList = new List<Action<MoveItemEvent>>();

		private RoleData curRoleData;

		public RoleData CurRoleData => curRoleData;

		public FormationRoleIcon RoleIcon => formationRoleIcon;

		private void OnDestroy()
		{
			for (int i = 0; i < onDropEventList.Count; i++)
			{
				Action<MoveItemEvent> listener = onDropEventList[i];
				moveItem.Event.RemoveExistListener(MoveItemEvent.ITEM_ON_DROP, listener);
			}
			onDropEventList.Clear();
			for (int j = 0; j < onLongPressEventList.Count; j++)
			{
				Action<MoveItemEvent> listener2 = onLongPressEventList[j];
				moveItem.Event.RemoveExistListener(MoveItemEvent.ITEM_ON_LONG_PRESS, listener2);
			}
			onLongPressEventList.Clear();
		}

		public override void Show()
		{
			if (isHiding)
			{
				base.MyGameObj.SetGoActive(bActive: true);
				isHiding = false;
			}
		}

		public override void Hide()
		{
			if (!isHiding)
			{
				curRoleData = null;
				base.MyGameObj.SetGoActive(bActive: false);
				isHiding = true;
			}
		}

		public void ResetRoleData()
		{
			formationRoleIcon.SetRole(curRoleData);
		}

		public void SetContent(RoleData roleData, SortType sortType)
		{
			formationRoleIcon.sortType = sortType;
			formationRoleIcon.SetRole(roleData);
			curRoleData = roleData;
		}

		public void AddOnDropCB(Action<MoveItemEvent> callback)
		{
			moveItem.Event.AddNotExistListener(MoveItemEvent.ITEM_ON_DROP, callback);
			if (!onDropEventList.Contains(callback))
			{
				onDropEventList.Add(callback);
			}
		}

		public void AddOnLongPressCB(Action<MoveItemEvent> callback)
		{
			moveItem.Event.AddNotExistListener(MoveItemEvent.ITEM_ON_LONG_PRESS, callback);
			if (!onLongPressEventList.Contains(callback))
			{
				onLongPressEventList.Add(callback);
			}
		}
	}
}
