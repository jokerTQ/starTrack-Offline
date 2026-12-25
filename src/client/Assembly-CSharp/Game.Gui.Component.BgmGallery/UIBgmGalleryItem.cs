using System;
using Game.Common;
using Game.Core.Extension;
using Game.Design;
using UnityEngine;

namespace Game.Gui.Component.BgmGallery
{
	public class UIBgmGalleryItem : MonoBehaviour
	{
		[SerializeField]
		private UIButton _btn;

		[SerializeField]
		private UILabel _lbName;

		private readonly string _LOCKED_STRING = "???";

		private R_DesignBgmRow _bgmRow;

		private Action<R_DesignBgmRow> _onClickAction;

		private Action<R_DesignBgmRow> _onHoverAction;

		private void Awake()
		{
			_btn.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonOnClickAction;
			_btn.gameObject.GetOrAddComponent<UIEventListener>().onHover = ButtonOnHoverAction;
		}

		public void SetOnClickAction(Action<R_DesignBgmRow> action)
		{
			_onClickAction = action;
		}

		public void SetOnHoverAction(Action<R_DesignBgmRow> action)
		{
			_onHoverAction = action;
		}

		public void SetBgmRowData(R_DesignBgmRow bgmRow)
		{
			_bgmRow = bgmRow;
			SetInfo();
		}

		private void ButtonOnClickAction(GameObject go)
		{
			if (_onClickAction != null)
			{
				_onClickAction(_bgmRow);
			}
		}

		private void ButtonOnHoverAction(GameObject go, bool hoverStatus)
		{
			if (_onHoverAction != null)
			{
				_onHoverAction((!hoverStatus) ? default(R_DesignBgmRow) : _bgmRow);
			}
		}

		private void SetInfo()
		{
			_lbName.text = ((!_bgmRow.IsGalleryTriggerPass()) ? _LOCKED_STRING : CommonUtil.GetText(_bgmRow.GalleryName));
		}
	}
}
