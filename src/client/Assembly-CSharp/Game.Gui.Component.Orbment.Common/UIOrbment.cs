using System;
using Game.Core.Extension;
using Game.Player.Orbment;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public class UIOrbment : MonoBehaviour
	{
		[SerializeField]
		private UIMasterSlot _masterSlot;

		[SerializeField]
		private UISlot[] _slots = new UISlot[0];

		private Game.Player.Orbment.Orbment _orbment;

		public virtual Game.Player.Orbment.Orbment Orbment
		{
			get
			{
				return _orbment;
			}
			set
			{
				_orbment = value;
				if (Orbment != null)
				{
					UpdateOrbment();
				}
			}
		}

		public Action<UISlotBase> OnSlotClicked { get; set; }

		public Action<UISlotBase, bool> OnSlotHovered { get; set; }

		public Action<UISlotBase, UIDimmerBase> OnSlotDimmerClicked { get; set; }

		public Action<UISlotBase, UIDimmerBase, bool> OnSlotDimmerHovered { get; set; }

		public UIMasterSlot GetMasterSlot()
		{
			return _masterSlot;
		}

		public UISlot[] GetSlots()
		{
			return _slots;
		}

		public virtual void Reset()
		{
			UpdateOrbment();
		}

		private void Awake()
		{
			if (_masterSlot != null)
			{
				UIMasterSlot masterSlot = _masterSlot;
				masterSlot.OnClicked = (Action<UISlotBase>)Delegate.Combine(masterSlot.OnClicked, new Action<UISlotBase>(OnSlotBaseClickedDo));
				UIMasterSlot masterSlot2 = _masterSlot;
				masterSlot2.OnHovered = (Action<UISlotBase, bool>)Delegate.Combine(masterSlot2.OnHovered, new Action<UISlotBase, bool>(OnSlotBaseHoveredDo));
				UIMasterSlot masterSlot3 = _masterSlot;
				masterSlot3.OnDimmerClicked = (Action<UISlotBase, UIDimmerBase>)Delegate.Combine(masterSlot3.OnDimmerClicked, new Action<UISlotBase, UIDimmerBase>(OnDimmerClickedDo));
				UIMasterSlot masterSlot4 = _masterSlot;
				masterSlot4.OnDimmerHovered = (Action<UISlotBase, UIDimmerBase, bool>)Delegate.Combine(masterSlot4.OnDimmerHovered, new Action<UISlotBase, UIDimmerBase, bool>(OnDimmerHoveredDo));
			}
			for (int i = 0; i < _slots.Length; i++)
			{
				UISlot obj = _slots[i];
				obj.OnClicked = (Action<UISlotBase>)Delegate.Combine(obj.OnClicked, new Action<UISlotBase>(OnSlotBaseClickedDo));
				UISlot obj2 = _slots[i];
				obj2.OnHovered = (Action<UISlotBase, bool>)Delegate.Combine(obj2.OnHovered, new Action<UISlotBase, bool>(OnSlotBaseHoveredDo));
				UISlot obj3 = _slots[i];
				obj3.OnDimmerClicked = (Action<UISlotBase, UIDimmerBase>)Delegate.Combine(obj3.OnDimmerClicked, new Action<UISlotBase, UIDimmerBase>(OnDimmerClickedDo));
				UISlot obj4 = _slots[i];
				obj4.OnDimmerHovered = (Action<UISlotBase, UIDimmerBase, bool>)Delegate.Combine(obj4.OnDimmerHovered, new Action<UISlotBase, UIDimmerBase, bool>(OnDimmerHoveredDo));
			}
		}

		private void OnSlotBaseClickedDo(UISlotBase slot)
		{
			OnSlotClicked.SafeInvoke(slot);
		}

		private void OnSlotBaseHoveredDo(UISlotBase slot, bool isOver)
		{
			OnSlotHovered.SafeInvoke(slot, isOver);
		}

		private void OnDimmerClickedDo(UISlotBase slot, UIDimmerBase dimmer)
		{
			OnSlotDimmerClicked.SafeInvoke(slot, dimmer);
		}

		private void OnDimmerHoveredDo(UISlotBase slot, UIDimmerBase dimmer, bool isOver)
		{
			OnSlotDimmerHovered.SafeInvoke(slot, dimmer, isOver);
		}

		protected virtual void UpdateOrbment()
		{
			UpdateMasterSlot();
			UpdateSlots();
		}

		protected virtual void UpdateMasterSlot()
		{
			if (!(_masterSlot == null))
			{
				_masterSlot.Quartz.Quartz = ((!Orbment.HasMasterQuartz()) ? null : Orbment.GetMasterQuartz());
			}
		}

		protected virtual void UpdateSlots()
		{
			for (int i = 0; i < 6; i++)
			{
				if (!(_slots[i] == null))
				{
					int slot = i + 1;
					_slots[i].Slot = slot;
					_slots[i].Link = Orbment.FindLink(slot);
					_slots[i].Locked = Orbment.IsLockedSlot(slot);
					_slots[i].ElementType = Orbment.GetSlotElementType(slot);
					_slots[i].MaxRank = Orbment.GetSlotMaxRank(slot);
					_slots[i].Rank = Orbment.GetSlotRank(slot);
					_slots[i].Quartz.Quartz = ((!Orbment.HasQuartz(slot)) ? null : Orbment.GetQuartz(slot));
				}
			}
		}
	}
}
