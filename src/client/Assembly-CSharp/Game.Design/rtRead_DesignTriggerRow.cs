using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct rtRead_DesignTriggerRow : IDesignTriggerDataRow
	{
		private const byte C_FIELD_LEN__ACAROUSELPARAMS = 2;

		private const byte C_FIELD_LEN__AROLEID = 2;

		private const byte C_FIELD_LEN__AROLEAMOUNT = 2;

		private const byte C_FIELD_LEN__AROLETYPE = 2;

		private const byte C_FIELD_LEN__ALEVELXPTYPES = 3;

		private const byte C_FIELD_LEN__ALEVELXPVALS = 3;

		private const byte C_FIELD_LEN__APANELPARAMS = 3;

		public bool _clientTriggerable;

		public int _triggerFailTriggerId;

		public int _saveGameEvent;

		public bool _aCarouselEnabled;

		public int _aCarouselType;

		public int _aCarouselOrder;

		public int[] _aCarouselParams;

		public bool _aAvgEnabled;

		public int _aAvgId;

		public bool _aBattleEnable;

		public int _aBattleMobGroup;

		public int _aBattleScene;

		public bool _aRoleEnabled;

		public int[] _aRoleID;

		public int[] _aRoleAmount;

		public int[] _aRoleType;

		public bool _aCurrEnabled;

		public int _aCurrType;

		public long _aCurrVal;

		public bool _aEnergyEnabled;

		public int _aEnergyVal;

		public bool _aItemEnabled;

		public int _aItem1Id;

		public int _aItem1Val;

		public int _aItem2Id;

		public int _aItem2Val;

		public int _aItem3Id;

		public int _aItem3Val;

		public int _aItem4Id;

		public int _aItem4Val;

		public int _aItem5Id;

		public int _aItem5Val;

		public bool _aLevelLvEnabled;

		public int _aLevelLvType;

		public int _aLevelLvVal;

		public bool _aLevelXpEnabled;

		public int[] _aLevelXpTypes;

		public int[] _aLevelXpVals;

		public bool _aNotificationEnabled;

		public BytesString _aNotificationID;

		public bool _aQuestEnabled;

		public int _aQuestAtype;

		public int _aQuestId;

		public int _aQuestStep;

		public bool _aGiftboxEnabled;

		public int _aGiftboxId;

		public bool _aOpenMarketEnabled;

		public int _aOpenMarketId;

		public bool _aOpenShopEnabled;

		public int _aOpenShopId;

		public bool _aOpenUrlEnabled;

		public BytesString _aOpenUrlName;

		public bool _aPanelEnabled;

		public BytesString _aPanelName;

		public int[] _aPanelParams;

		public bool _aSysMsgEnabled;

		public int _aSysMsgId;

		public int _aSysMsgType;

		public int _aSysMsgConfirmAct;

		public int _aSysMsgCancelAct;

		public bool _cCurrEnabled;

		public int _cCurrType;

		public int _cCurrCmp;

		public long _cCurrVal;

		public bool _cEnergyEnabled;

		public int _cEnergyCmp;

		public int _cEnergyVal;

		public bool _cFunctionActiveEnabled;

		public bool _cFunctionActive;

		public bool _cItemEnabled;

		public int _cItem1Backpack;

		public int _cItem1Id;

		public int _cItem1Cmp;

		public int _cItem1Val;

		public int _cItem2Backpack;

		public int _cItem2Id;

		public int _cItem2Cmp;

		public int _cItem2Val;

		public int _cItem3Backpack;

		public int _cItem3Id;

		public int _cItem3Cmp;

		public int _cItem3Val;

		public bool _cLevelLvEnabled;

		public int _cLevelLv1Type;

		public int _cLevelLv1Cmp;

		public int _cLevelLv1Val;

		public int _cLevelLv2Type;

		public int _cLevelLv2Cmp;

		public int _cLevelLv2Val;

		public bool _cLevelXpEnabled;

		public int _cLevelXpType;

		public int _cLevelXpCmp;

		public int _cLevelXpVal;

		public bool _cPlatformEnabled;

		public int _cPlatformType;

		public int _cPlatformCmp;

		public bool _cQuestEnabled;

		public int _cQuestId;

		public int _cQuestCtype;

		public int _cQuestStatus;

		public int _cQuestStep;

		public bool _cQuestMobEnabled;

		public int _cQuestMobQuestId;

		public int _cQuestMob1Id;

		public int _cQuestMob1Count;

		public int _cQuestMob2Id;

		public int _cQuestMob2Count;

		public int _cQuestMob3Id;

		public int _cQuestMob3Count;

		public bool _cTriggerEnabled;

		public int _cTriggerCtype;

		public int _cTrigger1Id;

		public int _cTrigger2Id;

		public int _cTrigger3Id;

		public int _id;

		public bool ClientTriggerable => _clientTriggerable;

		public int TriggerFailTriggerId => _triggerFailTriggerId;

		public int SaveGameEvent => _saveGameEvent;

		public int Id => _id;

		public bool ABattleEnable => _aBattleEnable;

		public int ABattleMobGroup => _aBattleMobGroup;

		public int ABattleScene => _aBattleScene;

		public bool ACurrEnabled => _aCurrEnabled;

		public int ACurrType => _aCurrType;

		public long ACurrVal => _aCurrVal;

		public bool AEnergyEnabled => _aEnergyEnabled;

		public int AEnergyVal => _aEnergyVal;

		public bool AItemEnabled => _aItemEnabled;

		public int AItem1Id => _aItem1Id;

		public int AItem1Val => _aItem1Val;

		public int AItem2Id => _aItem2Id;

		public int AItem2Val => _aItem2Val;

		public int AItem3Id => _aItem3Id;

		public int AItem3Val => _aItem3Val;

		public int AItem4Id => _aItem4Id;

		public int AItem4Val => _aItem4Val;

		public int AItem5Id => _aItem5Id;

		public int AItem5Val => _aItem5Val;

		public bool ALevelLvEnabled => _aLevelLvEnabled;

		public int ALevelLvType => _aLevelLvType;

		public int ALevelLvVal => _aLevelLvVal;

		public bool ALevelXpEnabled => _aLevelXpEnabled;

		public int[] ALevelXpTypes => _aLevelXpTypes;

		public int[] ALevelXpVals => _aLevelXpVals;

		public bool CCurrEnabled => _cCurrEnabled;

		public int CCurrType => _cCurrType;

		public int CCurrCmp => _cCurrCmp;

		public long CCurrVal => _cCurrVal;

		public bool CEnergyEnabled => _cEnergyEnabled;

		public int CEnergyCmp => _cEnergyCmp;

		public int CEnergyVal => _cEnergyVal;

		public bool CFunctionActiveEnabled => _cFunctionActiveEnabled;

		public bool CFunctionActive => _cFunctionActive;

		public bool CItemEnabled => _cItemEnabled;

		public int CItem1Backpack => _cItem1Backpack;

		public int CItem1Id => _cItem1Id;

		public int CItem1Cmp => _cItem1Cmp;

		public int CItem1Val => _cItem1Val;

		public int CItem2Backpack => _cItem2Backpack;

		public int CItem2Id => _cItem2Id;

		public int CItem2Cmp => _cItem2Cmp;

		public int CItem2Val => _cItem2Val;

		public int CItem3Backpack => _cItem3Backpack;

		public int CItem3Id => _cItem3Id;

		public int CItem3Cmp => _cItem3Cmp;

		public int CItem3Val => _cItem3Val;

		public bool CLevelLvEnabled => _cLevelLvEnabled;

		public int CLevelLv1Type => _cLevelLv1Type;

		public int CLevelLv1Cmp => _cLevelLv1Cmp;

		public int CLevelLv1Val => _cLevelLv1Val;

		public int CLevelLv2Type => _cLevelLv2Type;

		public int CLevelLv2Cmp => _cLevelLv2Cmp;

		public int CLevelLv2Val => _cLevelLv2Val;

		public bool CLevelXpEnabled => _cLevelXpEnabled;

		public int CLevelXpType => _cLevelXpType;

		public int CLevelXpCmp => _cLevelXpCmp;

		public int CLevelXpVal => _cLevelXpVal;

		public bool CPlatformEnabled => _cPlatformEnabled;

		public int CPlatformType => _cPlatformType;

		public int CPlatformCmp => _cPlatformCmp;

		public bool CQuestEnabled => _cQuestEnabled;

		public int CQuestId => _cQuestId;

		public int CQuestCtype => _cQuestCtype;

		public int CQuestStatus => _cQuestStatus;

		public int CQuestStep => _cQuestStep;

		public bool CQuestMobEnabled => _cQuestMobEnabled;

		public int CQuestMobQuestId => _cQuestMobQuestId;

		public int CQuestMob1Id => _cQuestMob1Id;

		public int CQuestMob1Count => _cQuestMob1Count;

		public int CQuestMob2Id => _cQuestMob2Id;

		public int CQuestMob2Count => _cQuestMob2Count;

		public int CQuestMob3Id => _cQuestMob3Id;

		public int CQuestMob3Count => _cQuestMob3Count;

		public bool CTriggerEnabled => _cTriggerEnabled;

		public int CTriggerCtype => _cTriggerCtype;

		public int CTrigger1Id => _cTrigger1Id;

		public int CTrigger2Id => _cTrigger2Id;

		public int CTrigger3Id => _cTrigger3Id;

		public bool CarouselEnabled => _aCarouselEnabled;

		public int CarouselType => _aCarouselType;

		public int CarouselOrder => _aCarouselOrder;

		public int[] CarouselParams => _aCarouselParams;

		public bool AvgEnabled => _aAvgEnabled;

		public int AvgId => _aAvgId;

		public bool RoleEnabled => _aRoleEnabled;

		public int[] RoleID => _aRoleID;

		public int[] RoleAmount => _aRoleAmount;

		public int[] RoleType => _aRoleType;

		public bool NotificationEnabled => _aNotificationEnabled;

		public string NotificationID => _aNotificationID.ToString();

		public bool QuestEnabled => _aQuestEnabled;

		public int QuestAtype => _aQuestAtype;

		public int QuestId => _aQuestId;

		public int QuestStep => _aQuestStep;

		public bool GiftboxEnabled => _aGiftboxEnabled;

		public int GiftboxId => _aGiftboxId;

		public bool OpenMarketEnabled => _aOpenMarketEnabled;

		public int OpenMarketId => _aOpenMarketId;

		public bool OpenShopEnabled => _aOpenShopEnabled;

		public int OpenShopId => _aOpenShopId;

		public bool OpenUrlEnabled => _aOpenUrlEnabled;

		public string OpenUrlName => _aOpenUrlName.ToString();

		public bool PanelEnabled => _aPanelEnabled;

		public string PanelName => _aPanelName.ToString();

		public int[] PanelParams => _aPanelParams;

		public bool SysMsgEnabled => _aSysMsgEnabled;

		public int SysMsgId => _aSysMsgId;

		public int SysMsgType => _aSysMsgType;

		public int SysMsgConfirmAct => _aSysMsgConfirmAct;

		public int SysMsgCancelAct => _aSysMsgCancelAct;

		public rtRead_DesignTriggerRow(byte[] aryBys, ref int iPos)
		{
			_clientTriggerable = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_triggerFailTriggerId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_saveGameEvent = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aCarouselEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aCarouselType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aCarouselOrder = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aCarouselParams = new int[2];
			for (int i = 0; i < _aCarouselParams.Length; i++)
			{
				_aCarouselParams[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_aAvgEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aAvgId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aBattleEnable = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aBattleMobGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aBattleScene = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aRoleEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aRoleID = new int[2];
			for (int j = 0; j < _aRoleID.Length; j++)
			{
				_aRoleID[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_aRoleAmount = new int[2];
			for (int k = 0; k < _aRoleAmount.Length; k++)
			{
				_aRoleAmount[k] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_aRoleType = new int[2];
			for (int l = 0; l < _aRoleType.Length; l++)
			{
				_aRoleType[l] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_aCurrEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aCurrType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aCurrVal = DesignUtil.PosRead_Int64(aryBys, ref iPos);
			_aEnergyEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aEnergyVal = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aItemEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aItem1Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aItem1Val = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aItem2Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aItem2Val = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aItem3Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aItem3Val = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aItem4Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aItem4Val = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aItem5Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aItem5Val = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aLevelLvEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aLevelLvType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aLevelLvVal = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aLevelXpEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aLevelXpTypes = new int[3];
			for (int m = 0; m < _aLevelXpTypes.Length; m++)
			{
				_aLevelXpTypes[m] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_aLevelXpVals = new int[3];
			for (int n = 0; n < _aLevelXpVals.Length; n++)
			{
				_aLevelXpVals[n] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_aNotificationEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aNotificationID = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_aQuestEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aQuestAtype = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aQuestId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aQuestStep = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aGiftboxEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aGiftboxId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aOpenMarketEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aOpenMarketId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aOpenShopEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aOpenShopId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aOpenUrlEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aOpenUrlName = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_aPanelEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aPanelName = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_aPanelParams = new int[3];
			for (int num = 0; num < _aPanelParams.Length; num++)
			{
				_aPanelParams[num] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_aSysMsgEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_aSysMsgId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aSysMsgType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aSysMsgConfirmAct = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_aSysMsgCancelAct = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cCurrEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_cCurrType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cCurrCmp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cCurrVal = DesignUtil.PosRead_Int64(aryBys, ref iPos);
			_cEnergyEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_cEnergyCmp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cEnergyVal = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cFunctionActiveEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_cFunctionActive = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_cItemEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_cItem1Backpack = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cItem1Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cItem1Cmp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cItem1Val = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cItem2Backpack = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cItem2Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cItem2Cmp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cItem2Val = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cItem3Backpack = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cItem3Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cItem3Cmp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cItem3Val = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cLevelLvEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_cLevelLv1Type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cLevelLv1Cmp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cLevelLv1Val = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cLevelLv2Type = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cLevelLv2Cmp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cLevelLv2Val = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cLevelXpEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_cLevelXpType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cLevelXpCmp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cLevelXpVal = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cPlatformEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_cPlatformType = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cPlatformCmp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cQuestEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_cQuestId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cQuestCtype = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cQuestStatus = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cQuestStep = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cQuestMobEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_cQuestMobQuestId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cQuestMob1Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cQuestMob1Count = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cQuestMob2Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cQuestMob2Count = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cQuestMob3Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cQuestMob3Count = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cTriggerEnabled = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_cTriggerCtype = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cTrigger1Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cTrigger2Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cTrigger3Id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 2; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int j = 0; j < 2; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int k = 0; k < 2; k++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int l = 0; l < 2; l++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int64(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			for (int m = 0; m < 3; m++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int n = 0; n < 3; n++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			for (int num = 0; num < 3; num++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int64(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}
	}
}
