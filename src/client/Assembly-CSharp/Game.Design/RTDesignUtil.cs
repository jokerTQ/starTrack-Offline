using System.IO;
using System.Text;
using Game.Core.Design;
using Game.Utility;
using UnityEngine;

namespace Game.Design
{
	public static class RTDesignUtil
	{
		public static R_DesignProgressivePriceForm ProgressivePriceForm;

		public static R_DesignVoiceForm VoiceForm;

		public static R_DesignRoleTargetForm RoleTargetForm;

		public static R_DesignSfxForm SfxForm;

		public static R_DesignLoadingForm LoadingForm;

		public static R_DesignBgmForm BgmForm;

		public static R_DesignItemExpForm ItemExpForm;

		public static R_DesignItemSettingForm ItemSettingForm;

		public static R_DesignSystemSwitcherForm SystemSwitcherForm;

		public static R_DesignTextForm TextForm;

		public static R_DesignTriggerForm TriggerForm;

		public static R_DesignSystemDefineForm SystemDefineForm;

		public static R_DesignSpriteForm SpriteForm;

		public static R_DesignStatusContextForm StatusContextForm;

		public static R_DesignStatusGroupForm StatusGroupForm;

		public static R_DesignUpgradeForm UpgradeForm;

		public static R_DesignStatusForm StatusForm;

		public static R_DesignWeaponModelForm WeaponModelForm;

		public static R_DesignCabinForm CabinForm;

		public static R_DesignBackgroundForm BackgroundForm;

		public static R_DesignCabinTechGroupForm CabinTechGroupForm;

		public static R_DesignCabinTechForm CabinTechForm;

		public static R_DesignAvgAtlasForm AvgAtlasForm;

		public static R_DesignAchievementForm AchievementForm;

		public static R_DesignAvgRoleForm AvgRoleForm;

		public static R_DesignAvgFaceForm AvgFaceForm;

		public static R_DesignCrewModForm CrewModForm;

		public static R_DesignItemIconForm ItemIconForm;

		public static R_DesignItemForm ItemForm;

		public static R_DesignSkillTargetForm SkillTargetForm;

		public static R_DesignLevelIvalForm LevelIvalForm;

		public static R_DesignExplorationCommonForm ExplorationCommonForm;

		public static R_DesignEnhancedItemForm EnhancedItemForm;

		public static R_DesignGachaMethodForm GachaMethodForm;

		public static R_DesignFactionRelationForm FactionRelationForm;

		public static R_DesignSkillForm SkillForm;

		public static R_DesignStoreForm StoreForm;

		public static R_DesignWorldEventForm WorldEventForm;

		public static R_DesignCabinUnlockForm CabinUnlockForm;

		public static R_DesignEquipmentForm EquipmentForm;

		public static R_DesignDistrictEventForm DistrictEventForm;

		public static R_DesignExploratorySkillForm ExploratorySkillForm;

		public static R_DesignExplorationCityForm ExplorationCityForm;

		public static R_DesignCostForm CostForm;

		public static R_DesignATBonusForm ATBonusForm;

		public static R_DesignAirshipUpgradeForm AirshipUpgradeForm;

		public static R_DesignCabinRecipeForm CabinRecipeForm;

		public static R_DesignBattleSceneForm BattleSceneForm;

		public static R_DesignQuartzForm QuartzForm;

		public static R_DesignMobGroupForm MobGroupForm;

		public static R_DesignSalvageGroupForm SalvageGroupForm;

		public static R_DesignQuickShopForm QuickShopForm;

		public static R_DesignLevelForm LevelForm;

		public static R_DesignKizunaForm KizunaForm;

		public static R_DesignItemDropForm ItemDropForm;

		public static R_DesignGiftboxForm GiftboxForm;

		public static R_DesignKizunaUnlockForm KizunaUnlockForm;

		public static R_DesignRoleModelInfoForm RoleModelInfoForm;

		public static R_DesignShopForm ShopForm;

		public static R_DesignCraftLearningForm CraftLearningForm;

		public static R_DesignConqueringForm ConqueringForm;

		public static R_DesignEqEnchantForm EqEnchantForm;

		public static R_DesignElementEffectForm ElementEffectForm;

