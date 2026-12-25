using System;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Battle.FleeMenu
{
	public class UIFleeMenu : MonoBehaviour
	{
		[SerializeField]
		private UIClick _yes;

		[SerializeField]
		private UIClick _no;

		[SerializeField]
		private UILabel _fleeRate;

		public Action<bool> OnClickCB { get; set; }

		public bool IsShow { get; private set; }

		public void Show(int rate)
		{
			base.transform.localScale = Vector3.one;
			_fleeRate.text = rate.ToString();
			IsShow = true;
		}

		public void Hide()
		{
			IsShow = false;
			base.transform.localScale = new Vector3(0f, 0f, 1f);
		}

		private void Awake()
		{
			_yes.Event.AddNotExistListener(1, OnYesClick);
			_no.Event.AddNotExistListener(1, OnNoClick);
		}

		private void OnDestroy()
		{
			_yes.Event.ClearListeners();
			_no.Event.ClearListeners();
		}

		private void OnYesClick(UIClickEvent e)
		{
			if (OnClickCB != null)
			{
				OnClickCB(obj: true);
			}
		}

		private void OnNoClick(UIClickEvent e)
		{
			if (OnClickCB != null)
			{
				OnClickCB(obj: false);
			}
		}
	}
}
