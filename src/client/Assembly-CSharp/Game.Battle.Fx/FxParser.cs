using System.Collections.Generic;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Battle.Fx
{
	public class FxParser
	{
		public class FxParserData
		{
			public int Order;
		}

		private List<FxHandlerBase> _handlerTable = new List<FxHandlerBase>();

		private bool _isInit;

		private FxParserData _parserData = new FxParserData();

		public FxParser()
		{
			_handlerTable.Add(new CriticalFTHandler(isAutoIncreaseOrder: false));
			_handlerTable.Add(new HPFTHandler(isAutoIncreaseOrder: true));
			_handlerTable.Add(new EPFTHandler(isAutoIncreaseOrder: true));
			_handlerTable.Add(new CPFTHandler(isAutoIncreaseOrder: true));
			_handlerTable.Add(new WeakPointFTHandler(isAutoIncreaseOrder: false));
			_handlerTable.Add(new GuardFTHandler(isAutoIncreaseOrder: true));
			_handlerTable.Add(new ResistFTHandler(isAutoIncreaseOrder: true));
			_handlerTable.Add(new MissFTHandler(isAutoIncreaseOrder: true));
			_handlerTable.Add(new StatusFTHandler(isAutoIncreaseOrder: false));
		}

		public void Init(Camera camera, PanelBattle panel)
		{
			if (!_isInit)
			{
				_isInit = true;
				for (int i = 0; i < _handlerTable.Count; i++)
				{
					_handlerTable[i].Init(_parserData, camera, panel);
				}
			}
		}

		public FxSet Parse(List<DamageArgs> damages)
		{
			FxSet fxSet = new FxSet();
			if (damages == null)
			{
				return fxSet;
			}
			for (int i = 0; i < damages.Count; i++)
			{
				_parserData.Order = 0;
				ParseFx(fxSet, damages[i]);
			}
			return fxSet;
		}

		private void ParseFx(FxSet set, DamageArgs args)
		{
			if (args == null)
			{
				return;
			}
			for (int i = 0; i < _handlerTable.Count; i++)
			{
				FxSet fxSet = _handlerTable[i].GetFxSet(args);
				for (int j = 0; j < fxSet.FTDatas.Count; j++)
				{
					set.AddFTData(fxSet.FTDatas[j]);
				}
			}
		}
	}
}
