using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIColosseumCharEffectInfo : MonoBehaviour
	{
		[SerializeField]
		private List<UIColosseumCharEffectObj> _listCharEffectObj;

		[SerializeField]
		private UIColosseumCharEffectObj _charEffectObj;

		[SerializeField]
		private UIGrid _grid;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UILabel _title;

		public void UpdateRole(int[] roleGroup, string title = "")
		{
			for (int i = 0; i < roleGroup.Length; i++)
			{
				if (i + 1 > _listCharEffectObj.Count)
				{
					GameObject gameObject = Object.Instantiate(_charEffectObj.gameObject) as GameObject;
					gameObject.transform.SetParent(_grid.transform, worldPositionStays: false);
					UIColosseumCharEffectObj component = gameObject.GetComponent<UIColosseumCharEffectObj>();
					_listCharEffectObj.Add(component);
				}
				_listCharEffectObj[i].UpdateRole(roleGroup[i]);
			}
			for (int j = 0; j < _listCharEffectObj.Count; j++)
			{
				if (j > roleGroup.Length - 1)
				{
					_listCharEffectObj[j].gameObject.SetGoActive(bActive: false);
				}
			}
			_scrollView.ResetPosition();
			_grid.Reposition();
			_title.text = title;
		}

		public void Open()
		{
			BR.GPanelMgr.PushReturnEvent(Close, this);
			base.gameObject.SetGoActive(bActive: true);
		}

		private void Close()
		{
			base.gameObject.SetGoActive(bActive: false);
		}
	}
}
