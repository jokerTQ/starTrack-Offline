using System;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignProgressivePriceRow : IDesignRTRow
	{
		private const byte C_FIELD_LEN__GACHA = 5;

		private const byte C_FIELD_LEN__TRAINING_EVENT = 10;

		private int _price;

		private int _discount;

		private int _continue_price;

		private int MarketRefreshPrice;

		private int _evtApPrice;

		private int _evtApDiscount;

		private int[] _gacha;

		private int[] _training_event;

		private int _towerAp;

		private int _enchantPrice;

		private int _conqueringRefreshPrice;

		private int _id;

		public ApPriceData ApPrice;

		public ApPriceData EvtApPrice;

		private bool _mbIsAvailable;

		public int[] Gacha => _gacha;

		public int EnchantPrice => _enchantPrice;

		public int ConqueringRefreshPrice => _conqueringRefreshPrice;

		public int Id => _id;

		public int RowMarketRefreshPrice => MarketRefreshPrice;

		public int ContinuePrice => _continue_price;

		public int TowerApPrice => _towerAp;

		public int RowConqueringRefreshPrice => _conqueringRefreshPrice;

		public int[] TrainingEventPrice => _training_event;

		public R_DesignProgressivePriceRow(byte[] aryBys, ref int iPos)
		{
			_price = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_discount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_continue_price = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			MarketRefreshPrice = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_evtApPrice = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_evtApDiscount = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_gacha = new int[5];
			for (int i = 0; i < _gacha.Length; i++)
			{
				_gacha[i] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_training_event = new int[10];
			for (int j = 0; j < _training_event.Length; j++)
			{
				_training_event[j] = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			}
			_towerAp = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_enchantPrice = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_conqueringRefreshPrice = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			ApPrice = null;
			EvtApPrice = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			for (int i = 0; i < 5; i++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			for (int j = 0; j < 10; j++)
			{
				DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			}
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (_discount < 0)
			{
				throw new Exception($"ID{Id} : Discount < 0");
			}
			if (_price < -1)
			{
				throw new Exception($"ID{Id} : Price < -1 ");
			}
			if (_price != -1 && _discount > _price)
			{
				throw new Exception($"ID{Id} : Discount > Price");
			}
			ApPrice = new ApPriceData(_price, _discount);
			EvtApPrice = new ApPriceData(_evtApPrice, _evtApDiscount);
		}

		public void Dispose()
		{
			_gacha = null;
			_training_event = null;
			ApPrice = null;
			EvtApPrice = null;
		}
	}
}
