using System;
using Game.Common.Button;
using UnityEngine;

namespace Game.Gui.Component.Colosseum
{
	public class UIRankSetting : MonoBehaviour
	{
		[SerializeField]
		private ConfirmBtn[] settingBtns;

		public void Init()
		{
			for (int i = 0; i < settingBtns.Length; i++)
			{
				settingBtns[i].Init();
				settingBtns[i].CoolDownSeconds = 2.1f;
			}
		}

		public void AddOnClickRankRequestBtnCB(int index, Action callback)
		{
			index = Mathf.Clamp(index, 0, settingBtns.Length - 1);
			settingBtns[index].AddOnClickBtnCB(callback);
		}
	}
}
