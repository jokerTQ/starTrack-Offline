using UnityEngine;

namespace Game.Core.Extension
{
	public static class AnimatorExtension
	{
		public static bool IsStatePlaying(this Animator anim, string stateName, int stateLayer = 0)
		{
			AnimatorStateInfo currentAnimatorStateInfo = anim.GetCurrentAnimatorStateInfo(stateLayer);
			if (currentAnimatorStateInfo.IsName(stateName))
			{
				return currentAnimatorStateInfo.loop || currentAnimatorStateInfo.normalizedTime < 1f;
			}
			return false;
		}

		public static bool IsStateFinished(this Animator anim, string stateName, int stateLayer = 0)
		{
			AnimatorStateInfo currentAnimatorStateInfo = anim.GetCurrentAnimatorStateInfo(stateLayer);
			if (currentAnimatorStateInfo.IsName(stateName))
			{
				return !currentAnimatorStateInfo.loop && currentAnimatorStateInfo.normalizedTime >= 1f;
			}
			return false;
		}

		public static float GetStateNormalizedTime(this Animator anim, int stateLayer = 0)
		{
			return anim.GetCurrentAnimatorStateInfo(stateLayer).normalizedTime;
		}

		public static float GetStateLength(this Animator anim, int stateLayer = 0)
		{
			return anim.GetCurrentAnimatorStateInfo(stateLayer).length;
		}

		public static bool IsState(this Animator anim, string stateName, int stateLayer = 0)
		{
			return anim.GetCurrentAnimatorStateInfo(stateLayer).IsName(stateName);
		}
	}
}
