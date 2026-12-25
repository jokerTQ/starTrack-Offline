using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Role;
using UnityEngine;

namespace Game.Gui.Panel.Charbook
{
	public class UICharbook : MonoBehaviour
	{
		private const int _DEPTH_OFFSET = 10;

		private const int _ENABLE_DEPTH = 0;

		private const int _DISABLE_DEPTH = 1;

		private List<UICharBookRole[]> _pageCharArray;

		private List<int> _pageDepth;

		[SerializeField]
		private Color disableColor;

		private void Awake()
		{
			int num = 0;
			_pageCharArray = new List<UICharBookRole[]>();
			_pageDepth = new List<int>();
			foreach (Transform item in base.transform)
			{
				_pageCharArray.Add(item.GetComponentsInChildren<UICharBookRole>(includeInactive: true));
				_pageDepth.Add(10 * num++);
			}
			Init();
			SingletonBase<PlayerRole>.Instance.Event.AddNotExistListener(34, RefreshCharBook);
		}

		private void OnDestory()
		{
			if (!BR.IsShuttingdown)
			{
				SingletonBase<PlayerRole>.Instance.Event.RemoveExistListener(34, RefreshCharBook);
			}
		}

		public void Init()
		{
			SingletonBase<PlayerRole>.Instance.GetRecords();
		}

		private void RefreshCharBook(RoleEvent evt)
		{
			ServerCharBookEventArgs serverCharBookEventArgs = (ServerCharBookEventArgs)evt.EventArgs;
			for (int i = 0; i < _pageCharArray.Count; i++)
			{
				UICharBookRole[] array = _pageCharArray[i];
				for (int j = 0; j < array.Length; j++)
				{
					if (serverCharBookEventArgs.CharBook.Contains(array[j].CharID))
					{
						array[j].SetDepth(_pageDepth[i]);
						array[j].SetColor(Color.white);
					}
					else
					{
						array[j].SetDepth(_pageDepth[i] + 1);
						array[j].SetColor(disableColor);
					}
				}
			}
		}
	}
}
