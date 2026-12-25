using System.Collections.Generic;
using Game.Gui.Component.Orbment.Common;
using Game.Gui.Component.Orbment.Enigma;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Dashboard
{
	public sealed class UIDashboard : UIOrbment
	{
		[SerializeField]
		private UIEnigma _enigma;

		[SerializeField]
		private UIDashboardLink[] _links = new UIDashboardLink[0];

		[SerializeField]
		private UIDashboardEpInfo _epInfo;

		private Dictionary<int, Vector3> _slotPosLookup;

		public UIEnigma Enigma => _enigma;

		public UIDashboardLink[] Links => _links;

		public UIDashboardEpInfo EpInfo => _epInfo;

		private Dictionary<int, Vector3> SlotPosLookup
		{
			get
			{
				if (_slotPosLookup == null)
				{
					_slotPosLookup = new Dictionary<int, Vector3>();
					UISlot[] slots = GetSlots();
					for (int i = 0; i < slots.Length; i++)
					{
						_slotPosLookup[i] = slots[i].transform.localPosition;
					}
				}
				return _slotPosLookup;
			}
		}

		public override void Reset()
		{
			base.Reset();
			ResetEnigma();
			ResetSlots();
			ResetLinks();
			ResetEpInfo();
		}

		public void ResetEnigma()
		{
			if (!(_enigma == null))
			{
				_enigma.Reset();
			}
		}

		public void ResetSlots()
		{
			UISlot[] slots = GetSlots();
			for (int i = 0; i < slots.Length; i++)
			{
				UIDashboardSlot uIDashboardSlot = slots[i] as UIDashboardSlot;
				if (!(uIDashboardSlot == null))
				{
					uIDashboardSlot.ResetToggleState();
				}
			}
		}

		public void ResetLinks()
		{
			UpdateLinks();
		}

		public void ResetEpInfo()
		{
			UpdateEpInfo();
		}

		protected override void UpdateOrbment()
		{
			base.UpdateOrbment();
			UpdateEnigma();
			UpdateLinks();
			UpdateEpInfo();
		}

		protected override void UpdateSlots()
		{
			base.UpdateSlots();
			int num = 0;
			foreach (UIDashboardSlot item in IterateSlotByLinkOrder())
			{
				item.transform.localPosition = SlotPosLookup[num++];
			}
		}

		private void UpdateEnigma()
		{
			if (!(_enigma == null))
			{
				_enigma.Orbment = Orbment;
			}
		}

		private void UpdateLinks()
		{
			for (int i = 0; i < 4 && i < _links.Length; i++)
			{
				if (Orbment.HasLink(i))
				{
					Dictionary<int, int> elements = Orbment.GetElements(i);
					_links[i].SetOriginalValue(elements);
					_links[i].SetValue(elements);
					_links[i].gameObject.SetGoActive(bActive: true);
				}
				else
				{
					_links[i].gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private void UpdateEpInfo()
		{
			if (!(_epInfo == null))
			{
				int num = 0;
				for (int i = 1; i <= 6; i++)
				{
					num += Orbment.GetSlotEp(i);
				}
				_epInfo.OriginalValue = num;
				_epInfo.Value = num;
			}
		}

		private IEnumerable<UIDashboardSlot> IterateSlotByLinkOrder()
		{
			UISlot[] slots = GetSlots();
			foreach (int[] ary in Orbment.IterateLinks())
			{
				foreach (int slot in ary)
				{
					if (slot != 0)
					{
						yield return (UIDashboardSlot)slots[slot - 1];
					}
				}
			}
		}
	}
}
