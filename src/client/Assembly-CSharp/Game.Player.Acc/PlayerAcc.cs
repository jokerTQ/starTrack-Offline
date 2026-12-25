using System.Collections.Generic;
using BiliSdk;
using Defines;
using Game.BiliSdk;
using Game.Common;
using Game.Conf;
using Game.Core.Async;
using Game.Core.Common;
using Game.Player.Currency;
using Game.Player.General;
using Game.Player.Level;

namespace Game.Player.Acc
{
	public sealed class PlayerAcc : SingletonBase<PlayerAcc>
	{
		private readonly string AUID_KEY = "PlayerAccAuid";

		private bool _dirty;

		private GameSdkType _sdkType = GameSdkType.Bili;

		private List<int> AchieveLevel = new List<int> { 5, 10, 15, 20, 25, 30, 35, 40, 45, 50 };

		public GameSdkType GameSdkType
		{
			get
			{
				if (!_dirty)
				{
					GameInterface gameInterface = PlatformGame.game();
					_sdkType = gameInterface.GameSdkType;
					_dirty = true;
				}
				return _sdkType;
			}
		}

		public string Acc { get; set; }

		public bool Concurrent { get; set; }

		public BiliLoginData BiliLoginData { get; set; }

		public bool AccCreateDone { get; set; }

		public string Token { get; set; }

		public bool Relogin { get; set; }

		public bool SwitchUser { get; set; }

		private void Awake()
		{
			if (CommonUtil.BiliSDKEnabled() && GameSdkType == GameSdkType.BiliUO)
			{
				SingletonBase<PlayerLevel>.Instance.Event.AddNotExistListener(2, OnLevelUpdatedEventBiliUo);
			}
			else if (CommonUtil.MarsSDKEnabled())
			{
				SingletonBase<PlayerLevel>.Instance.Event.AddNotExistListener(2, OnLevelUpdatedEventUjMars);
			}
		}

		public void OnLevelUpdatedEventBiliUo(LevelEvent e)
		{
			LevelUpdatedEventArgs levelUpdatedEventArgs = (LevelUpdatedEventArgs)e.EventArgs;
			if (levelUpdatedEventArgs.NewLevel.Type == LevelType.Player && levelUpdatedEventArgs.NewLevel.Lv > levelUpdatedEventArgs.OldLevel.Lv)
			{
				string uid = BR.GPlayerAcc.BiliLoginData.uid;
				int lv = levelUpdatedEventArgs.NewLevel.Lv;
				long int64HashCode = CommonUtil.GetInt64HashCode(CommonUtil.SpliteAndCombine(SingletonBase<PlayerGeneral>.Instance.Uid));
				int balance = (int)SingletonBase<PlayerCurrency>.Instance.Balance(CurrencyType.Cash);
				int roleLevelUpTime = levelUpdatedEventArgs.RoleLevelUpTime;
				int firstLoginTime = SingletonBase<PlayerGeneral>.Instance.FirstLoginTime;
				BiliApis.LevelUp(int64HashCode, uid, lv, balance, firstLoginTime, roleLevelUpTime);
			}
		}

		public void OnLevelUpdatedEventUjMars(LevelEvent e)
		{
			LevelUpdatedEventArgs levelUpdatedEventArgs = (LevelUpdatedEventArgs)e.EventArgs;
			if (levelUpdatedEventArgs.NewLevel.Type != LevelType.Player || levelUpdatedEventArgs.NewLevel.Lv <= levelUpdatedEventArgs.OldLevel.Lv)
			{
				return;
			}
			int lv = levelUpdatedEventArgs.NewLevel.Lv;
			if (AchieveLevel.Contains(lv))
			{
				if (BR.Edition == E_Edition.ZHTW)
				{
					FacebooksdkLogEvent.AchievedLevel(lv);
					GoogleAdsLogEvent.instance.LevelUp(lv);
				}
				else if (BR.Edition == E_Edition.JAPAN)
				{
					AppsFlyerLogEvent.AchievedLevel(lv);
				}
			}
		}

		public void ResetLoginData()
		{
			BiliLoginData = null;
			Acc = null;
			Token = null;
			Concurrent = false;
		}

		public AskTokenVerifyRequest AskLoginToken()
		{
			AskTokenVerifyRequest askTokenVerifyRequest = SingletonBase<AsyncOpManager>.Instance.CreateManagedAsyncOp<AskTokenVerifyRequest>(0f, new object[0]);
			if (askTokenVerifyRequest.Error == null)
			{
				if (GameSdkType == GameSdkType.Bili || GameSdkTypeUtil.IsIos(GameSdkType) || GameSdkType == GameSdkType.ShareJoy)
				{
					askTokenVerifyRequest.Execute(SingletonBase<PlayerAcc>.Instance.BiliLoginData.accessToken, SingletonBase<PlayerAcc>.Instance.BiliLoginData.uid, (int)GameSdkType);
				}
				else if (GameSdkType == GameSdkType.BiliUO)
				{
					askTokenVerifyRequest.Execute(SingletonBase<PlayerAcc>.Instance.BiliLoginData.channelToken, SingletonBase<PlayerAcc>.Instance.BiliLoginData.sessionid, SingletonBase<PlayerAcc>.Instance.BiliLoginData.uid);
				}
			}
			return askTokenVerifyRequest;
		}

		public AskTokenVerifyRequest AskLoginTokenWithArgs(params object[] args)
		{
			AskTokenVerifyRequest askTokenVerifyRequest = SingletonBase<AsyncOpManager>.Instance.CreateManagedAsyncOp<AskTokenVerifyRequest>(0f, new object[0]);
			if (askTokenVerifyRequest.Error == null)
			{
				askTokenVerifyRequest.Execute(args);
			}
			return askTokenVerifyRequest;
		}

		public GenerateOrderInfoRequest GenerateOrderInfo(string acc, string money, string goodID)
		{
			GenerateOrderInfoRequest generateOrderInfoRequest = SingletonBase<AsyncOpManager>.Instance.CreateManagedAsyncOp<GenerateOrderInfoRequest>(0f, new object[0]);
			if (generateOrderInfoRequest.Error == null)
			{
				generateOrderInfoRequest.Execute(money, goodID, (int)GameSdkType, acc, BiliApis.GetSdkVersionName());
			}
			return generateOrderInfoRequest;
		}

		public AskMarsOrderListRequest GetMarsOrderList(ConfigWebApis.WebApiID webID, int sdkType, string acc)
		{
			AskMarsOrderListRequest askMarsOrderListRequest = SingletonBase<AsyncOpManager>.Instance.CreateManagedAsyncOp<AskMarsOrderListRequest>(0f, new object[0]);
			if (askMarsOrderListRequest.Error == null)
			{
				askMarsOrderListRequest.Execute(webID, sdkType, acc);
			}
			return askMarsOrderListRequest;
		}
	}
}
