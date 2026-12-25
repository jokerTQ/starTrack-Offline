using System.Collections.Generic;
using Game.Battle.Cameras;
using Game.Battle.Fx;
using Game.Battle.Map;
using Game.Battle.Skill;
using Game.Battle.Skill.Cinematic;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Battle.TimeLine;
using Game.Common.Curve;
using Game.Common.Role.Doll;
using Game.Common.StatusFx;
using Game.Common.Tween;
using Game.Core.Common.FSM;
using Game.Core.Util;
using Game.Gui.Panel;
using Game.Player.Battle;
using MovementEffects;
using UnityEngine;

namespace Game.Battle.Role.Doll
{
	public abstract class AttackBehavior : DollBehaviour<AttackArgs>
	{
		[SerializeField]
		private float _distance = 5f;

		private GameObject CameraCenter;

		protected BattleDoll _attackerDoll;

		private Dictionary<BattleDoll, List<DamageArgs>> _attackeeDamages;

		[SerializeField]
		private float _duration = 2f;

		protected FxParser FxParser;

		protected float PerformDuration
		{
			get
			{
				return _duration;
			}
			set
			{
				_duration = value;
			}
		}

		protected EnBCState CameraView
		{
			get
			{
				List<Vector3> list = new List<Vector3>();
				for (int i = 0; i < base.Args.Data.Damages.Count; i++)
				{
					if (base.Args.Data.Damages[i].KnockbackPoint != null)
					{
						list.Add(MapManager.GetTilePosition(base.Args.Data.Damages[i].KnockbackPoint));
					}
					else
					{
						list.Add(base.Args.Data.Damages[i].Defender.DollPos);
					}
				}
				Vector3 massCenter = Vector3Util.GetMassCenter(list);
				float b = Vector3.Distance(base.Args.Data.Attacker.DollPos, massCenter);
				float num = Mathf.Max(base.Args.Distance, b);
				return (!(num < _distance)) ? EnBCState.AttackViewState : EnBCState.NVLinearState;
			}
		}

		protected PanelBattle PanelBattle { get; private set; }

		protected BatCameraCtrl BatCamera { get; private set; }

		protected SkillAreaCtrl AreaCtrl { get; private set; }

		protected MapManager MapManager { get; private set; }

		protected TimeLineManager TimeLineManager { get; private set; }

		protected TeamCtrl TeamCtrl { get; private set; }

		public void SetUserData(StateUserData data)
		{
			PanelBattle = data.Get<PanelBattle>("PanelBattle");
			BatCamera = data.Get<BatCameraCtrl>("CameraCtrl");
			AreaCtrl = data.Get<SkillAreaCtrl>("SkillAreaCtrl");
			MapManager = data.Get<MapManager>("MapManager");
			TimeLineManager = data.Get<TimeLineManager>("TimeLineManager");
			TeamCtrl = data.Get<TeamCtrl>("TeamCtrl");
		}

		public void ForcedEndAttack()
		{
			base.Args.Director.Stop();
			FixBscScirptKnockback();
			BatCamera.gameObject.SetGoActive(bActive: true);
			PanelBattle.SpaceRevertUI();
			if (!base.Args.Data.Attacker.IsSpell)
			{
				_attackerDoll.StopSpell();
			}
			Timing.RunCoroutine(OnStop());
		}

		protected virtual void Awake()
		{
			FxParser = new FxParser();
		}

		protected virtual void Start()
		{
			CameraCenter = new GameObject("Camera Center");
			CameraCenter.transform.parent = base.gameObject.transform;
			CameraCenter.transform.position = Vector3.zero;
		}

		protected sealed override void OnExecute()
		{
			FxParser.Init(BatCamera.camera, PanelBattle);
			BatCamera.Target = ((!base.Args.Data.IsMapCenter) ? base.Args.Data.Attacker.Doll.CameraHP : CameraCenter.transform);
			BatCamera.ChangeState(EnBCState.NVLinearState);
			if (base.Args.NeedCamera)
			{
				BatCamera.OnApproachStopCB = PlayStart;
			}
			else
			{
				PlayStart();
			}
		}

		protected abstract void OnSkillStart();

		protected abstract void OnSkillEnd();

		protected abstract IEnumerator<float> OnStop();

