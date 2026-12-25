using System;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIRewardSetting : MonoBehaviour
	{
		private Action<int> onClickBtnCb;

		[SerializeField]
		private GameObject[] rewardBtns;

		public void Init()
		{
			for (int i = 0; i < rewardBtns.Length; i++)
			{
				UIEventListener.Get(rewardBtns[i]).onClick = CbOnClickBtn;
			}
		}

		public void AddOnClickRewardTypeBtnCb(Action<int> callback)
		{
			onClickBtnCb = (Action<int>)Delegate.Combine(onClickBtnCb, callback);
		}

		private void CbOnClickBtn(GameObject go)
		{
			for (int i = 0; i < rewardBtns.Length; i++)
			{
				if (rewardBtns[i] == go && onClickBtnCb != null)
				{
					onClickBtnCb(i);
					break;
				}
			}
		}
	}
}
