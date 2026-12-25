using Game.Battle.Skill.Cinematic.Util;
using Game.Core.Extension;
using TitanUtil;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Timeline
{
	public sealed class BscFxTimeline : BscTimeline
	{
		private GameObject _go;

		private ParticleSystem[] _particles;

		private bool _particlePlayed;

		private int _emissionStartFrame;

		private int _emissionEndFrame;

		public override bool AutoRollbackSupport => false;

		public override bool ConcurrencySupport => false;

		public int EmissionStartFrame
		{
			get
			{
				return _emissionStartFrame;
			}
			set
			{
				_emissionStartFrame = Mathf.Clamp(value, 0, base.NumFrames);
			}
		}

		public int EmissionEndFrame
		{
			get
			{
				return _emissionEndFrame;
			}
			set
			{
				_emissionEndFrame = Mathf.Clamp(value, _emissionStartFrame, base.NumFrames);
			}
		}

		public BscFxTimeline(BscFxTimelineData data = null)
			: base(BscTimelineType.Fx, data)
		{
			_go = null;
			_particles = null;
			_particlePlayed = false;
			EmissionStartFrame = ((data != null) ? data.EmissionStartFrame : 0);
			EmissionEndFrame = ((!(data != null)) ? base.NumFrames : data.EmissionEndFrame);
		}

		public new GameObject GetAffectedTarget()
		{
			GameObject gameObject = BscUtil.TryGetGameObject(base.GetAffectedTarget());
			if (gameObject == null)
			{
				Log.Warn("Target '{0}' is not '{1}'", base.ParentTrack.AffectedTargetUid, typeof(GameObject).Name);
			}
			return gameObject;
		}

		protected override void OnTimelineReset()
		{
			_go = null;
			_particles = null;
			_particlePlayed = false;
		}

		protected override void OnTimelineEnter()
		{
			_go = GetAffectedTarget();
			if (!(_go == null))
			{
				_go.SetGoActive(bActive: true);
				_particles = _go.GetComponentsInChildren<ParticleSystem>();
			}
		}

		protected override void OnTimelineTick()
		{
			if (!(_go == null))
			{
				if (!base.IsForwarding && !_particlePlayed)
				{
					PlayParticlesBasedOnCurrentTime();
					_particlePlayed = true;
				}
				if (_particlePlayed)
				{
					EnableOrDisableEmission();
				}
			}
		}

		protected override void OnTimelineLeave()
		{
			if (!(_go == null))
			{
				_particles.Map(delegate(ParticleSystem particle)
				{
					particle.Stop(withChildren: false);
				});
				_go.SetGoActive(bActive: false);
			}
		}

		protected override BscTimelineData OnSerialize()
		{
			BscFxTimelineData bscFxTimelineData = ScriptableObject.CreateInstance<BscFxTimelineData>();
			bscFxTimelineData.EmissionStartFrame = EmissionStartFrame;
			bscFxTimelineData.EmissionEndFrame = EmissionEndFrame;
			return bscFxTimelineData;
		}

		private void PlayParticlesBasedOnCurrentTime()
		{
			_particles.Map(delegate(ParticleSystem particle)
			{
				particle.Simulate(base.Time, withChildren: false, restart: true);
				if (particle.IsAlive(withChildren: false))
				{
					particle.Play(withChildren: false);
				}
			});
		}

		private void EnableOrDisableEmission()
		{
			bool flag = base.Time >= BscUtil.FrameToTime(EmissionStartFrame) && base.Time <= BscUtil.FrameToTime(EmissionEndFrame);
			_particles.Map(delegate(ParticleSystem particle)
			{
				particle.enableEmission = flag;
			});
		}
	}
}
