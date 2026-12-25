#define LOG_DEBUG
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Defines;
using Game.BiliSdk;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Core.Res;
using Game.Core.Scene;
using Game.Core.Util;
using Game.Design;
using Game.Gui.Panel;
using Game.Item;
using Game.Player.Acc;
using Game.Player.Backpack;
using Game.Player.Common;
using Game.Player.Currency;
using Game.Player.Energy;
using Game.Player.General;
using Game.Player.Mail;
using Game.Player.Mall;
using Game.Player.Role;
using Game.Player.Trigger;
using Game.Res.Atlas;
using Game.Utility;
using MovementEffects;
using TitanUtil;
using UbiCustomEvent;
using UnityEngine;

namespace Game.Common
{
	public static class CommonUtil
	{
		private const string _WEB_CB_CLOSE_LAUNCHER = "CloseLauncher";

		private const string _WEB_CB_REDIRECT_TO_ERROR_PAGE = "RedirectToErrorPage";

		public static string ParseLoginTimeToHour(long timestamp)
		{
			long num = (long)(EpochTime.Current - (double)timestamp);
			long num2 = num / 3600;
			Log.Debug("timespan = " + num2 + " / lasttime = " + timestamp);
			if (num2 > 0)
			{
				return num2.ToString();
			}
			return "1";
		}

		public static void DisplayRewardNotifier(int rewardNotifierType, int order = 1)
		{
			GlobalCarouselHandler globalComponent = BR.GGameRuntime.GetGlobalComponent<GlobalCarouselHandler>();
			globalComponent.AddCommand(1, order, rewardNotifierType);
		}

		public static void AddMarquee(string txt, int order = 1, int repeat = 0)
		{
			GlobalCarouselHandler globalComponent = BR.GGameRuntime.GetGlobalComponent<GlobalCarouselHandler>();
			globalComponent.AddCommand(2, order, txt, repeat);
		}

		public static void AddShowOff(string playerName, int showOffID, int order = 1, int repeat = 0, int[] intArgs = null)
		{
			GlobalCarouselHandler globalComponent = BR.GGameRuntime.GetGlobalComponent<GlobalCarouselHandler>();
			globalComponent.AddCommand(3, order, playerName, showOffID, repeat, intArgs);
		}

		public static string GetCurrencyTextString(Game.Player.Currency.CurrencyType type)
		{
			int textId;
			switch (type)
			{
			case Game.Player.Currency.CurrencyType.Cash:
				textId = 1000;
				break;
			case Game.Player.Currency.CurrencyType.Mira:
				textId = 1001;
				break;
			case Game.Player.Currency.CurrencyType.SepithEarth:
				textId = 1002;
				break;
			case Game.Player.Currency.CurrencyType.SepithFire:
				textId = 1003;
				break;
			case Game.Player.Currency.CurrencyType.SepithMirage:
				textId = 1008;
				break;
			case Game.Player.Currency.CurrencyType.SepithSpace:
				textId = 1007;
				break;
			case Game.Player.Currency.CurrencyType.SepithTime:
				textId = 1006;
				break;
			case Game.Player.Currency.CurrencyType.SepithWater:
				textId = 1004;
				break;
			case Game.Player.Currency.CurrencyType.SepithWind:
				textId = 1005;
				break;
			case Game.Player.Currency.CurrencyType.Friendship:
				textId = 1009;
				break;
			case Game.Player.Currency.CurrencyType.GuildPoints:
				textId = 1381;
				break;
			case Game.Player.Currency.CurrencyType.ColosseumPoints:
				textId = 1384;
				break;
			default:
				textId = 0;
				break;
			}
			return GetText(textId);
		}

		public static string GetEnergyTextString(EnergyType type)
		{
			int textId = ((type == EnergyType.EventAP) ? 1171 : 0);
			return GetText(textId);
		}

		public static string GetText(int textId)
		{
			if (RTDesignUtil.TextForm == null)
			{
				if (BR.GDeveLog)
				{
					Debug.Log("TDesignUtil.TextForm is null");
				}
				return null;
			}
			return RTDesignUtil.TextForm.GetText(textId);
		}

