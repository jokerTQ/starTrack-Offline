using System;
using System.Collections.Generic;

namespace Game.Design
{
	public static class FileVsRTForm
	{
		private static readonly List<string> C_FormFileNameList = new List<string>(113)
		{
			"bgm", "energy", "item_exp", "item_setting", "loading", "progressive_price", "role_target", "sfx", "sprite", "status_context",
			"status_group", "system_define", "system_switcher", "text", "trigger", "voice", "achievement", "avg_atlas", "avg_face", "avg_role",
			"background", "cabin", "cabin_technology", "cabin_technology_group", "crewmod", "cron", "dgn_mob_ai", "enhanced_item", "exploration_common", "faction_relation",
			"gacha_method", "item", "item_icon", "level_ival", "skill_target", "status", "upgrade", "weapon_model", "airship_upgrade", "at_bonus",
			"avatarbonus", "battle_scene", "cabin_recipe", "cabin_unlock", "cost", "dgn_timer_setting", "district_event", "equipment", "exploration_city", "exploratory_skill",
			"giftbox", "itemdrop", "kizuna", "kizuna_unlock", "level", "mob_group", "quartz", "quick_shop", "salvage_group", "skill",
			"store", "world_event", "attribute_up", "avatarbonus_group", "bat_role_property", "beginner_carnival", "bulletin", "conquering", "craft_learning", "element_effect",
			"eq_enchant", "event_dungeon", "ex_quest_guide", "kizuna_base_addition", "kizuna_group", "mail", "orbment", "quest", "raid", "role_consume_context",
			"role_model_info", "shop", "avg_replay", "booktabs", "dgn_instance_info", "dgn_section_info", "login_bonus", "mall", "role", "role_training",
			"star_plate", "star_stone", "training_event", "tutor", "dgn_break_box", "endless_tower", "gacha", "show_off", "wordfilter", "challenge_reward",
			"dgn_result", "expedition", "friendship_unlock", "gacha_box", "guild_build_equip", "guild_level", "limited_reward", "notification", "progressive_data", "role_attribute_bonus",
			"role_attribute_bonus_rule", "role_shop", "tutorial"
		};

