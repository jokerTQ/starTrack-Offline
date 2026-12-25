using System;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	[RequireComponent(typeof(BoxCollider))]
	public abstract class UIDimmerBase : MonoBehaviour
	{
		private bool _dimmed;

		private bool _dirty = true;

		public bool Dimmed
		{
			get
			{
				return _dimmed;
			}
			set
			{
				if (_dimmed != value || _dirty)
				{
					_dimmed = value;
					_dirty = false;
					base.gameObject.SetGoActive(_dimmed);
					OnDimmed(_dimmed);
				}
			}
		}

		public Action<UIDimmerBase> OnClicked { get; set; }

		public Action<UIDimmerBase, bool> OnHovered { get; set; }

		protected virtual void OnDimmed(bool dimmed)
		{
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
