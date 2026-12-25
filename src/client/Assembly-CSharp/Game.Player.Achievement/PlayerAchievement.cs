using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Player;
using Game.Player.Session;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Achievement
{
	public sealed class PlayerAchievement : PlayerBase<PlayerAchievement>
	{
		private class AchievementRpcRequestCmdComparer : IEqualityComparer<AchievementRpcRequestCmd>
		{
			private static AchievementRpcRequestCmdComparer _inst;

			internal static AchievementRpcRequestCmdComparer CommInst
			{
				get
				{
					if (_inst == null)
					{
						_inst = new AchievementRpcRequestCmdComparer();
					}
					return _inst;
				}
			}

			public bool Equals(AchievementRpcRequestCmd x, AchievementRpcRequestCmd y)
			{
				return x == y;
			}

			public int GetHashCode(AchievementRpcRequestCmd x)
			{
				return (int)x;
			}
		}

		private AchievementModel _model = new AchievementModel();

		private Dictionary<AchievementRpcRequestCmd, bool> _cmdSendFlag;

		public static int CanShareTime;

		public static int SharableTimeLimit = 30;

		private float _mfLastPollMoreTime;

		private AchievementRpcReq _mOpMoreReq;

		public bool IsReady => _model.IsReady;

		public Dictionary<int, int> RoleCreateInfo { get; private set; }

		public EventDispatcher<AchievementEvent> Event { get; private set; }

		public PlayerAchievement()
		{
			Event = new EventDispatcher<AchievementEvent>();
		}

		public static int CurrentTime()
		{
			DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			return (int)(DateTime.UtcNow - dateTime).TotalSeconds;
		}

		private void Awake()
		{
			Event = new EventDispatcher<AchievementEvent>();
			SingletonBase<PlayerSession>.Instance.Event.AddNotExistListener(2, OnSessionLoggedInEvent);
			SetRpcCmdSendFlag();
		}

		private void OnDestroy()
		{
			BR.UnRegProxyUpdate(UpdatePollMore);
		}

		public int GetPoint()
		{
			return _model.GetPoint();
		}

		public bool HasNormalUnrewarded()
		{
			return _model.HasNormalUnrewarded();
		}

		public bool HasAnyTutorialProceeding()
		{
			return _model.HasAnyTutorialProceeding();
		}

		public bool IsAchieved(int achvID)
		{
			return _model.IsAchieved(achvID);
		}

		public Achievement GetAchievement(int achvID)
		{
			return _model.GetAchievement(achvID);
		}

		public AchievementResult GetNextResult()
		{
			return _model.GetNextResult();
		}

		public List<Achievement> GetParentAchievmentListByTab(int tabID)
		{
			return _model.GetParentAchievmentListByTab(tabID);
		}

		public bool HasExpiration(int type)
		{
			return _model.HasExpiration(type);
		}

		public AchievementExpiration GetExpiration(int type)
		{
			return _model.GetExpiration(type);
		}

		public Dictionary<int, int> GetRoleExchangeData()
		{
			return _model.GetRoleExchangeData();
		}

		public bool CheckShareCoolTime()
		{
			return CurrentTime() >= CanShareTime;
		}

		private void UpdatePollMore()
		{
			if (!(Time.time < _mfLastPollMoreTime))
			{
				_mfLastPollMoreTime = Time.time + 5f;
				if (!_cmdSendFlag[AchievementRpcRequestCmd.Poll] && (bool)SingletonBase<PlayerSession>.FInstanced && SingletonBase<PlayerSession>.FInstanced.IsSessionEstablished)
				{
					PollMoreResults();
				}
			}
		}

		public void ResetAllSendFlags()
		{
			Array values = Enum.GetValues(typeof(AchievementRpcRequestCmd));
			for (int i = 0; i < values.Length; i++)
			{
				AchievementRpcRequestCmd key = (AchievementRpcRequestCmd)(int)values.GetValue(i);
				if (_cmdSendFlag.ContainsKey(key))
				{
					_cmdSendFlag[key] = false;
				}
			}
		}

		public AchievementRpcReq RequestInitData(float timeout = 0f)
		{
			if (IsRpcCmdSending(AchievementRpcRequestCmd.InitData))
			{
				return null;
			}
			_cmdSendFlag[AchievementRpcRequestCmd.InitData] = true;
			AchievementRpcReq achievementRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<AchievementRpcReq>(timeout, new object[0]);
			if (achievementRpcReq.Error == null)
			{
				achievementRpcReq.Execute(AchievementRpcRequestCmd.InitData, 0);
			}
			_mfLastPollMoreTime = Time.time + 5f;
			BR.RegProxyUpdate(UpdatePollMore);
			return achievementRpcReq;
		}

		public AchievementRpcReq PollMoreResults(float timeout = 10f)
		{
			if (IsRpcCmdSending(AchievementRpcRequestCmd.Poll))
			{
				_cmdSendFlag[AchievementRpcRequestCmd.Poll] = false;
				return null;
			}
			if (_mOpMoreReq != null)
			{
				_mOpMoreReq.Dispose();
				_mOpMoreReq = null;
			}
			_cmdSendFlag[AchievementRpcRequestCmd.Poll] = true;
			_mOpMoreReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<AchievementRpcReq>(timeout, new object[0]);
			if (_mOpMoreReq.Error == null)
			{
				_mOpMoreReq.Execute(AchievementRpcRequestCmd.Poll, 0);
			}
			return _mOpMoreReq;
		}

		public AchievementRpcReq ReceiveReward(int achvID, float timeout = 0f)
		{
			if (IsRpcCmdSending(AchievementRpcRequestCmd.Reward))
			{
				return null;
			}
			_cmdSendFlag[AchievementRpcRequestCmd.Reward] = true;
			AchievementRpcReq achievementRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<AchievementRpcReq>(timeout, new object[0]);
			if (achievementRpcReq.Error == null)
			{
				achievementRpcReq.Execute(AchievementRpcRequestCmd.Reward, achvID);
			}
			return achievementRpcReq;
		}

		public AchievementRpcReq ReceiveAllReward(float timeout = 0f)
		{
			if (IsRpcCmdSending(AchievementRpcRequestCmd.RewardAll))
			{
				return null;
			}
			_cmdSendFlag[AchievementRpcRequestCmd.RewardAll] = true;
			AchievementRpcReq achievementRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<AchievementRpcReq>(timeout, new object[0]);
			if (achievementRpcReq.Error == null)
			{
				achievementRpcReq.Execute(AchievementRpcRequestCmd.RewardAll, 0);
			}
			return achievementRpcReq;
		}

		public AchievementRpcReq RequestRoleExchangeData(float timeout = 0f)
		{
			if (IsRpcCmdSending(AchievementRpcRequestCmd.RoleExchangeData))
			{
				return null;
			}
			_cmdSendFlag[AchievementRpcRequestCmd.RoleExchangeData] = true;
			AchievementRpcReq achievementRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<AchievementRpcReq>(timeout, new object[0]);
			if (achievementRpcReq.Error == null)
			{
				achievementRpcReq.Execute(AchievementRpcRequestCmd.RoleExchangeData, 0);
			}
			return achievementRpcReq;
		}

		public AchievementRpcReq SendSharingNotification(float timeout = 0f)
		{
			if (IsRpcCmdSending(AchievementRpcRequestCmd.Sharing))
			{
				return null;
			}
			_cmdSendFlag[AchievementRpcRequestCmd.Sharing] = true;
			AchievementRpcReq achievementRpcReq = BR.GAsyncOpMgr.CreateManagedAsyncOp<AchievementRpcReq>(timeout, new object[0]);
			if (achievementRpcReq.Error == null)
			{
				achievementRpcReq.Execute(AchievementRpcRequestCmd.Sharing, 0);
			}
			return achievementRpcReq;
		}

		public void OnClientCmdReceived(AchievementRpcReplyCmd cmd, ulong id, uint intArg, string jsonData)
		{
			if (intArg == 0)
			{
				switch (cmd)
				{
				case AchievementRpcReplyCmd.InitData:
					OnJsonInitDataReceived(jsonData);
					if (!_model.IsReady)
					{
						return;
					}
					PollMoreResults();
					break;
				case AchievementRpcReplyCmd.Result:
					OnJsonResultReceived(jsonData);
					PollMoreResults();
					break;
				case AchievementRpcReplyCmd.Empty:
					OnEmptyResultReceived();
					break;
				case AchievementRpcReplyCmd.Reward:
					OnRewardSuccessReceived(jsonData);
					break;
				case AchievementRpcReplyCmd.RewardAll:
					OnAllRewardsReceived(jsonData);
					break;
				case AchievementRpcReplyCmd.RoleExchangeData:
					OnRoleExchangeDataReceived(jsonData);
					break;
				case AchievementRpcReplyCmd.Sharing:
					OnSharingReceived(jsonData);
					break;
				default:
					Log.Warn("unknown rpc cmd {0}", cmd);
					break;
				}
			}
			else
			{
				switch ((AchievementRpcErrno)intArg)
				{
				case AchievementRpcErrno.InitError:
					OnInitDataError();
					break;
				case AchievementRpcErrno.PollError:
					OnPollDataError();
					break;
				case AchievementRpcErrno.RewardError:
					OnRewardError();
					break;
				case AchievementRpcErrno.RewardAllError:
					OnRewardAllError();
					break;
				case AchievementRpcErrno.RoleExchangeError:
					OnRoleExchangeError();
					break;
				case AchievementRpcErrno.SharingError:
					OnSharingError();
					break;
				case AchievementRpcErrno.UnknownRpcCmd:
					OnUnknownRpcCmdReceived((int)cmd);
					break;
				case AchievementRpcErrno.CooldownNotOver:
					OnCooldownNotOverReceived((int)cmd);
					break;
				}
			}
			if (BR.GAsyncOpMgr.HasManagedAsyncOp(id))
			{
				AchievementRpcReq managedAsyncOp = BR.GAsyncOpMgr.GetManagedAsyncOp<AchievementRpcReq>(id);
				managedAsyncOp.Done(AchievementRpcReq.ToAchievementException((AchievementRpcErrno)intArg, cmd));
			}
		}

		private void SetRpcCmdSendFlag()
		{
			_cmdSendFlag = new Dictionary<AchievementRpcRequestCmd, bool>(AchievementRpcRequestCmdComparer.CommInst);
			Array values = Enum.GetValues(typeof(AchievementRpcRequestCmd));
			for (int i = 0; i < values.Length; i++)
			{
				AchievementRpcRequestCmd key = (AchievementRpcRequestCmd)(int)values.GetValue(i);
				_cmdSendFlag.Add(key, value: false);
			}
		}

		private bool IsRpcCmdSending(AchievementRpcRequestCmd cmd)
		{
			if (!_cmdSendFlag.ContainsKey(cmd))
			{
				Log.Warn("Invalid Rpc Request Cmd {0}", cmd);
				return false;
			}
			if (_cmdSendFlag[cmd])
			{
				Log.Warn("Rpc Request Cmd {0} is sending", cmd);
				return true;
			}
			return false;
		}

		private IEnumerator<float> WaitAndResendPollMoreResults()
		{
			while (true)
			{
				yield return Timing.WaitForSeconds(5f);
				if (SingletonBase<PlayerSession>.Instance.IsSessionEstablished)
				{
					PollMoreResults();
				}
			}
		}

		private void ResetRpcCmdSendFlag()
		{
			if (_cmdSendFlag != null)
			{
				_cmdSendFlag.Clear();
				Array values = Enum.GetValues(typeof(AchievementRpcRequestCmd));
				for (int i = 0; i < values.Length; i++)
				{
					AchievementRpcRequestCmd key = (AchievementRpcRequestCmd)(int)values.GetValue(i);
					_cmdSendFlag.Add(key, value: false);
				}
			}
		}

		private void OnSessionLoggedInEvent(SessionEvent e)
		{
			ResetRpcCmdSendFlag();
		}

		private void OnJsonInitDataReceived(string jsonInitData)
		{
			_cmdSendFlag[AchievementRpcRequestCmd.InitData] = false;
			_model.ProcessJsonInitData(jsonInitData);
			Event.Dispatch(1, new AchievementEvent());
		}

		private void OnJsonResultReceived(string jsonResult)
		{
			_cmdSendFlag[AchievementRpcRequestCmd.Poll] = false;
			_model.ProcessJsonResult(jsonResult);
			Event.Dispatch(2, new AchievementEvent());
		}

		private void OnEmptyResultReceived()
		{
			_cmdSendFlag[AchievementRpcRequestCmd.Poll] = false;
			Event.Dispatch(3, new AchievementEvent());
		}

		private void OnRewardSuccessReceived(string jsonReward)
		{
			_cmdSendFlag[AchievementRpcRequestCmd.Reward] = false;
			int achvID = _model.ProcessJsonReward(jsonReward);
			Event.Dispatch(4, new AchievementEvent(new RewardReceivingSuccessEventArgs
			{
				AchvID = achvID
			}));
		}

		private void OnAllRewardsReceived(string jsonRewardList)
		{
			_cmdSendFlag[AchievementRpcRequestCmd.RewardAll] = false;
			AchievementModel.AllRewardReceivingResult allRewardReceivingResult = _model.ProcessJsonAllReward(jsonRewardList);
			Event.Dispatch(6, new AchievementEvent(new AllRewardReceivedEventArgs
			{
				AllSuccess = (allRewardReceivingResult.allSuccess == 1),
				ReceivedList = allRewardReceivingResult.list
			}));
		}

		private void OnRoleExchangeDataReceived(string jsonInfo)
		{
			_cmdSendFlag[AchievementRpcRequestCmd.RoleExchangeData] = false;
			_model.ProccessJsonRoleExchangeData(jsonInfo);
			Event.Dispatch(7, new AchievementEvent());
		}

		private void OnSharingReceived(string jsonInfo)
		{
			_cmdSendFlag[AchievementRpcRequestCmd.Sharing] = false;
			Event.Dispatch(8, new AchievementEvent());
		}

		private void OnInitDataError()
		{
			_cmdSendFlag[AchievementRpcRequestCmd.InitData] = false;
		}

		private void OnPollDataError()
		{
			_cmdSendFlag[AchievementRpcRequestCmd.Poll] = false;
		}

		private void OnRewardError()
		{
			_cmdSendFlag[AchievementRpcRequestCmd.Reward] = false;
			Event.Dispatch(5, new AchievementEvent());
		}

		private void OnRewardAllError()
		{
			_cmdSendFlag[AchievementRpcRequestCmd.RewardAll] = false;
		}

		private void OnRoleExchangeError()
		{
			_cmdSendFlag[AchievementRpcRequestCmd.RoleExchangeData] = false;
		}

		private void OnSharingError()
		{
			_cmdSendFlag[AchievementRpcRequestCmd.Sharing] = false;
		}

		private void OnUnknownRpcCmdReceived(int cmd)
		{
		}

		private void OnCooldownNotOverReceived(int cmd)
		{
			_cmdSendFlag[(AchievementRpcRequestCmd)cmd] = false;
		}
	}
}
