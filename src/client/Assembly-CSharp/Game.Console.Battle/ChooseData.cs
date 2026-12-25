using System;
using Game.Core.Extension;

namespace Game.Console.Battle
{
	public class ChooseData
	{
		public string Text { get; set; }

		public Action OnChoose { get; set; }

		public bool IsMask { get; set; }

		public void OnCb()
		{
			OnChoose.SafeInvoke();
		}
	}
}
