#define LOG_DEBUG
using System.Text;
using TitanUtil;

namespace Game.Core.Gui.Panel.Tool
{
	public class LayerControlPrinter : IPanelInfoPrinter
	{
		public void Print(string title, params object[] args)
		{
			if (args != null && args.Length > 0)
			{
				PanelLaunchSetting panelLaunchSetting = (PanelLaunchSetting)args[0];
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine(title);
				stringBuilder.AppendLine($"Panel Name: {panelLaunchSetting.Name}");
				stringBuilder.AppendLine($"Panel Anchor: {panelLaunchSetting.PanelAnchor.ToString()}");
				stringBuilder.AppendLine($"Panel Option: {panelLaunchSetting.CtrlOption.ToString()}");
				stringBuilder.AppendLine($"Panel Layer: {panelLaunchSetting.Layer}");
				stringBuilder.AppendLine($"Panel Group: {panelLaunchSetting.Group.ToString()}");
				stringBuilder.AppendLine(string.Format("Panel Parent: {0}", (!(panelLaunchSetting.Parent == null)) ? panelLaunchSetting.Parent.name : "null"));
				Log.Debug(stringBuilder.ToString());
			}
		}
	}
}
