using System;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Player.General;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UISortOrder : UIClickBase
	{
		public enum SortOrderGroup
		{
			None,
			Char
		}

		private const string PREFSKEY = "UISorOrder";

		private const int DESCENDING_TRUE = 1;

		private const int DESCENDING_FALSE = 2;

		[SerializeField]
		private UISprite _sprite;

		private bool _descending = true;

		[SerializeField]
		private SortOrderGroup _group;

		public bool Descending
		{
			get
			{
				if (_group != 0)
				{
					if (PlayerPrefs.GetInt(GetPrefsKey()) == 0)
					{
						PlayerPrefs.SetInt(GetPrefsKey(), 1);
						_descending = true;
					}
					else
					{
						_descending = PlayerPrefs.GetInt(GetPrefsKey()) == 1;
					}
				}
				return _descending;
			}
			set
			{
				if (_group != 0)
				{
					int value2 = 2;
					if (value)
					{
						value2 = 1;
					}
					PlayerPrefs.SetInt(GetPrefsKey(), value2);
				}
				_descending = value;
				SetOrdrtIcon();
			}
		}

		public Action<bool> OnClickCb { get; set; }

		protected void OnEnable()
		{
			SetOrdrtIcon();
		}

		protected override void OnDestroy()
		{
			OnClickCb = null;
			base.OnDestroy();
		}

		protected override void OnLeftClick(bool isHeavy)
		{
			Descending = !Descending;
			OnClickCb.SafeInvoke(Descending);
		}

		private void SetOrdrtIcon()
		{
			if ((bool)_sprite)
			{
				Vector3 localEulerAngles = _sprite.transform.localEulerAngles;
				localEulerAngles.z = (Descending ? (-180) : 0);
				_sprite.transform.localEulerAngles = localEulerAngles;
			}
		}

		private string GetPrefsKey()
		{
			return string.Format("{0}_{1}_{2}", SingletonBase<PlayerGeneral>.Instance.Uid, "UISorOrder", _group.ToString());
		}
	}
}
