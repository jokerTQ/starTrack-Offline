using Game.Core.Common;
using Game.Gui.Component.Common;
using Game.Gui.UIBasse;
using Game.Player.StarStone;

namespace Game.Gui.Panel.StarStone
{
	public class UIStarStoneStrengthenList : UIAutoCreateListBase
	{
		public UIPage uIPage;

		private UIStarStoneStrengthen _uIStarStoneStrengthen;

		public void ShowListData(UIStarStoneStrengthen uIStarStoneStrengthen)
		{
			_uIStarStoneStrengthen = uIStarStoneStrengthen;
			uIPage.Init(9, SingletonBase<PlayerStarStone>.Instance.GetFreeStarStoneCount(), OnChangePage, uIPage.GetNowPageNum());
		}

		private void OnChangePage()
		{
			ShowData(9);
		}

		public UIStarStoneStrengthen GetUIStarStoneStrengthen()
		{
			return _uIStarStoneStrengthen;
		}
	}
}
