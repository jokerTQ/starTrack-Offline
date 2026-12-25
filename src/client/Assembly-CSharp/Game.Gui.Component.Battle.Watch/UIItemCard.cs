using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public class UIItemCard : UICardBase
	{
		[SerializeField]
		private UIItem _prefab;

		[SerializeField]
		private UIGrid _tabel;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UILabel _unknownLabel;

		private List<UIItem> _pool = new List<UIItem>();

		protected override void OnAwake()
		{
		}

		protected override void OnStart()
		{
		}

		protected override void OnUpdate()
		{
		}

		protected override void OnDataUpdate()
		{
			Clean();
			if (base.Visible)
			{
				ShowData();
			}
			else
			{
				HideData();
			}
			Refresh();
		}

		public override void Refresh()
		{
			_tabel.repositionNow = true;
			_tabel.Reposition();
			_scrollView.ResetPosition();
		}

		private void Create()
		{
			GameObject gameObject = (GameObject)Object.Instantiate(_prefab.gameObject);
			_pool.Add(gameObject.GetComponent<UIItem>());
			gameObject.name = _pool.Count.ToString();
			gameObject.transform.SetParent(_tabel.transform, worldPositionStays: false);
			gameObject.SetGoActive(bActive: false);
		}

		private void Clean()
		{
			for (int i = 0; i < _pool.Count; i++)
			{
				_pool[i].gameObject.SetGoActive(bActive: false);
			}
			_unknownLabel.gameObject.SetGoActive(bActive: false);
		}

		private void ShowData()
		{
			for (int i = 0; i < base.Role.DropItems.Items.Count; i++)
			{
				if (i >= _pool.Count)
				{
					Create();
				}
				_pool[i].gameObject.SetGoActive(bActive: true);
				_pool[i].SetItem(base.Role.DropItems.Items[i]);
			}
		}

		private void HideData()
		{
			_unknownLabel.text = base.UnknownString;
			_unknownLabel.gameObject.SetGoActive(bActive: true);
		}
	}
}
