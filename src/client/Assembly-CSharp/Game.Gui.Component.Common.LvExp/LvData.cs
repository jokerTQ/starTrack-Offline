namespace Game.Gui.Component.Common.LvExp
{
	public class LvData
	{
		public int Level { get; private set; }

		public int MaxExp { get; private set; }

		public LvData(int lv, int maxExp)
		{
			Level = lv;
			MaxExp = maxExp;
		}
	}
}
