using System;
using Game.Core.Common;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.Common
{
	public abstract class CustomGridScrollDataBase : MonoBehaviour
	{
		[SerializeField]
		protected UICustomGrid _customGrid;

		[SerializeField]
		protected int _maxIdx;

		protected abstract void ToGridDragChange(int idx, UICustomScrollViewItem item);

		[MonoScriptCheckerWhiteList]
		protected abstract void ToOnEnable();

		private bool GridDragChange(int idx, UICustomScrollViewItem item)
		{
			if (idx <= _maxIdx)
			{
				item.name = Convert.ToString(idx);
				ToGridDragChange(idx, item);
				return true;
			}
			return false;
		}

		private void OnEnable()
		{
			_customGrid.onDragChangeItem = GridDragChange;
			ToOnEnable();
			_customGrid.Reposition();
		}
	}
}
