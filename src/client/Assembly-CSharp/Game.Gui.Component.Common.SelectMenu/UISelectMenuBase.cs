using System.Collections.Generic;
using Game.HotKey;
using UnityEngine;

namespace Game.Gui.Component.Common.SelectMenu
{
	public abstract class UISelectMenuBase : MonoBehaviour, IShowHide
	{
		[SerializeField]
		private UIPanel _menuPanel;

		[SerializeField]
		private UISelectButton _selectBtnPefab;

		[SerializeField]
		protected Vector3 _space;

		[SerializeField]
		private UISlider _scrollBar;

		[SerializeField]
		private bool _useKey = true;

		[SerializeField]
		protected UILabel _msg;

		protected List<UISelectButton> _selectBtns = new List<UISelectButton>();

		private TweenScale _tweenIn;

		private bool _block;

		private float _recordScorllValue;

		protected Vector3 StartPos => _selectBtnPefab.transform.localPosition;

		protected int Index { get; set; }

		private float ScorllValue
		{
			get
			{
				return _scrollBar.value;
			}
			set
			{
				_scrollBar.value = value;
				_recordScorllValue = _scrollBar.value;
			}
		}

		private bool IsScorllModify => !(Mathf.Abs(_recordScorllValue - ScorllValue) <= float.Epsilon);

		private int ClipVisitableAmount => (int)(_menuPanel.height / _space.y);

		private bool HasScroll => _selectBtns.Count > ClipVisitableAmount;

		private float ScrollGap => (!HasScroll) ? 0f : (1f / (float)(_selectBtns.Count - ClipVisitableAmount));

		public bool EnableInput
		{
			get
			{
				return _useKey;
			}
			set
			{
				_useKey = value;
			}
		}

		public void Show(object obj = null)
		{
			_block = true;
			if ((bool)_tweenIn)
			{
				_tweenIn.ResetToBeginning();
				_tweenIn.Play(forward: true);
			}
			else
			{
				base.transform.localScale = Vector3.one;
			}
			base.gameObject.SetGoActive(bActive: true);
			OnShow(obj);
		}

		public void Hide(object obj = null)
		{
			if ((bool)_tweenIn)
			{
				_tweenIn.ResetToBeginning();
				_tweenIn.Play(forward: false);
			}
			OnHide();
		}

		private void Awake()
		{
			_selectBtnPefab.gameObject.SetGoActive(bActive: false);
			_tweenIn = GetComponent<TweenScale>();
			OnAwake();
			Hide();
		}

		private void Start()
		{
			OnStart();
		}

		private void Update()
		{
			if (_block)
			{
				_block = false;
				return;
			}
			if (EnableInput)
			{
				if (Input.GetKeyUp(HotKeyManager.Instance.GetKeyCode(3, 302)))
				{
					SelectPrevious();
				}
				if (Input.GetKeyUp(HotKeyManager.Instance.GetKeyCode(3, 301)))
				{
					SelectNext();
				}
				if (Input.GetKeyUp(HotKeyManager.Instance.GetKeyCode(1, 202)))
				{
					Select();
				}
			}
			OnUpdate();
		}

		protected abstract void OnAwake();

		protected abstract void OnStart();

		protected virtual void OnMenuEnable()
		{
		}

		protected virtual void OnMenuDisable()
		{
		}

		protected abstract void OnUpdate();

		protected abstract void OnClick(UISelectButton btn);

		protected abstract void OnHover(UISelectButton btn, bool isOver);

		protected abstract void OnShow(object obj);

		protected abstract void OnHide();

		protected UISelectButton CreateBtn(Vector3 pos)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(_selectBtnPefab.gameObject);
			gameObject.transform.SetParent(_menuPanel.transform, worldPositionStays: false);
			gameObject.transform.localPosition = pos;
			gameObject.SetGoActive(bActive: true);
			UISelectButton component = gameObject.GetComponent<UISelectButton>();
			component.Index = _selectBtns.Count;
			component.OnClickCB = Click;
			component.OnHoverCB = OnHover;
			_selectBtns.Add(component);
			return component;
		}

		private void Click(UISelectButton btn)
		{
			if (btn != null)
			{
				Index = btn.Index;
			}
			OnClick(btn);
		}

		private void Hover(UISelectButton btn, bool isOver)
		{
			if (btn != null && isOver)
			{
				Index = btn.Index;
			}
			OnHover(btn, isOver);
		}

		private void CallHide()
		{
			Hide();
		}

		protected void ResetScrollPosition()
		{
			ScorllValue = 0f;
			UIScrollView component = _menuPanel.GetComponent<UIScrollView>();
			if (component != null)
			{
				component.ResetPosition();
			}
		}

		protected void ClearSelectBtn()
		{
			ScorllValue = 0f;
			_scrollBar.ForceUpdate();
			for (int i = 0; i < _selectBtns.Count; i++)
			{
				Object.Destroy(_selectBtns[i].gameObject);
			}
			_selectBtns.Clear();
			Index = 0;
		}

		protected void Select()
		{
			if (_selectBtns.Count > 0 && Index < _selectBtns.Count && IsVisible(_selectBtns[Index].gameObject))
			{
				SimulateNGUIClick(_selectBtns[Index].gameObject);
			}
		}

		protected void SelectPrevious()
		{
			if (_selectBtns.Count > 0 && Index > 0 && IsVisible(_selectBtns[Index].gameObject))
			{
				for (int i = 0; i < _selectBtns.Count; i++)
				{
					SimulateNGUIHover(_selectBtns[i].gameObject, hover: false);
				}
				Index--;
				SimulateNGUIHover(_selectBtns[Index].gameObject, hover: true);
				FoucsSelectButton(-1);
			}
		}

		protected void SelectNext()
		{
			if (_selectBtns.Count > 0 && Index < _selectBtns.Count - 1 && IsVisible(_selectBtns[Index].gameObject))
			{
				for (int i = 0; i < _selectBtns.Count; i++)
				{
					SimulateNGUIHover(_selectBtns[i].gameObject, hover: false);
				}
				Index++;
				SimulateNGUIHover(_selectBtns[Index].gameObject, hover: true);
				FoucsSelectButton(1);
			}
		}

		protected void SimulateNGUIHover(GameObject go, bool hover)
		{
			go.SendMessage("OnHover", hover, SendMessageOptions.DontRequireReceiver);
		}

		protected void SimulateNGUIClick(GameObject go)
		{
			go.SendMessage("OnClick", null, SendMessageOptions.DontRequireReceiver);
		}

		private void FoucsSelectButton(int sign)
		{
			if (IsScorllModify)
			{
				if (sign > 0)
				{
					ScorllValue = (float)(Index - 2) * ScrollGap;
				}
				else
				{
					ScorllValue = (float)Index * ScrollGap;
				}
			}
			if (!IsVisible(_selectBtns[Index].gameObject))
			{
				ScorllValue += ScrollGap * (float)sign;
			}
		}

		private bool IsVisible(GameObject go)
		{
			Camera camera = NGUITools.FindCameraForLayer(go.layer);
			Collider collider = go.collider;
			Vector3 inPos = camera.WorldToScreenPoint(collider.bounds.center);
			if (UICamera.Raycast(inPos))
			{
				return (bool)UICamera.lastHit.collider && UICamera.lastHit.collider == collider;
			}
			return false;
		}
	}
}
