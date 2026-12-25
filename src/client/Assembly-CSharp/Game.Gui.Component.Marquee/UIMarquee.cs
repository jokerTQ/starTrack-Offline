using System;
using System.Collections;
using System.Collections.Generic;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Gui.Component.Marquee
{
	public class UIMarquee : MonoBehaviour
	{
		private class LabelPool
		{
			private UIMarqueeLabel _prefab;

			private List<UIMarqueeLabel> _pool = new List<UIMarqueeLabel>();

			private Transform UseTransform { get; set; }

			private Transform PoolTransform => _prefab.transform.parent;

			private bool HasLabel => _pool.Count > 0;

			public LabelPool(UIMarqueeLabel prefab, Transform parent)
			{
				_prefab = prefab;
				UseTransform = parent;
			}

			public UIMarqueeLabel GetLabel()
			{
				UIMarqueeLabel uIMarqueeLabel = ((!HasLabel) ? NewLabel() : PopPool());
				uIMarqueeLabel.transform.SetParent(UseTransform, worldPositionStays: false);
				return uIMarqueeLabel;
			}

			public void ResetLabel(UIMarqueeLabel label)
			{
				if (!_pool.Contains(label))
				{
					if (_pool.Count >= 10)
					{
						UnityEngine.Object.Destroy(label.gameObject);
						return;
					}
					_pool.Add(label);
					label.transform.SetParent(PoolTransform, worldPositionStays: false);
				}
			}

			private UIMarqueeLabel NewLabel()
			{
				return (UIMarqueeLabel)UnityEngine.Object.Instantiate(_prefab);
			}

			private UIMarqueeLabel PopPool()
			{
				UIMarqueeLabel result = _pool[_pool.Count - 1];
				_pool.RemoveAt(_pool.Count - 1);
				return result;
			}
		}

		[SerializeField]
		private UIMarqueeLabel _prefab;

		[SerializeField]
		[Range(0f, 5f)]
		private float _speed = 1f;

		[SerializeField]
		private float _gap = 20f;

		private LabelPool _pool;

		[SerializeField]
		private UIPanel _panel;

		private List<UIMarqueeLabel> _labels = new List<UIMarqueeLabel>();

		private LabelPool Pool
		{
			get
			{
				if (_pool == null)
				{
					_pool = new LabelPool(_prefab, base.transform);
				}
				return _pool;
			}
		}

		private UIPanel Panel
		{
			get
			{
				if (!_panel)
				{
					_panel = GetComponentInChildren<UIPanel>();
				}
				return _panel;
			}
		}

		private Vector3 StartPivot
		{
			get
			{
				Vector3 position = base.transform.position;
				position.x = Panel.GetViewSize().x * 0.5f;
				return position;
			}
		}

		private Vector3 EndPivot
		{
			get
			{
				Vector3 position = base.transform.position;
				position.x = Panel.GetViewSize().x * -0.5f;
				return position;
			}
		}

		private Vector3 Gap => new Vector3(_gap, 0f, 0f);

		private Vector3 Speed => new Vector3(_speed, 0f, 0f);

		private Vector3 CurrentStartPivot
		{
			get
			{
				Vector3 result = StartPivot;
				if (_labels.Count > 0)
				{
					UIMarqueeLabel uIMarqueeLabel = _labels[_labels.Count - 1];
					Vector3 vector = uIMarqueeLabel.EndPivot + Gap;
					if (vector.x > StartPivot.x)
					{
						result = vector;
					}
				}
				return result;
			}
		}

		public bool IsBusy { get; private set; }

		public void SendMsg(string text)
		{
			UIMarqueeLabel label = Pool.GetLabel();
			label.SetData(new MarqueeData(text));
			label.transform.localPosition = CurrentStartPivot;
			_labels.Add(label);
			if (!IsBusy)
			{
				PlayTweens(base.gameObject, 1);
			}
			IsBusy = true;
		}

		public void Skip()
		{
			if (IsBusy)
			{
				for (int i = 0; i < _labels.Count; i++)
				{
					Pool.ResetLabel(_labels[i]);
				}
				_labels.Clear();
				IsBusy = false;
				PlayTweens(base.gameObject, 99);
			}
		}

		private void LateUpdate()
		{
			UpdateLabel();
		}

		private void UpdateLabel()
		{
			if (_labels.Count < 1)
			{
				return;
			}
			UIMarqueeLabel uIMarqueeLabel = null;
			for (int i = 0; i < _labels.Count; i++)
			{
				_labels[i].transform.localPosition -= Speed;
				if (_labels[i].EndPivot.x < EndPivot.x)
				{
					uIMarqueeLabel = _labels[i];
				}
			}
			if ((bool)uIMarqueeLabel)
			{
				_labels.Remove(uIMarqueeLabel);
				Pool.ResetLabel(uIMarqueeLabel);
				if (_labels.Count == 0)
				{
					IsBusy = false;
					PlayTweens(base.gameObject, 99);
				}
			}
		}

		private void PlayTweens(GameObject target, int id, Action cb = null)
		{
			UITweener[] componentsInChildren = target.GetComponentsInChildren<UITweener>();
			if (componentsInChildren != null)
			{
				AddCallBack(componentsInChildren, id, cb);
				foreach (UITweener uITweener in componentsInChildren)
				{
					uITweener.enabled = false;
					uITweener.ResetToBeginning();
					if (uITweener.tweenGroup == id)
					{
						uITweener.Play(forward: true);
					}
				}
			}
			else
			{
				cb.SafeInvoke();
			}
		}

		private void AddCallBack(IList tweens, int id, Action cb)
		{
			if (cb == null)
			{
				return;
			}
			UITweener uITweener = null;
			float num = 0f;
			for (int i = 0; i < tweens.Count; i++)
			{
				UITweener uITweener2 = (UITweener)tweens[i];
				if (uITweener2.tweenGroup == id && uITweener2.delay + uITweener2.duration > num)
				{
					uITweener = uITweener2;
					num = uITweener2.delay + uITweener2.duration;
				}
			}
			if ((bool)uITweener)
			{
				EventDelegate eventDelegate = new EventDelegate(cb.Invoke);
				eventDelegate.oneShot = true;
				uITweener.AddOnFinished(eventDelegate);
			}
		}
	}
}
