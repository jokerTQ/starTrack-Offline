namespace Game.BiliSdk
{
	public enum GameEvent
	{
		Init = 10001,
		OnInitRecAssets,
		InitSDK,
		InitSDKDone,
		AskCyHost,
		AskCyHostSuccess,
		ResourceChecking,
		ResourceCheckingDone,
		DownloadAB,
		DownloadABDone,
		SwitchLoginScene,
		LoginSceneStart,
		OnStartButtonClicked,
		SDKLogin,
		LoginWithCyToken,
		Relogin,
		AskCyTokenVerify,
		ServerCyTokenRequest,
		ServerCyTokenReply,
		ServerAccCreate,
		ServerTokenCreate,
		AskToken,
		TokenLogin,
		ServerLoginSuccess,
		SwitchToSceneSync,
		WaitDesign,
		SyncWithServer,
		CyStartGame,
		ExplorationSceneStart
	}
}
