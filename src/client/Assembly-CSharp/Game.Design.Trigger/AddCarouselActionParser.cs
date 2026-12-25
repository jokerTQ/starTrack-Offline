using System;
using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(AddCarouselActionParser))]
	public class AddCarouselActionParser : BaseTriggerActionParser<AddCarouselAction>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.CarouselEnabled;
		}

		protected override void OnParse(AddCarouselAction action, IDesignTriggerDataRow row)
		{
			action.CarouselType = row.CarouselType;
			action.Params = new object[row.CarouselParams.Length];
			action.Order = row.CarouselOrder;
			Array.Copy(row.CarouselParams, action.Params, action.Params.Length);
		}
	}
}