		public static void LaunchMall(MallPageType mallPage = MallPageType.BC, bool bIsDupOpen = false, int mallID = 0)
		{
			if (!RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("PlayerMall"))
			{
				BR.GSceneMgr.ShowConfirmMsg(250, (Action<UnitSettingOption[]>)null, (UnitSettingOption[])null);
				return;
			}
			if (mallID != 0)
			{
				mallPage = SingletonBase<PlayerMall>.Instance.MallData.GetGoodsageType(mallID);
				if (mallPage == MallPageType.NONE)
				{
					mallPage = MallPageType.BC;
				}
			}
			if (mallPage == MallPageType.MIRA || MarsSDKEnabled())
			{
			}
			ResCbAcquire<PanelRes> cb = null;
			if (bIsDupOpen)
			{
				cb = onReLaunchMall;
			}
			string empty = string.Empty;
			empty = ((mallPage >= MallPageType.CARD) ? "panel_special_offer" : "panel_mall");
			if (mallID != 0)
			{
				object[] args = new object[1] { mallID };
				BR.GCorePanelMgr.LaunchPanel(empty, PanelAnchor.Center, cb, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, args);
			}
			else
			{
				object[] args2 = new object[1] { mallPage };
				BR.GCorePanelMgr.LaunchPanel(empty, PanelAnchor.Center, cb, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, args2);
			}
		}

		public static void LaunchRole(UIRolePageType RolePage = UIRolePageType.Menu, ResCbAcquire<PanelRes> cb = null)
		{
			object[] args = new object[1] { RolePage };
			BR.GCorePanelMgr.LaunchPanel("panel_role", PanelAnchor.Center, cb, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, args);
		}

		private static void onReLaunchMall(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			PanelMall panel = BR.GCorePanelMgr.GetPanel<PanelMall>();
			if ((bool)panel)
			{
				panel.OnActSetCommonObj();
			}
		}

		public static void OpenUrl(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				Log.Warn("Empty URL to redirect to");
				return;
			}
			Log.Info("Redirect to URL '{0}'", url);
		}

		public static void ShowRedirectMsg(string url)
		{
			Action<UnitSettingOption[]> confirmCb = delegate
			{
				OpenUrl(url);
			};
			BR.GSceneMgr.ShowConfirmCacelMsg(157, confirmCb, null);
		}

		public static void ShowPrepayMsg(Action confirmCb, Action cancelCb)
		{
			Action<UnitSettingOption[]> confirmCb2 = delegate
			{
				LaunchMall();
				confirmCb.SafeInvoke();
			};
			Action<UnitSettingOption[]> cancelCb2 = delegate
			{
				cancelCb.SafeInvoke();
			};
			BR.GSceneMgr.ShowConfirmCacelMsg(50, 51, 52, confirmCb2, cancelCb2);
		}

		public static void ShowApNotEnoughMsg()
		{
			SingletonBase<PlayerTrigger>.Instance.SendTriggerCmd(501);
		}