		private void PlayStart()
		{
			if (base.Args.NeedCamera)
			{
				BatCamera.OnApproachStopCB = null;
				BatCamera.ChangeState(EnBCState.PerformState);
			}
			_attackerDoll = base.Args.Data.Attacker.Doll;
			_attackeeDamages = SkillUtil.NormalizeDamages(base.Args.Data, base.Args.Director.NumHits);
			AttackerLookAimpoint();
			if (base.Args.Data.IsItem)
			{
				_attackerDoll.PlayUseItem();
			}
			OnSkillStart();
			BscPlayCmd bscPlayCmd = new BscPlayCmd();
			bscPlayCmd.SetTrackTargetsToOverride(BscTrackKind.Caster, base.Args.BscCaster);
			bscPlayCmd.SetTrackTargetsToOverride(BscTrackKind.Cutin, base.Args.BscCasterCutIn);
			bscPlayCmd.SetTrackTargetsToOverride(BscTrackKind.Opponent, base.Args.BscOpponents);
			bscPlayCmd.SetTrackTargetsToOverride(BscTrackKind.Camera, BatCamera);
			bscPlayCmd.SkillAimpoint = SkillUtil.NormalizeSkillAimpoint(base.Args.Data);
			bscPlayCmd.OnTakeBegan = Began;
			bscPlayCmd.OnTakeEnded = Ended;
			bscPlayCmd.OnHit = BscHit;
			bscPlayCmd.OnKnockback = BscKnockback;
			bscPlayCmd.OnTag = BscTag;
			bscPlayCmd.OnStopped = BscStopped;
			base.Args.Director.Play(bscPlayCmd);
		}

		private void Began(BscDirector bsc, bool isFirstTake, bool isLastTake)
		{
			if (bsc.CinemaKind == BscCinemaKind.BoardSkill)
			{
				BatCamera.gameObject.SetGoActive(bActive: true);
				PanelBattle.SpaceRevertUI();
			}
			else
			{
				BatCamera.gameObject.SetGoActive(bActive: false);
				PanelBattle.SpaceHideUI();
			}
		}

		private void Ended(BscDirector bsc, bool isFirstTake, bool isLastTake)
		{
		}

		private void BscHit(BscDirector bsc, Object arg, Object opponent)
		{
			if (bsc.CinemaKind != BscCinemaKind.SpaceSkill)
			{
				OnHit(PopAttackeeDamage((BattleDoll)opponent));
			}
		}

		private void OnHit(DamageArgs hitee)
		{
			if (hitee != null)
			{
				if (!hitee.Defender.IsFreeze)
				{
					LookAttacker(hitee);
					PlayInjured(hitee);
				}
				ShowFloatingText(hitee);
				ShowHpBar(hitee);
			}
		}

		private void BscKnockback(BscDirector bsc, float time, Object opponent)
		{
			if (bsc.CinemaKind != BscCinemaKind.SpaceSkill)
			{
				OnKnockback(base.Args.GetDamageArgs((BattleDoll)opponent), time);
			}
		}

		private void OnKnockback(DamageArgs hitee, float time)
		{
			BscKnockback(hitee, time);
		}

		private void BscTag(BscDirector bsc, BscTagKind kind, BscTagData data)
		{
			if (kind == BscTagKind.SkillEnd)
			{
				OnSkillEnd();
			}
		}

		private void BscStopped(BscDirector bsc)
		{
			FixBscScirptKnockback();
			BatCamera.gameObject.SetGoActive(bActive: true);
			PanelBattle.SpaceRevertUI();
			if (!base.Args.Data.Attacker.IsSpell)
			{
				_attackerDoll.StopSpell();
			}
			Timing.RunCoroutine(OnStop());
		}

		private void FixBscScirptKnockback()
		{
			if (!MapManager)
			{
				return;
			}
			if ((bool)base.Args.Data.Attacker.Doll)
			{
				base.Args.Data.Attacker.Doll.transform.position = MapManager.GetTilePosition(base.Args.Data.Attacker.Deployment.Center);
			}
			for (int i = 0; i < base.Args.Data.Damages.Count; i++)
			{
				if (base.Args.Data.Damages[i].KnockbackPoint != null)
				{
					Vector3 tilePosition = MapManager.GetTilePosition(base.Args.Data.Damages[i].KnockbackPoint);
					base.Args.Data.Damages[i].Defender.Doll.transform.position = tilePosition;
				}
			}
		}

