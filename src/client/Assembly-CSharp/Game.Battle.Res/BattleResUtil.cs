using System.Collections.Generic;
using Game.Battle.Res.Skill;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Player.Battle;
using Game.Player.Role;
using Game.Res;
using Game.Res.Atlas;
using Game.Res.Audio;
using Game.Res.Camera;
using Game.Res.Character;
using Game.Res.Cutin;
using Game.Res.Fx;
using Game.Res.Item;
using UnityEngine;

namespace Game.Battle.Res
{
	public static class BattleResUtil
	{
		public static void OrderItemsLibrary(ResAgent resAgent)
		{
			string path = string.Format("{0}/{0}", "bat_library");
			ItemResCmd cmd = new ItemResCmd(path);
			resAgent.AddCommand(ResType.Item, "bat_library", cmd);
		}

		public static void OrderSpellFx(ResAgent resAgent)
		{
			string path = string.Format("{0}", "fx_spell");
			FxResCmd cmd = new FxResCmd(path);
			resAgent.AddCommand(ResType.Fx, "fx_spell", cmd);
		}

		public static void OrderSfx(ResAgent resAgent, int id)
		{
			if (RTDesignUtil.SfxForm.HasRow(id))
			{
				AudioResCmd cmd = new AudioResCmd(RTDesignUtil.SfxForm.GetRow(id).SfxName, Game.Res.Audio.AudioType.Sfx);
				resAgent.AddCommand(ResType.Audio, RTDesignUtil.SfxForm.GetRow(id).SfxName, cmd);
			}
		}

		public static void OrderCamera(ResAgent resAgent)
		{
			string text = string.Format("{0}/{0}", "batca_00");
			CameraResCmd cmd = new CameraResCmd(text, text);
			resAgent.AddCommand(ResType.Camera, "batca_00", cmd);
		}

		public static void OrderBattleCommonSkill(ResAgent resAgent)
		{
			for (int i = 100000; i <= 100100; i++)
			{
				string skillScriptName = RTDesignUtil.SkillForm.GetSkillScriptName(i);
				if (!string.IsNullOrEmpty(skillScriptName))
				{
					OrderOneSkill(resAgent, skillScriptName, 0f);
				}
			}
		}

		public static void OrderPanel(BattleResAgent resAgent)
		{
			PanelResCmd cmd = new PanelResCmd("panel_battle");
			resAgent.AddCommand(ResType.Panel, "panel_battle", cmd);
		}

		public static void OrderHumans(BattleResAgent resAgent, List<RoleData> rData, float interval = 0f)
		{
			for (int i = 0; i < rData.Count; i++)
			{
				RoleData roleData = rData[i];
				OrderOneHuman(resAgent, roleData, interval);
			}
		}

		private static void OrderOneSkill(ResAgent agent, string strSkillName, float fInterval = 0f)
		{
			if (!string.IsNullOrEmpty(strSkillName))
			{
				agent.AddCommand(ResType.BscDirector, strSkillName, new SkillResCmd(strSkillName, agent.transform, fInterval));
			}
		}

		public static void OrderMobs(BattleResAgent resAgent)
		{
			for (int i = 0; i < SingletonBase<PlayerBattle>.Instance.PreLoadMobIDs.Count; i++)
			{
				int iRowId = SingletonBase<PlayerBattle>.Instance.PreLoadMobIDs[i];
				R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(iRowId);
				R_DesignRoleModelInfoRow row2 = RTDesignUtil.RoleModelInfoForm.GetRow(row.ModelInfo);
				OrderRoleVoice(resAgent, row2);
				CharResCmd cmd = new CharResCmd(row2.BattleModel, row2.BattleAct, string.Empty);
				resAgent.AddCommand(ResType.Char, row2.BattleModel, cmd);
				resAgent.AddCommand(ResType.CutIn, row2.CharBattlePortrait, new CutInResCmd(GetDesignAtlas(row2.CharBattlePortrait)));
				string skillScriptName = RTDesignUtil.SkillForm.GetSkillScriptName(row.CommonAtk);
				OrderOneSkill(resAgent, skillScriptName, 0f);
				string skillScriptName2 = RTDesignUtil.SkillForm.GetSkillScriptName(row.Counter);
				OrderOneSkill(resAgent, skillScriptName2, 0f);
				resAgent.AddCommand(ResType.BscDirector, row2.DeadAct, new SkillResCmd(row2.DeadAct, resAgent.transform, 0f));
				for (int j = 0; j < row.skills.Count; j++)
				{
					string skillScriptName3 = RTDesignUtil.SkillForm.GetSkillScriptName(row.skills[j]);
					OrderOneSkill(resAgent, skillScriptName3, 0f);
				}
			}
		}