		public static void ShowApPanel()
		{
			PanelUtil.LaunchPanel("panel_aprecharge", PanelAnchor.Center, null, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		public static void ShowSharedRole(string sharedRoleJson)
		{
			RoleData item = SingletonBase<PlayerRole>.Instance.CreateDummyRoleByShareInfoJson(sharedRoleJson);
			List<RoleData> roleList = new List<RoleData> { item };
			PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, delegate
			{
				PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
				panel.SetRoleList(roleList, 0, DisplayType.Player);
			});
		}

		public static void SetRoleBehaviorSprite(UISprite sprite, BehaviorInfo behaviorInfo)
		{
			if (sprite == null)
			{
				Log.Warn("sprite is null");
				return;
			}
			sprite.enabled = true;
			switch (behaviorInfo.Id)
			{
			case RoleBehavior.Expedition:
				if (behaviorInfo.IsReal)
				{
					AtlasUtil.LoadAtlas(262, sprite);
				}
				else
				{
					AtlasUtil.LoadAtlas(267, sprite);
				}
				break;
			case RoleBehavior.IdleCabin:
				if (behaviorInfo.IsReal)
				{
					AtlasUtil.LoadAtlas(265, sprite);
				}
				else
				{
					AtlasUtil.LoadAtlas(270, sprite);
				}
				break;
			case RoleBehavior.Production:
				if (behaviorInfo.IsReal)
				{
					AtlasUtil.LoadAtlas(266, sprite);
				}
				else
				{
					AtlasUtil.LoadAtlas(271, sprite);
				}
				break;
			case RoleBehavior.TeamStarter:
				if (behaviorInfo.IsReal)
				{
					AtlasUtil.LoadAtlas(263, sprite);
				}
				else
				{
					AtlasUtil.LoadAtlas(268, sprite);
				}
				break;
			case RoleBehavior.TeamSubstitute:
				if (behaviorInfo.IsReal)
				{
					AtlasUtil.LoadAtlas(264, sprite);
				}
				else
				{
					AtlasUtil.LoadAtlas(269, sprite);
				}
				break;
			case RoleBehavior.None:
				AtlasUtil.LoadAtlas(261, sprite);
				break;
			default:
				sprite.enabled = false;
				break;
			}
		}

		public static void SetElementSprite(UISprite sprite, ElementType element)
		{
			if (!(sprite == null))
			{
				sprite.enabled = true;
				switch (element)
				{
				case ElementType.Void:
					AtlasUtil.LoadAtlas(308, sprite);
					return;
				case ElementType.Earth:
					AtlasUtil.LoadAtlas(301, sprite);
					return;
				case ElementType.Water:
					AtlasUtil.LoadAtlas(302, sprite);
					return;
				case ElementType.Fire:
					AtlasUtil.LoadAtlas(303, sprite);
					return;
				case ElementType.Wind:
					AtlasUtil.LoadAtlas(304, sprite);
					return;
				case ElementType.Time:
					AtlasUtil.LoadAtlas(305, sprite);
					return;
				case ElementType.Space:
					AtlasUtil.LoadAtlas(306, sprite);
					return;
				case ElementType.Mirage:
					AtlasUtil.LoadAtlas(307, sprite);
					return;
				}
				sprite.enabled = false;
				Log.Warn("Invalid element {0}", element);
			}
		}

		public static void SetAvatarAdvancingMaterialSprite(UISprite sprite, bool isMaterial)
		{
			if (!(sprite == null))
			{
				if (isMaterial)
				{
					sprite.enabled = true;
				}
				else
				{
					sprite.enabled = false;
				}
			}
		}

		public static void SetAvatarBonusBack(UISprite sprite, int bonusRank)
		{
			if (!(sprite == null))
			{
				sprite.enabled = true;
				switch (bonusRank)
				{
				case 0:
					sprite.enabled = false;
					return;
				case 1:
					AtlasUtil.LoadAtlas(200010001, sprite);
					return;
				case 2:
					AtlasUtil.LoadAtlas(200010002, sprite);
					return;
				case 3:
					AtlasUtil.LoadAtlas(200010003, sprite);
					return;
				case 4:
					AtlasUtil.LoadAtlas(200010004, sprite);
					return;
				case 5:
					AtlasUtil.LoadAtlas(200010005, sprite);
					return;
				}
				sprite.enabled = false;
				Log.Warn("Invalid AvatarBonusBack {0}", bonusRank);
			}
		}

		public static string GetRoleClassTextString(ClassType type)
		{
			int textId = 0;
			switch (type)
			{
			case ClassType.DefencePhysical:
				textId = 9511;
				break;
			case ClassType.AttackPhysical:
				textId = 9512;
				break;
			case ClassType.SupportPhysical:
				textId = 9513;
				break;
			case ClassType.DefenceMagical:
				textId = 9516;
				break;
			case ClassType.AttackMagical:
				textId = 9517;
				break;
			case ClassType.SupportMagical:
				textId = 9518;
				break;
			default:
				Log.Warn("Invalid role class {0}", type);
				break;
			}
			return GetText(textId);
		}

		public static void SetRankSprite(UISprite sprite, RoleRank rank)
		{
			if (!(sprite == null))
			{
				sprite.enabled = true;
				switch (rank)
				{
				case RoleRank.N:
					sprite.spriteName = "ui_common_icon_raity_n";
					return;
				case RoleRank.R:
					sprite.spriteName = "ui_common_icon_raity_r";
					return;
				case RoleRank.SR:
					sprite.spriteName = "ui_common_icon_raity_sr";
					return;
				case RoleRank.SSR:
					sprite.spriteName = "ui_common_icon_raity_ssr";
					return;
				case RoleRank.LE:
					sprite.spriteName = "ui_common_icon_rarity_le";
					return;
				}
				sprite.enabled = false;
				Log.Warn("Invalid rank {0}", rank);
			}
		}

		public static string PFullName(string name, int otype, string oid)
		{
			string result = name;
			if (SingletonBase<PlayerGeneral>.Instance.Ptype == 32 && otype == 32)
			{
				result = $"{name}({oid})";
			}
			return result;
		}

		public static string PName(int otype, string oid)
		{
			string result = string.Empty;
			if (SingletonBase<PlayerGeneral>.Instance.Ptype == 32 && otype == 32)
			{
				result = $"{oid}";
			}
			return result;
		}

		public static string GetRelatioLevelName(int level)
		{
			string result = string.Empty;
			switch (level)
			{
			case 1:
				result = GetText(1162);
				break;
			case 2:
				result = GetText(1163);
				break;
			case 3:
				result = GetText(1164);
				break;
			case 4:
				result = GetText(1165);
				break;
			default:
				Log.Error("Unexpected relation level {0}", level);
				break;
			}
			return result;
		}

		public static bool BiliSDKEnabled()
		{
#if STARTRACK_NOSDK
			// The Bili SDK endpoints died in 2020; the manual account/password panel is the only
			// login path that reaches our gate (same effect as the old IL retfalse patch).
			return false;
#else
			ConfigSdk config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigSdk>();
			return GameSdkTypeUtil.IsUsingBili(config.GameSdkType);
#endif
		}

		public static bool MarsSDKEnabled()
		{
			ConfigSdk config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigSdk>();
			return GameSdkTypeUtil.IsUsingMars(config.GameSdkType);
		}

		public static bool MarsOfficialEnabled()
		{
			ConfigSdk config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigSdk>();
			return GameSdkTypeUtil.IsUsingMarsOfficial(config.GameSdkType);
		}

		public static bool IsUseWiFi()
		{
			return Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork;
		}

		public static bool IsUse4G()
		{
			return Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork;
		}

		public static int GetMobileOSType()
		{
			return 1;
		}

		public static string GetPlatformText()
		{
			return "Android";
		}

		public static string AreaName(int areaID)
		{
			if (areaID >= 0 && areaID < 99)
			{
				return RTDesignUtil.TextForm.GetText(200010501 + areaID);
			}
			Debug.LogError("areaID 錯誤!!");
			return string.Empty;
		}

		public static string Gender(int genderID)
		{
			if (genderID >= 0 && genderID < 3)
			{
				return RTDesignUtil.TextForm.GetText(987 + genderID);
			}
			Debug.LogError("genderID 錯誤!!");
			return string.Empty;
		}

		public static List<Mail> UnreadTargetMails(string keyWords)
		{
			List<Mail> list = new List<Mail>();
			string empty = string.Empty;
			for (int i = 0; i < SingletonBase<PlayerMail>.Instance.MailList.Count; i++)
			{
				R_DesignMailRow row = RTDesignUtil.MailForm.GetRow(SingletonBase<PlayerMail>.Instance.MailList[i].formatId);
				empty = ((!RTDesignUtil.TextForm.HasRow(row.Subject)) ? string.Empty : RTDesignUtil.TextForm.GetRow(row.Subject).Text);
				if (!SingletonBase<PlayerMail>.Instance.MailList[i].read && empty.Contains(keyWords))
				{
					list.Add(SingletonBase<PlayerMail>.Instance.MailList[i]);
				}
			}
			return list;
		}

		public static List<Mail> UnreadTargetMails(int keyID)
		{
			List<Mail> list = new List<Mail>();
			for (int i = 0; i < SingletonBase<PlayerMail>.Instance.MailList.Count; i++)
			{
				if (!SingletonBase<PlayerMail>.Instance.MailList[i].read && SingletonBase<PlayerMail>.Instance.MailList[i].formatId == keyID)
				{
					list.Add(SingletonBase<PlayerMail>.Instance.MailList[i]);
				}
			}
			return list;
		}

		public static void ReadTargetMails(List<Mail> mailList)
		{
			for (int i = 0; i < mailList.Count; i++)
			{
				if (!mailList[i].read && (!mailList[i].hasAttachment || !SingletonBase<PlayerBackpack>.Instance.CheckAnyBackpackFull()) && (!mailList[i].hasAttachment || !SingletonBase<PlayerRole>.Instance.IsRoleOverflow(showMsg: true)) && (mailList[i].Type == 1 || mailList[i].Type == 3))
				{
					Timing.RunCoroutine(ReadMail(mailList[i].uid));
				}
			}
		}

		public static IEnumerator<float> ReadMail(string uid)
		{
			SingletonBase<PlayerMail>.Instance.SendReceiveReq(uid);
			yield return Timing.WaitForSeconds(1f);
		}

		public static void SetNGUIListinerClick(Component cComp, UIEventListener.VoidDelegate deleCallBack, bool bAdd = false)
		{
			string text = null;
			UIEventListener uIEventListener = null;
			if (!cComp)
			{
				text = "Component不存在";
			}
			else if (!cComp.gameObject)
			{
				text = "Comp.gameObject不存在";
			}
			else
			{
				uIEventListener = UIEventListener.Get(cComp.gameObject);
			}
			if (!uIEventListener)
			{
				text = "無法取得UIEventListener";
			}
			if (string.IsNullOrEmpty(text))
			{
				if (bAdd)
				{
					UIEventListener uIEventListener2 = uIEventListener;
					uIEventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener2.onClick, deleCallBack);
				}
				else
				{
					uIEventListener.onClick = deleCallBack;
				}
			}
			else if (GameRuntime.IsDevelopmentMode)
			{
				Debug.LogWarning("設定UIEventListener發生錯誤: 異常原因=" + text + GlobalFunc.GetTraceMethodName());
			}
		}

