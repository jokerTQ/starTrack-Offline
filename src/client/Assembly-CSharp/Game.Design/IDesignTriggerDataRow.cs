namespace Game.Design
{
	public interface IDesignTriggerDataRow
	{
		bool ClientTriggerable { get; }

		int TriggerFailTriggerId { get; }

		bool ABattleEnable { get; }

		int ABattleMobGroup { get; }

		int ABattleScene { get; }

		bool ACurrEnabled { get; }

		int ACurrType { get; }

		long ACurrVal { get; }

		bool AEnergyEnabled { get; }

		int AEnergyVal { get; }

		bool AItemEnabled { get; }

		int AItem1Id { get; }

		int AItem1Val { get; }

		int AItem2Id { get; }

		int AItem2Val { get; }

		int AItem3Id { get; }

		int AItem3Val { get; }

		int AItem4Id { get; }

		int AItem4Val { get; }

		int AItem5Id { get; }

		int AItem5Val { get; }

		bool ALevelLvEnabled { get; }

		int ALevelLvType { get; }

		int ALevelLvVal { get; }

		bool ALevelXpEnabled { get; }

		int[] ALevelXpTypes { get; }

		int[] ALevelXpVals { get; }

		bool CCurrEnabled { get; }

		int CCurrType { get; }

		int CCurrCmp { get; }

		long CCurrVal { get; }

		bool CEnergyEnabled { get; }

		int CEnergyCmp { get; }

		int CEnergyVal { get; }

		bool CFunctionActiveEnabled { get; }

		bool CFunctionActive { get; }

		bool CItemEnabled { get; }

		int CItem1Backpack { get; }

		int CItem1Id { get; }

		int CItem1Cmp { get; }

		int CItem1Val { get; }

		int CItem2Backpack { get; }

		int CItem2Id { get; }

		int CItem2Cmp { get; }

		int CItem2Val { get; }

		int CItem3Backpack { get; }

		int CItem3Id { get; }

		int CItem3Cmp { get; }

		int CItem3Val { get; }

		bool CLevelLvEnabled { get; }

		int CLevelLv1Type { get; }

		int CLevelLv1Cmp { get; }

		int CLevelLv1Val { get; }

		int CLevelLv2Type { get; }

		int CLevelLv2Cmp { get; }

		int CLevelLv2Val { get; }

		bool CLevelXpEnabled { get; }

		int CLevelXpType { get; }

		int CLevelXpCmp { get; }

		int CLevelXpVal { get; }

		bool CPlatformEnabled { get; }

		int CPlatformType { get; }

		int CPlatformCmp { get; }

		bool CQuestEnabled { get; }

		int CQuestId { get; }

		int CQuestCtype { get; }

		int CQuestStatus { get; }

		int CQuestStep { get; }

		bool CQuestMobEnabled { get; }

		int CQuestMobQuestId { get; }

		int CQuestMob1Id { get; }

		int CQuestMob1Count { get; }

		int CQuestMob2Id { get; }

		int CQuestMob2Count { get; }

		int CQuestMob3Id { get; }

		int CQuestMob3Count { get; }

		bool CTriggerEnabled { get; }

		int CTriggerCtype { get; }

		int CTrigger1Id { get; }

		int CTrigger2Id { get; }

		int CTrigger3Id { get; }

		int Id { get; }

		bool CarouselEnabled { get; }

		int CarouselType { get; }

		int CarouselOrder { get; }

		int[] CarouselParams { get; }

		bool AvgEnabled { get; }

		int AvgId { get; }

		bool RoleEnabled { get; }

		int[] RoleID { get; }

		int[] RoleAmount { get; }

		int[] RoleType { get; }

		bool NotificationEnabled { get; }

		string NotificationID { get; }

		bool QuestEnabled { get; }

		int QuestAtype { get; }

		int QuestId { get; }

		int QuestStep { get; }

		bool GiftboxEnabled { get; }

		int GiftboxId { get; }

		bool OpenMarketEnabled { get; }

		int OpenMarketId { get; }

		bool OpenShopEnabled { get; }

		int OpenShopId { get; }

		bool OpenUrlEnabled { get; }

		string OpenUrlName { get; }

		bool PanelEnabled { get; }

		string PanelName { get; }

		int[] PanelParams { get; }

		bool SysMsgEnabled { get; }

		int SysMsgId { get; }

		int SysMsgType { get; }

		int SysMsgConfirmAct { get; }

		int SysMsgCancelAct { get; }
	}
}
