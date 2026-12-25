using Game.Design;

namespace Game.Player.Gacha
{
	public class ValidGachaIdData
	{
		public int Id;

		public int Order;

		public ValidGachaIdData(int gachaId)
		{
			Id = gachaId;
			Order = RTDesignUtil.GachaBoxForm.GetRow(gachaId).Order;
		}
	}
}
