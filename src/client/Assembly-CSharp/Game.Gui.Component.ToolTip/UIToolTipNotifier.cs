using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Component.ToolTip
{
	public class UIToolTipNotifier : MonoBehaviour
	{
		public ToolTipTextSetting TitleSetting;

		public ToolTipTextSetting ContentSetting;

		public bool UpdateCenterPosition = true;

		private bool _hovering;

		private Camera _cam;

		private BoxCollider _collider;

		private Camera Cam
		{
			get
			{
				if (!_cam)
				{
					_cam = base.transform.GetComponentInParent<Camera>();
				}
				return _cam;
			}
		}

		private BoxCollider Collider
		{
			get
			{
				if (!_collider)
				{
					_collider = base.gameObject.GetComponent<BoxCollider>();
				}
				return _collider;
			}
		}

		private void Start()
		{
			base.gameObject.GetOrAddComponent<UIEventListener>().onPress = OnHoverAction;
		}

		private void OnDisable()
		{
			if (_hovering)
			{
				OnHoverAction(null, hoverStatus: false);
			}
		}

		private void OnApplicationFocus(bool focusStatus)
		{
			if (focusStatus && UICamera.Raycast(Input.mousePosition) && UICamera.hoveredObject == base.gameObject)
			{
				OnHoverAction(null, hoverStatus: true);
			}
		}

		private void OnHoverAction(GameObject go, bool hoverStatus)
		{
			_hovering = hoverStatus;
			ToolTipData toolTipData = ((!hoverStatus) ? null : new ToolTipData(TitleSetting, ContentSetting, UpdateCenterPosition));
			if (toolTipData == null)
			{
				PanelToolTip panel = BR.GCorePanelMgr.GetPanel<PanelToolTip>();
				if ((bool)panel)
				{
					BR.GCorePanelMgr.ClosePanel("panel_tool_tip");
				}
			}
			else
			{
				BR.GCorePanelMgr.LaunchPanel("panel_tool_tip", PanelAnchor.Center, OnPanelToolTipLaunched, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI, toolTipData);
			}
		}

		private void OnPanelToolTipLaunched(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			ToolTipData data = (ToolTipData)args[0];
			PanelToolTip panel = BR.GCorePanelMgr.GetPanel<PanelToolTip>();
			panel.ShowContent(data);
		}
	}
}
