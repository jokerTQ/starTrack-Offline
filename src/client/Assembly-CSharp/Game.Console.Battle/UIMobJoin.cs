using System.Collections.Generic;
using MovementEffects;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UIMobJoin : MonoBehaviour
	{
		[SerializeField]
		private UIGrid _grid;

		private bool _isInit = true;

		private List<UIMobTab> Tabs;

		public BattleConsoleData BCData { get; set; }

		public void UpdateMenu()
		{
			if (_isInit)
			{
				Timing.RunCoroutine(Init());
			}
			else
			{
				RefreshBtns();
			}
		}

		private IEnumerator<float> Init()
		{
			_isInit = false;
			yield return Timing.WaitForOneFrame;
			Tabs = new List<UIMobTab>(_grid.GetComponentsInChildren<UIMobTab>());
			for (int i = 0; i < Tabs.Count; i++)
			{
				Tabs[i].IsGroup = false;
				Tabs[i].OnClickCb = OnMobClickToRemove;
			}
			RefreshBtns();
		}

		private void OnMobClickToRemove(int id)
		{
			BCData.JoinIds.Remove(id);
			RefreshBtns();
		}

		private void RefreshBtns()
		{
			int num = 0;
			for (int i = 0; i < Tabs.Count; i++)
			{
				if (i < BCData.JoinIds.Count)
				{
					Tabs[num].gameObject.SetGoActive(bActive: true);
					Tabs[num].SetMob(BCData, BCData.JoinIds[i]);
				}
				else
				{
					Tabs[num].gameObject.SetGoActive(bActive: false);
				}
				num++;
			}
		}
	}
}
