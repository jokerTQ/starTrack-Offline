namespace Game.Gui.Component.Common.FloatingText
{
	public class UIDynamicFloatingText : UIFloatingText
	{
		private UILabel _label;

		private UILabel Label
		{
			get
			{
				if (_label == null)
				{
					_label = GetComponentInChildren<UILabel>();
				}
				return _label;
			}
		}

		protected override void OnPlay(FTData data)
		{
			if (!(Label == null))
			{
				Label.text = data.text;
				Label.color = data.color;
			}
		}
	}
}
