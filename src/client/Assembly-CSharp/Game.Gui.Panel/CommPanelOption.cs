using Game.Core.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class CommPanelOption : MonoBehaviour
	{
		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private UIButton[] _btn;

		public void Init()
		{
		}

		public void ShowAllBtnController(bool isShow)
		{
			for (int i = 0; i < _btn.Length; i++)
			{
				if (_btn[i] != null)
				{
					_btn[i].isEnabled = isShow;
				}
			}
			_grid.Reposition();
		}

		public void ShowBtnController(PanelOptionBtn optionBtn, bool isShow)
		{
			_btn[(int)optionBtn].isEnabled = isShow;
			_grid.Reposition();
		}
	}
}
