using System;
using System.Collections.Generic;
using Defines;
using Game.Common;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Event;
using Game.Core.Gui.Panel;
using Game.Core.Player;
using Game.Core.Util;
using Game.Design;
using Game.Gui.Panel;
using Game.Player.Backpack;
using Game.Player.Quest;
using Game.Player.Role;
using TitanStack;
using TitanUtil;

namespace Game.Player.RoleShop
{
	public sealed class PlayerRoleShop : PlayerBase<PlayerRoleShop>
	{
		public static List<List<RoleShopData>> RoleShopDatas;

		private static Dictionary<int, Dictionary<int, bool>> BlockData;

		private static List<int> RoleShopIds;

		public static int Ascend = 1;

		public static int NowRuleID = 1;

		public static int NowTab;

		private bool _mbInitStepsComplite;

		public static bool CanExchange { get; private set; }

		public static bool CanMishiChat { get; private set; }

		public static bool CanSSRExchange { get; private set; }

		public EventDispatcher<RoleShopEvent> Event { get; private set; }

		private void Awake()
		{
			Event = new EventDispatcher<RoleShopEvent>();
			_mbInitStepsComplite = false;
			_dataInit();
			ReLoadRoleShopData();
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnUpdateBackpack);
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnUpdateBackpack);
			}
			resetData();
		}

		private void resetData()
		{
			if (RoleShopIds != null)
			{
				RoleShopIds.Clear();
			}
			if (RoleShopDatas != null)
			{
				for (int i = 0; i < 3; i++)
				{
					if (RoleShopDatas[i] != null)
					{
						RoleShopDatas[i].Clear();
					}
				}
			}
			if (BlockData != null)
			{
				BlockData.Clear();
			}
		}

		private bool _isRoleBlock(R_DesignRoleShopRow row)
		{
			if (row.RowCondQuestID > 0 && SingletonBase<PlayerBackpack>.Instance.GetItemCount(row.ItemID) == 0)
			{
				if (!SingletonBase<PlayerQuest>.Instance.HasQuest(row.RowCondQuestID))
				{
					return true;
				}
				Game.Player.Quest.Quest quest = SingletonBase<PlayerQuest>.Instance.GetQuest(row.RowCondQuestID);
				if (quest.Status != QuestStatus.Completed)
				{
					return true;
				}
			}
			return false;
		}

		private void addRoleShopData(R_DesignRoleShopRow row)
		{
			bool flag = BitwiseFlagHelper.HasFlag((int)row.Notify, 4);
			bool flag2 = BitwiseFlagHelper.HasFlag((int)row.Notify, 8);
			if (!flag && !flag2)
			{
				RoleShopDatas[2].Add(new RoleShopData(row.Id, row.RoleID, row.ItemID, row.ItemCount, row.Sort, row.DescriptID));
				return;
			}
			if (flag)
			{
				RoleShopDatas[0].Add(new RoleShopData(row.Id, row.RoleID, row.ItemID, row.ItemCount, row.Sort, row.DescriptID));
			}
			if (flag2)
			{
				RoleShopDatas[1].Add(new RoleShopData(row.Id, row.RoleID, row.ItemID, row.ItemCount, row.Sort, row.DescriptID));
			}
		}

		private void _dataInit()
		{
			RoleShopDatas = new List<List<RoleShopData>>();
			RoleShopDatas.Add(new List<RoleShopData>());
			RoleShopDatas.Add(new List<RoleShopData>());
			RoleShopDatas.Add(new List<RoleShopData>());
			BlockData = new Dictionary<int, Dictionary<int, bool>>();
			RoleShopIds = new List<int>();
		}

		private void HandleValidIds(RoleShopRpcClientCmd cmd, List<string> strargs)
		{
			if (BR.GDeveLog)
			{
				Log.Info("===== RoleShop get valid ids =====");
			}
			string text = strargs[0];
			if (BR.GDeveLog)
			{
				Log.Info("ids={0}", text);
			}
			RoleShopIdList obj = null;
			if (!JsonSerializationUtil.DeserializeObject(text, ref obj))
			{
				Log.Error("decode role shop id list json error!");
				return;
			}
			resetData();
			RoleShopIds = obj.ids;
			R_DesignRoleShopForm roleShopForm = RTDesignUtil.RoleShopForm;
			for (int i = 0; i < RoleShopIds.Count; i++)
			{
				R_DesignRoleShopRow row = roleShopForm.GetRow(RoleShopIds[i]);
				if (_isRoleBlock(row))
				{
					if (!BlockData.ContainsKey(row.RowCondQuestID))
					{
						BlockData[row.RowCondQuestID] = new Dictionary<int, bool>();
					}
					BlockData[row.RowCondQuestID].Add(row.Id, value: true);
				}
				else
				{
					addRoleShopData(row);
				}
			}
			if (!_mbInitStepsComplite)
			{
				ReLoadRoleShopData();
				_mbInitStepsComplite = true;
			}
			else
			{
				Event.Dispatch(2, new RoleShopEvent(obj.ids));
			}
		}

		private void OnUpdateBackpack(BackpackEvent evt)
		{
			if ((int)evt.EventArgs == 9)
			{
				ReLoadRoleShopData();
			}
		}

		public void SortUseRule(int index, int ruleid = 1)
		{
			switch (ruleid)
			{
			case 2:
				RoleShopDatas[index].Sort(new SortRule2());
				break;
			case 3:
				RoleShopDatas[index].Sort(new SortRule3());
				break;
			case 4:
				RoleShopDatas[index].Sort(new SortRule4());
				break;
			default:
				RoleShopDatas[index].Sort(new SortRule1());
				break;
			}
			NowRuleID = ruleid;
		}

		public void ReLoadRoleShopDataFromQuest(int questID)
		{
			if (!BlockData.ContainsKey(questID))
			{
				return;
			}
			R_DesignRoleShopForm roleShopForm = RTDesignUtil.RoleShopForm;
			foreach (KeyValuePair<int, bool> item in BlockData[questID])
			{
				R_DesignRoleShopRow row = roleShopForm.GetRow(item.Key);
				addRoleShopData(row);
			}
			BlockData.Remove(questID);
		}

		private bool subCheckOneRoleShopData(RoleShopData data)
		{
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			flag = data.HaveCount >= data.NeedCount;
			if (flag)
			{
				if (BitwiseFlagHelper.HasFlag((int)RTDesignUtil.RoleShopForm.GetRow(data.ID).Notify, 2))
				{
					flag2 = true;
				}
				if (RoleUtil.NotConsumeMishi(data.RoleID, RoleRarity.SSR) == E_BoolFlag.TRUE)
				{
					flag3 = true;
				}
			}
			CanExchange |= flag;
			CanMishiChat |= flag2;
			CanSSRExchange |= flag3;
			return CanExchange && CanMishiChat && CanSSRExchange;
		}

		private void updateCanExchange()
		{
			bool canExchange = CanExchange;
			bool canMishiChat = CanMishiChat;
			CanExchange = false;
			CanMishiChat = false;
			CanSSRExchange = false;
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < RoleShopDatas[i].Count && !subCheckOneRoleShopData(RoleShopDatas[i][j]); j++)
				{
				}
				if (CanExchange && CanMishiChat && CanSSRExchange)
				{
					break;
				}
			}
			PanelMenuBtn panel = BR.GCorePanelMgr.GetPanel<PanelMenuBtn>("panel_main_menubtn");
			if (!panel)
			{
				return;
			}
			if (canExchange != CanExchange)
			{
				if (CanExchange)
				{
					panel.Event.Dispatch(3, new PanelMenuBtnEvent(2));
				}
				else
				{
					panel.Event.Dispatch(4, new PanelMenuBtnEvent(2));
				}
			}
			if (canMishiChat != CanMishiChat)
			{
				if (CanMishiChat)
				{
					panel.Event.Dispatch(5, new PanelMenuBtnEvent(2));
				}
				else
				{
					panel.Event.Dispatch(6, new PanelMenuBtnEvent(2));
				}
			}
		}

		public void ReLoadRoleShopData()
		{
			R_DesignRoleShopForm roleShopForm = RTDesignUtil.RoleShopForm;
			for (int i = 0; i < RoleShopIds.Count; i++)
			{
				R_DesignRoleShopRow row = roleShopForm.GetRow(RoleShopIds[i]);
				if (BlockData.ContainsKey(row.RowCondQuestID) && BlockData[row.RowCondQuestID].ContainsKey(row.Id) && !_isRoleBlock(row))
				{
					BlockData[row.RowCondQuestID].Remove(row.Id);
					if (BlockData[row.RowCondQuestID].Count == 0)
					{
						BlockData.Remove(row.RowCondQuestID);
					}
					addRoleShopData(row);
				}
			}
			SortUseRule(0, NowRuleID);
			updateCanExchange();
			Event.Dispatch(3);
		}

		public void OnClientCmdReceived(RoleShopRpcClientCmd cmd, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case RoleShopRpcClientCmd.exchange:
			{
				if (BR.GDeveLog)
				{
					Log.Info("===== RoleShop exchange =====");
				}
				uint num2 = intargs[0];
				Event.Dispatch(1, new RoleShopEvent((int)num2));
				break;
			}
			case RoleShopRpcClientCmd.getValidIds:
				HandleValidIds(cmd, strargs);
				break;
			case RoleShopRpcClientCmd.error:
			{
				int num = (int)intargs[0];
				if (num == 142)
				{
					BR.GSceneMgr.ShowConfirmMsg(200002911, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				}
				break;
			}
			}
		}

		public void RequestServerExchange(uint roleID, int inviteCount)
		{
			ServerRpc.PlayerRoleShopServerCmd(272u, new List<uint>
			{
				roleID,
				(uint)NowTab,
				(uint)inviteCount
			});
		}

		public void RequestServerGetValidIds()
		{
			ServerRpc.PlayerRoleShopServerCmd(273u, null);
		}

		private RoleShopException RpcErrorToException(RoleShopRpcErrno errno)
		{
			if (errno == RoleShopRpcErrno.CooldownNotOver)
			{
				return new RoleShopException(16);
			}
			return new RoleShopException(17, errno);
		}

		public void cb_OpenCharExchangePanel(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			BR.GCorePanelMgr.GetPanel<PanelCharExchange>().OpenPanel();
		}
	}
}
