using System;
using Game.Core.Event;
using UnityEngine;

namespace Game.Res.Common
{
	[RequireComponent(typeof(Animator))]
	public class AnimatorCtrl : MonoBehaviour
	{
		private AnimatorData _currData;

		private AnimatePerform _animatePerform;

		private AnimatorStateInfo _info;

		private float _lastNormalizedTime;

		private bool _isLeave;

		private bool _isPerformEnter;

		private bool _isPerformLeave;

		private EventDispatcher<AnimatorEvent> _event;

		public AnimatorConf Conf { get; set; }

		public Animator Animator { get; private set; }

		private string CurrState { get; set; }

		private string LastState { get; set; }

		private bool IsSetParameter { get; set; }

		public EventDispatcher<AnimatorEvent> Event
		{
			get
			{
				if (_event == null)
				{
					_event = new EventDispatcher<AnimatorEvent>();
				}
				return _event;
			}
		}

		public void SetBool(string name, bool value)
		{
			IsSetParameter = true;
			Animator.SetBool(name, value);
		}

		public void SetFloat(string name, float value)
		{
			IsSetParameter = true;
			Animator.SetFloat(name, value);
		}

		public void SetInteger(string name, int value)
		{
			IsSetParameter = true;
			Animator.SetInteger(name, value);
		}

		public void SetTrigger(string name)
		{
			IsSetParameter = true;
			Animator.SetTrigger(name);
		}

		private void Awake()
		{
			Animator = GetComponent<Animator>();
			Conf = GetComponent<AnimatorConf>();
			CurrState = string.Empty;
			LastState = string.Empty;
		}

		private void Update()
		{
			UpdateData();
			if (_currData != null)
			{
				_info = Animator.GetCurrentAnimatorStateInfo(0);
				AnimatorListener();
			}
		}

		private void OnDestroy()
		{
			if (_event != null)
			{
				_event.Dispose();
			}
			_event = null;
		}

		private void UpdateData()
		{
			if ((bool)Animator)
			{
				string text = Animator.runtimeAnimatorController.name;
				text = text.Split(new string[1] { "(Clone)" }, StringSplitOptions.None)[0];
				_currData = Conf.GetData(text);
			}
			else
			{
				_currData = null;
			}
		}

		private void AnimatorListener()
		{
			for (int i = 0; i < _currData.StatesName.Count; i++)
			{
				if (_info.IsName(_currData.StatesName[i]))
				{
					CurrState = _currData.StatesName[i];
				}
			}
			if (LastState != CurrState)
			{
				_lastNormalizedTime = 0f;
				if (!_isLeave)
				{
					Event.Dispatch(2, new AnimatorEvent(LastState));
					_isLeave = true;
				}
				_animatePerform = _currData.GetPerform(LastState);
				if (_animatePerform != null && !_isPerformLeave && _animatePerform.EndState == LastState)
				{
					Event.Dispatch(4, new AnimatorEvent(_animatePerform, LastState));
					_isPerformLeave = true;
				}
				LastState = CurrState;
				if (IsSetParameter)
				{
					_isPerformEnter = false;
					_isPerformLeave = false;
				}
				_isLeave = false;
				Event.Dispatch(1, new AnimatorEvent(CurrState));
				if (_currData.GetPerform(CurrState) != null && _animatePerform != null)
				{
					AnimatePerform perform = _currData.GetPerform(CurrState);
					if (_animatePerform.StartState != perform.StartState)
					{
						_isPerformEnter = false;
						_isPerformLeave = false;
					}
				}
				_animatePerform = _currData.GetPerform(CurrState);
				if (_animatePerform != null && !_isPerformEnter && _animatePerform.StartState == CurrState)
				{
					Event.Dispatch(3, new AnimatorEvent(_animatePerform, CurrState));
					_isPerformEnter = true;
				}
			}
			else if (_info.loop)
			{
				if (_info.normalizedTime - _lastNormalizedTime >= 1f)
				{
					if (_lastNormalizedTime == 0f)
					{
						Event.Dispatch(2, new AnimatorEvent(LastState));
						_animatePerform = _currData.GetPerform(LastState);
						if (_animatePerform != null && !_isPerformLeave && _animatePerform.EndState == LastState)
						{
							Event.Dispatch(4, new AnimatorEvent(_animatePerform, LastState));
							_isPerformLeave = true;
						}
						Event.Dispatch(1, new AnimatorEvent(CurrState));
					}
					else
					{
						Event.Dispatch(2, new AnimatorEvent(LastState));
						Event.Dispatch(1, new AnimatorEvent(CurrState));
					}
				}
				_lastNormalizedTime = (int)_info.normalizedTime;
			}
			else if (_info.normalizedTime >= 1f)
			{
				if (!_isLeave)
				{
					Event.Dispatch(2, new AnimatorEvent(LastState));
					_isLeave = true;
				}
				_animatePerform = _currData.GetPerform(LastState);
				if (_animatePerform != null && !_isPerformLeave && _animatePerform.EndState == LastState)
				{
					Event.Dispatch(4, new AnimatorEvent(_animatePerform, LastState));
					_isPerformLeave = true;
				}
			}
		}
	}
}
