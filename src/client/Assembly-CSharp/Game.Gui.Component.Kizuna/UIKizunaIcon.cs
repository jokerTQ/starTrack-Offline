using System.Collections.Generic;
using Game.Core.Gui.Panel;
using Game.Gui.Component.Tips;
using Game.Gui.Panel;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Kizuna
{
	[RequireComponent(typeof(UIWidget))]
	public class UIKizunaIcon : UITipsObject
	{
		[SerializeField]
		private UISprite _portraits;

		private UIWidget _widget;

		private RoleData _iconRole;

		private RoleData _infoRole;

		private List<RoleData> _roleDataList;

		private UIWidget Widget
		{
			get
			{
				if (!_widget)
				{
					_widget = GetComponent<UIWidget>();
				}
				return _widget;
			}
		}

		private List<RoleData> RoleDataList
		{
			get
			{
				if (_roleDataList == null)
				{
					_roleDataList = new List<RoleData>(1);
				}
				return _roleDataList;
			}
		}

		public Color Color
		{
			get
			{
				return _portraits.color;
			}
			set
			{
				_portraits.color = value;
			}
		}

		public void Show(RoleData iconRole, RoleData infoRole = null)
		{
			if (iconRole != null)
			{
				_iconRole = iconRole;
				_infoRole = infoRole;
				Widget.alpha = 1f;
				AtlasUtil.LoadAtlas(_iconRole.Portrait110, _portraits);
			}
		}

		public void Hide()
		{
			_iconRole = null;
			_infoRole = null;
			Widget.alpha = 0f;
		}

		protected override void OnTips()
		{
			if (_iconRole != null)
			{
				SetTipsInfo(_iconRole.Name);
			}
		}

		private void OnClick()
		{
			if (_infoRole != null)
			{
				if (RoleDataList.Count == 0)
				{
					RoleDataList.Add(_infoRole);
				}
				else
				{
					RoleDataList[0] = _infoRole;
				}
				PanelUtil.CheckLaunchPanelBeforeDo("panel_charinfo", PanelAnchor.Center, PanelControlOption.ActivePanel, SetRoleList);
			}
		}

		private void SetRoleList()
		{
			PanelCharInfo panel = BR.GCorePanelMgr.GetPanel<PanelCharInfo>();
			panel.SetRoleList(RoleDataList, 0, DisplayType.Normal);
		}
	}
}