		public static R_DesignBattleRolePropertyForm BattleRolePropertyForm;

		public static R_DesignAttributeUpForm AttributeUpForm;

		public static R_DesignBulletinForm BulletinForm;

		public static R_DesignBeginnerCarnivalForm BeginnerCarnivalForm;

		public static R_DesignQuestForm QuestForm;

		public static R_DesignOrbmentForm OrbmentForm;

		public static R_DesignRoleConsumeContextForm RoleConsumeContextForm;

		public static R_DesignRaidForm RaidForm;

		public static R_DesignKizunaGroupForm KizunaGroupForm;

		public static R_DesignQuestGuideForm QuestGuideForm;

		public static R_DesignMailForm MailForm;

		public static R_DesignKizunaBaseAdditionForm KizunaBaseAdditionForm;

		public static R_DesignTutorForm TutorForm;

		public static R_DesignAvgReplayForm AvgReplayForm;

		public static R_DesignMallForm MallForm;

		public static R_DesignTrainingEventForm TrainingEventForm;

		public static R_DesignLoginBonusForm LoginBonusForm;

		public static R_DesignBooktabsForm BooktabsForm;

		public static R_DesignRoleTrainingForm RoleTrainingForm;

		public static R_DesignRoleForm RoleForm;

		public static R_DesignEndlessTowerForm EndlessTowerForm;

		public static R_DesignWordFilterForm WordFilterForm;

		public static R_DesignGachaForm GachaForm;

		public static R_DesignShowOffForm ShowOffForm;

		public static R_DesignRoleShopForm RoleShopForm;

		public static R_DesignChallengeForm ChallengeForm;

		public static R_DesignTutorialForm TutorialForm;

		public static R_DesignGachaBoxForm GachaBoxForm;

		public static R_DesignNotificationForm NotificationForm;

		public static R_DesignGuildForm GuildForm;

		public static R_DesignFriendshipUnlockForm FriendshipUnlockForm;

		public static R_DesignExpeditionForm ExpeditionForm;

		public static R_DesignLimitedRewardForm LimitedRewardForm;

		public static R_DesignGuildBuildEquipForm GuildBuildEquipForm;

		public static R_DesignRoleAttributeBonusRuleForm RoleAttributeBonusRuleForm;

		public static R_DesignStarPlateForm StarPlateForm;

		public static R_DesignStarStoneForm StarStoneForm;

		public static TextDesign_TutorialQuestSkip TutorialQuestSkip;

		public static TextDesign_AdvancingGuide AdvancingGuide;

		public static TextDesign_UILoginBonus UILoginBonusDisplay;

		public static R_DesignDgnInstanceForm DungeonInstanceForm;

		public static R_DesignDgnSectionForm DungeonSectionForm;

		public static R_DesignEventDungeonForm EventDungeonForm;

		public static R_DesignDgnBreakBoxForm DgnBreakBoxForm;

		public static R_DesignRoleAttributeBonusForm RoleAttrBonusForm;

		public static R_DesignDgnResultForm DgnResultForm;

		public static R_DesignDgnMobAIForm DgnMobAIForm;

		public static R_DesignAvatarBonusForm AvatarBonusForm;

		public static R_DesignAvatarBonusGroupForm AvatarBonusGroupForm;

		public static R_DesignEnergyForm EnergyForm;

		public static R_DesignProgressiveDataForm ProgressiveDataForm;

		public static R_DesignCronForm CronForm;

