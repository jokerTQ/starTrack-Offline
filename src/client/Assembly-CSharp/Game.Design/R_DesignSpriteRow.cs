using System;
using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignSpriteRow : IDesignRTRow
	{
		private BytesString _atlas;

		private BytesString _sprite;

		private int _id;

		private bool _mbIsAvailable;

		public string Atlas => _atlas.ToString();

		public string Sprite => _sprite.ToString();

		public int Id => _id;

		public R_DesignSpriteRow(byte[] aryBys, ref int iPos)
		{
			_atlas = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_sprite = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			if (_atlas.IsNullOrEmpty())
			{
				throw new Exception($"[ID: {Id}] the atlas path can't be None!");
			}
		}

		public void Dispose()
		{
			_atlas.Dispose();
			_sprite.Dispose();
		}
	}
}
