using System.Collections;
using Game.Tool.Pattern.Command;

namespace Game.Common.Notifier
{
	public class CarouselCommandHolder : DefaultCommandHolder
	{
		private class OrderComparer : IComparer
		{
			public int Compare(object x, object y)
			{
				IOrderCommand orderCommand = x as IOrderCommand;
				IOrderCommand orderCommand2 = y as IOrderCommand;
				if (orderCommand == null || orderCommand2 == null)
				{
					return 0;
				}
				if (orderCommand.Priority > orderCommand2.Priority)
				{
					return -1;
				}
				if (orderCommand.Priority == orderCommand2.Priority)
				{
					return 0;
				}
				return 1;
			}
		}

		private static IComparer _FComparer;

		private static IComparer FOrderComp
		{
			get
			{
				if (_FComparer == null)
				{
					_FComparer = new OrderComparer();
				}
				return _FComparer;
			}
		}

		public override void AddCommand(ICommand cmd)
		{
			base.AddCommand(cmd);
			if (cmd is IOrderCommand)
			{
				cmdList.Sort(FOrderComp);
			}
		}
	}
}
