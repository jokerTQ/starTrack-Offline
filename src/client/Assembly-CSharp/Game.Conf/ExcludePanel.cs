using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Conf
{
	[Serializable]
	public class ExcludePanel
	{
		[SerializeField]
		private List<string> _whenEnableSectionPanelOpened;

		public List<string> WhenEnableSectionPanelOpened
		{
			get
			{
				return _whenEnableSectionPanelOpened;
			}
			set
			{
				_whenEnableSectionPanelOpened = value;
			}
		}
	}
}
