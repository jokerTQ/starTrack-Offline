using Game.Core.Common;
using UnityEngine;

namespace Game.Gui.Component.Common.DynamicText
{
	public class UIDynamicText : MonoBehaviour
	{
		private UIFollow _follow;

		private UILabel _label;

		private TweenPosition _tPos;

		private TweenScale _tScale;

		private TweenAlpha _tAlpha;

		private PooledGameObject _poolObject;

		private PooledGameObject PoolObject
		{
			get
			{
				if (_poolObject == null)
				{
					_poolObject = GetComponent<PooledGameObject>();
				}
				return _poolObject;
			}
		}

		public void Play(Transform target, Camera camera, string text)
		{
			_follow.SetTarget(target, camera);
			_label.text = text;
			_tPos.enabled = true;
			_tScale.enabled = true;
			_tAlpha.enabled = true;
		}

		public void Recycle()
		{
			_tPos.ResetToBeginning();
			_tScale.ResetToBeginning();
			_tAlpha.ResetToBeginning();
			PoolObject.Recycle();
		}

		private void Awake()
		{
			_follow = GetComponent<UIFollow>();
			_label = GetComponentInChildren<UILabel>();
			_tPos = GetComponentInChildren<TweenPosition>();
			_tScale = GetComponentInChildren<TweenScale>();
			_tAlpha = GetComponentInChildren<TweenAlpha>();
		}
	}
}
