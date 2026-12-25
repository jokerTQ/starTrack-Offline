using UnityEngine;

namespace MarsSDK
{
	public class PermissionCallback
	{
		public delegate void PermissionDelegate(string[] permission);

		private event PermissionDelegate _eventConfirm;

		private event PermissionDelegate _eventCancel;

		private event PermissionDelegate _eventDanied;

		public PermissionCallback(PermissionDelegate confirm = null, PermissionDelegate cancel = null, PermissionDelegate denied = null)
		{
			this._eventConfirm = confirm;
			this._eventCancel = cancel;
			this._eventDanied = denied;
		}

		public void OnConfirm(string[] permissions)
		{
			if (this._eventConfirm != null)
			{
				this._eventConfirm(permissions);
			}
			else
			{
				Debug.LogError("[Unity PermissionCallback] OnConfirm , but no instance here");
			}
		}

		public void OnCancel(string[] permissions)
		{
			if (this._eventCancel != null)
			{
				this._eventCancel(permissions);
			}
			else
			{
				Debug.LogError("[Unity PermissionCallback] OnCancel , but no instance here");
			}
		}

		public void OnDenied(string[] permissions)
		{
			if (this._eventDanied != null)
			{
				this._eventDanied(permissions);
			}
			else
			{
				Debug.LogError("[Unity PermissionCallback] OnDenied , but no instance here");
			}
		}
	}
}
