using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	[RequireComponent(typeof(UIButton))]
	public abstract class UISlotBase : MonoBehaviour
	{
		[SerializeField]
		private UIQuartzBase _quartz;

		[SerializeField]
		private UIDimmerBase _dimmer;

		public int Slot { get; set; }

		public UIQuartzBase Quartz => _quartz;

		public bool Dimmed
		{
			get
			{
				return _dimmer != null && _dimmer.Dimmed;
			}
			set
			{
				if (_dimmer != null)
				{
					_dimmer.Dimmed = value;
				}
			}
		}

		public Action<UISlotBase> OnClicked { get; set; }

		public Action<UISlotBase, bool> OnHovered { get; set; }

		public Action<UISlotBase, UIDimmerBase> OnDimmerClicked { get; set; }

		public Action<UISlotBase, UIDimmerBase, bool> OnDimmerHovered { get; set; }

		private void OnDimmerClickedDo(UIDimmerBase dimmer)
		{
			OnDimmerClicked.SafeInvoke(this, dimmer);
		}

		private void OnDimmerHoveredDo(UIDimmerBase dimmer, bool isOver)
		{
			OnDimmerHovered.SafeInvoke(this, dimmer, isOver);
		}

		private void Awake()
		{
			if (_dimmer != null)
			{
				UIDimmerBase dimmer = _dimmer;
				dimmer.OnClicked = (Action<UIDimmerBase>)Delegate.Combine(dimmer.OnClicked, new Action<UIDimmerBase>(OnDimmerClickedDo));
				UIDimmerBase dimmer2 = _dimmer;
				dimmer2.OnHovered = (Action<UIDimmerBase, bool>)Delegate.Combine(dimmer2.OnHovered, new Action<UIDimmerBase, bool>(OnDimmerHoveredDo));
			}
		}

		private void OnClick()
		{
			OnClicked.SafeInvoke(this);
		}

		private void OnHover(bool isOver)
		{
			OnHovered.SafeInvoke(this, isOver);
		}
	}
}
