using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Gui.Component.Battle.Result
{
	public class UICutInCtrl : MonoBehaviour
	{
		public const string In = "Level_up_in";

		public const string Out = "Level_up_out";

		[SerializeField]
		private GameObject _ani_LvUp;

		[FormerlySerializedAs("HotPoint")]
		[SerializeField]
		private Transform HardPoint;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private GameObject _lvUpSprite;

		[SerializeField]
		private UILabel _text;

		[SerializeField]
		private List<string> _notes;

		private GameObject _cutIn;

		private Action _revert;

		private bool _showLvUp = true;

		private int _countNote;

		[SerializeField]
		private float _duration = 0.5f;

		private float Counter { get; set; }

		private bool Timer { get; set; }

		private Action TimeOut { get; set; }

		public Action OnFinish { get; set; }

		public bool ShowLvUp
		{
			get
			{
				return _showLvUp;
			}
			set
			{
				_showLvUp = value;
				_lvUpSprite.SetGoActive(value);
			}
		}

		public void SetCutIn(GameObject cutIn, Action revert)
		{
			if (_revert != null)
			{
				_revert();
			}
			_cutIn = cutIn;
			_cutIn.transform.SetParent(HardPoint, worldPositionStays: false);
			_revert = revert;
		}

		public void SetNotes(List<string> notes)
		{
			if (notes != null)
			{
				_notes = notes;
			}
		}

		public void Play()
		{
			_countNote = 0;
			_ani_LvUp.SetGoActive(bActive: true);
			StartTime(ShowText);
		}

		private void Awake()
		{
			if (!HardPoint)
			{
				HardPoint = base.transform;
			}
		}

		private void Update()
		{
			UpdateTime();
		}

		private void OnDestroy()
		{
			_cutIn = null;
			_revert = null;
			TimeOut = null;
			OnFinish = null;
		}

		private void ShowText()
		{
			if (_countNote < _notes.Count)
			{
				_text.text = _notes[_countNote];
				_countNote++;
				_animator.SetTrigger("Level_up_in");
				StartTime(ShowText);
			}
			else
			{
				_animator.SetTrigger("Level_up_out");
				StartTime(PlayEnd);
			}
		}

		private void PlayEnd()
		{
			_ani_LvUp.SetGoActive(bActive: false);
			if (OnFinish != null)
			{
				OnFinish();
			}
		}

		private void StartTime(Action callback)
		{
			InitTime();
			TimeOut = callback;
			Timer = true;
		}

		private void InitTime()
		{
			Counter = 0f;
			Timer = false;
		}

		private void UpdateTime()
		{
			if (Timer)
			{
				if (Counter < _duration)
				{
					Counter += Time.deltaTime;
					return;
				}
				InitTime();
				TimeOut();
			}
		}
	}
}
