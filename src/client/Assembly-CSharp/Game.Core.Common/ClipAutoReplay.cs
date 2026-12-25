using UnityEngine;

namespace Game.Core.Common
{
	public class ClipAutoReplay : MonoBehaviour
	{
		private Animator _anim;

		private void Awake()
		{
			_anim = GetComponent<Animator>();
		}

		private void Update()
		{
			if (!(_anim != null))
			{
				return;
			}
			AnimatorStateInfo currentAnimatorStateInfo = _anim.GetCurrentAnimatorStateInfo(0);
			if (currentAnimatorStateInfo.normalizedTime >= 1f)
			{
				AnimationInfo animationInfo = _anim.GetCurrentAnimationClipState(0)[0];
				if (currentAnimatorStateInfo.IsName(animationInfo.clip.name))
				{
					_anim.CrossFade(animationInfo.clip.name, 0f, -1, 0f);
				}
			}
		}
	}
}
