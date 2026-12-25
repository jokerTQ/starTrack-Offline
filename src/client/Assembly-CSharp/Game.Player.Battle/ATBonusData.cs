using Game.Design;
using Newtonsoft.Json;

namespace Game.Player.Battle
{
	[JsonObject(MemberSerialization.OptIn)]
	public class ATBonusData
	{
		[JsonProperty("id")]
		private int _id;

		[JsonProperty("on_turn_start")]
		private bool _on_turn_start;

		private bool _isShow = true;

		private R_DesignATBonusRow Row => RTDesignUtil.ATBonusForm.GetRow(Id);

		public int Id => _id;

		public ATBonusCase Case => Row.Case;

		public bool IsNoDelay => Case == ATBonusCase.NoDelay;

		public string Icon => (!_isShow) ? string.Empty : Row.Icon;

		public int Num => _isShow ? Row.Num : 0;

		public string Info => (!_isShow) ? string.Empty : Row.Info;

		public void Activate()
		{
			if (_on_turn_start)
			{
				_isShow = false;
			}
		}
	}
}
