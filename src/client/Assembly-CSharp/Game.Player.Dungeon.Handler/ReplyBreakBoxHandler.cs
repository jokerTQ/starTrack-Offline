using System.Collections.Generic;

namespace Game.Player.Dungeon.Handler
{
	public class ReplyBreakBoxHandler : IRpcHandler
	{
		private PlayerDungeonEvent _breakBoxReply;

		public ReplyBreakBoxHandler()
		{
			_breakBoxReply = new PlayerDungeonEvent();
			_breakBoxReply.Code = 0;
			_breakBoxReply.SetContent(new ReplyBreakBoxContent());
		}

		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			PlayerDungeon.RpcLog(cmd, intargs, strargs);
			if (intargs != null && intargs.Count > 0)
			{
				int result = -1;
				int result2 = 0;
				int result3 = -1;
				InteractArgument interactArgument = new InteractArgument(intargs);
				int.TryParse(strargs[0], out result3);
				int.TryParse(strargs[1], out result);
				int.TryParse(strargs[2], out result2);
				BreakBoxRequest request = default(BreakBoxRequest);
				request.type = result;
				request.sid = result2;
				request.uid = interactArgument.Uid;
				_breakBoxReply.Code = result3;
				ReplyBreakBoxContent content = _breakBoxReply.GetContent<ReplyBreakBoxContent>();
				content.Argument = interactArgument;
				content.Request = request;
				PlayerDungeon.Dispatch(48, _breakBoxReply);
			}
		}
	}
}
