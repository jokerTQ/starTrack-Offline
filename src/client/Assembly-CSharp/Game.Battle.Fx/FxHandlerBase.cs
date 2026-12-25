using Game.Gui.Panel;
using UnityEngine;

namespace Game.Battle.Fx
{
	public abstract class FxHandlerBase
	{
		protected Camera mainCamera;

		protected PanelBattle panel;

		protected FxParser.FxParserData parserData;

		private bool IsAutoIncreaseOrder;

		public FxHandlerBase(bool isAutoIncreaseOrder)
		{
			IsAutoIncreaseOrder = isAutoIncreaseOrder;
		}

		public void Init(FxParser.FxParserData fxParserData, Camera camera, PanelBattle panel)
		{
			parserData = fxParserData;
			mainCamera = camera;
			this.panel = panel;
		}

		public FxSet GetFxSet(DamageArgs args)
		{
			if (OnCondition(args))
			{
				FxSet result = OnGetFxSet(args);
				if (IsAutoIncreaseOrder)
				{
					parserData.Order++;
				}
				return result;
			}
			return new FxSet();
		}

		protected abstract bool OnCondition(DamageArgs args);

		protected abstract FxSet OnGetFxSet(DamageArgs args);
	}
}
