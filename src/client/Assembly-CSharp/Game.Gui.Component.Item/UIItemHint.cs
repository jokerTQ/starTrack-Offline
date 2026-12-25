using Game.Gui.Component.Orbment.Common;
using Game.Item;
using Game.Player.Orbment;
using UnityEngine;

namespace Game.Gui.Component.Item
{
	public class UIItemHint : MonoBehaviour
	{
		[SerializeField]
		private UIQuartzHint quartzHint;

		[SerializeField]
		private UILabel _hint;

		public void Show(ItemStruct item)
		{
			if (item == null)
			{
				Hide();
			}
			else if (OrbmentUtil.IsQuartz(item.Id))
			{
				Quartz quartz = new Quartz(item);
				quartzHint.Show(quartz);
				_hint.text = string.Empty;
			}
			else
			{
				quartzHint.Reset();
				_hint.text = $"{item.Note1}\n{item.Note2}";
			}
		}

		public void Hide()
		{
			_hint.text = string.Empty;
			quartzHint.Reset();
		}
	}
}
