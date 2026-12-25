namespace Game.Player.Gacha
{
	public enum GachaRpcCmd
	{
		GachaReq = 1,
		GachaRply = 2,
		GachaHistoryReq = 3,
		GachaHistoryRply = 4,
		GetValidBoxIdsReq = 5,
		GetValidBoxIdsRply = 6,
		GetLastOneReq = 7,
		GetLastOneRply = 8,
		ResetGachaBoxReq = 9,
		ResetGachaBox = 10,
		UnlockGacha = 11,
		GachaDataReq = 12,
		GachaDataRply = 13,
		UnlockBox = 14,
		DailyGacha = 15,
		ResetAllDailyGacha = 16,
		ProgressGachaTimes = 17,
		ClearProgressGachaTimes = 18,
		GmGachaRply = 19,
		FetchPregachaComplete = 20,
		FetchPregachaReq = 21,
		FetchPregachaRply = 22,
		PayPregachaReq = 23,
		PayPregachaRply = 24,
		GetTimesRecordList = 25,
		GetTimesRecordListRply = 26,
		Error = 65535
	}
}