		private static readonly List<Type> C_RTFormTypeList = new List<Type>(113)
		{
			typeof(R_DesignBgmForm),
			typeof(R_DesignEnergyForm),
			typeof(R_DesignItemExpForm),
			typeof(R_DesignItemSettingForm),
			typeof(R_DesignLoadingForm),
			typeof(R_DesignProgressivePriceForm),
			typeof(R_DesignRoleTargetForm),
			typeof(R_DesignSfxForm),
			typeof(R_DesignSpriteForm),
			typeof(R_DesignStatusContextForm),
			typeof(R_DesignStatusGroupForm),
			typeof(R_DesignSystemDefineForm),
			typeof(R_DesignSystemSwitcherForm),
			typeof(R_DesignTextForm),
			typeof(R_DesignTriggerForm),
			typeof(R_DesignVoiceForm),
			typeof(R_DesignAchievementForm),
			typeof(R_DesignAvgAtlasForm),
			typeof(R_DesignAvgFaceForm),
			typeof(R_DesignAvgRoleForm),
			typeof(R_DesignBackgroundForm),
			typeof(R_DesignCabinForm),
			typeof(R_DesignCabinTechForm),
			typeof(R_DesignCabinTechGroupForm),
			typeof(R_DesignCrewModForm),
			typeof(R_DesignCronForm),
			typeof(R_DesignDgnMobAIForm),
			typeof(R_DesignEnhancedItemForm),
			typeof(R_DesignExplorationCommonForm),
			typeof(R_DesignFactionRelationForm),
			typeof(R_DesignGachaMethodForm),
			typeof(R_DesignItemForm),
			typeof(R_DesignItemIconForm),
			typeof(R_DesignLevelIvalForm),
			typeof(R_DesignSkillTargetForm),
			typeof(R_DesignStatusForm),
			typeof(R_DesignUpgradeForm),
			typeof(R_DesignWeaponModelForm),
			typeof(R_DesignAirshipUpgradeForm),
			typeof(R_DesignATBonusForm),
			typeof(R_DesignAvatarBonusForm),
			typeof(R_DesignBattleSceneForm),
			typeof(R_DesignCabinRecipeForm),
			typeof(R_DesignCabinUnlockForm),
			typeof(R_DesignCostForm),
			typeof(R_DesignDgnTimeSettingForm),
			typeof(R_DesignDistrictEventForm),
			typeof(R_DesignEquipmentForm),
			typeof(R_DesignExplorationCityForm),
			typeof(R_DesignExploratorySkillForm),
			typeof(R_DesignGiftboxForm),
			typeof(R_DesignItemDropForm),
			typeof(R_DesignKizunaForm),
			typeof(R_DesignKizunaUnlockForm),
			typeof(R_DesignLevelForm),
			typeof(R_DesignMobGroupForm),
			typeof(R_DesignQuartzForm),
			typeof(R_DesignQuickShopForm),
			typeof(R_DesignSalvageGroupForm),
			typeof(R_DesignSkillForm),
			typeof(R_DesignStoreForm),
			typeof(R_DesignWorldEventForm),
			typeof(R_DesignAttributeUpForm),
			typeof(R_DesignAvatarBonusGroupForm),
			typeof(R_DesignBattleRolePropertyForm),
			typeof(R_DesignBeginnerCarnivalForm),
			typeof(R_DesignBulletinForm),
			typeof(R_DesignConqueringForm),
			typeof(R_DesignCraftLearningForm),
			typeof(R_DesignElementEffectForm),
			typeof(R_DesignEqEnchantForm),
			typeof(R_DesignEventDungeonForm),
			typeof(R_DesignQuestGuideForm),
			typeof(R_DesignKizunaBaseAdditionForm),
			typeof(R_DesignKizunaGroupForm),
			typeof(R_DesignMailForm),
			typeof(R_DesignOrbmentForm),
			typeof(R_DesignQuestForm),
			typeof(R_DesignRaidForm),
			typeof(R_DesignRoleConsumeContextForm),
			typeof(R_DesignRoleModelInfoForm),
			typeof(R_DesignShopForm),
			typeof(R_DesignAvgReplayForm),
			typeof(R_DesignBooktabsForm),
			typeof(R_DesignDgnInstanceForm),
			typeof(R_DesignDgnSectionForm),
			typeof(R_DesignLoginBonusForm),
			typeof(R_DesignMallForm),
			typeof(R_DesignRoleForm),
			typeof(R_DesignRoleTrainingForm),
			typeof(R_DesignStarPlateForm),
			typeof(R_DesignStarStoneForm),
			typeof(R_DesignTrainingEventForm),
			typeof(R_DesignTutorForm),
			typeof(R_DesignDgnBreakBoxForm),
			typeof(R_DesignEndlessTowerForm),
			typeof(R_DesignGachaForm),
			typeof(R_DesignShowOffForm),
			typeof(R_DesignWordFilterForm),
			typeof(R_DesignChallengeForm),
			typeof(R_DesignDgnResultForm),
			typeof(R_DesignExpeditionForm),
			typeof(R_DesignFriendshipUnlockForm),
			typeof(R_DesignGachaBoxForm),
			typeof(R_DesignGuildBuildEquipForm),
			typeof(R_DesignGuildForm),
			typeof(R_DesignLimitedRewardForm),
			typeof(R_DesignNotificationForm),
			typeof(R_DesignProgressiveDataForm),
			typeof(R_DesignRoleAttributeBonusForm),
			typeof(R_DesignRoleAttributeBonusRuleForm),
			typeof(R_DesignRoleShopForm),
			typeof(R_DesignTutorialForm)
		};

		private static readonly List<string> C_TextDesignNameList = new List<string>(3) { "TutorialSkipQuestIds", "panel_advancing_guide", "LoginBonusGroupDisplay" };

		private static readonly List<Type> C_TextDesignTypeList = new List<Type>(3)
		{
			typeof(TextDesign_TutorialQuestSkip),
			typeof(TextDesign_AdvancingGuide),
			typeof(TextDesign_UILoginBonus)
		};

		public static Type FileNameToRTType(string strFileName)
		{
			int num = C_FormFileNameList.IndexOf(strFileName);
			if (num < 0)
			{
				num = C_TextDesignNameList.IndexOf(strFileName);
				if (num < 0)
				{
					return null;
				}
				return C_TextDesignTypeList[num];
			}
			return C_RTFormTypeList[num];
		}

		public static string TypeToFileName(Type tpDesign)
		{
			int num = C_RTFormTypeList.IndexOf(tpDesign);
			if (num < 0)
			{
				num = C_TextDesignTypeList.IndexOf(tpDesign);
				if (num < 0)
				{
					return null;
				}
				return C_TextDesignNameList[num];
			}
			return C_FormFileNameList[num];
		}

		public static List<Type> OutputAllRTDesignTypes()
		{
			List<Type> list = new List<Type>(C_RTFormTypeList);
			list.AddRange(C_TextDesignTypeList);
			return list;
		}

		public static E_RTDesignKind GetDesignKind(Type tpDesign)
		{
			if (tpDesign == null)
			{
				return E_RTDesignKind.Unknow;
			}
			if (C_RTFormTypeList.Contains(tpDesign))
			{
				return E_RTDesignKind.RTForm;
			}
			if (C_TextDesignTypeList.Contains(tpDesign))
			{
				return E_RTDesignKind.Text;
			}
			return E_RTDesignKind.Unknow;
		}
	}
}
