using System;
using System.Collections.Generic;
using Game.Battle.Role;
using Game.Battle.Skill;
using MovementEffects;
using UnityEngine;

namespace Game.Common.Role.Doll
{
	public class SpellBehavior : DollBehaviour<SpellArgs>
	{
		private FxSpellCtrl _fxSpell;

		private Action _playEndAction;

		private CoroutineHandle _spellCorHandler;

		public FxSpellCtrl FxSpell
		{
			get
			{
				return _fxSpell;
			}
			set
			{
				_fxSpell = value;
				_fxSpell.transform.parent = base.transform;
			}
		}

		public void ForcedEndSpell()
		{
			BattleUnit unit = base.Args.Unit;
			unit.RemoveSpellFx();
			if (Timing.IsRunning(_spellCorHandler))
			{
				Timing.KillCoroutines(_spellCorHandler);
				if (_playEndAction != null)
				{
					_playEndAction();
				}
			}
		}

		protected override void OnExecute()
		{
			BattleUnit unit = base.Args.Unit;
			ObjectFollow spellFx = FxSpell.GetSpellFx(base.Args.Skill.Element, unit.BodyType);
			if (!spellFx)
			{
				Debug.LogError(base.Args.Skill.Name + "技能無法取得可用的ObjectFollow!");
			}
			else
			{
				unit.AddSpellFx(spellFx);
			}
			unit.Doll.LookAt(base.Args.Aimpoint);
			_playEndAction = base.Args.OnPlayEnd;
			_spellCorHandler = Timing.RunCoroutine(Wait());
		}

		private IEnumerator<float> Wait()
		{
			float fWaitTime = 1.5f;
			if (BR.GShortenBsc)
			{
				fWaitTime = Mathf.Max(b: fWaitTime - fWaitTime * (float)BR.GShortenBscSpellReady / 100f, a: Time.deltaTime);
			}
			yield return Timing.WaitForSeconds(fWaitTime);
			base.Args.OnPlayEnd();
		}
	}
}
