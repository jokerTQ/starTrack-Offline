using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Backpack;
using Game.Player.Role;
using Game.Player.RoleShop;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Panel.Notifier.Updater
{
	public class RoleRecommendationUpdater : NotifyUpdater
	{
		[SerializeField]
		private UILabel _shardNumber;

		[SerializeField]
		private UISprite _roleSprite;

		[SerializeField]
		private UIButton _exchange;

		[SerializeField]
		private GameObject _tip;

		public override void UpdateNotifier(object[] args)
		{
			if (args == null || args.Length < 2)
			{
				return;
			}
			R_DesignRoleShopRow roleShopRow = (R_DesignRoleShopRow)args[1];
			if (!roleShopRow.IsAvailable())
			{
				return;
			}
			if (_shardNumber != null)
			{
				_shardNumber.text = $"{SingletonBase<PlayerBackpack>.Instance.GetItemCount(BackpackType.Soul, roleShopRow.ItemID)}/{roleShopRow.ItemCount}";
			}
			R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(roleShopRow.RoleID);
			if (_roleSprite != null)
			{
				AtlasUtil.LoadAtlas(RTDesignUtil.RoleModelInfoForm.GetRow(row.ModelInfo).CharAvgHalf, _roleSprite, LoadAtlasOptions.MakePixelPerfect);
			}
			if (_exchange != null && SingletonBase<PlayerBackpack>.Instance.GetItemCount(BackpackType.Soul, roleShopRow.ItemID) >= roleShopRow.ItemCount)
			{
				EventDelegate.Set(_exchange.onClick, delegate
				{
					SingletonBase<PlayerRoleShop>.Instance.Event.AddNotExistListener(1, ExchangeEvent);
					SingletonBase<PlayerRoleShop>.Instance.RequestServerExchange((uint)roleShopRow.RoleID, 1);
				});
				_exchange.gameObject.SetGoActive(bActive: true);
				_tip.gameObject.SetGoActive(bActive: false);
			}
			else
			{
				_exchange.gameObject.SetGoActive(bActive: false);
				_tip.gameObject.SetGoActive(bActive: true);
			}
		}

		private void ExchangeEvent(RoleShopEvent e)
		{
			int id = (int)e.EventArgs;
			RoleData roleData = SingletonBase<PlayerRole>.Instance.CreateDummyRole(id, 1);
			GlobalCarouselHandler globalComponent = BR.GGameRuntime.GetGlobalComponent<GlobalCarouselHandler>();
			globalComponent.AddCommand(1, 999, 6, roleData);
			SingletonBase<PlayerRoleShop>.Instance.Event.RemoveExistListener(1, ExchangeEvent);
		}
	}
}
