using Game.Common;

namespace Game.Player.TrainingEvent
{
	public class TrainingEventRushGiftEventArgs
	{
		public bool Success;

		public int ID;

		public int Exp;

		public GiftBoxResultInfo GiftResult;

		public void Dispose()
		{
			if (GiftResult != null)
			{
				GiftResult.Dispose();
			}
			GiftResult = null;
		}
	}
}
