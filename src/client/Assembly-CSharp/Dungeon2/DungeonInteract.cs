using System.Collections.Generic;
using Game.Common.StatusFx;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using MovementEffects;
using UnityEngine;

namespace Dungeon2
{
	public class DungeonInteract : MonoBehaviour, IDungeonInteract, IDungeonUnit
	{
		private const string _OPEN = "open";

		private const string _CLOSE = "close";

		protected InteractInfo _info;

		private int _type;

		private Animator _animator;

		private bool _status;

		private IEnumerator<float> _enumerator;

		private InteractAnimeHandler _animeHandler;

		private TweenAudio[] _audios;

		protected virtual void Awake()
		{
			FindAnimator();
			FindAudios();
			_animator.SetBool("Status", _status);
		}

		private void OnEnable()
		{
			_animator.SetBool("Status", _status);
		}

		public string GetName()
		{
			return base.name;
		}

		public virtual bool CanInteract()
		{
			return true;
		}

		public bool GetStatus()
		{
			return _status;
		}

		private void OnDestroy()
		{
			if (_enumerator != null)
			{
				Timing.KillCoroutines(base.name);
			}
			_animator = null;
			_audios = null;
			_info = default(InteractInfo);
			_animeHandler = null;
		}

		public bool IsActive()
		{
			return base.gameObject.activeSelf;
		}

		public void SetAnimHandler(InteractAnimeHandler animeHandler)
		{
			_animeHandler = animeHandler;
			_animeHandler.SetInteract(this);
		}

		public int GetUnitType()
		{
			return _info.type;
		}

		public string GetUId()
		{
			return _info.uid;
		}

		public int GetIId()
		{
			return _info.sid;
		}

		public Vector3 GetForward()
		{
			return base.transform.forward;
		}

		public void Lock()
		{
			_info.isUnlock = false;
		}

		public bool IsUnlock()
		{
			return _info.isUnlock && !IsPlaying();
		}

		public void SetInfo(InteractInfo info)
		{
			_info = info;
		}

		public int GetSize()
		{
			return 1;
		}

		public Vector3 GetPosition()
		{
			return base.transform.localPosition;
		}

		public Transform GetTransform()
		{
			return base.transform;
		}

		public bool IsPlaying()
		{
			return _enumerator != null;
		}

		public void PlayAnime(bool status)
		{
			_status = status;
			if (_animator == null)
			{
				return;
			}
			if (_animator.GetBool("Status") == _status)
			{
				OnStatusTrig();
				OnAnimFinish();
			}
			else if (IsAnimatorOperatable())
			{
				DebugTool.Log("====== PlayAnim:{0}    status:{1}", base.name, _status);
				_enumerator = StartPlayAnime(_status);
				Timing.RunCoroutine(_enumerator, base.name);
			}
			else
			{
				OnStatusTrig();
				OnAnimFinish();
			}
			if (_audios != null && _audios.Length > 0)
			{
				for (int i = 0; i < _audios.Length; i++)
				{
					_audios[i].PlayForward();
					_audios[i].ResetToBeginning();
					_audios[i].PlayForward();
				}
			}
		}

		public InteractType GetInteractedType()
		{
			return _info.interactedType;
		}

		public void SetInteractedType(InteractType type)
		{
			_info.interactedType = type;
		}

		public void SetUnlock(bool isUnlock)
		{
			_info.isUnlock = isUnlock;
		}

		private IEnumerator<float> StartPlayAnime(bool status)
		{
			yield return Timing.WaitForSeconds(0f);
			_animator.SetTrigger("PlayAnime");
			yield return Timing.WaitForSeconds(0.3f);
			_animator.SetBool("Status", _status);
			OnStatusTrig();
			string stateName = ((!status) ? "close" : "open");
			bool isStateFinished2 = _animator.IsStateFinished(stateName);
			bool isState3 = _animator.IsState(stateName);
			float animeStateLength2 = _animator.GetStateLength();
			do
			{
				isState3 = _animator.IsState(stateName);
				yield return Timing.WaitForSeconds(0.3f);
			}
			while (!isState3);
			do
			{
				isStateFinished2 = _animator.IsStateFinished(stateName);
				isState3 = _animator.IsState(stateName);
				animeStateLength2 = _animator.GetStateLength();
				yield return Timing.WaitForSeconds(0.3f);
			}
			while (isState3 && !isStateFinished2 && animeStateLength2 > 0f);
			OnAnimFinish();
		}

		private bool IsAnimatorOperatable()
		{
			return _animator != null && base.gameObject.activeInHierarchy && _animator.runtimeAnimatorController != null;
		}

		private void FindAnimator()
		{
			if (!(_animator != null))
			{
				_animator = base.transform.GetComponent<Animator>();
				if (_animator == null)
				{
					_animator = base.transform.GetComponentInChildren<Animator>();
				}
			}
		}

		private void FindAudios()
		{
			if (_audios == null)
			{
				_audios = base.transform.GetComponents<TweenAudio>();
			}
		}

		private void OnStatusTrig()
		{
			if (_info.interactedUnlockType == InteractAnimeUnlockType.StatusTrig)
			{
				SingletonBase<DungeonManager>.Instance.UnlockInput(GetUId());
			}
			if (_animeHandler != null)
			{
				_animeHandler.DoStatusTrigAction(_status);
			}
		}

		private void OnAnimFinish()
		{
			if (_enumerator != null)
			{
				Timing.KillCoroutines(base.name);
			}
			_enumerator = null;
			if (_info.interactedUnlockType == InteractAnimeUnlockType.AnimeFinish)
			{
				SingletonBase<DungeonManager>.Instance.UnlockInput(GetUId());
			}
			if (_animeHandler != null)
			{
				_animeHandler.DoAction(_status);
			}
		}

		public void PlayFX(int enableFxId, List<int> oneShotFxList = null)
		{
			StatusFxCtrl component = GetComponent<StatusFxCtrl>();
			if (component == null)
			{
				return;
			}
			if (enableFxId != -1)
			{
				component.AddStatus(StatusFxUtil.StatusFxConf.GetStatusFx(enableFxId));
			}
			if (oneShotFxList != null)
			{
				for (int i = 0; i < oneShotFxList.Count; i++)
				{
					int id = oneShotFxList[i];
					component.AddStatus(StatusFxUtil.StatusFxConf.GetStatusFx(id));
				}
			}
		}
	}
}
