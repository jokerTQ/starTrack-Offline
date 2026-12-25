using Game.Gui.UIBasse;

namespace Game.Gui.Panel.StarStone
{
	public class UIStarStoneSacrificeList : UIAutoCreateListBase
	{
		private UIStarStoneStrengthen _uIStarStoneStrengthen;

		public void ShowSacrificeList(UIStarStoneStrengthen uIStarStoneStrengthen)
		{
			_uIStarStoneStrengthen = uIStarStoneStrengthen;
			ShowData(5);
		}

		public UIStarStoneStrengthen GetUIStarStoneStrengthen()
		{
			return _uIStarStoneStrengthen;
		}
	}
}
