using System.Collections.Generic;
using Game.Battle.Role;
using Game.Battle.Role.Doll;
using Game.Core.Common.FSM;
using UnityEngine;

namespace Game.Battle.Skill
{
	public class SkillArea : MonoBehaviour
	{
		private bool IsHide;

		private bool IsStopMask;

		private IArea _target;

		private List<BattleUnit> _lastTargets = new List<BattleUnit>();

		private AreaColorCtrl _areaColor;

		private static readonly List<BattleUnit> EmptyHitTargets = new List<BattleUnit>();

		public EnMask Mask { get; set; }

		public SkillAreaSpec Spec { get; private set; }

		public SkillAreaCollider AreaCollider { get; private set; }

		public IArea Target
		{
			get
			{
				return _target;
			}
			set
			{
				_target = value;
				Update();
			}
		}

		public void StopMask()
		{
			IsStopMask = true;
			CloseTargetsMask();
		}

		public void HideMask()
		{
			HideTargetMask();
		}

		public void Show()
		{
			if (IsHide)
			{
				for (int i = 0; i < base.transform.childCount; i++)
				{
					base.transform.GetChild(i).gameObject.SetGoActive(bActive: true);
				}
				IsHide = false;
			}
		}

		public void Hide()
		{
			if (!IsHide)
			{
				for (int i = 0; i < base.transform.childCount; i++)
				{
					base.transform.GetChild(i).gameObject.SetGoActive(bActive: false);
				}
				IsHide = true;
			}
		}

		public void SetUpSpec(StateUserData userData, SkillAreaSpec skillAreaSpec)
		{
			if (Spec == null)
			{
				Spec = skillAreaSpec;
				AreaCollider = new SkillAreaCollider(userData, Spec);
			}
			SetAreaColor();
		}

		public List<BattleUnit> GetHitTargets()
		{
			if (Target != null)
			{
				return AreaCollider.GetHitTarget(Target);
			}
			return EmptyHitTargets;
		}

		private void Update()
		{
			if (!IsHide)
			{
				UpdateFollow();
				UpdateTargetsMask();
			}
		}

		private void UpdateFollow()
		{
			if (Target == null || Target.AreaTransform == null)
			{
				return;
			}
			if (Spec.EnShape == EnShape.Circle)
			{
				if (Spec.EnArea != 0)
				{
					base.transform.position = Target.AreaTransform.position;
				}
				return;
			}
			if (Spec.Skill.TargetInfo.SelectMap)
			{
				base.transform.position = Spec.Caster.DollPos;
			}
			base.transform.LookAt(Target.AreaTransform.position);
		}

		private void UpdateTargetsMask()
		{
			if (Mask != 0 && !IsStopMask)
			{
				CloseTargetsMask();
				_lastTargets = GetHitTargets();
				for (int i = 0; i < _lastTargets.Count; i++)
				{
					_lastTargets[i].AreaSelect(Mask);
				}
			}
		}

		private void CloseTargetsMask()
		{
			for (int i = 0; i < _lastTargets.Count; i++)
			{
				_lastTargets[i].UnAreaSelect(Mask);
			}
		}

		private void HideTargetMask()
		{
			for (int i = 0; i < _lastTargets.Count; i++)
			{
				_lastTargets[i].HideAreaSelect(Mask);
			}
		}

		private void SetAreaColor()
		{
			_areaColor = GetComponent<AreaColorCtrl>();
			if (Spec.Caster.GameTeam == EnTeam.Player)
			{
				if (Spec.Skill.TargetInfo.CastEnemy)
				{
					_areaColor.SetColor(EnKind.PlayerAttack);
				}
				else
				{
					_areaColor.SetColor(EnKind.PlayerSupport);
				}
			}
			else if (Spec.Skill.TargetInfo.CastEnemy)
			{
				_areaColor.SetColor(EnKind.EnemyAttack);
			}
			else
			{
				_areaColor.SetColor(EnKind.EnemySupport);
			}
		}
	}
}
