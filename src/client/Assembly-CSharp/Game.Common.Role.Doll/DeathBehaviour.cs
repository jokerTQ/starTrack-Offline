using System.Collections.Generic;
using Game.Battle;
using Game.Battle.Cameras;
using Game.Battle.Role;
using Game.Battle.Skill.Cinematic;
using Game.Battle.Skill.Cinematic.Timeline;
using Game.Core.Extension;
using MovementEffects;
using UnityEngine;

namespace Game.Common.Role.Doll
{
	public class DeathBehaviour : DollBehaviour<DeathArgs>
	{
		private const float _alpha_decrease_time = 0.2f;

		private const float _alpha_decrease_value = 0.06f;

		private GameObject CameraCenter;

		private Shader _oShader = Shader.Find("Sugiyama/Toon/Color_UJ");

		private Shader _nShader = Shader.Find("Sugiyama/Toon/Color_UJ_Alpha");

		private EnBCState CameraState => (base.Args.DeathLength == 1) ? EnBCState.NVDirectState : EnBCState.DeathState;

		public BatCameraCtrl BatCamera { get; set; }

		public BattleUnitManager UnitManager { get; set; }

		public void ForcedEndDeath()
		{
			for (int i = 0; i < base.Args.DeathLength; i++)
			{
				BattleUnit unit = base.Args.GetUnit(i);
				if (unit.GameTeam == EnTeam.Player)
				{
					unit.Doll.PlayDead();
				}
				else
				{
					UnitManager.DestroyUnit(unit);
				}
			}
		}

		private void Start()
		{
			CameraCenter = new GameObject("Death Camera Center");
			CameraCenter.transform.parent = base.gameObject.transform;
			CameraCenter.transform.position = Vector3.zero;
		}

		protected override void OnExecute()
		{
			CameraCenter.transform.position = base.Args.CameraCenter;
			BatCamera.Target = CameraCenter.transform;
			BatCamera.ChangeState(CameraState);
			PlayStart();
		}

		private void PlayStart()
		{
			BatCamera.OnApproachStopCB = null;
			for (int i = 0; i < base.Args.DeathLength; i++)
			{
				BattleUnit unit = base.Args.GetUnit(i);
				BscDirector director = base.Args.GetDirector(unit);
				BscPlayCmd bscPlayCmd = new BscPlayCmd(GetType());
				bscPlayCmd.SetTrackTargetsToOverride(BscTrackKind.Caster, unit.Doll);
				bscPlayCmd.OnTakeBegan = Began;
				bscPlayCmd.OnTag = Tag;
				bscPlayCmd.OnStopped = Stopped;
				director.Play(bscPlayCmd);
			}
		}

		private void Began(BscDirector bsc, bool isFirstTake, bool isLastTake)
		{
			BattleUnit unit = base.Args.GetUnit(bsc);
			if (unit.GameTeam != 0)
			{
				DoChangeShader();
				if (!IsInvoking("DoAlphaDecrement"))
				{
					InvokeRepeating("DoAlphaDecrement", 0f, 0.2f);
				}
			}
		}

		private void Tag(BscDirector bsc, BscTagKind kind, BscTagData data)
		{
			if (kind == BscTagKind.SkillEnd)
			{
				OnSkillEnd();
			}
		}

		private void OnSkillEnd()
		{
			if (!base.Args.IsLast)
			{
				base.Args.OnPlayEnd.SafeInvoke();
			}
		}

		private void Stopped(BscDirector bsc)
		{
			BattleUnit unit = base.Args.GetUnit(bsc);
			if (unit.GameTeam == EnTeam.Player)
			{
				unit.Doll.PlayDead();
			}
			else
			{
				Invoke("DoCancelInvoke", 1f);
			}
			Object.Destroy(bsc.gameObject);
			if (base.Args.IsLast)
			{
				Timing.RunCoroutine(DeathEnd());
			}
		}

		private void DoChangeShader()
		{
			for (int i = 0; i < base.Args.DeathLength; i++)
			{
				BattleUnit unit = base.Args.GetUnit(i);
				if (unit.GameTeam != 0)
				{
					List<UnityEngine.Material> materials = unit.Doll.MaterialCtrl.Materials;
					ChangeShader(materials);
					GameObject gameObject = unit.Doll.gameObject.transform.FindChild("shadow").gameObject;
					if (gameObject != null)
					{
						gameObject.SetGoActive(bActive: false);
					}
				}
			}
		}

		private void ChangeShader(List<UnityEngine.Material> mats)
		{
			Color color = default(Color);
			for (int i = 0; i < mats.Count && !(mats[i] == null); i++)
			{
				mats[i].shader = _nShader;
				color = mats[i].GetColor("_Alpha");
				color.a = 1f;
				mats[i].SetColor("_Alpha", color);
			}
		}

		private void DoAlphaDecrement()
		{
			for (int i = 0; i < base.Args.DeathLength; i++)
			{
				BattleUnit unit = base.Args.GetUnit(i);
				if (unit.GameTeam != 0)
				{
					List<UnityEngine.Material> materials = unit.Doll.MaterialCtrl.Materials;
					AlphaDecrement(materials);
				}
			}
		}

		private void AlphaDecrement(List<UnityEngine.Material> mats)
		{
			Color color = default(Color);
			for (int i = 0; i < mats.Count && !(mats[i] == null); i++)
			{
				color = mats[i].GetColor("_Alpha");
				if (color.a <= 0f)
				{
					break;
				}
				color.a -= 0.06f;
				mats[i].SetColor("_Alpha", color);
			}
		}

		private void DoCancelInvoke()
		{
			for (int i = 0; i < base.Args.DeathLength; i++)
			{
				BattleUnit unit = base.Args.GetUnit(i);
				if (unit.GameTeam != 0)
				{
					UnitManager.DestroyUnit(unit);
				}
			}
			CancelInvoke("DoAlphaDecrement");
			if (base.Args.IsLast)
			{
				base.Args.OnPlayEnd.SafeInvoke();
			}
		}

		private IEnumerator<float> DeathEnd()
		{
			yield return Timing.WaitForSeconds(1f);
			base.Args.OnPlayEnd.SafeInvoke();
		}
	}
}
