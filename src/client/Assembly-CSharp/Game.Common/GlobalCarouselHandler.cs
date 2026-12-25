using System.Collections.Generic;
using Defines;
using Game.Common.Notifier;
using Game.Core.Common;
using Game.Core.Common.Global;
using Game.Core.Util;
using Game.Design;
using Game.Player.Achievement;
using Game.Player.Backpack;
using Game.Player.Currency;
using Game.Player.Level;
using Game.Player.Role;
using Game.Player.Trigger;
using Game.Player.Trigger.Action;
using Game.Tool.Pattern.Command;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Common
{
	[GameGlobal(typeof(GlobalCarouselHandler))]
	public class GlobalCarouselHandler : MonoBehaviour
	{
		private Dictionary<int, ICommandHolder> _cmdHolders = new Dictionary<int, ICommandHolder>();

		private void Awake()
		{
			SingletonBase<PlayerTrigger>.Instance.Event.AddNotExistListener(1, OnTriggerTriggeredEvent);
			SingletonBase<PlayerLevel>.Instance.Event.AddNotExistListener(2, OnLevelUpdatedEvent);
			SingletonBase<PlayerCurrency>.Instance.Event.AddNotExistListener(2, OnBcUpdateEvent);
		}

		private void Start()
		{
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(2, OnRoleUpdateEvent);
			SingletonBase<PlayerBackpack>.Instance.Event.AddNotExistListener(1, OnRoleRecommendationUpdaterEvent);
		}

		private void OnDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerTrigger>.Instance.Event.RemoveExistListener(1, OnTriggerTriggeredEvent);
				SingletonBase<PlayerLevel>.Instance.Event.RemoveExistListener(2, OnLevelUpdatedEvent);
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(2, OnRoleUpdateEvent);
				SingletonBase<PlayerCurrency>.Instance.Event.RemoveExistListener(2, OnBcUpdateEvent);
				SingletonBase<PlayerBackpack>.Instance.Event.RemoveExistListener(1, OnRoleRecommendationUpdaterEvent);
			}
		}

		public void AddCommand(int type, int order, params object[] args)
		{
			ShowPanel(type, order, args);
		}

		private void OnTriggerTriggeredEvent(TriggerEvent e)
		{
			TriggerTriggeredEventArgs triggerTriggeredEventArgs = (TriggerTriggeredEventArgs)e.EventArgs;
			ITriggerAction[] actions = RTDesignUtil.TriggerForm.GetActions(triggerTriggeredEventArgs.Id, 61442);
			if (actions != null)
			{
				foreach (ITriggerAction triggerAction in actions)
				{
					AddCarouselAction addCarouselAction = (AddCarouselAction)triggerAction;
					ShowPanel(addCarouselAction.CarouselType, addCarouselAction.Order, addCarouselAction.Params);
				}
			}
		}

		private void OnLevelUpdatedEvent(LevelEvent e)
		{
			LevelUpdatedEventArgs levelUpdatedEventArgs = (LevelUpdatedEventArgs)e.EventArgs;
			if (levelUpdatedEventArgs.NewLevel.Type == LevelType.Player && levelUpdatedEventArgs.NewLevel.Lv > levelUpdatedEventArgs.OldLevel.Lv)
			{
				ShowPanel(1, 999, 5);
			}
		}

		private void OnRoleUpdateEvent(RoleEvent e)
		{
			if (e.EventArgs is ServerRoleUpdateEventArgs serverRoleUpdateEventArgs && serverRoleUpdateEventArgs.CreateType != RoleCreateType.Normal && serverRoleUpdateEventArgs.Roles != null)
			{
				ICommandHolder cmdHolder = GetCmdHolder(1);
				for (int i = 0; i < serverRoleUpdateEventArgs.Roles.Count; i++)
				{
					RoleData roleData = serverRoleUpdateEventArgs.Roles[i];
					ExecuteCommand(1, new RewardNotifierCommand(cmdHolder, 1, new object[2] { 6, roleData }, new CheckNotInBattle()));
				}
			}
		}

		private void OnBcUpdateEvent(CurrencyEvent e)
		{
			if (e.EventArgs is CurrencyBalanceChangedEventArgs currencyBalanceChangedEventArgs && currencyBalanceChangedEventArgs.Type == CurrencyType.Cash && currencyBalanceChangedEventArgs.Delta > 0)
			{
				ICommandHolder cmdHolder = GetCmdHolder(1);
				if (BR.Lang == E_Lang.Zh)
				{
					ExecuteCommand(1, new RewardNotifierCommand(cmdHolder, 998, new object[3] { 7, currencyBalanceChangedEventArgs.Delta, currencyBalanceChangedEventArgs.NewBC }, new CheckNotInBattle()));
				}
			}
		}

		private void OnRoleRecommendationUpdaterEvent(BackpackEvent e)
		{
			if ((int)e.EventArgs != 9)
			{
				return;
			}
			List<R_DesignRoleShopRow> list = null;
			using (Dictionary<int, int>.Enumerator enumerator = e.modifyItems.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!R_DesignRoleShopForm.ItemRoleMapping.ContainsKey(enumerator.Current.Key))
					{
						continue;
					}
					list = R_DesignRoleShopForm.ItemRoleMapping[enumerator.Current.Key];
					for (int i = 0; i < list.Count; i++)
					{
						R_DesignRoleShopRow r_DesignRoleShopRow = list[i];
						if (BitwiseFlagHelper.HasFlag((int)r_DesignRoleShopRow.Notify, 1))
						{
							Dictionary<int, int> roleExchangeData = SingletonBase<PlayerAchievement>.Instance.GetRoleExchangeData();
							if ((!roleExchangeData.ContainsKey(r_DesignRoleShopRow.RoleID) || roleExchangeData[r_DesignRoleShopRow.RoleID] <= 0) && SingletonBase<PlayerBackpack>.Instance.GetItemCount(BackpackType.Soul, enumerator.Current.Key) - enumerator.Current.Value < r_DesignRoleShopRow.ItemCount)
							{
								ShowPanel(1, 1, 8, r_DesignRoleShopRow);
							}
						}
					}
				}
			}
		}

		private void ShowPanel(int type, int order, params object[] args)
		{
			ICommand command = GetCommand(type, order, args);
			ExecuteCommand(type, command);
		}

		private ICommand GetCommand(int type, int order, params object[] args)
		{
			switch (type)
			{
			case 1:
				return new RewardNotifierCommand(GetCmdHolder(type), order, args);
			case 2:
				return new MarqueeCommand(GetCmdHolder(type), order, args);
			case 3:
				return new ShowOffCommand(GetCmdHolder(type), order, args);
			default:
				Log.Warn("unknown carousel type:{0}", type);
				return new IdleCommand(GetCmdHolder(type));
			}
		}

		private void ExecuteCommand(int type, ICommand cmd)
		{
			ICommandHolder cmdHolder = GetCmdHolder(type);
			cmdHolder.AddCommand(cmd);
			if (!cmdHolder.IsWorking)
			{
				Timing.RunCoroutine(cmdHolder.Run());
			}
		}

		private ICommandHolder GetCmdHolder(int type)
		{
			if (!_cmdHolders.ContainsKey(type))
			{
				ICommandHolder value = new CarouselCommandHolder();
				_cmdHolders.Add(type, value);
			}
			return _cmdHolders[type];
		}
	}
}
