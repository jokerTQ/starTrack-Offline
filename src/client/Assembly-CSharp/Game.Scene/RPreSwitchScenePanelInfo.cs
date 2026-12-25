namespace Game.Scene
{
	internal struct RPreSwitchScenePanelInfo
	{
		public string PanelName;

		public object[] AryArgs;

		private bool _isAvailable;

		public bool IsAvailable => _isAvailable;

		public RPreSwitchScenePanelInfo(string strPnlName, object[] aryObj)
		{
			PanelName = strPnlName;
			AryArgs = aryObj;
			_isAvailable = true;
		}
	}
}
