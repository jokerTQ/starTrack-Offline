using UnityEngine;

namespace Game.Conf
{
	public sealed class ConfigPanel : ScriptableObject
	{
		[SerializeField]
		private ExcludePanel _excludePanel;

		public ExcludePanel ExcludePanel
		{
			get
			{
				return _excludePanel;
			}
			set
			{
				_excludePanel = value;
			}
		}
	}
}
