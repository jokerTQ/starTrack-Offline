using Defines;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignRoleModelInfoRow : IDesignRTRow
	{
		private int _name;

		private int _comment;

		private int _speak1;

		private int _speak2;

		private int _speak3;

		private BytesString _deathSound;

		private BytesString _portrait;

		private bool _showHalf;

		private BytesString _battleModel;

		private BytesString _battleAct;

		private BytesString _deadAct;

		private int _voi_await;

		private int _voi_spell;

		private int _voi_cast;

		private int _voi_item;

		private int _voi_wound1;

		private int _voi_wound2;

		private int _voi_down;

		private int _voi_victory1;

		private int _voi_victory2;

		private int _portrait256;

		private int _portrait110;

		private int _charAvgHalf;

		private int _charAvgHead;

		private int _charBattlePortrait;

		private int _charBattleFacePortrait;

		private int _charGachaCard;

		private int _sbreakSprite;

		private int _cutinSprite;

		private int _id;

		public string VoiAwait;

		public string VoiSpell;

		public string VoiCast;

		public string VoiItem;

		public string VoiWound1;

		public string VoiWound2;

		public string VoiDown;

		public string VoiVictory1;

		public string VoiVictory2;

		private bool _mbIsAvailable;

		public int Comment => _comment;

		public int Speak1 => _speak1;

		public int Speak2 => _speak2;

		public int Speak3 => _speak3;

		public string DeathSound => _deathSound.ToString();

		public string Portrait => _portrait.ToString();

		public bool ShowHalf => _showHalf;

		public string BattleModel => _battleModel.ToString();

		public string BattleAct => _battleAct.ToString();

		public string DeadAct => _deadAct.ToString();

		public int Portrait256 => _portrait256;

		public int Portrait110 => _portrait110;

		public int CharAvgHalf => _charAvgHalf;

		public int CharAvgHead => _charAvgHead;

		public int CharBattlePortrait => _charBattlePortrait;

		public int CharBattleFacePortrait => _charBattleFacePortrait;

		public int CharGachaCard => _charGachaCard;

		public int SbreakSprite => _sbreakSprite;

		public int CutinSprite => _cutinSprite;

		public int Id => _id;

		public string Name => RTDesignUtil.TextForm.GetRow(_name).Text;

		public R_DesignRoleModelInfoRow(byte[] aryBys, ref int iPos)
		{
			_name = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_comment = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_speak1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_speak2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_speak3 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_deathSound = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_portrait = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_showHalf = DesignUtil.PosRead_Boolean(aryBys, ref iPos);
			_battleModel = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_battleAct = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_deadAct = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_voi_await = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_voi_spell = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_voi_cast = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_voi_item = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_voi_wound1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_voi_wound2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_voi_down = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_voi_victory1 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_voi_victory2 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_portrait256 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_portrait110 = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_charAvgHalf = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_charAvgHead = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_charBattlePortrait = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_charBattleFacePortrait = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_charGachaCard = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_sbreakSprite = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_cutinSprite = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			VoiAwait = null;
			VoiSpell = null;
			VoiCast = null;
			VoiItem = null;
			VoiWound1 = null;
			VoiWound2 = null;
			VoiDown = null;
			VoiVictory1 = null;
			VoiVictory2 = null;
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
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Boolean(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			VoiAwait = GetVoice(_voi_await);
			VoiSpell = GetVoice(_voi_spell);
			VoiCast = GetVoice(_voi_cast);
			VoiItem = GetVoice(_voi_item);
			VoiWound1 = GetVoice(_voi_wound1);
			VoiWound2 = GetVoice(_voi_wound2);
			VoiDown = GetVoice(_voi_down);
			VoiVictory1 = GetVoice(_voi_victory1);
			VoiVictory2 = GetVoice(_voi_victory2);
		}

		public void Dispose()
		{
			_battleModel.Dispose();
			_battleAct.Dispose();
			_deadAct.Dispose();
		}

		private string GetVoice(int id)
		{
			return (!RTDesignUtil.VoiceForm.HasRow(id)) ? string.Empty : RTDesignUtil.VoiceForm.GetRow(id).VoiceName;
		}
	}
}
