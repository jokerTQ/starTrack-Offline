using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Gui.Component.Battle.Result
{
	public class UIPageCtrl : MonoBehaviour
	{
		[SerializeField]
		private UIPageFlip _page;

		[SerializeField]
		private UISlider _slider;

		[SerializeField]
		private UICenterOnChild _UICenterOnChild;

		private bool IsOnPageChageCB;

		private float StepValue
		{
			get
			{
				if (_slider.numberOfSteps != 0)
				{
					return 1f / (float)(_slider.numberOfSteps - 1);
				}
				return _slider.value;
			}
		}

		public void OnValueChange()
		{
			if ((bool)_page && (bool)_slider)
			{
				if (IsOnPageChageCB)
				{
					IsOnPageChageCB = false;
				}
				else
				{
					_page.ToPage((int)(_slider.value / StepValue));
				}
			}
		}

		private void Awake()
		{
			if (!_page)
			{
				_page = GetComponent<UIPageFlip>();
			}
			_page.AddCallBack(OnPageChage);
			if (!_slider)
			{
				_slider = GetComponentInChildren<UISlider>();
			}
		}

		private void Start()
		{
			_UICenterOnChild.Recenter();
		}

		private void Update()
		{
			HandleSliderCollider();
		}

		private void OnPageChage()
		{
			if ((bool)_page && (bool)_slider)
			{
				IsOnPageChageCB = true;
				_slider.value = StepValue * (float)_page.Page;
				_UICenterOnChild.Recenter();
			}
		}

		private void HandleSliderCollider()
		{
			if ((bool)_page && (bool)_slider && _slider.collider.enabled != _page.Active)
			{
				_slider.collider.enabled = _page.Active;
			}
		}
	}
}
