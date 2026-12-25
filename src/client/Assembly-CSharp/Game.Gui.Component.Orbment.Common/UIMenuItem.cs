using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	[RequireComponent(typeof(UIButton))]
	public class UIMenuItem : MonoBehaviour
	{
		[SerializeField]
		private int _id;

		[SerializeField]
		private UIDimmerBase _dimmer;

		private bool _dimmed;

		public int Id => _id;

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

		public Action<UIMenuItem> OnClicked { get; set; }

		public Action<UIMenuItem, bool> OnHovered { get; set; }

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