		private static void OrderVoice(ResAgent resAgent, string path)
		{
			if (path != null && path != string.Empty)
			{
				resAgent.AddCommand(ResType.Audio, path, new AudioResCmd(path, Game.Res.Audio.AudioType.Voice));
			}
		}

		private static void OrderTimeLineAtlas(BattleResAgent resAgent, int designAtlasId)
		{
			string designAtlas = GetDesignAtlas(designAtlasId);
			AtlasResCmd atlasResCmd = new AtlasResCmd(designAtlas);
			atlasResCmd.Defaultpath = "battle_char/default_01/default_01";
			resAgent.AddCommand(ResType.Atlas, designAtlas, atlasResCmd);
		}

		private static string GetDesignAtlas(int id)
		{
			return (!RTDesignUtil.SpriteForm.HasRow(id)) ? string.Empty : RTDesignUtil.SpriteForm.GetRow(id).Atlas;
		}

		private static void OrderRoleVoice(ResAgent resAgent, R_DesignRoleModelInfoRow data)
		{
			if (data.IsAvailable())
			{
				OrderVoice(resAgent, data.VoiAwait);
				OrderVoice(resAgent, data.VoiSpell);
				OrderVoice(resAgent, data.VoiCast);
				OrderVoice(resAgent, data.VoiItem);
				OrderVoice(resAgent, data.VoiWound1);
				OrderVoice(resAgent, data.VoiWound2);
				OrderVoice(resAgent, data.VoiDown);
				OrderVoice(resAgent, data.VoiVictory1);
				OrderVoice(resAgent, data.VoiVictory2);
			}
		}

		internal static void OrderOnePlayreHumRes(ResAgent resAgent, RoleData roleData, float interval = 0f)
		{
			CharResCmd cmd = new CharResCmd(roleData.BattleModel, roleData.BattleAct, roleData.WeaponModel);
			resAgent.AddCommand(ResType.Char, roleData.BattleModel + roleData.WeaponModel, cmd);
			string skillScriptName = RTDesignUtil.SkillForm.GetSkillScriptName(roleData.CommonAtk);
			OrderOneSkill(resAgent, skillScriptName, interval);
			string skillScriptName2 = RTDesignUtil.SkillForm.GetSkillScriptName(roleData.Counter);
			OrderOneSkill(resAgent, skillScriptName2, interval);
			resAgent.AddCommand(ResType.BscDirector, roleData.DeadAct, new SkillResCmd(roleData.DeadAct, resAgent.transform, interval));
			for (int i = 0; i < roleData.arts.Count; i++)
			{
				string skillScriptName3 = RTDesignUtil.SkillForm.GetSkillScriptName(roleData.arts[i], "BattleResUtil.OrderOnePlayerHumRes_Art");
				OrderOneSkill(resAgent, skillScriptName3, interval);
			}
			if (roleData.crafts != null)
			{
				for (int j = 0; j < roleData.crafts.Count; j++)
				{
					string skillScriptName4 = RTDesignUtil.SkillForm.GetSkillScriptName(roleData.crafts[j], "BattleResUtil.OrderOnePlayerHumRes_Craft");
					OrderOneSkill(resAgent, skillScriptName4, interval);
				}
			}
			else
			{
				Debug.LogWarning(roleData.Name + " has no crafts?");
			}
			OrderRoleVoice(resAgent, roleData.RoleModelRow);
		}

		internal static void OrderOneHuman(BattleResAgent resAgent, RoleData roleData, float interval = 0f)
		{
			resAgent.AddCommand(ResType.CutIn, roleData.BattlePortrait, new CutInResCmd(GetDesignAtlas(roleData.BattlePortrait)));
			OrderOnePlayreHumRes(resAgent, roleData, interval);
		}
	}
}
