using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Scene;
using Game.Item;
using Game.Player.Airship;
using Game.Player.Backpack;
using Game.Player.Role;
using TitanUtil;

namespace Game.Player.Dungeon.Handler
{
	public class ErrorHandler : IRpcHandler
	{
		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			int num = intargs[0];
			Log.Info("*=== Dungeon Rpc error handle: {0}, {1}", num, IListExtension.ToString(strargs));
			switch (num)
			{
			case 2:
				OnEnterGameError();
				break;
			case 48:
				OnEnterGameError();
				break;
			case 6:
				PlayerDungeon.Dispatch(1, new PlayerDungeonEvent(num, new StringArgContent(strargs)));
				break;
			case 7:
				ShowErrorMsg(7);
				break;
			case 9:
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(691112, null, UnitSettingOption.TextFormatParam(strargs.ToArray()));
				break;
			case 8:
				ShowErrorMsg(8, strargs);
				break;
			case 17:
				ShowErrorMsg(17, strargs);
				break;
			case 22:
				ShowErrorMsg(22, strargs);
				break;
			case 20:
				ShowErrorMsg(20, strargs);
				break;
			case 23:
				UseItemHandle(strargs);
				break;
			case 24:
				SalvageOutOfUseHandle(strargs);
				break;
			case 25:
				SalvageErrHandle(strargs);
				break;
			case 34:
				ShootTargetHandle(strargs);
				break;
			case 33:
				ShowErrorMsg(33, strargs);
				break;
			case 21:
				MobDeadHandle(strargs);
				break;
			case 42:
				ShowErrorMsg(42, strargs);
				break;
			case 37:
				ShowErrorMsg(37, strargs);
				break;
			case 43:
				ShowErrorMsg(43, strargs);
				break;
			case 40:
				BanItem();
				break;
			case 41:
				BanArt();
				break;
			case 38:
				ShowErrorMsg(38, strargs);
				break;
			case 19:
				InteractLock(strargs);
				break;
			case 35:
				OnEnterGameError();
				CommonUtil.ShowApNotEnoughMsg();
				break;
			case 36:
				OnEnterGameError();
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(655005, null);
				break;
			case 44:
				if (strargs[0] == "1")
				{
					OnEnterGameError();
					SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull();
				}
				break;
			case 45:
				if (strargs[0] == "1")
				{
					OnEnterGameError();
					SingletonBase<PlayerAirship>.Instance.CheckPassengerCountStatus(overflow: true, showMsg: true);
				}
				break;
			case 46:
				if (strargs[0] == "1")
				{
					OnEnterGameError();
					SingletonBase<PlayerRole>.Instance.IsRoleOverflow(showMsg: true);
				}
				break;
			case 49:
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(8625, null);
				OnEnterGameError();
				break;
			case 50:
				OnEnterGameError();
				ShowItemNotEnoughMsg(strargs);
				break;
			case 51:
				ShowErrorMsg(num, strargs);
				break;
			case 52:
				ShowErrorMsg(num, strargs);
				break;
			case 53:
				ShowErrorMsg(num, strargs);
				break;
			default:
				PlayerDungeon.Dispatch(1, new PlayerDungeonEvent(num, new StringArgContent(strargs)));
				break;
			}
		}

		private void InteractLock(List<string> strargs)
		{
			if (strargs != null && strargs.Count > 0)
			{
			}
		}

		private void BanItem()
		{
			SingletonBase<SceneManager>.Instance.ShowConfirmMsg(691117, null);
		}

		private void BanArt()
		{
			SingletonBase<SceneManager>.Instance.ShowConfirmMsg(691118, null);
		}

		private void ShootTargetHandle(List<string> strargs)
		{
			if (strargs != null && strargs.Count > 0)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(691116, null);
				PlayerDungeon.Dispatch(1, new PlayerDungeonEvent(34, new StringArgContent(strargs)));
			}
		}

		private void UseToolSalvageHandle(List<string> strargs)
		{
			if (strargs != null && strargs.Count > 0)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(691115, null);
				PlayerDungeon.Dispatch(1, new PlayerDungeonEvent(32, new StringArgContent(strargs)));
			}
		}

		private void SalvageErrHandle(List<string> strargs)
		{
			if (strargs != null && strargs.Count > 0)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(691114, null, UnitSettingOption.TextFormatParam(IListExtension.ToString(strargs)));
				PlayerDungeon.Dispatch(1, new PlayerDungeonEvent(25, new StringArgContent(strargs)));
			}
		}

		private void SalvageOutOfUseHandle(List<string> strargs)
		{
			PlayerDungeon.Dispatch(1, new PlayerDungeonEvent(24, new StringArgContent(strargs)));
		}

		private void UseItemHandle(List<string> strargs)
		{
			if (strargs != null && strargs.Count > 0)
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(691113, null, UnitSettingOption.TextFormatParam(IListExtension.ToString(strargs)));
			}
		}

		private void MobDeadHandle(List<string> strargs)
		{
		}

		private void ShowErrorMsg(int errcode, List<string> strargs = null)
		{
			SingletonBase<SceneManager>.Instance.ShowConfirmMsg(691111, null, UnitSettingOption.TextFormatParam(errcode.ToString()));
			PlayerDungeon.Dispatch(2, new PlayerDungeonEvent(errcode));
			PlayerDungeon.Dispatch(1, new PlayerDungeonEvent(errcode, new StringArgContent(strargs)));
			PlayerDungeon.Dispatch(41, new PlayerDungeonEvent(errcode, new ReplyWipeOutEvent()));
		}

		private void ShowItemNotEnoughMsg(List<string> strargs)
		{
			ItemStruct itemStruct = new ItemStruct(int.Parse(strargs[1]));
			SingletonBase<SceneManager>.Instance.ShowConfirmMsg(2001303, null, UnitSettingOption.TextFormatParam(itemStruct.ItemName2, strargs[2]));
		}

		private void OnEnterGameError()
		{
			PlayerDungeon.Dispatch(2, new PlayerDungeonEvent(1, null));
			PlayerDungeon.Dispatch(41, new PlayerDungeonEvent(1, new ReplyWipeOutEvent()));
		}
	}
}
