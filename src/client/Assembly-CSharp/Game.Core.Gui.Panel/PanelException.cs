using Game.Core.Common;

namespace Game.Core.Gui.Panel
{
	public sealed class PanelException : ExceptionBase
	{
		public PanelException(int no, params object[] args)
			: base(no, args)
		{
		}

		protected override string ToMessage(int no, params object[] args)
		{
			switch (no)
			{
			case 6:
				return $"get empty panel in cache, check you already load it,  panel name = {args[0]}";
			case 1:
				return $"input panel is null, check this panel is not load or be deleted; other info {args[0]}";
			case 2:
				return $"the panel is not in the layer list name = {args[0]}";
			case 3:
				return $"layer is out flow: layer = {args[0]} , max layer = {args[1]}, {args[2]}";
			case 4:
				return $"package is out flow: idx = {args[0]} , total = {args[1]}";
			case 5:
				return string.Format("panel is not opened", args[0]);
			case 8:
				return $"panel is alread exist in the panel cache";
			case 9:
				return $"group value is illegal :{args[0]}";
			default:
				return string.Empty;
			}
		}
	}
}