		private DamageArgs PopAttackeeDamage(BattleDoll doll)
		{
			List<DamageArgs> value = null;
			DamageArgs result = null;
			if (_attackeeDamages.TryGetValue(doll, out value) && value.Count > 0)
			{
				result = value[0];
				value.RemoveAt(0);
			}
			return result;
		}

		protected void OnEndFx()
		{
			_attackerDoll.PlayCpFx();
			for (int i = 0; i < base.Args.Data.Damages.Count; i++)
			{
				BattleUnit defender = base.Args.Data.Damages[i].Defender;
				BattleDoll doll = base.Args.Data.Damages[i].Defender.Doll;
				DamageArgs damageArgs = base.Args.Data.Damages[i];
				doll.PlayCpFx();
				ShowHpBar(damageArgs);
				for (int j = 0; j < damageArgs.status.Count; j++)
				{
					StatusData statusData = damageArgs.status[j];
					PanelBattle.IconCtrl.HandleStatus(defender, statusData);
					if (statusData.status.HasFx())
					{
						if (statusData.Add)
						{
							doll.AddStatusFx(StatusFxUtil.StatusFxConf.GetStatusFx(statusData.status.Fx));
						}
						else if (statusData.Remove)
						{
							doll.RemoveStatusFx(StatusFxUtil.StatusFxConf.GetStatusFx(statusData.status.Fx));
						}
					}
				}
				PanelBattle.IconCtrl.UpdateBarVisiable(defender);
				if (damageArgs.IsResurrect)
				{
					TeamCtrl.RemoveMember(defender);
					TeamCtrl.AddMember(defender);
					defender.IsDeath = false;
					defender.Doll.PlayRecover();
				}
				if (damageArgs.IsCancelSpell && defender.IsSpell)
				{
					AreaCtrl.RemoveArea(defender);
				}
			}
		}

		protected void ShowFloatingText()
		{
			FxSet fxSet = FxParser.Parse(base.Args.Data.Damages);
			for (int i = 0; i < fxSet.FTDatas.Count; i++)
			{
				PanelBattle.FloatingText.CloneAndPlay(fxSet.FTDatas[i]);
			}
		}

		protected void ShowFloatingText(DamageArgs arg)
		{
			FxSet fxSet = FxParser.Parse(new List<DamageArgs> { arg });
			for (int i = 0; i < fxSet.FTDatas.Count; i++)
			{
				PanelBattle.FloatingText.CloneAndPlay(fxSet.FTDatas[i]);
			}
		}

		protected void ShowHpBar(DamageArgs arg)
		{
			if (arg.IsHit && arg.HasHP)
			{
				PanelBattle.BattleHpBarCtrl.PlayHpBar(arg.Defender);
			}
		}

		protected void LookAttacker(DamageArgs arg)
		{
			if (arg.IsHit && base.Args.Data.Skill.IsInjured && !arg.Defender.IsSpell)
			{
				arg.Defender.Doll.LookAt(_attackerDoll.transform.position);
			}
		}

		protected void PlayInjured(DamageArgs arg)
		{
			if (arg.IsHit && base.Args.Data.Skill.IsInjured)
			{
				arg.Defender.Doll.PlayInjured();
			}
		}

		protected void BscKnockback(DamageArgs arg, float time)
		{
			if (arg != null && arg.KnockbackPoint != null)
			{
				Vector3 tilePosition = MapManager.GetTilePosition(arg.KnockbackPoint);
				SimpleTweenerUtil.TweenPositionTo(arg.Defender.Doll.gameObject, tilePosition, time, SimpleEaseCurve.EaseType.EaseOutExpo);
			}
		}

		private void AttackerLookAimpoint()
		{
			if (base.Args.Data.Damages.Count <= 0)
			{
				return;
			}
			bool flag = true;
			for (int i = 0; i < base.Args.Data.Damages.Count; i++)
			{
				if (base.Args.Data.Damages[i].Defender == base.Args.Data.Attacker)
				{
					flag = false;
				}
			}
			if (flag)
			{
				_attackerDoll.LookAt(base.Args.Data.Aimpoint);
			}
		}
	}
}
