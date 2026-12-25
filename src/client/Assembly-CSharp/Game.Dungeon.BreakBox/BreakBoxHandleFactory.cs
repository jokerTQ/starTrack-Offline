using System.Collections.Generic;

namespace Game.Dungeon.BreakBox
{
	public class BreakBoxHandleFactory
	{
		private Dictionary<int, IBreakBoxRequestHandler> _handlers = new Dictionary<int, IBreakBoxRequestHandler>();

		public IBreakBoxRequestHandler GetHandler(int type)
		{
			if (!_handlers.ContainsKey(type))
			{
				CreateHandler(type);
			}
			return _handlers[type];
		}

		private void CreateHandler(int type)
		{
			IBreakBoxRequestHandler value;
			switch (type)
			{
			case 1:
				value = new MobBreakBoxRequestHandler();
				break;
			case 3:
				value = new ItemBreakBoxRequestHandler();
				break;
			case 2:
				value = new CurrencyBreakBoxRequestHandler(8);
				break;
			case 5:
				value = new CurrencyBreakBoxRequestHandler(183);
				break;
			default:
				value = new DefaultBreakBoxRequestHandler();
				break;
			}
			_handlers.Add(type, value);
		}
	}
}
