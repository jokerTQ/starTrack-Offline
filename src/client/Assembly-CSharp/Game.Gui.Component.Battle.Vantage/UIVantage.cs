using System;
using System.Collections;
using System.Collections.Generic;
using Game.Player.Battle;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Battle.Vantage
{
	public class UIVantage : MonoBehaviour
	{
		private Dictionary<EnCombatState, UIVantageType> _pool;

		private Dictionary<EnCombatState, UIVantageType> Pool
		{
			get
			{
				if (_pool == null)
				{
					_pool = new Dictionary<EnCombatState, UIVantageType>(EnCombatStateComparer.CommInst);
					UIVantageType[] componentsInChildren = GetComponentsInChildren<UIVantageType>();
					foreach (UIVantageType uIVantageType in componentsInChildren)
					{
						if (!_pool.ContainsKey(uIVantageType.State))
						{
							_pool.Add(uIVantageType.State, uIVantageType);
							continue;
						}
						Log.Warn("There already have {0}, check out!!", uIVantageType.State);
					}
				}
				return _pool;
			}
		}

		public Action OnFinish { get; set; }

		public void Play(EnCombatState combatState)
		{
			if (!Pool.ContainsKey(combatState))
			{
				OnPlayEndCB();
			}
			else
			{
				PlayTweens(Pool[combatState].gameObject, 1);
			}
		}

		private void PlayTweens(GameObject target, int id)
		{
			UITweener[] componentsInChildren = target.GetComponentsInChildren<UITweener>();
			if (componentsInChildren != null)
			{
				AddCallBack(componentsInChildren, id);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if (componentsInChildren[i].tweenGroup == id)
					{
						componentsInChildren[i].ResetToBeginning();
						componentsInChildren[i].Play(forward: true);
					}
				}
			}
			else
			{
				OnPlayEndCB();
			}
		}

		private void AddCallBack(IList tweens, int id)
		{
			UITweener uITweener = null;
			float num = 0f;
			for (int i = 0; i < tweens.Count; i++)
			{
				UITweener uITweener2 = (UITweener)tweens[i];
				if (uITweener2.tweenGroup == id && uITweener2.delay + uITweener2.duration > num)
				{
					uITweener = uITweener2;
					num = uITweener2.delay + uITweener2.duration;
				}
			}
			if ((bool)uITweener)
			{
				EventDelegate eventDelegate = new EventDelegate(OnPlayEndCB);
				eventDelegate.oneShot = true;
				uITweener.AddOnFinished(eventDelegate);
			}
		}

		private void OnPlayEndCB()
		{
			if (OnFinish != null)
			{
				OnFinish();
			}
		}
	}
}
