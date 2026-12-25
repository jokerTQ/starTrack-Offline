using System.Collections.Generic;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Component.Battle.Watch
{
	public class UIResistanceCard : UICardBase
	{
		[SerializeField]
		private UIResistIcon _prefab;

		[SerializeField]
		private UIGrid _tabel;

		[SerializeField]
		private UIScrollView _scrollView;

		[SerializeField]
		private UILabel _unknownLabel;

		private List<UIResistIcon> _pool = new List<UIResistIcon>();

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
			_pool.Add(gameObject.GetComponent<UIResistIcon>());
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
			List<ResistStatusData> resistStatuses = base.Role.GetResistStatuses();
			for (int i = 0; i < resistStatuses.Count; i++)
			{
				if (i >= _pool.Count)
				{
					Create();
				}
				_pool[i].gameObject.SetGoActive(bActive: true);
				_pool[i].SetItem(resistStatuses[i]);
			}
		}

		private void HideData()
		{
			_unknownLabel.text = base.UnknownString;
			_unknownLabel.gameObject.SetGoActive(bActive: true);
		}
	}
}
