using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Core.Res;
using MovementEffects;
using UnityEngine;

namespace Game.Scene.Init.Initiator
{
	public sealed class PanelInitiator : InitiatorBase
	{
		public override E_InitErrLv ErrorLevel => E_InitErrLv.PASS;

		protected override IEnumerator<float> OnExecute()
		{
			if (BR.PanelBundleEnable)
			{
				if ((bool)SingletonBase<AtlasRefHandler>.FInstanced)
				{
					Object.DestroyImmediate(SingletonBase<AtlasRefHandler>.FInstanced.gameObject);
					yield return Timing.WaitForOneFrame;
				}
				IEnumerator<float> enu = CommUIIntitator.Instance.LoadAtlasRefFile();
				while (enu.MoveNext())
				{
					yield return Timing.WaitForOneFrame;
				}
			}
			string[] panelsToLoad = new string[10] { "panel_loading", "panel_sysmsg", "panel_loading_minor", "panel_loading_split01", "panel_loading_darken", "panel_game_setting", "panel_rewardnotifier", "panel_marquee", "panel_main_chat", "panel_charinfo" };
			if ((bool)BR.GPanelMgr)
			{
				BR.GPanelMgr.AddNoPolicyRemove("panel_main_menubtn");
				BR.GPanelMgr.AddNoPolicyRemove("panel_main_background");
				BR.GPanelMgr.AddNoPolicyRemove("panel_main_titlelist");
				BR.GPanelMgr.AddNoPolicyRemove("panel_main_areaname");
				BR.GPanelMgr.AddNoPolicyRemove("panel_main_option");
				BR.GPanelMgr.AddNoPolicyRemove("panel_tool_tip");
				BR.GPanelMgr.AddNoPolicyRemove("panel_eqptupgrade");
				BR.GPanelMgr.AddNoPolicyRemove("panel_tutoriaSkip");
			}
			if (!SingletonBase<PanelManager>.Instance)
			{
				yield break;
			}
			for (int i = 0; i < panelsToLoad.Length; i++)
			{
				ResOp<PanelRes> op = BR.GCorePanelMgr.LoadPanel(panelsToLoad[i]);
				if (op != null)
				{
					while (!op.IsDone)
					{
						yield return Timing.WaitForOneFrame;
					}
					if (op.Error != null)
					{
						base.Error = op.Error;
						break;
					}
				}
				BR.GPanelMgr.AddNoPolicyRemove(panelsToLoad[i]);
			}
		}
	}
}
