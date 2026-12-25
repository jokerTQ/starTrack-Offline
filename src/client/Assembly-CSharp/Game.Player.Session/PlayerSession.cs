using System.Collections.Generic;
using Game.BiliSdk;
using Game.Common;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Player;
using Game.Player.Gm;
using MovementEffects;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Session
{
	public sealed class PlayerSession : PlayerBase<PlayerSession>, ClientEvent
	{
		private const string _GM_SESSION_CMD = "session";

		private const string _GM_SESSION_DISCONNECT_SUB_CMD = "disconnect";

		private EstablishRequest _sessionEstablishReq;

		private IEnumerator<float> _heartbeatCoroutine;

		public EventDispatcher<SessionEvent> Event { get; private set; }

		public bool IsSessionEstablishing
		{
			get
			{
				EstablishRequest sessionEstablishReq = _sessionEstablishReq;
				return sessionEstablishReq != null && (sessionEstablishReq.IsConnecting || sessionEstablishReq.IsLoggingIn || !sessionEstablishReq.IsDone);
			}
		}

		public bool IsSessionEstablished
		{
			get
			{
				EstablishRequest sessionEstablishReq = _sessionEstablishReq;
				return sessionEstablishReq != null && sessionEstablishReq.IsConnected && sessionEstablishReq.IsLoggedIn && sessionEstablishReq.IsDone;
			}
		}

		public bool IsSessionLoggingIn
		{
			get
			{
				EstablishRequest sessionEstablishReq = _sessionEstablishReq;
				return sessionEstablishReq != null && !sessionEstablishReq.IsDone && sessionEstablishReq.IsLoggingIn;
			}
		}

		private bool IsSessionConnecting
		{
			get
			{
				EstablishRequest sessionEstablishReq = _sessionEstablishReq;
				return sessionEstablishReq != null && !sessionEstablishReq.IsDone && sessionEstablishReq.IsConnecting;
			}
		}

		public EstablishRequest Establish(string host, int port, string username, string password, float timeout = 300f)
		{
			EstablishRequest establishRequest = BR.GAsyncOpMgr.CreateManagedAsyncOp<EstablishRequest>(timeout, new object[0]);
			if (establishRequest.Error == null)
			{
				if (IsSessionEstablishing)
				{
					establishRequest.Done(new SessionException(3));
				}
				else if (IsSessionEstablished)
				{
					establishRequest.Done(new SessionException(4));
				}
				else
				{
					Timing.RunCoroutine(EstablishCoroutine(establishRequest, host, port, username, password));
				}
			}
			return establishRequest;
		}

		public void ResetEstablishReq()
		{
			EstablishRequest sessionEstablishReq = _sessionEstablishReq;
			if (sessionEstablishReq != null && !sessionEstablishReq.IsDone)
			{
				sessionEstablishReq.Done(new SessionException(5));
			}
			_sessionEstablishReq = null;
			StopHeartbeatCoroutine();
		}

		private void Awake()
		{
			_sessionEstablishReq = null;
			_heartbeatCoroutine = null;
			Event = new EventDispatcher<SessionEvent>();
			SingletonBase<PlayerGm>.Instance.Event.AddNotExistListener(255, OnClientGmCmdEvent);
		}

		public void OnConnected(string addr)
		{
			if (IsSessionConnecting)
			{
				EstablishRequest sessionEstablishReq = _sessionEstablishReq;
				sessionEstablishReq.OnConnected(addr);
			}
		}

		public void OnConnectTimeout(string addr)
		{
			if (IsSessionConnecting)
			{
				EstablishRequest sessionEstablishReq = _sessionEstablishReq;
				sessionEstablishReq.OnConnectTimeout(addr);
			}
		}

		public void OnConnectError(string addr, int errno, string errmsg)
		{
			if (IsSessionConnecting)
			{
				_sessionEstablishReq.OnConnectError(addr, errno, errmsg);
			}
		}

		public void OnLoginReply(bool success, uint errno)
		{
			if (IsSessionLoggingIn)
			{
				_sessionEstablishReq.OnLoginReply(success, (LoginErrno)errno);
			}
			if (!success && errno == 4)
			{
				Event.Dispatch(4);
			}
		}

		public void OnQueueReply(uint status, uint index, uint waitTime)
		{
			if (IsSessionLoggingIn)
			{
				_sessionEstablishReq.OnQueueReply((QueueReplyStatus)status, index, waitTime);
			}
			switch ((QueueReplyStatus)status)
			{
			case QueueReplyStatus.Waiting:
			case QueueReplyStatus.Ready:
			{
				SessionQueueEventArgs sessionQueueEventArgs = new SessionQueueEventArgs();
				sessionQueueEventArgs.Status = (QueueReplyStatus)status;
				sessionQueueEventArgs.Index = (int)index;
				sessionQueueEventArgs.WaitTime = (int)waitTime;
				SessionEvent evt = new SessionEvent(sessionQueueEventArgs);
				Event.Dispatch(6, evt);
				break;
			}
			case QueueReplyStatus.ErrorClientChanged:
				Event.Dispatch(7);
				break;
			default:
				Event.Dispatch(8);
				break;
			}
		}

		public void OnDisconnected(string addr)
		{
			EstablishRequest sessionEstablishReq = _sessionEstablishReq;
			if (sessionEstablishReq != null && !sessionEstablishReq.IsDone)
			{
				sessionEstablishReq.Done(new SessionException(5));
			}
			_sessionEstablishReq = null;
			Event.Dispatch(1);
			StopHeartbeatCoroutine();
		}

		public void OnMessageError(MessageError type, int errno, string errmsg)
		{
		}

		private void OnClientGmCmdEvent(GmEvent e)
		{
			ClientGmCmdExecEventArgs clientGmCmdExecEventArgs = (ClientGmCmdExecEventArgs)e.EventArgs;
			if (clientGmCmdExecEventArgs.Cmd.Equals("session") && clientGmCmdExecEventArgs.Inputs.Count >= 1)
			{
				string text = clientGmCmdExecEventArgs.Inputs[0];
				if (text.Equals("disconnect") && (IsSessionEstablished || IsSessionLoggingIn))
				{
					StackCore.Instance.Disconnect();
				}
			}
		}

		public void OnClientCmdReceived(SessionRpcCmd cmd, ulong id, List<uint> intargs, List<string> strargs)
		{
			switch (cmd)
			{
			case SessionRpcCmd.NotifySessionEstablished:
				HandleNotifyLoggedIn(id, intargs, strargs);
				break;
			case SessionRpcCmd.NotifySessionClosed:
				HandleNotifyLoggedOut(id, intargs, strargs);
				break;
			case SessionRpcCmd.HeartbeatReply:
				HandleHeartbeatReply(id, intargs, strargs);
				break;
			default:
				Log.Warn("Unknown cmd '{0}' received", cmd);
				break;
			}
		}

		private void HandleNotifyLoggedIn(ulong id, List<uint> intargs, List<string> strargs)
		{
			if (IsSessionEstablished)
			{
				SessionEvent evt = new SessionEvent(new SessionLoggedInEventArgs());
				Event.Dispatch(2, evt);
				StartHeartbeatCoroutine();
			}
		}

		private void HandleNotifyLoggedOut(ulong id, List<uint> intargs, List<string> strargs)
		{
			if (IsSessionEstablished)
			{
				_sessionEstablishReq = null;
				SessionLoggedOutEventArgs sessionLoggedOutEventArgs = new SessionLoggedOutEventArgs();
				sessionLoggedOutEventArgs.Reason = (LogoutReason)intargs[0];
				SessionEvent evt = new SessionEvent(sessionLoggedOutEventArgs);
				Event.Dispatch(3, evt);
				SdkLogout();
				StopHeartbeatCoroutine();
			}
		}

		private void HandleHeartbeatReply(ulong id, List<uint> intargs, List<string> strargs)
		{
			BR.GAsyncOpMgr.TryGetManagedAsyncOp<HeartbeatRpcRequest>(id)?.Done();
		}

		private void SdkLogout()
		{
			if (CommonUtil.BiliSDKEnabled())
			{
				BiliApis.Logout();
			}
		}

		private HeartbeatRpcRequest SendHeartbeatRpcRequest(float timeout)
		{
			HeartbeatRpcRequest heartbeatRpcRequest = BR.GAsyncOpMgr.CreateManagedAsyncOp<HeartbeatRpcRequest>(timeout, new object[0]);
			if (heartbeatRpcRequest.Error == null)
			{
				heartbeatRpcRequest.Execute();
			}
			return heartbeatRpcRequest;
		}

		private IEnumerator<float> EstablishCoroutine(EstablishRequest req, string host, int port, string username, string password)
		{
			_sessionEstablishReq = req;
			while (true)
			{
				StackCore core = Object.FindObjectOfType<StackCore>();
				if (core == null)
				{
					break;
				}
				Object.Destroy(core.gameObject);
				yield return Timing.WaitForOneFrame;
			}
			StackCore.Instance.RegisterClientEventHandler(this);
			req.Execute(host, port, username, password);
		}

		private void StartHeartbeatCoroutine()
		{
			if (_heartbeatCoroutine == null)
			{
				_heartbeatCoroutine = HeartbeatCoroutine();
				Timing.RunCoroutine(_heartbeatCoroutine, "PlayerSession._heartbeatCoroutine");
			}
		}

		private void StopHeartbeatCoroutine()
		{
			if (_heartbeatCoroutine != null)
			{
				Timing.KillCoroutines("PlayerSession._heartbeatCoroutine");
				_heartbeatCoroutine = null;
			}
		}

		private IEnumerator<float> HeartbeatCoroutine()
		{
			int successiveLostCounter = 0;
			while (true)
			{
				HeartbeatRpcRequest req = SendHeartbeatRpcRequest(300f);
				while (!req.IsDone)
				{
					yield return Timing.WaitForOneFrame;
				}
				if (req.Error != null)
				{
					Log.Error("Failed to send heartbeat: {0}", req.Error.ToString());
					successiveLostCounter++;
				}
				else
				{
					successiveLostCounter = 0;
				}
				if (successiveLostCounter >= 600)
				{
					successiveLostCounter = 0;
					Event.Dispatch(5);
				}
				yield return Timing.WaitForSeconds(300.1f);
			}
		}
	}
}
