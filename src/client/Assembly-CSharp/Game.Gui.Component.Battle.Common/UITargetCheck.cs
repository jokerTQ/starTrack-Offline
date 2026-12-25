using UnityEngine;

namespace Game.Gui.Component.Battle.Common
{
	public class UITargetCheck : MonoBehaviour
	{
		[SerializeField]
		private UIButton _confirm;

		[SerializeField]
		private UIButton _cancel;

		private bool _isShow;

		public bool IsShow => _isShow;

		public void AddClick(CheckBtnType type, EventDelegate.Callback callback)
		{
			switch (type)
			{
			case CheckBtnType.confirm:
				EventDelegate.Add(_confirm.onClick, callback);
				break;
			case CheckBtnType.cancel:
				EventDelegate.Add(_cancel.onClick, callback);
				break;
			}
		}

		public void RemoveClick(CheckBtnType type, EventDelegate.Callback callback)
		{
			switch (type)
			{
			case CheckBtnType.confirm:
				EventDelegate.Remove(_confirm.onClick, callback);
				break;
			case CheckBtnType.cancel:
				EventDelegate.Remove(_cancel.onClick, callback);
				break;
			}
		}

		public void OnShow()
		{
			_isShow = true;
			base.gameObject.SetGoActive(bActive: true);
			if ((bool)_confirm)
			{
				_confirm.gameObject.SetGoActive(bActive: true);
			}
			if ((bool)_cancel)
			{
				_cancel.gameObject.SetGoActive(bActive: true);
			}
		}

		public void OnHide()
		{
			_isShow = false;
			base.gameObject.SetGoActive(bActive: false);
			if ((bool)_confirm)
			{
				_confirm.gameObject.SetGoActive(bActive: false);
			}
			if ((bool)_cancel)
			{
				_cancel.gameObject.SetGoActive(bActive: false);
			}
		}
	}
}
