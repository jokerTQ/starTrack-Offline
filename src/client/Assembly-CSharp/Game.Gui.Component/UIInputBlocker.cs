using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component
{
	public class UIInputBlocker : MonoBehaviour
	{
		private enum BlockType
		{
			Activated,
			Alpha,
			Scaling
		}

		private static List<UIInputBlocker> Blockers = new List<UIInputBlocker>();

		[SerializeField]
		private BlockType _type;

		[SerializeField]
		private UIRect _target;

		private bool _isRegistered;

		private bool IsActivated
		{
			get
			{
				if (_type != 0)
				{
					return false;
				}
				return base.isActiveAndEnabled;
			}
		}

		private bool IsAlpha
		{
			get
			{
				if (_type != BlockType.Alpha)
				{
					return false;
				}
				if (!_target)
				{
					Debug.LogWarning("the target must have set UIPanel or UIWidget");
					return false;
				}
				return _target.alpha >= 0.01f;
			}
		}

		private bool IsScaling
		{
			get
			{
				if (_type != BlockType.Scaling)
				{
					return false;
				}
				if (Mathf.Abs(base.transform.lossyScale.x) < 1E-05f || Mathf.Abs(base.transform.lossyScale.y) < 1E-05f)
				{
					return false;
				}
				return true;
			}
		}

		private bool NeedBlock => IsActivated || IsAlpha || IsScaling;

		public static bool IsBlock => Blockers.Count > 0;

		private void OnDisable()
		{
			RemoveBlock();
		}

		private void Update()
		{
			if (NeedBlock)
			{
				AddBlock();
			}
			else
			{
				RemoveBlock();
			}
		}

		private void AddBlock()
		{
			if (!_isRegistered)
			{
				_isRegistered = true;
				Blockers.Add(this);
			}
		}

		private void RemoveBlock()
		{
			if (_isRegistered)
			{
				_isRegistered = false;
				Blockers.Remove(this);
			}
		}
	}
}
