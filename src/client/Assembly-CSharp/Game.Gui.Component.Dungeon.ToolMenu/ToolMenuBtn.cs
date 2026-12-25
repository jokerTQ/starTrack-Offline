using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.ToolMenu
{
	public class ToolMenuBtn : MonoBehaviour
	{
		[SerializeField]
		private ToolMenuButtonType _btnType;

		[SerializeField]
		private BtnLocker _locker;

		private UIButton _uiBtn;

		private bool _isLock;

		public ToolMenuButtonType BtnType => _btnType;

		private void Awake()
		{
			_uiBtn = GetComponent<UIButton>();
			SetLock(_isLock);
		}

		public void SetLock(bool isLock)
		{
			if (_isLock != isLock)
			{
				if (_uiBtn != null)
				{
					_uiBtn.isEnabled = !isLock;
				}
				_isLock = isLock;
				if (_locker != null)
				{
					_locker.SetLock(isLock);
				}
			}
		}
	}
}
