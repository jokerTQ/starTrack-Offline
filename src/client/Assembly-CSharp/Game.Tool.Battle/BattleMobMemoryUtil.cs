using Game.Battle.Res.Skill;
using Game.Design;
using Game.Res;
using Game.Res.Audio;
using Game.Res.Character;
using Game.Res.Cutin;

namespace Game.Tool.Battle
{
	public class BattleMobMemoryUtil
	{
		public static void OrderMobs(ResAgent resAgent, int id)
		{
			R_DesignRoleForm roleForm = RTDesignUtil.RoleForm;
			R_DesignRoleModelInfoForm roleModelInfoForm = RTDesignUtil.RoleModelInfoForm;
			R_DesignSkillForm skillForm = RTDesignUtil.SkillForm;
			R_DesignRoleRow row = roleForm.GetRow(id);
			R_DesignRoleModelInfoRow row2 = roleModelInfoForm.GetRow(row.ModelInfo);
			OrderRoleVoice(resAgent, row2);
			CharResCmd cmd = new CharResCmd(row2.BattleModel, row2.BattleAct, string.Empty);
			resAgent.AddCommand(ResType.Char, row2.BattleModel, cmd);
			resAgent.AddCommand(ResType.CutIn, row2.CharBattlePortrait, new CutInResCmd(GetDesignAtlas(row2.CharBattlePortrait)));
			string skillScriptName = skillForm.GetSkillScriptName(row.CommonAtk);
			resAgent.AddCommand(ResType.BscDirector, skillScriptName, new SkillResCmd(skillScriptName, resAgent.transform, 0f));
			string skillScriptName2 = skillForm.GetSkillScriptName(row.Counter);
			resAgent.AddCommand(ResType.BscDirector, skillScriptName2, new SkillResCmd(skillScriptName2, resAgent.transform, 0f));
			resAgent.AddCommand(ResType.BscDirector, row2.DeadAct, new SkillResCmd(row2.DeadAct, resAgent.transform, 0f));
			for (int i = 0; i < row.skills.Count; i++)
			{
				string skillScriptName3 = skillForm.GetSkillScriptName(row.skills[i]);
				resAgent.AddCommand(ResType.BscDirector, skillScriptName3, new SkillResCmd(skillScriptName3, resAgent.transform, 0f));
			}
		}

		private static void OrderRoleVoice(ResAgent resAgent, R_DesignRoleModelInfoRow data)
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

		private static void OrderVoice(ResAgent resAgent, string path)
		{
			if (path != null && path != string.Empty)
			{
				resAgent.AddCommand(ResType.Audio, path, new AudioResCmd(path, AudioType.Voice));
			}
		}

		private static string GetDesignAtlas(int id)
		{
			return (!RTDesignUtil.SpriteForm.HasRow(id)) ? string.Empty : RTDesignUtil.SpriteForm.GetRow(id).Atlas;
		}
	}
}
