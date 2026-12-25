using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using TitanStack;

namespace Game.Player.Notification
{
	public class NotificationRpcReq : AsyncOpBase
	{
		private NotificationException _notificationException;

		public NotificationException NotificationException
		{
			get
			{
				if (_notificationException == null && base.InternalError != null)
				{
					int no = base.InternalError.No;
					if (no == 5)
					{
						_notificationException = new NotificationException(16);
					}
					else
					{
						_notificationException = new NotificationException(17, base.InternalError.ToString());
					}
				}
				return _notificationException;
			}
		}

		public override ExceptionBase Error => NotificationException;

		public NotificationRpcReq(ulong id, float timeout)
			: base(id, timeout)
		{
			_notificationException = null;
		}

		protected override void OnExecute(params object[] args)
		{
			NotificationRequestRpcCmd cmd = (NotificationRequestRpcCmd)(int)args[0];
			List<uint> intArgs = (List<uint>)args[1];
			List<string> strArgs = (List<string>)args[2];
			SendNotificationServerCmd(cmd, base.Id, intArgs, strArgs);
		}

		public void Done(NotificationException notificationException)
		{
			_notificationException = notificationException;
			Done();
		}

		public static NotificationException ToNotificationException(NotificationRpcErrno errno, params object[] args)
		{
			switch (errno)
			{
			case NotificationRpcErrno.Success:
				return null;
			case NotificationRpcErrno.CooldownNotOver:
				return new NotificationException(32);
			default:
				return new NotificationException(33, errno);
			}
		}

		protected static void SendNotificationServerCmd(NotificationRequestRpcCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
		{
			ServerRpc.PlayerNotificationServerCmd((uint)cmd, id, intArgs, strArgs);
		}
	}
}
