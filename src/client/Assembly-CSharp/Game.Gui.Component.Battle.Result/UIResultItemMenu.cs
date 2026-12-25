using Game.Battle;
using Game.Gui.Component.Common;
using Game.Item;
using UnityEngine;

namespace Game.Gui.Component.Battle.Result
{
	public class UIResultItemMenu : UISwitch
	{
		[SerializeField]
		private UIResultItem _itemPrfab;

		[SerializeField]
		private UIGrid _grid;

		private bool _isFirst = true;

		public void SetData(ResultData data)
		{
			if (data.Items.Count == 0)
			{
				base.NeedShow = false;
				_isFirst = false;
				return;
			}
			base.NeedShow = true;
			for (int i = 0; i < data.Items.Count; i++)
			{
				AddItem(data.Items[i]);
			}
			_grid.repositionNow = true;
		}

		protected override void OnEnter()
		{
			if (_isFirst)
			{
				InFinished();
				_isFirst = false;
			}
		}

		private void AddItem(ItemStruct item)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(_itemPrfab.gameObject);
			gameObject.transform.position = Vector3.zero;
			gameObject.transform.SetParent(_grid.transform, worldPositionStays: false);
			UIResultItem component = gameObject.GetComponent<UIResultItem>();
			component.SetItem(item);
			gameObject.SetGoActive(bActive: true);
		}
	}
}
