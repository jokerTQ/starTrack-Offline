using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component.Battle.Timeline
{
	public class UIDelayCtrl : MonoBehaviour
	{
		[SerializeField]
		private UIDelay _tlDelayPrf;

		private List<UIDelay> _delayUse;

		private List<UIDelay> _delayLib;

		public void Show(UICardBase card)
		{
			UIDelay uIDelay = GetUIDelay();
			uIDelay.SetInfo(card);
		}

		public void Hide()
		{
			for (int i = 0; i < _delayUse.Count; i++)
			{
				UIDelay uIDelay = _delayUse[i];
				uIDelay.Hide();
				uIDelay.transform.position = _tlDelayPrf.transform.position;
				_delayLib.Add(uIDelay);
			}
			_delayUse.Clear();
		}

		public void Release()
		{
			Hide();
			for (int i = 0; i < _delayLib.Count; i++)
			{
				Object.Destroy(_delayLib[i].gameObject);
			}
			_delayLib.Clear();
		}

		private void Awake()
		{
			_delayUse = new List<UIDelay>();
			_delayLib = new List<UIDelay>();
		}

		private UIDelay GetUIDelay()
		{
			UIDelay component;
			if (_delayLib.Count == 0)
			{
				GameObject gameObject = (GameObject)Object.Instantiate(_tlDelayPrf.gameObject);
				gameObject.transform.parent = base.transform;
				gameObject.transform.localScale = Vector3.one;
				component = gameObject.GetComponent<UIDelay>();
				_delayUse.Add(component);
				return component;
			}
			int index = _delayLib.Count - 1;
			component = _delayLib[index];
			_delayLib.Remove(component);
			_delayUse.Add(component);
			return component;
		}
	}
}