		public static void RecInstancedForm(IDesignRTForm IForm)
		{
			if (IForm is R_DesignProgressivePriceForm)
			{
				ProgressivePriceForm = (R_DesignProgressivePriceForm)IForm;
			}
			else if (IForm is R_DesignVoiceForm)
			{
				VoiceForm = (R_DesignVoiceForm)IForm;
			}
			else if (IForm is R_DesignRoleTargetForm)
			{
				RoleTargetForm = (R_DesignRoleTargetForm)IForm;
			}
			else if (IForm is R_DesignSfxForm)
			{
				SfxForm = (R_DesignSfxForm)IForm;
			}
			else if (IForm is R_DesignLoadingForm)
			{
				LoadingForm = (R_DesignLoadingForm)IForm;
			}
			else if (IForm is R_DesignBgmForm)
			{
				BgmForm = (R_DesignBgmForm)IForm;
			}
			else if (IForm is R_DesignItemExpForm)
			{
				ItemExpForm = (R_DesignItemExpForm)IForm;
			}
			else if (IForm is R_DesignItemSettingForm)
			{
				ItemSettingForm = (R_DesignItemSettingForm)IForm;
			}
			else if (IForm is R_DesignSystemSwitcherForm)
			{
				SystemSwitcherForm = (R_DesignSystemSwitcherForm)IForm;
			}
			else if (IForm is R_DesignTextForm)
			{
				TextForm = (R_DesignTextForm)IForm;
			}
			else if (IForm is R_DesignTriggerForm)
			{
				TriggerForm = (R_DesignTriggerForm)IForm;
			}
			else if (IForm is R_DesignSystemDefineForm)
			{
				SystemDefineForm = (R_DesignSystemDefineForm)IForm;
			}
			else if (IForm is R_DesignSpriteForm)
			{
				SpriteForm = (R_DesignSpriteForm)IForm;
			}
			else if (IForm is R_DesignStatusContextForm)
			{
				StatusContextForm = (R_DesignStatusContextForm)IForm;
			}
			else if (IForm is R_DesignStatusGroupForm)
			{
				StatusGroupForm = (R_DesignStatusGroupForm)IForm;
			}
			else if (IForm is R_DesignUpgradeForm)
			{
				UpgradeForm = (R_DesignUpgradeForm)IForm;
			}
			else if (IForm is R_DesignStatusForm)
			{
				StatusForm = (R_DesignStatusForm)IForm;
			}
			else if (IForm is R_DesignWeaponModelForm)
			{
				WeaponModelForm = (R_DesignWeaponModelForm)IForm;
			}
			else if (IForm is R_DesignCabinForm)
			{
				CabinForm = (R_DesignCabinForm)IForm;
			}
			else if (IForm is R_DesignBackgroundForm)
			{
				BackgroundForm = (R_DesignBackgroundForm)IForm;
			}
			else if (IForm is R_DesignCabinTechGroupForm)
			{
				CabinTechGroupForm = (R_DesignCabinTechGroupForm)IForm;
			}
			else if (IForm is R_DesignCabinTechForm)
			{
				CabinTechForm = (R_DesignCabinTechForm)IForm;
			}
			else if (IForm is R_DesignAvgAtlasForm)
			{
				AvgAtlasForm = (R_DesignAvgAtlasForm)IForm;
			}
			else if (IForm is R_DesignAchievementForm)
			{
				AchievementForm = (R_DesignAchievementForm)IForm;
			}
			else if (IForm is R_DesignAvgRoleForm)
			{
				AvgRoleForm = (R_DesignAvgRoleForm)IForm;
			}
			else if (IForm is R_DesignAvgFaceForm)
			{
				AvgFaceForm = (R_DesignAvgFaceForm)IForm;
			}
			else if (IForm is R_DesignCrewModForm)
			{
				CrewModForm = (R_DesignCrewModForm)IForm;
			}
			else if (IForm is R_DesignItemIconForm)
			{
				ItemIconForm = (R_DesignItemIconForm)IForm;
			}
			else if (IForm is R_DesignItemForm)
			{
				ItemForm = (R_DesignItemForm)IForm;
			}
			else if (IForm is R_DesignSkillTargetForm)
			{
				SkillTargetForm = (R_DesignSkillTargetForm)IForm;
			}
			else if (IForm is R_DesignLevelIvalForm)
			{
				LevelIvalForm = (R_DesignLevelIvalForm)IForm;
			}
			else if (IForm is R_DesignExplorationCommonForm)
			{
				ExplorationCommonForm = (R_DesignExplorationCommonForm)IForm;
			}
			else if (IForm is R_DesignEnhancedItemForm)
			{
				EnhancedItemForm = (R_DesignEnhancedItemForm)IForm;
			}
			else if (IForm is R_DesignGachaMethodForm)
			{
				GachaMethodForm = (R_DesignGachaMethodForm)IForm;
			}
			else if (IForm is R_DesignFactionRelationForm)
			{
				FactionRelationForm = (R_DesignFactionRelationForm)IForm;
			}
			else if (IForm is R_DesignSkillForm)
			{
				SkillForm = (R_DesignSkillForm)IForm;
			}
			else if (IForm is R_DesignStoreForm)
			{
				StoreForm = (R_DesignStoreForm)IForm;
			}
			else if (IForm is R_DesignWorldEventForm)
			{
				WorldEventForm = (R_DesignWorldEventForm)IForm;
			}
			else if (IForm is R_DesignCabinUnlockForm)
			{
				CabinUnlockForm = (R_DesignCabinUnlockForm)IForm;
			}
			else if (IForm is R_DesignEquipmentForm)
			{
				EquipmentForm = (R_DesignEquipmentForm)IForm;
			}
			else if (IForm is R_DesignDistrictEventForm)
			{
				DistrictEventForm = (R_DesignDistrictEventForm)IForm;
			}
			else if (IForm is R_DesignExploratorySkillForm)
			{
				ExploratorySkillForm = (R_DesignExploratorySkillForm)IForm;
			}
			else if (IForm is R_DesignExplorationCityForm)
			{
				ExplorationCityForm = (R_DesignExplorationCityForm)IForm;
			}
			else if (IForm is R_DesignCostForm)
			{
				CostForm = (R_DesignCostForm)IForm;
			}
			else if (IForm is R_DesignATBonusForm)
			{
				ATBonusForm = (R_DesignATBonusForm)IForm;
			}
			else if (IForm is R_DesignAirshipUpgradeForm)
			{
				AirshipUpgradeForm = (R_DesignAirshipUpgradeForm)IForm;
			}
			else if (IForm is R_DesignCabinRecipeForm)
			{
				CabinRecipeForm = (R_DesignCabinRecipeForm)IForm;
			}
			else if (IForm is R_DesignBattleSceneForm)
			{
				BattleSceneForm = (R_DesignBattleSceneForm)IForm;
			}
			else if (IForm is R_DesignQuartzForm)
			{
				QuartzForm = (R_DesignQuartzForm)IForm;
			}
			else if (IForm is R_DesignMobGroupForm)
			{
				MobGroupForm = (R_DesignMobGroupForm)IForm;
			}
			else if (IForm is R_DesignSalvageGroupForm)
			{
				SalvageGroupForm = (R_DesignSalvageGroupForm)IForm;
			}
			else if (IForm is R_DesignQuickShopForm)
			{
				QuickShopForm = (R_DesignQuickShopForm)IForm;
			}
			else if (IForm is R_DesignLevelForm)
			{
				LevelForm = (R_DesignLevelForm)IForm;
			}
			else if (IForm is R_DesignKizunaForm)
			{
				KizunaForm = (R_DesignKizunaForm)IForm;
			}
			else if (IForm is R_DesignItemDropForm)
			{
				ItemDropForm = (R_DesignItemDropForm)IForm;
			}
			else if (IForm is R_DesignGiftboxForm)
			{
				GiftboxForm = (R_DesignGiftboxForm)IForm;
			}
			else if (IForm is R_DesignKizunaUnlockForm)
			{
				KizunaUnlockForm = (R_DesignKizunaUnlockForm)IForm;
			}
			else if (IForm is R_DesignRoleModelInfoForm)
			{
				RoleModelInfoForm = (R_DesignRoleModelInfoForm)IForm;
			}
			else if (IForm is R_DesignShopForm)
			{
				ShopForm = (R_DesignShopForm)IForm;
			}
			else if (IForm is R_DesignCraftLearningForm)
			{
				CraftLearningForm = (R_DesignCraftLearningForm)IForm;
			}
			else if (IForm is R_DesignConqueringForm)
			{
				ConqueringForm = (R_DesignConqueringForm)IForm;
			}
			else if (IForm is R_DesignEqEnchantForm)
			{
				EqEnchantForm = (R_DesignEqEnchantForm)IForm;
			}
			else if (IForm is R_DesignElementEffectForm)
			{
				ElementEffectForm = (R_DesignElementEffectForm)IForm;
			}
			else if (IForm is R_DesignBattleRolePropertyForm)
			{
				BattleRolePropertyForm = (R_DesignBattleRolePropertyForm)IForm;
			}
			else if (IForm is R_DesignAttributeUpForm)
			{
				AttributeUpForm = (R_DesignAttributeUpForm)IForm;
			}
			else if (IForm is R_DesignBulletinForm)
			{
				BulletinForm = (R_DesignBulletinForm)IForm;
			}
			else if (IForm is R_DesignBeginnerCarnivalForm)
			{
				BeginnerCarnivalForm = (R_DesignBeginnerCarnivalForm)IForm;
			}
			else if (IForm is R_DesignQuestForm)
			{
				QuestForm = (R_DesignQuestForm)IForm;
			}
			else if (IForm is R_DesignOrbmentForm)
			{
				OrbmentForm = (R_DesignOrbmentForm)IForm;
			}
			else if (IForm is R_DesignRoleConsumeContextForm)
			{
				RoleConsumeContextForm = (R_DesignRoleConsumeContextForm)IForm;
			}
			else if (IForm is R_DesignRaidForm)
			{
				RaidForm = (R_DesignRaidForm)IForm;
			}
			else if (IForm is R_DesignKizunaGroupForm)
			{
				KizunaGroupForm = (R_DesignKizunaGroupForm)IForm;
			}
			else if (IForm is R_DesignQuestGuideForm)
			{
				QuestGuideForm = (R_DesignQuestGuideForm)IForm;
			}
			else if (IForm is R_DesignMailForm)
			{
				MailForm = (R_DesignMailForm)IForm;
			}
			else if (IForm is R_DesignKizunaBaseAdditionForm)
			{
				KizunaBaseAdditionForm = (R_DesignKizunaBaseAdditionForm)IForm;
			}
			else if (IForm is R_DesignTutorForm)
			{
				TutorForm = (R_DesignTutorForm)IForm;
			}
			else if (IForm is R_DesignAvgReplayForm)
			{
				AvgReplayForm = (R_DesignAvgReplayForm)IForm;
			}
			else if (IForm is R_DesignMallForm)
			{
				MallForm = (R_DesignMallForm)IForm;
			}
			else if (IForm is R_DesignTrainingEventForm)
			{
				TrainingEventForm = (R_DesignTrainingEventForm)IForm;
			}
			else if (IForm is R_DesignLoginBonusForm)
			{
				LoginBonusForm = (R_DesignLoginBonusForm)IForm;
			}
			else if (IForm is R_DesignBooktabsForm)
			{
				BooktabsForm = (R_DesignBooktabsForm)IForm;
			}
			else if (IForm is R_DesignRoleTrainingForm)
			{
				RoleTrainingForm = (R_DesignRoleTrainingForm)IForm;
			}
			else if (IForm is R_DesignRoleForm)
			{
				RoleForm = (R_DesignRoleForm)IForm;
			}
			else if (IForm is R_DesignEndlessTowerForm)
			{
				EndlessTowerForm = (R_DesignEndlessTowerForm)IForm;
			}
			else if (IForm is R_DesignWordFilterForm)
			{
				WordFilterForm = (R_DesignWordFilterForm)IForm;
			}
			else if (IForm is R_DesignGachaForm)
			{
				GachaForm = (R_DesignGachaForm)IForm;
			}
			else if (IForm is R_DesignShowOffForm)
			{
				ShowOffForm = (R_DesignShowOffForm)IForm;
			}
			else if (IForm is R_DesignRoleShopForm)
			{
				RoleShopForm = (R_DesignRoleShopForm)IForm;
			}
			else if (IForm is R_DesignChallengeForm)
			{
				ChallengeForm = (R_DesignChallengeForm)IForm;
			}
			else if (IForm is R_DesignTutorialForm)
			{
				TutorialForm = (R_DesignTutorialForm)IForm;
			}
			else if (IForm is R_DesignGachaBoxForm)
			{
				GachaBoxForm = (R_DesignGachaBoxForm)IForm;
			}
			else if (IForm is R_DesignNotificationForm)
			{
				NotificationForm = (R_DesignNotificationForm)IForm;
			}
			else if (IForm is R_DesignGuildForm)
			{
				GuildForm = (R_DesignGuildForm)IForm;
			}
			else if (IForm is R_DesignFriendshipUnlockForm)
			{
				FriendshipUnlockForm = (R_DesignFriendshipUnlockForm)IForm;
			}
			else if (IForm is R_DesignExpeditionForm)
			{
				ExpeditionForm = (R_DesignExpeditionForm)IForm;
			}
			else if (IForm is R_DesignLimitedRewardForm)
			{
				LimitedRewardForm = (R_DesignLimitedRewardForm)IForm;
			}
			else if (IForm is R_DesignGuildBuildEquipForm)
			{
				GuildBuildEquipForm = (R_DesignGuildBuildEquipForm)IForm;
			}
			else if (IForm is R_DesignRoleAttributeBonusRuleForm)
			{
				RoleAttributeBonusRuleForm = (R_DesignRoleAttributeBonusRuleForm)IForm;
			}
			else if (IForm is R_DesignStarPlateForm)
			{
				StarPlateForm = (R_DesignStarPlateForm)IForm;
			}
			else if (IForm is R_DesignStarStoneForm)
			{
				StarStoneForm = (R_DesignStarStoneForm)IForm;
			}
			else if (IForm is R_DesignDgnInstanceForm)
			{
				DungeonInstanceForm = (R_DesignDgnInstanceForm)IForm;
			}
			else if (IForm is R_DesignDgnSectionForm)
			{
				DungeonSectionForm = (R_DesignDgnSectionForm)IForm;
			}
			else if (IForm is R_DesignEventDungeonForm)
			{
				EventDungeonForm = (R_DesignEventDungeonForm)IForm;
			}
			else if (IForm is R_DesignDgnBreakBoxForm)
			{
				DgnBreakBoxForm = (R_DesignDgnBreakBoxForm)IForm;
			}
			else if (IForm is R_DesignRoleAttributeBonusForm)
			{
				RoleAttrBonusForm = (R_DesignRoleAttributeBonusForm)IForm;
			}
			else if (IForm is R_DesignDgnResultForm)
			{
				DgnResultForm = (R_DesignDgnResultForm)IForm;
			}
			else if (IForm is R_DesignDgnMobAIForm)
			{
				DgnMobAIForm = (R_DesignDgnMobAIForm)IForm;
			}
			else if (IForm is R_DesignAvatarBonusForm)
			{
				AvatarBonusForm = (R_DesignAvatarBonusForm)IForm;
			}
			else if (IForm is R_DesignAvatarBonusGroupForm)
			{
				AvatarBonusGroupForm = (R_DesignAvatarBonusGroupForm)IForm;
			}
			else if (IForm is R_DesignEnergyForm)
			{
				EnergyForm = (R_DesignEnergyForm)IForm;
			}
			else if (IForm is R_DesignProgressiveDataForm)
			{
				ProgressiveDataForm = (R_DesignProgressiveDataForm)IForm;
			}
			else if (IForm is R_DesignCronForm)
			{
				CronForm = (R_DesignCronForm)IForm;
			}
		}