		public static void ShowCostMsg(int costID, int costSysMsgID, int notEnoughSysMsgID, Action<UnitSettingOption[]> confirmCb, params string[] args)
		{
			string text = string.Empty;
			Dictionary<Game.Player.Currency.CurrencyType, int> costCurrencyList = SingletonBase<CostHandler>.Instance.GetCostCurrencyList(costID);
			using (Dictionary<Game.Player.Currency.CurrencyType, int>.Enumerator enumerator = costCurrencyList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Game.Player.Currency.CurrencyType key = enumerator.Current.Key;
					int value = enumerator.Current.Value;
					if (value != 0)
					{
						text = ((!(text == string.Empty)) ? $"{text}、{GetCurrencyTextString(key)}x{value}" : $"{GetCurrencyTextString(key)}x{value}");
					}
				}
			}
			Dictionary<int, int> costItems = SingletonBase<CostHandler>.Instance.GetCostItems(costID);
			using (Dictionary<int, int>.Enumerator enumerator2 = costItems.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					int key2 = enumerator2.Current.Key;
					int value2 = enumerator2.Current.Value;
					ItemStruct itemStruct = RTDesignUtil.ItemForm.GetItemStruct(key2, bClone: false);
					text = ((!(text == string.Empty)) ? $"{text}、{itemStruct.ItemName}x{value2}" : $"{itemStruct.ItemName}x{value2}");
				}
			}
			List<string> list = new List<string>();
			list.Add(text);
			if (SingletonBase<CostHandler>.Instance.IsResourceEnough(costID))
			{
				list.AddRange(args);
				SingletonBase<SceneManager>.Instance.ShowConfirmCacelMsg(costSysMsgID, confirmCb, null, UnitSettingOption.TextFormatParam(list.ToArray()));
			}
			else
			{
				SingletonBase<SceneManager>.Instance.ShowConfirmMsg(notEnoughSysMsgID, null, UnitSettingOption.TextFormatParam(list.ToArray()));
			}
		}

		public static List<int> ConvertStringToIntList(string str, char separator = ',')
		{
			string[] array = str.Split(separator);
			List<int> list = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(int.Parse(array[i]));
			}
			return list;
		}

		public static List<string> ConvertStringToStringList(string str, char separator = ',')
		{
			string[] array = str.Split(separator);
			List<string> list = new List<string>();
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(array[i]);
			}
			return list;
		}

		public static T GetDicObjectValue<T>(Dictionary<int, T> dic, int keyNum) where T : new()
		{
			return dic.ContainsKey(keyNum) ? dic[keyNum] : (dic[keyNum] = new T());
		}

		public static string GetAttrDescription(RoleAttribute roleAttribute, int attrValue)
		{
			string arg = "+";
			string text = "%";
			if (attrValue < 0)
			{
				arg = string.Empty;
			}
			switch (roleAttribute)
			{
			case RoleAttribute.HitExtraRate:
			case RoleAttribute.MissExtraRate:
			case RoleAttribute.Critical:
			case RoleAttribute.CriticalExtraRate:
			case RoleAttribute.ExpExtraRate:
			case RoleAttribute.TotalDamageRate:
			case RoleAttribute.FinalAtkReduceRate:
			case RoleAttribute.EarthEpCostRate:
			case RoleAttribute.WaterEpCostRate:
			case RoleAttribute.FireEpCostRate:
			case RoleAttribute.WindEpCostRate:
			case RoleAttribute.TimeEpCostRate:
			case RoleAttribute.SpaceEpCostRate:
			case RoleAttribute.MirageEpCostRate:
			case RoleAttribute.CpCostRate:
				text = "%";
				break;
			default:
				text = string.Empty;
				break;
			}
			return $"{arg}{attrValue}{text}";
		}

		public static long GetInt64HashCode(string strText)
		{
			long result = 0L;
			if (!string.IsNullOrEmpty(strText))
			{
				byte[] bytes = Encoding.Unicode.GetBytes(strText);
				SHA256 sHA = new SHA256CryptoServiceProvider();
				byte[] value = sHA.ComputeHash(bytes);
				long num = BitConverter.ToInt64(value, 0);
				long num2 = BitConverter.ToInt64(value, 8);
				long num3 = BitConverter.ToInt64(value, 24);
				result = num ^ num2 ^ num3;
			}
			return result;
		}

		public static string SpliteAndCombine(string word)
		{
			string[] separator = new string[1] { "-" };
			string[] array = word.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			string text = string.Empty;
			for (int i = 0; i < array.Length; i++)
			{
				text += array[i];
			}
			return text;
		}

		public static List<string> GetAllFilePathFromPath(string strFrom, string[] aryIgnoreTopDirs)
		{
			List<string> list = new List<string>();
			List<string> list2 = null;
			if (!Directory.Exists(strFrom))
			{
				Debug.Log("來源資料夾不存在: " + strFrom);
				return list;
			}
			if (aryIgnoreTopDirs != null && aryIgnoreTopDirs.Length > 0)
			{
				list2 = new List<string>(aryIgnoreTopDirs);
			}
			string[] files = Directory.GetFiles(strFrom, "*.*", SearchOption.TopDirectoryOnly);
			if (files != null && files.Length > 0)
			{
				list.AddRange(files);
			}
			files = Directory.GetDirectories(strFrom, "*", SearchOption.TopDirectoryOnly);
			if (files != null && files.Length > 0)
			{
				string text = null;
				string[] array = null;
				for (int i = 0; i < files.Length; i++)
				{
					text = files[i];
					if (list2 != null)
					{
						bool flag = false;
						for (int j = 0; j < list2.Count; j++)
						{
							if (text.EndsWith(list2[j]))
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							continue;
						}
					}
					array = Directory.GetFiles(text, "*.*", SearchOption.AllDirectories);
					if (array != null && array.Length > 0)
					{
						list.AddRange(array);
					}
				}
			}
			return list;
		}

		public static int CopyFiles(string from, string to, bool ignoreMeta = true, bool debug = true, string[] aryIgnoreTopDirs = null)
		{
			List<string> allFilePathFromPath = GetAllFilePathFromPath(from, aryIgnoreTopDirs);
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			int num = 0;
			for (int i = 0; i < allFilePathFromPath.Count; i++)
			{
				empty3 = allFilePathFromPath[i];
				if (ignoreMeta && empty3.EndsWith("meta"))
				{
					continue;
				}
				empty = empty3.Replace(from, to);
				empty2 = Path.GetDirectoryName(empty);
				if (!Directory.Exists(empty2))
				{
					Directory.CreateDirectory(empty2);
				}
				DateTime lastWriteTime = File.GetLastWriteTime(empty3);
				DateTime lastWriteTime2 = File.GetLastWriteTime(empty);
				if (lastWriteTime.CompareTo(lastWriteTime2) != 0)
				{
					num++;
					File.Copy(empty3, empty, overwrite: true);
					if (debug)
					{
						Debug.Log("file '" + empty3 + "' has been copied to '" + empty + "'");
					}
				}
			}
			return num;
		}

		public static void DeleteAllFiles(string path)
		{
			string[] directories = Directory.GetDirectories(path, "*", SearchOption.TopDirectoryOnly);
			string[] files = Directory.GetFiles(path, "*", SearchOption.TopDirectoryOnly);
			for (int i = 0; i < directories.Length; i++)
			{
				Directory.Delete(directories[i], recursive: true);
			}
			for (int j = 0; j < files.Length; j++)
			{
				File.Delete(files[j]);
			}
		}

		public static bool ReplaceEnumKeyDictionary<T1, T2>(IEqualityComparer<T1> comparer, ref Dictionary<T1, T2> sourceAndReturn)
		{
			if (comparer == null)
			{
				return false;
			}
			if (sourceAndReturn == null)
			{
				return false;
			}
			Dictionary<T1, T2> dictionary = new Dictionary<T1, T2>(comparer);
			if (sourceAndReturn.Count > 0)
			{
				using (Dictionary<T1, T2>.Enumerator enumerator = sourceAndReturn.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						dictionary[enumerator.Current.Key] = enumerator.Current.Value;
					}
				}
			}
			sourceAndReturn = dictionary;
			return true;
		}

		public static int[] SkillRowToElementsNeed(R_DesignSkillRow rRow)
		{
			return new int[7] { rRow.EarthNeed, rRow.WaterNeed, rRow.FireNeed, rRow.WindNeed, rRow.TimeNeed, rRow.SpaceNeed, rRow.MirageNeed };
		}

		public static Dictionary<int, int> SkillRowToElementsNeedMap(R_DesignSkillRow rRow)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>(7);
			dictionary.Add(1, rRow.EarthNeed);
			dictionary.Add(2, rRow.WaterNeed);
			dictionary.Add(3, rRow.FireNeed);
			dictionary.Add(4, rRow.WindNeed);
			dictionary.Add(5, rRow.TimeNeed);
			dictionary.Add(6, rRow.SpaceNeed);
			dictionary.Add(7, rRow.MirageNeed);
			return dictionary;
		}

		public static void ConnectWithoutReturnInit(int msgId = 12)
		{
			LoginUtil.ReLogin(msgId);
		}

		public static void ShowErrorMsgAndReturnInit(int msgId = 12)
		{
			ShowErrorMsgAndReturnInit(msgId, (UnitSettingOption[])null);
		}

		public static void ShowErrorMsgAndReturnInit(int msgId, params UnitSettingOption[] contentArgs)
		{
			Action<UnitSettingOption[]> errorHandler = GetErrorHandler();
			BR.GSceneMgr.ShowConfirmMsg(msgId, errorHandler, contentArgs);
		}

		public static void ShowErrorMsgAndReturnInit(string msg)
		{
			ShowErrorMsgAndReturnInit(msg, (UnitSettingOption[])null);
		}

		public static void ShowErrorMsgAndReturnInit(string msg, params UnitSettingOption[] contentArgs)
		{
			Action<UnitSettingOption[]> errorHandler = GetErrorHandler();
			BR.GSceneMgr.ShowConfirmMsg(msg, errorHandler, contentArgs);
		}

		public static void RestartGame(params UnitSettingOption[] options)
		{
			SingletonBase<PlayerAcc>.Instance.ResetLoginData();
			SingletonBase<BSCallbackListerner>.Instance.Reset();
			BR.GPanelMgr.UnRegPureNeedShow("ReLogin");
			BR.GSceneMgr.SwitchScene("final", showLoading: false);
		}

		private static Action<UnitSettingOption[]> GetErrorHandler()
		{
			Action<UnitSettingOption[]> action = RestartGame;
			if (GameStartInfo.StartFromWeb)
			{
				if (GameStartInfo.StartFromLauncher)
				{
					return CloseWebLauncher;
				}
				return RedirectToErrorWebPage;
			}
			return RestartGame;
		}

		private static void CloseWebLauncher(params UnitSettingOption[] options)
		{
			Application.ExternalCall("CloseLauncher");
		}

		private static void RedirectToErrorWebPage(params UnitSettingOption[] options)
		{
			Application.ExternalCall("RedirectToErrorPage");
		}

		private static void RestartUbiLauncher(params UnitSettingOption[] options)
		{
			UbiCustomEventInvoke.Restart();
		}
	}
}
