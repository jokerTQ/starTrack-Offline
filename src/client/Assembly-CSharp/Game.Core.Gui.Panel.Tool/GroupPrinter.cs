#define LOG_DEBUG
using System.Text;
using TitanUtil;

namespace Game.Core.Gui.Panel.Tool
{
	public class GroupPrinter : IPanelInfoPrinter
	{
		private PanelStorageGroup _group;

		public GroupPrinter(PanelStorageGroup group)
		{
			_group = group;
		}

		public void Print(string title, params object[] args)
		{
			int layerTotal = _group.GetLayerTotal();
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < layerTotal; i++)
			{
				string panelName = _group.GetPanelName(i);
				PanelRes res = _group.GetRes(panelName);
				string arg = string.Empty;
				string arg2 = string.Empty;
				UIPanel[] componentsInChildren = res.GetComponentsInChildren<UIPanel>();
				foreach (UIPanel uIPanel in componentsInChildren)
				{
					arg = $"{arg}{uIPanel.depth},";
					arg2 = $"{arg2}{uIPanel.depth - res.DepthOffset},";
				}
				stringBuilder.AppendLine($"-----------------------------------------------");
				stringBuilder.AppendLine($">layer: {res.Layer}");
				stringBuilder.AppendLine($">>name: {res.name}");
				stringBuilder.AppendLine($">>>start from: {res.DepthOffset}");
				stringBuilder.AppendLine($">>>>original depth: {arg2}");
				stringBuilder.AppendLine($">>>>>depth: {arg}");
				stringBuilder.AppendLine($">>>>>>priority: {res.Priority}");
				stringBuilder.AppendLine($"-----------------------------------------------");
			}
			Log.Debug(">>>---PrintLayerList {0} \n{1}\n", title, stringBuilder.ToString());
		}
	}
}
