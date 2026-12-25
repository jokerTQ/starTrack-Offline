using System.Collections.Generic;
using Game.Common.Role.Doll;
using Game.Res.Audio;
using UnityEngine;

namespace Game.Battle.Role.Doll
{
	public class BattleDoll : DollBase
	{
		public class State
		{
			public const string Idle = "bat_idle";
		}

		private bool _selected;

		private BattleDollMaterialCtrl _materialCtrl;

		private RoleCpFxCtrl _cpFxCtrl;

		private Transform _topHP;

		private Transform _cameraHP;

		private Transform _bottomHP;

		private Transform _shadowHP;

		public float AnimatorSpeed
		{
			get
			{
				return _animator.speed;
			}
			set
			{
				_animator.speed = value;
			}
		}

		public bool Selected
		{
			get
			{
				return _selected;
			}
			set
			{
				_selected = value;
				if (_selected)
				{
					_materialCtrl.AddMask(EnMask.Current);
				}
				else
				{
					_materialCtrl.RemoveMask(EnMask.Current);
				}
			}
		}

		public BattleDollMaterialCtrl MaterialCtrl => _materialCtrl;

		public Transform TopHP
		{
			get
			{
				if (!_topHP && (bool)_hpConf)
				{
					_topHP = _hpConf.GetHp("hp_top").Hp;
				}
				return (!_topHP) ? base.transform : _topHP;
			}
		}

		public Transform CameraHP
		{
			get
			{
				if (!_cameraHP && (bool)_hpConf)
				{
					_cameraHP = _hpConf.GetHp("CameraTarget").Hp;
				}
				return (!_cameraHP) ? base.transform : _cameraHP;
			}
		}

		public Transform BottomHP
		{
			get
			{
				if (!_bottomHP)
				{
					_bottomHP = CreateHotPoint("hp_bottom", new Vector3(0f, -0.5f, 0f));
				}
				return (!_bottomHP) ? base.transform : _bottomHP;
			}
		}

		public Transform ShadowHP
		{
			get
			{
				if (!_shadowHP && (bool)_hpConf)
				{
					_shadowHP = _hpConf.GetHp("Bip001").Hp;
				}
				return (!_shadowHP) ? base.transform : _shadowHP;
			}
		}

		public AudioRes VoiAwait { get; set; }

		public AudioRes VoiSpell { get; set; }

		public AudioRes VoiCast { get; set; }

		public AudioRes VoiItem { get; set; }

		public AudioRes VoiWound1 { get; set; }

		public AudioRes VoiWound2 { get; set; }

		public AudioRes VoiDown { get; set; }

		public AudioRes VoiVictory1 { get; set; }

		public AudioRes VoiVictory2 { get; set; }

		public void AddMask(EnMask mask)
		{
			_materialCtrl.AddMask(mask);
		}

		public void RemoveMask(EnMask mask)
		{
			_materialCtrl.RemoveMask(mask);
		}

		public void RemoveLastMask()
		{
			_materialCtrl.RemoveLastMask();
		}

		public void PlayLand()
		{
			_animator.SetTrigger("Land");
		}

		public void StartSpell()
		{
			if (base.IsAnimator && !_animator.GetBool("ArtsLoop"))
			{
				_animator.SetTrigger("Arts");
				_animator.SetBool("ArtsLoop", value: true);
				PlayAudio(VoiSpell);
			}
		}

		public void StopSpell()
		{
			if (base.IsAnimator && _animator.GetBool("ArtsLoop"))
			{
				_animator.SetBool("ArtsLoop", value: false);
			}
		}

		public void PlayCast()
		{
			PlayAudio(VoiCast);
		}

		public void PlayDead()
		{
			_animator.SetTrigger("Dead");
			PlayAudio(VoiDown);
		}

		public void PlayRecover()
		{
			_animator.SetTrigger("Recover");
		}

		public void PlayUseItem()
		{
			PlayAudio(VoiItem);
		}

		public void PlayCheerUp()
		{
			PlayAudio(VoiAwait);
		}

		public void PlayVictory(bool voice)
		{
			_animator.SetTrigger("Victory");
			if (voice)
			{
				RandomPlayAudio(VoiVictory1, VoiVictory2);
			}
		}

		public void PlayCpFx()
		{
			if (_cpFxCtrl == null)
			{
				_cpFxCtrl = GetComponent<RoleCpFxCtrl>();
			}
			if (!(_cpFxCtrl == null))
			{
				_cpFxCtrl.Play();
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_materialCtrl = base.gameObject.AddComponent<BattleDollMaterialCtrl>();
		}

		private Transform CreateHotPoint(string name, Vector3 v3)
		{
			GameObject gameObject = new GameObject(name);
			gameObject.transform.parent = base.transform;
			gameObject.transform.localPosition = v3;
			return gameObject.transform;
		}

		protected override void OnInjured()
		{
			RandomPlayAudio(VoiWound1, VoiWound2);
		}

		private void RandomPlayAudio(params AudioRes[] audios)
		{
			List<AudioRes> list = new List<AudioRes>();
			for (int i = 0; i < audios.Length; i++)
			{
				if (audios[i] != null)
				{
					list.Add(audios[i]);
				}
			}
			if (list.Count >= 1)
			{
				int index = Random.Range(0, list.Count);
				PlayAudio(list[index]);
			}
		}

		private void PlayAudio(AudioRes audio)
		{
			if (audio != null)
			{
				audio.PlayCtrl.Play();
			}
		}
	}
}
