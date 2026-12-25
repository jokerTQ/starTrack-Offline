using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UITabelHelper : MonoBehaviour
	{
		private UITable _uiTable;

		private UITable UITable
		{
			get
			{
				if (!_uiTable)
				{
					_uiTable = GetComponent<UITable>();
				}
				return _uiTable;
			}
		}

		public void Refersh()
		{
			if ((bool)UITable)
			{
				UITable.repositionNow = true;
			}
		}

		private void Awake()
		{
			_uiTable = GetComponent<UITable>();
		}
	}
}