		public static void RecInstancedForm(IDesignRTText IText)
		{
			if (IText is TextDesign_TutorialQuestSkip)
			{
				TutorialQuestSkip = (TextDesign_TutorialQuestSkip)IText;
			}
			else if (IText is TextDesign_AdvancingGuide)
			{
				AdvancingGuide = (TextDesign_AdvancingGuide)IText;
			}
			else if (IText is TextDesign_UILoginBonus)
			{
				UILoginBonusDisplay = (TextDesign_UILoginBonus)IText;
			}
		}

		public static void ClearStaticRef()
		{
			ProgressivePriceForm = null;
			VoiceForm = null;
			RoleTargetForm = null;
			SfxForm = null;
			LoadingForm = null;
			BgmForm = null;
			ItemExpForm = null;
			ItemSettingForm = null;
			SystemSwitcherForm = null;
			TextForm = null;
			TriggerForm = null;
			SystemDefineForm = null;
			SpriteForm = null;
			StatusContextForm = null;
			StatusGroupForm = null;
			UpgradeForm = null;
			StatusForm = null;
			WeaponModelForm = null;
			CabinForm = null;
			BackgroundForm = null;
			CabinTechGroupForm = null;
			CabinTechForm = null;
			AvgAtlasForm = null;
			AchievementForm = null;
			AvgRoleForm = null;
			AvgFaceForm = null;
			CrewModForm = null;
			ItemIconForm = null;
			ItemForm = null;
			SkillTargetForm = null;
			LevelIvalForm = null;
			ExplorationCommonForm = null;
			EnhancedItemForm = null;
			GachaMethodForm = null;
			FactionRelationForm = null;
			SkillForm = null;
			StoreForm = null;
			WorldEventForm = null;
			CabinUnlockForm = null;
			EquipmentForm = null;
			DistrictEventForm = null;
			ExploratorySkillForm = null;
			ExplorationCityForm = null;
			CostForm = null;
			ATBonusForm = null;
			AirshipUpgradeForm = null;
			CabinRecipeForm = null;
			BattleSceneForm = null;
			QuartzForm = null;
			MobGroupForm = null;
			SalvageGroupForm = null;
			QuickShopForm = null;
			LevelForm = null;
			KizunaForm = null;
			ItemDropForm = null;
			GiftboxForm = null;
			KizunaUnlockForm = null;
			RoleModelInfoForm = null;
			ShopForm = null;
			CraftLearningForm = null;
			ConqueringForm = null;
			EqEnchantForm = null;
			ElementEffectForm = null;
			BattleRolePropertyForm = null;
			AttributeUpForm = null;
			BulletinForm = null;
			BeginnerCarnivalForm = null;
			QuestForm = null;
			OrbmentForm = null;
			RoleConsumeContextForm = null;
			RaidForm = null;
			KizunaGroupForm = null;
			QuestGuideForm = null;
			MailForm = null;
			KizunaBaseAdditionForm = null;
			TutorForm = null;
			AvgReplayForm = null;
			MallForm = null;
			TrainingEventForm = null;
			LoginBonusForm = null;
			BooktabsForm = null;
			RoleTrainingForm = null;
			RoleForm = null;
			EndlessTowerForm = null;
			WordFilterForm = null;
			GachaForm = null;
			ShowOffForm = null;
			RoleShopForm = null;
			ChallengeForm = null;
			TutorialForm = null;
			GachaBoxForm = null;
			NotificationForm = null;
			GuildForm = null;
			FriendshipUnlockForm = null;
			ExpeditionForm = null;
			LimitedRewardForm = null;
			GuildBuildEquipForm = null;
			RoleAttributeBonusRuleForm = null;
			StarPlateForm = null;
			StarStoneForm = null;
			DungeonInstanceForm = null;
			DungeonSectionForm = null;
			DgnBreakBoxForm = null;
			RoleAttrBonusForm = null;
			DgnResultForm = null;
			AvatarBonusForm = null;
			AvatarBonusGroupForm = null;
			EnergyForm = null;
			CronForm = null;
			TutorialQuestSkip = null;
			AdvancingGuide = null;
			UILoginBonusDisplay = null;
		}

		public static string DesignTextToString(TextAsset cTxt, bool bIsReadBytes)
		{
			if (cTxt == null)
			{
				return null;
			}
			string empty = string.Empty;
			if (!bIsReadBytes)
			{
				return RemoveTextComments(cTxt.text);
			}
			return DecryptTextDesignBytes(cTxt.bytes);
		}

		public static string RemoveTextComments(string strSrcText)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (StringReader stringReader = new StringReader(strSrcText))
			{
				while (stringReader.Peek() != -1)
				{
					string strText = stringReader.ReadLine();
					strText = GlobalFunc.CutStrBeforeKey(ref strText, "//");
					strText = strText.Trim();
					if (!string.IsNullOrEmpty(strText))
					{
						stringBuilder.AppendLine(strText);
					}
				}
			}
			return stringBuilder.ToString();
		}

		public static string DecryptTextDesignBytes(byte[] arySrc)
		{
			int num = arySrc.Length - 1;
			byte[] array = new byte[num + 1];
			for (int num2 = num; num2 >= 0; num2--)
			{
				array[num - num2] = (byte)(arySrc[num2] ^ 0xFFu);
			}
			return Encoding.UTF8.GetString(array);
		}
	}
}
