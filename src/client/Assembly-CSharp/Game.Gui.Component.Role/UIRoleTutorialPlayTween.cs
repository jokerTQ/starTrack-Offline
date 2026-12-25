using AnimationOrTween;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Component.Role
{
	public class UIRoleTutorialPlayTween : MonoBehaviour
	{
		[SerializeField]
		private Trigger trigger;

		[SerializeField]
		private RolePanelType panelType;

		[SerializeField]
		private int tweenIndex;

		private bool mActivated;

		private bool mStarted;

		private PanelRole _panelRole;

		public PanelRole PanelRole
		{
			get
			{
				if (_panelRole == null)
				{
					_panelRole = BR.GCorePanelMgr.GetPanel<PanelRole>("panel_role");
				}
				return _panelRole;
			}
		}

		private void Start()
		{
			mStarted = true;
		}

		private void OnEnable()
		{
			if (mStarted)
			{
				OnHover(UICamera.IsHighlighted(base.gameObject));
			}
			if (UICamera.currentTouch != null)
			{
				if (trigger == Trigger.OnPress || trigger == Trigger.OnPressTrue)
				{
					mActivated = UICamera.currentTouch.pressed == base.gameObject;
				}
				if (trigger == Trigger.OnHover || trigger == Trigger.OnHoverTrue)
				{
					mActivated = UICamera.currentTouch.current == base.gameObject;
				}
			}
			UIToggle component = GetComponent<UIToggle>();
			if (component != null)
			{
				EventDelegate.Add(component.onChange, OnToggle);
			}
		}

		private void OnDisable()
		{
			UIToggle component = GetComponent<UIToggle>();
			if (component != null)
			{
				EventDelegate.Remove(component.onChange, OnToggle);
			}
		}

		private void OnDragOver()
		{
			if (trigger == Trigger.OnHover)
			{
				OnHover(isOver: true);
			}
		}

		private void OnHover(bool isOver)
		{
			if (base.enabled && (trigger == Trigger.OnHover || (trigger == Trigger.OnHoverTrue && isOver) || (trigger == Trigger.OnHoverFalse && !isOver)))
			{
				mActivated = isOver && trigger == Trigger.OnHover;
				Play(isOver);
			}
		}

		private void OnDragOut()
		{
			if (base.enabled && mActivated)
			{
				mActivated = false;
				Play(playDirection: false);
			}
		}

		private void OnPress(bool isPressed)
		{
			if (base.enabled && (trigger == Trigger.OnPress || (trigger == Trigger.OnPressTrue && isPressed) || (trigger == Trigger.OnPressFalse && !isPressed)))
			{
				mActivated = isPressed && trigger == Trigger.OnPress;
				Play(isPressed);
			}
		}

		private void OnClick()
		{
			if (base.enabled && trigger == Trigger.OnClick)
			{
				Play(playDirection: true);
			}
		}

		private void OnDoubleClick()
		{
			if (base.enabled && trigger == Trigger.OnDoubleClick)
			{
				Play(playDirection: true);
			}
		}

		private void OnSelect(bool isSelected)
		{
			if (base.enabled && (trigger == Trigger.OnSelect || (trigger == Trigger.OnSelectTrue && isSelected) || (trigger == Trigger.OnSelectFalse && !isSelected)))
			{
				mActivated = isSelected && trigger == Trigger.OnSelect;
				Play(isSelected);
			}
		}

		private void OnToggle()
		{
			if (base.enabled && !(UIToggle.current == null) && (trigger == Trigger.OnActivate || (trigger == Trigger.OnActivateTrue && UIToggle.current.value) || (trigger == Trigger.OnActivateFalse && !UIToggle.current.value)))
			{
				Play(UIToggle.current.value);
			}
		}

		private void Play(bool playDirection)
		{
			if (PanelRole != null)
			{
				PanelRole.PlayTutorialTween(panelType, tweenIndex, this, playDirection);
			}
			else
			{
				Debug.LogWarning("角色介面不存在，無法撥放跨界面教學Tween");
			}
		}
	}
}
