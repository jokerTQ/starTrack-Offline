using System;
using System.Collections.Generic;
using Game.Battle.Role;
using UnityEngine;

namespace Game.Battle.Skill
{
	public class SkillAreaSpec
	{
		private static Dictionary<EnArea, SkillAreaData> _dataPool = new Dictionary<EnArea, SkillAreaData>(EnAreaComparer.CommInst);

		private BattleUnitManager _unitManager;

		public BattleUnit Caster { get; private set; }

		public SkillInfo Skill { get; private set; }

		public List<BattleUnit> Opponents => SkillTargetUtil.GetSkillTargets(Caster, _unitManager.Units, Skill.TargetInfo.Cast);

		public EnArea EnArea
		{
			get
			{
				try
				{
					return Skill.TargetInfo.Area;
				}
				catch (Exception ex)
				{
					Debug.LogError(ex.Message + ex.StackTrace, Caster.Doll);
					return EnArea.None;
				}
			}
		}

		public float Rng => Skill.Rng;

		public Vector3 StartPos { get; set; }

		public EnShape EnShape { get; private set; }

		public Vector3 Scale { get; private set; }

		public SkillAreaSpec(BattleUnit caster, BattleUnitManager unitManager)
		{
			Skill = caster.CurrSelectSkill;
			Caster = caster;
			_unitManager = unitManager;
			StartPos = caster.DollPos;
			SetSpecSetting(EnArea);
		}

		public static void ClearStaticRef()
		{
			_dataPool.Clear();
		}

		public static SkillAreaData GetAreaData(EnArea area)
		{
			SkillAreaData value = null;
			if (!_dataPool.TryGetValue(area, out value))
			{
				value = new SkillAreaData(area);
				_dataPool.Add(area, value);
			}
			return value;
		}

		private void SetSpecSetting(EnArea area)
		{
			switch (area)
			{
			case EnArea.None:
				SetAreaDetail(0f);
				break;
			case EnArea.FullMap:
				SetAreaDetail(30f);
				break;
			case EnArea.Single:
				SetAreaDetail(1f);
				break;
			case EnArea.Circle0:
				SetAreaDetail(4f);
				break;
			case EnArea.Circle1:
				SetAreaDetail(6f);
				break;
			case EnArea.Circle2:
				SetAreaDetail(8f);
				break;
			case EnArea.Circle3:
				SetAreaDetail(10f);
				break;
			case EnArea.Circle4:
				SetAreaDetail(12f);
				break;
			case EnArea.Circle5:
				SetAreaDetail(14f);
				break;
			case EnArea.Circle6:
				SetAreaDetail(16f);
				break;
			case EnArea.Rectangle1:
				SetAreaDetail(EnShape.Rectangle, 1.2f);
				break;
			case EnArea.Rectangle2:
				SetAreaDetail(EnShape.Rectangle, 2.4f);
				break;
			case EnArea.Rectangle3:
				SetAreaDetail(EnShape.Rectangle, 3.6000001f);
				break;
			case EnArea.Rectangle4:
				SetAreaDetail(EnShape.Rectangle, 4.8f);
				break;
			case EnArea.Rectangle5:
				SetAreaDetail(EnShape.Rectangle, 6f);
				break;
			case EnArea.Rectangle6:
				SetAreaDetail(EnShape.Rectangle, 7.2000003f);
				break;
			case EnArea.Rectangle7:
				SetAreaDetail(EnShape.Rectangle, 14.400001f);
				break;
			case EnArea.Rectangle8:
				SetAreaDetail(EnShape.Rectangle, 20.400002f);
				break;
			default:
				SetAreaDetail(EnShape.None, 0f);
				break;
			}
		}

		private void SetAreaDetail(float areaWidth)
		{
			SetAreaDetail(EnShape.Circle, areaWidth * 1.2f);
		}

		private void SetAreaDetail(EnShape shape, float areaWidth)
		{
			EnShape = shape;
			switch (shape)
			{
			case EnShape.Circle:
				Scale = new Vector3(areaWidth, areaWidth, areaWidth);
				break;
			case EnShape.Rectangle:
				Scale = new Vector3(areaWidth, 1f, Rng * 1.2f);
				break;
			default:
				Scale = default(Vector3);
				break;
			}
		}
	}
}
