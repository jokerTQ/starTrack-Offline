using TitanUtil;

namespace Game.Player.Status.Case
{
	public static class StatusCaseHandlerFactory
	{
		public static StatusCaseHandlerBase Create(Status status)
		{
			switch (status.Case)
			{
			case StatusCase.Basic:
				return new Basic(status);
			case StatusCase.GainHp:
				return new GainHp(status);
			case StatusCase.LoseHp:
				return new LoseHp(status);
			case StatusCase.GainEp:
				return new GainEp(status);
			case StatusCase.LoseEp:
				return new LoseEp(status);
			case StatusCase.GainCp:
				return new GainCp(status);
			case StatusCase.LoseCp:
				return new LoseCp(status);
			case StatusCase.GainDelay:
				return new GainDelay(status);
			case StatusCase.LoseDelay:
				return new LoseDelay(status);
			case StatusCase.IncreaseHpMax:
				return new IncreaseHpMax(status);
			case StatusCase.DecreaseHpMax:
				return new DecreaseHpMax(status);
			case StatusCase.IncreaseEpMax:
				return new IncreaseEpMax(status);
			case StatusCase.DecreaseEpMax:
				return new DecreaseEpMax(status);
			case StatusCase.IncreaseStr:
				return new IncreaseStr(status);
			case StatusCase.DecreaseStr:
				return new DecreaseStr(status);
			case StatusCase.IncreaseDef:
				return new IncreaseDef(status);
			case StatusCase.DecreaseDef:
				return new DecreaseDef(status);
			case StatusCase.IncreaseAts:
				return new IncreaseAts(status);
			case StatusCase.DecreaseAts:
				return new DecreaseAts(status);
			case StatusCase.IncreaseAdf:
				return new IncreaseAdf(status);
			case StatusCase.DecreaseAdf:
				return new DecreaseAdf(status);
			case StatusCase.IncreaseSpd:
				return new IncreaseSpd(status);
			case StatusCase.DecreaseSpd:
				return new DecreaseSpd(status);
			case StatusCase.IncreaseMov:
				return new IncreaseMov(status);
			case StatusCase.DecreaseMov:
				return new DecreaseMov(status);
			case StatusCase.IncreaseDex:
				return new IncreaseDex(status);
			case StatusCase.DecreaseDex:
				return new DecreaseDex(status);
			case StatusCase.IncreaseAgl:
				return new IncreaseAgl(status);
			case StatusCase.DecreaseAgl:
				return new DecreaseAgl(status);
			case StatusCase.IncreaseRng:
				return new IncreaseRng(status);
			case StatusCase.DecreaseRng:
				return new DecreaseRng(status);
			case StatusCase.IncreaseHit:
				return new IncreaseHit(status);
			case StatusCase.DecreaseHit:
				return new DecreaseHit(status);
			case StatusCase.IncreaseMiss:
				return new IncreaseMiss(status);
			case StatusCase.DecreaseMiss:
				return new DecreaseMiss(status);
			case StatusCase.IncreaseCritical:
				return new IncreaseCritical(status);
			case StatusCase.DecreaseCritical:
				return new DecreaseCritical(status);
			case StatusCase.IncreaseLuck:
				return new IncreaseLuck(status);
			case StatusCase.DecreaseLuck:
				return new DecreaseLuck(status);
			case StatusCase.IncreaseEarthAdd:
				return new IncreaseEarthAdd(status);
			case StatusCase.DecreaseEarthAdd:
				return new DecreaseEarthAdd(status);
			case StatusCase.IncreaseWaterAdd:
				return new IncreaseWaterAdd(status);
			case StatusCase.DecreaseWaterAdd:
				return new DecreaseWaterAdd(status);
			case StatusCase.IncreaseFireAdd:
				return new IncreaseFireAdd(status);
			case StatusCase.DecreaseFireAdd:
				return new DecreaseFireAdd(status);
			case StatusCase.IncreaseWindAdd:
				return new IncreaseWindAdd(status);
			case StatusCase.DecreaseWindAdd:
				return new DecreaseWindAdd(status);
			case StatusCase.IncreaseTimeAdd:
				return new IncreaseTimeAdd(status);
			case StatusCase.DecreaseTimeAdd:
				return new DecreaseTimeAdd(status);
			case StatusCase.IncreaseSpaceAdd:
				return new IncreaseSpaceAdd(status);
			case StatusCase.DecreaseSpaceAdd:
				return new DecreaseSpaceAdd(status);
			case StatusCase.IncreaseMirageAdd:
				return new IncreaseMirageAdd(status);
			case StatusCase.DecreaseMirageAdd:
				return new DecreaseMirageAdd(status);
			case StatusCase.IncreaseAllElementAdd:
				return new IncreaseAllElementAdd(status);
			case StatusCase.DecreaseAllElementAdd:
				return new DecreaseAllElementAdd(status);
			case StatusCase.IncreaseHitExtraRate:
				return new IncreaseHitExtraRate(status);
			case StatusCase.DecreaseHitExtraRate:
				return new DecreaseHitExtraRate(status);
			case StatusCase.IncreaseMissExtraRate:
				return new IncreaseMissExtraRate(status);
			case StatusCase.DecreaseMissExtraRate:
				return new DecreaseMissExtraRate(status);
			case StatusCase.IncreaseCriticalExtra:
				return new IncreaseCriticalExtra(status);
			case StatusCase.DecreaseCriticalExtra:
				return new DecreaseCriticalExtra(status);
			case StatusCase.IncreaseCriticalExtraRate:
				return new IncreaseCriticalExtraRate(status);
			case StatusCase.DecreaseCriticalExtraRate:
				return new DecreaseCriticalExtraRate(status);
			case StatusCase.IncreaseEarthEpCostRate:
				return new IncreaseEarthEpCostRate(status);
			case StatusCase.DecreaseEarthEpCostRate:
				return new DecreaseEarthEpCostRate(status);
			case StatusCase.IncreaseWaterEpCostRate:
				return new IncreaseWaterEpCostRate(status);
			case StatusCase.DecreaseWaterEpCostRate:
				return new DecreaseWaterEpCostRate(status);
			case StatusCase.IncreaseFireEpCostRate:
				return new IncreaseFireEpCostRate(status);
			case StatusCase.DecreaseFireEpCostRate:
				return new DecreaseFireEpCostRate(status);
			case StatusCase.IncreaseWindEpCostRate:
				return new IncreaseWindEpCostRate(status);
			case StatusCase.DecreaseWindEpCostRate:
				return new DecreaseWindEpCostRate(status);
			case StatusCase.IncreaseTimeEpCostRate:
				return new IncreaseTimeEpCostRate(status);
			case StatusCase.DecreaseTimeEpCostRate:
				return new DecreaseTimeEpCostRate(status);
			case StatusCase.IncreaseSpaceEpCostRate:
				return new IncreaseSpaceEpCostRate(status);
			case StatusCase.DecreaseSpaceEpCostRate:
				return new DecreaseSpaceEpCostRate(status);
			case StatusCase.IncreaseMirageEpCostRate:
				return new IncreaseMirageEpCostRate(status);
			case StatusCase.DecreaseMirageEpCostRate:
				return new DecreaseMirageEpCostRate(status);
			case StatusCase.IncreaseCpCostRate:
				return new IncreaseCpCostRate(status);
			case StatusCase.DecreaseCpCostRate:
				return new DecreaseCpCostRate(status);
			case StatusCase.IncreaseCpCostPoint:
				return new IncreaseCpCostPoint(status);
			case StatusCase.DecreaseCpCostPoint:
				return new DecreaseCpCostPoint(status);
			case StatusCase.IncreaseExpExtra:
				return new SepithBonus(status);
			case StatusCase.DecreaseExpExtra:
				return new SepithBonus(status);
			case StatusCase.IncreaseExpExtraRate:
				return new SepithBonus(status);
			case StatusCase.DecreaseExpExtraRate:
				return new SepithBonus(status);
			case StatusCase.IncreaseTotalDamageRate:
				return new IncreaseTotalDamageRate(status);
			case StatusCase.DecreaseTotalDamageRate:
				return new DecreaseTotalDamageRate(status);
			case StatusCase.IncreaseTotalDamagePoint:
				return new IncreaseTotalDamagePoint(status);
			case StatusCase.DecreaseTotalDamagePoint:
				return new DecreaseTotalDamagePoint(status);
			case StatusCase.IncreaseFinalAtkReduceRate:
				return new IncreaseFinalAtkReduceRate(status);
			case StatusCase.DecreaseFinalAtkReduceRate:
				return new DecreaseFinalAtkReduceRate(status);
			case StatusCase.IncreaseFinalAtkReducePoint:
				return new IncreaseFinalAtkReducePoint(status);
			case StatusCase.DecreaseFinalAtkReducePoint:
				return new DecreaseFinalAtkReducePoint(status);
			case StatusCase.DecreaseElementDamage:
				return new IncreaseElementDamage(status);
			case StatusCase.IncreaseElementDamage:
				return new DecreaseElementDamage(status);
			case StatusCase.DecreaseElementBeingDamaged:
				return new DecreaseElementBeingDamaged(status);
			case StatusCase.IncreaseElementBeingDamaged:
				return new IncreaseElementBeingDamaged(status);
			case StatusCase.DecreaseGainHp:
				return new DecreaseGainHp(status);
			case StatusCase.IncreaseGainHp:
				return new IncreaseGainHp(status);
			case StatusCase.ImmuneAnyDamage:
				return new ImmuneAnyDamage(status);
			case StatusCase.ReflectAnyDamage:
				return new ReflectAnyDamage(status);
			case StatusCase.ImmunePhysicalDamage:
				return new ImmunePhysicalDamage(status);
			case StatusCase.ReflectPhysicalDamage:
				return new ReflectPhysicalDamage(status);
			case StatusCase.ImmuneMagicalDamage:
				return new ImmuneMagicalDamage(status);
			case StatusCase.ReflectMagicalDamage:
				return new ReflectMagicalDamage(status);
			case StatusCase.BanCrafts:
				return new BanCrafts(status);
			case StatusCase.BanArts:
				return new BanArts(status);
			case StatusCase.BanItems:
				return new BanItems(status);
			case StatusCase.Stun:
				return new Stun(status);
			case StatusCase.Petrify:
				return new Petrify(status);
			case StatusCase.Chaos:
				return new Chaos(status);
			case StatusCase.Blind:
				return new Blind(status);
			case StatusCase.Flee:
				return new Flee(status);
			case StatusCase.Sleep:
				return new Sleep(status);
			case StatusCase.Toxic:
				return new Toxic(status);
			case StatusCase.Burn:
				return new Burn(status);
			case StatusCase.Freeze:
				return new Freeze(status);
			case StatusCase.Invisible:
				return new Invisible(status);
			case StatusCase.ImmediateDeath:
				return new ImmediateDeath(status);
			case StatusCase.Resurrect:
				return new Resurrect(status);
			case StatusCase.ImmuneDeath:
				return new ImmuneDeath(status);
			case StatusCase.InterruptSpellingSkill:
				return new InterruptSpellingSkill(status);
			case StatusCase.IncreaseAllEpCostRate:
				return new IncreaseAllEpCostRate(status);
			case StatusCase.DecreaseAllEpCostRate:
				return new DecreaseAllEpCostRate(status);
			case StatusCase.IncreaseSkillTarry:
				return new IncreaseSkillTarry(status);
			case StatusCase.DecreaseSkillTarry:
				return new DecreaseSkillTarry(status);
			case StatusCase.IncreaseAllElementSkillTarry:
				return new IncreaseAllElementSkillTarry(status);
			case StatusCase.DecreaseAllElementSkillTarry:
				return new DecreaseAllElementSkillTarry(status);
			case StatusCase.IncreaseSkillHealingAmount:
				return new IncreaseSkillHealingAmount(status);
			case StatusCase.DecreaseSkillHealingAmount:
				return new DecreaseSkillHealingAmount(status);
			case StatusCase.IncreaseTotalDamageBySkillType:
				return new IncreaseTotalDamageBySkillType(status);
			case StatusCase.IncreaseTotalDamageByIncreaseHp:
				return new IncreaseTotalDamageByIncreaseHp(status);
			case StatusCase.IncreaseTotalDamageByDecreaseHp:
				return new IncreaseTotalDamageByDecreaseHp(status);
			case StatusCase.IncreaseTotalDamageIfOvercoming:
				return new IncreaseTotalDamageIfOvercoming(status);
			case StatusCase.IncreaseSpellingTarry:
				return new IncreaseSpellingTarry(status);
			case StatusCase.DecreaseSpellingTarry:
				return new DecreaseSpellingTarry(status);
			case StatusCase.IncreaseAllElementSpellingTarry:
				return new IncreaseAllElementSpellingTarry(status);
			case StatusCase.DecreaseAllElementSpellingTarry:
				return new DecreaseAllElementSpellingTarry(status);
			case StatusCase.ItemBuff:
				return new ItemBuff(status);
			case StatusCase.ItemRemain:
				return new ItemRemain(status);
			case StatusCase.DamageByCasterAttr:
				return new DamageByCasterAttr(status);
			case StatusCase.IncreaseDropRoll:
				return new IncreaseDropRoll(status);
			case StatusCase.IncreaseCriticalDamage:
				return new IncreaseCriticalDamage(status);
			case StatusCase.HurtConvertToHp:
				return new HurtConvertToHp(status);
			case StatusCase.DamageConvertToHpPassive:
				return new DamageConvertToHpPassive(status);
			case StatusCase.DamageConvertToEpPassive:
				return new DamageConvertToEpPassive(status);
			case StatusCase.DamageConvertToCpPassive:
				return new DamageConvertToCpPassive(status);
			case StatusCase.DamageConvertToHp:
				return new DamageConvertToHp(status);
			case StatusCase.DamageConvertToEp:
				return new DamageConvertToEp(status);
			case StatusCase.DamageConvertToCp:
				return new DamageConvertToCp(status);
			case StatusCase.SingleTaunt:
				return new SingleTaunt(status);
			case StatusCase.AreaTaunt:
				return new AreaTaunt(status);
			case StatusCase.IgnoreShield:
				return new IgnoreShield(status);
			case StatusCase.SepithBonus:
				return new SepithBonus(status);
			case StatusCase.GiftBoxReward:
				return new GiftBoxReward(status);
			case StatusCase.IncreaseRetreatRate:
				return new IncreaseRetreatRate(status);
			case StatusCase.DecreaseRetreatRate:
				return new DecreaseRetreatRate(status);
			case StatusCase.Observe:
				return new Observe(status);
			default:
				Log.Warn("Trying to create unknown status case handler '{0}'", status.Case);
				return null;
			}
		}
	}
}
