using System.Collections.Generic;
using Game.Core.Async;
using Game.Core.Common;
using TitanStack;

namespace Game.Player.LoginBonus
{
	public class LoginBonusRpcReq : AsyncOpBase
	{
		private LoginBonusException _loginBonusException;

		public LoginBonusException LoginBonusException
		{
			get
			{
				if (_loginBonusException == null && base.InternalError != null)
				{
					int no = base.InternalError.No;
					if (no == 5)
					{
						_loginBonusException = new LoginBonusException(16);
					}
					else
					{
						_loginBonusException = new LoginBonusException(17, base.InternalError.ToString());
					}
				}
				return _loginBonusException;
			}
		}

		public override ExceptionBase Error => LoginBonusException;

		public LoginBonusRpcReq(ulong id, float timeout)
			: base(id, timeout)
		{
			_loginBonusException = null;
		}

		protected override void OnExecute(params object[] args)
		{
			LoginBonusRpcCmd cmd = (LoginBonusRpcCmd)(int)args[0];
			List<uint> intArgs = (List<uint>)args[1];
			SendLoginBonusServerCmd(cmd, base.Id, intArgs);
		}

		public void Done(LoginBonusException loginBonusException)
		{
			_loginBonusException = loginBonusException;
			Done();
		}

		public static LoginBonusException ToLoginBonusException(LoginBonusRpcErrno errno, params object[] args)
		{
			switch (errno)
			{
			case LoginBonusRpcErrno.Success:
				return null;
			case LoginBonusRpcErrno.CooldownNotOver:
				return new LoginBonusException(32);
			default:
				return new LoginBonusException(33, errno);
			}
		}

		protected static void SendLoginBonusServerCmd(LoginBonusRpcCmd cmd, ulong id, List<uint> intArgs)
		{
			ServerRpc.PlayerLoginBonusServerCmd((uint)cmd, id, intArgs);
		}
	}
}
