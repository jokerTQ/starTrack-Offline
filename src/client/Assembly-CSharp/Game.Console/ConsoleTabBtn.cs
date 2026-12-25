using System;
using Game.Core.Extension;
using Game.Gui.Component.Common;
using UnityEngine;

namespace Game.Console
{
	public class ConsoleTabBtn : UIClickBase
	{
		[SerializeField]
		private UILabel _label;

		public int _id;

		public int Id
		{
			get
			{
				return _id;
			}
			set
			{
				_id = value;
				base.gameObject.name = value.ToString();
				_label.text = value.ToString();
			}
		}

		public Action<int> OnClickCb { get; set; }

		protected override void OnLeftClick(bool isHeavy)
		{
			OnClickCb.SafeInvoke(Id);
		}
	}
}
