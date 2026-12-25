using Game.Gui.Component.Orbment.Common;
using Game.Item;
using Game.Player.Orbment;
using UnityEngine;

namespace Game.Gui.Component.Identify.Content
{
	public class UIIdentifyHovering : MonoBehaviour
	{
		[SerializeField]
		private UILabel titleLabel;

		[SerializeField]
		private UILabel contentLabel;

		[SerializeField]
		private UIQuartzHint _uiQuartzHint;

		public void SetContent(ItemStruct item)
		{
			ResetHint();
			if (item == null)
			{
				ResetHint();
			}
			else if (OrbmentUtil.IsQuartz(item.Id))
			{
				Quartz quartz = new Quartz(item);
				if (quartz != null)
				{
					_uiQuartzHint.Show(quartz);
				}
			}
			else
			{
				titleLabel.text = item.Note1;
				contentLabel.text = item.Note2;
			}
		}

		private void ResetHint()
		{
			_uiQuartzHint.Reset();
			titleLabel.text = string.Empty;
			contentLabel.text = string.Empty;
		}
	}
}
