namespace Game.Gui.Component.ToolTip
{
	public class ToolTipData
	{
		public ToolTipTextSetting Title;

		public ToolTipTextSetting Content;

		public bool UpdateCenterPosition;

		public ToolTipData(ToolTipTextSetting title, ToolTipTextSetting content, bool updateCenterPosition = true)
		{
			Title = title;
			Content = content;
			UpdateCenterPosition = updateCenterPosition;
		}
	}
}
