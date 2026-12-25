using System;
using System.Collections.Generic;
using Game.Core.Gui.Panel;
using Game.Item;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelCampMonitor : PanelBase
	{
		public const int None = 0;

		public const int BegingInteraction = 1;

		public const int UpdateInteraction = 2;

		public const int FinishInteraction = 3;

		public const int UpdateFriendship = 4;

		public const int CloseMonitor = 5;

		[SerializeField]
		private UICampInformation mInformation;

		[SerializeField]
		private UICampRoleInteraction mRoleInteraction;

		[NonSerialized]
		public int RoleFriendship;

		protected override void OnPanelAwake()
		{
			mInformation.gameObject.SetGoActive(bActive: false);
			mRoleInteraction.gameObject.SetGoActive(bActive: false);
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
		}

		public void Init()
		{
			mInformation.gameObject.SetGoActive(bActive: true);
			mRoleInteraction.gameObject.SetGoActive(bActive: false);
			mInformation.Init();
		}

		public void ShowRoleInteraction(string uid, List<ItemStruct> resource)
		{
			mInformation.gameObject.SetGoActive(bActive: false);
			mRoleInteraction.gameObject.SetGoActive(bActive: true);
			RoleFriendship = 0;
			mRoleInteraction.NowRoleUID = uid;
			mRoleInteraction.PresentData = resource;
			mRoleInteraction.Init();
		}

		public void ShowInformation()
		{
			mInformation.gameObject.SetGoActive(bActive: true);
			mRoleInteraction.gameObject.SetGoActive(bActive: false);
			mInformation.Init();
		}

		public void UpdateRoleInteraction(List<ItemStruct> resource)
		{
			mRoleInteraction.PresentData = resource;
			mRoleInteraction.UpdateFriendship(RoleFriendship);
		}

		public void CloseCampMonitor()
		{
			base.gameObject.SetGoActive(bActive: false);
		}
	}
}
