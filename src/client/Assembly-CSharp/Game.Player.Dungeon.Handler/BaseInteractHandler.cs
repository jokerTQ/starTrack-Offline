using System.Collections.Generic;
using Game.Core.Common.Json;

namespace Game.Player.Dungeon.Handler
{
	public abstract class BaseInteractHandler : IRpcHandler
	{
		private PlayerDungeonEvent _evt = new PlayerDungeonEvent();

		public void Handle(int cmd, List<int> intargs, List<string> strargs)
		{
			PlayerDungeon.RpcLog(cmd, intargs, strargs);
			ReplyInteractEvent evt = new ReplyInteractEvent();
			evt = OnHandle(cmd, intargs, strargs, evt);
			if (strargs.Count > 0)
			{
				string text = strargs[0];
				if (text != string.Empty)
				{
					evt.InteractArgsList.AddRange(ConvertJsonToInteractArgList(text));
				}
			}
			if (evt.InteractArgsList.Count > 0)
			{
				_evt.SetContent(evt);
				PlayerDungeon.Dispatch(GetEventType(), _evt);
			}
		}

		protected abstract int GetEventType();

		protected virtual ReplyInteractEvent OnHandle(int cmd, List<int> intargs, List<string> strargs, ReplyInteractEvent evt)
		{
			return evt;
		}

		private List<InteractArgument> ConvertJsonToInteractArgList(string jsonStr)
		{
			List<InteractArgument> list = new List<InteractArgument>();
			List<List<int>> obj = null;
			if (JsonSerializationUtil.DeserializeObject(jsonStr, ref obj))
			{
				for (int i = 0; i < obj.Count; i++)
				{
					list.Add(new InteractArgument(obj[i]));
				}
			}
			return list;
		}
	}
}
