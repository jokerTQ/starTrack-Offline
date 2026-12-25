using System;
using System.Collections.Generic;
using Defines;
using Dungeon2;
using Game.Common;
using Game.Common.Clickable;
using Game.Conf;
using Game.Design.Trigger;

public static class ScanUtil_AutoGen
{
	public static Dictionary<string, Type> S_ConfigAttrs = new Dictionary<string, Type>(8)
	{
		{
			"common/panel",
			typeof(ConfigPanel)
		},
		{
			"common/design",
			typeof(ConfigDesign)
		},
		{
			"system/general",
			typeof(ConfigGeneral)
		},
		{
			"system/login",
			typeof(ConfigLogin)
		},
		{
			"system/patch",
			typeof(ConfigPatch)
		},
		{
			"system/version",
			typeof(ConfigVersion)
		},
		{
			"system/webapis",
			typeof(ConfigWebApis)
		},
		{
			"system/sdk",
			typeof(ConfigSdk)
		}
	};

	public static List<RTRemoteClickBtnInfo> S_RemoteBtnAttrs = new List<RTRemoteClickBtnInfo>(1)
	{
		new RTRemoteClickBtnInfo(1, typeof(CheckAndCancelUIInputFocus))
	};

	public static List<Type> S_GameGlobalAttrs = new List<Type>(10)
	{
		typeof(GlobalCarouselHandler),
		typeof(GlobalClientGmCmdHandler),
		typeof(GlobalEndlessTowerHandler),
		typeof(GlobalOpenUrlhandler),
		typeof(GlobalPanelLauncher),
		typeof(GlobalSessionEventHandler),
		typeof(GlobalShowSysMsgHandler),
		typeof(GlobalTriggerFailChecker),
		typeof(GlobalTutorialCtrl),
		typeof(DungeonGlobalComponent)
	};

	public static List<Type> S_TriggerParserAttrs = new List<Type>(24)
	{
		typeof(AddCarouselActionParser),
		typeof(AvgActionParser),
		typeof(BattleActionParser),
		typeof(CreateRoleActionParser),
		typeof(CurrencyActionParser),
		typeof(EnergyActionParser),
		typeof(ModifyItemActionParser),
		typeof(ModifyLevelActionParser),
		typeof(ModifyNotificationActionParser),
		typeof(ModifyQuestActionParser),
		typeof(OpenGiftBoxActionParser),
		typeof(OpenMarketActionParser),
		typeof(OpenShopActionParser),
		typeof(OpenUrlActionParser),
		typeof(ShowPanelActionParser),
		typeof(ShowSysMsgActionParser),
		typeof(CheckCurrencyConditionParser),
		typeof(CheckEnergyConditionParser),
		typeof(CheckFunctionActiveConditionParser),
		typeof(CheckItemConditionParser),
		typeof(CheckLevelLvConditionParser),
		typeof(CheckPlatformConditionParser),
		typeof(CheckQuestConditionParser),
		typeof(CheckTriggerConditionParser)
	};
}
