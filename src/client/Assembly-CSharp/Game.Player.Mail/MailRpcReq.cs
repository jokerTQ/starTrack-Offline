using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using TitanStack;
using UnityEngine;

namespace Game.Player.Mail
{
	public class MailRpcReq : AsyncOpBase
	{
		private MailException _MailException;

		public MailException MailException
		{
			get
			{
				if (_MailException == null && base.InternalError != null)
				{
					int no = base.InternalError.No;
					if (no == 5)
					{
						_MailException = new MailException(16);
					}
					else
					{
						_MailException = new MailException(17, base.InternalError.ToString());
					}
				}
				return _MailException;
			}
		}

		public override ExceptionBase Error => MailException;

		public MailRpcReq(ulong id, float timeout)
			: base(id, timeout)
		{
			_MailException = null;
		}

		protected override void OnExecute(params object[] args)
		{
			MailRpcCmd cmd = (MailRpcCmd)(int)args[0];
			List<uint> intArgs = args[1] as List<uint>;
			List<string> strArgs = args[2] as List<string>;
			SendMailServerCmd(cmd, base.Id, intArgs, strArgs);
		}

		public void Done(MailException mailException)
		{
			_MailException = mailException;
			Done();
		}

		public static MailException ToMailException(MailRpcErrno errno, params object[] args)
		{
			switch (errno)
			{
			case MailRpcErrno.Success:
				return null;
			case MailRpcErrno.CooldownNotOver:
				return new MailException(32);
			default:
				return new MailException(33, errno);
			}
		}

		protected static void SendMailServerCmd(MailRpcCmd cmd, ulong id, List<uint> intArgs, List<string> strArgs)
		{
			ServerRpc.PlayerMailServerCmd((uint)cmd, id, intArgs, strArgs);
			if (BR.GDeveLog)
			{
				Debug.Log("MailRpcReq:SendMailServerCmd: cmd = " + cmd);
			}
		}
	}
}
