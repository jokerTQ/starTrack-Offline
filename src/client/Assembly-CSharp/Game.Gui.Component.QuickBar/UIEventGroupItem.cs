using UnityEngine;

namespace Game.Gui.Component.QuickBar
{
	public class UIEventGroupItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _subTitle;

		[SerializeField]
		private GameObject _unreadNotifier;

		public void SetTitle(string title, string subTitle)
		{
			if (_title != null)
			{
				_title.text = title;
			}
			if (_subTitle != null)
			{
				_subTitle.text = subTitle;
			}
		}

		public void SetUnreadNotifier(bool state)
		{
			if (_unreadNotifier != null)
			{
				_unreadNotifier.SetGoActive(state);
			}
		}

		public bool IsUnreadNotifierActive()
		{
			if (_unreadNotifier != null)
			{
				return _unreadNotifier.activeInHierarchy;
			}
			return false;
		}

		public void SetOnClickAction(UIEventListener.VoidDelegate action)
		{
			UIEventListener.Get(base.gameObject).onClick = action;
		}
	}
}
