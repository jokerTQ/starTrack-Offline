using System.Collections.Generic;
using Game.Player.Battle;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Gui.Component.Battle.ATBonus
{
	public class UIATBonus : MonoBehaviour
	{
		[SerializeField]
		private UIATBonusIcon _iconPrf;

		[SerializeField]
		private UIATBonusInfo _info;

		[SerializeField]
		[FormerlySerializedAs("_hotPoint")]
		private Transform _hardPoint;

		private UIPanel _panel;

		private UIPanel Panel
		{
			get
			{
				if (!_panel)
				{
					_panel = GetComponent<UIPanel>();
				}
				return _panel;
			}
		}

		private UIATBonusInfo Info => _info;

		private List<Transform> HPs { get; set; }

		private List<UIATBonusIcon> Icons { get; set; }

		private UIATBonusIcon First => Icons[0];

		public void InitAT(List<ATBonusData> bonuses)
		{
			for (int i = 0; i < bonuses.Count; i++)
			{
				CreateIcon(bonuses[i]);
			}
			_info.UpdateInfo(First.Data);
		}

		public void SyncAT(List<ATBonusData> bonuses)
		{
			for (int i = 0; i < Icons.Count; i++)
			{
				Icons[i].Init(bonuses[i]);
				Icons[i].SetPosTo(HPs[i]);
			}
		}

		public void ActiveFirst()
		{
			First.Activate();
			_info.UpdateInfo(First.Data);
		}

		public void Next(ATBonusData bonus)
		{
			FirstIconMoveNext(bonus);
			_info.UpdateInfo(First.Data);
			UpdataIconPosition();
		}

		public void Hide()
		{
			Panel.alpha = 0f;
		}

		public void Show()
		{
			Panel.alpha = 1f;
		}

		private void Awake()
		{
			InitHotPoints();
			Icons = new List<UIATBonusIcon>();
		}

		private void InitHotPoints()
		{
			HPs = new List<Transform>();
			if ((bool)_hardPoint)
			{
				for (int i = 0; i < _hardPoint.childCount; i++)
				{
					HPs.Add(_hardPoint.GetChild(i));
				}
				HPs.Sort(SortByY);
			}
		}

		private static int SortByY(Transform a, Transform b)
		{
			if (a.position.y < b.position.y)
			{
				return 1;
			}
			if (a.position.y > b.position.y)
			{
				return -1;
			}
			return 0;
		}

		public void Reset()
		{
			for (int num = Icons.Count - 1; num >= 0; num--)
			{
				Object.Destroy(Icons[num].gameObject);
				Icons[num] = null;
			}
			Icons.Clear();
		}

		private UIATBonusIcon CreateIcon(ATBonusData bonus)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(_iconPrf.gameObject);
			gameObject.transform.parent = base.transform;
			gameObject.transform.localScale = Vector3.one;
			UIATBonusIcon component = gameObject.GetComponent<UIATBonusIcon>();
			component.Init(bonus);
			component.SetPosTo(HPs[Icons.Count]);
			Icons.Add(component);
			return component;
		}

		private void FirstIconMoveNext(ATBonusData bonus)
		{
			if (Icons.Count >= 1)
			{
				UIATBonusIcon first = First;
				Icons.RemoveAt(0);
				first.Init(bonus);
				first.SetPosTo(HPs[Icons.Count]);
				Icons.Add(first);
			}
		}

		private void UpdataIconPosition()
		{
			for (int i = 0; i < Icons.Count; i++)
			{
				Icons[i].MovePosTo(HPs[i]);
			}
		}
	}
}
