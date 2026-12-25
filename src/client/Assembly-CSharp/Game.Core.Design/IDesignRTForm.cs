namespace Game.Core.Design
{
	public interface IDesignRTForm
	{
		int RowCount { get; }

		bool IsAvailable { get; }

		string ReadFileBytes(byte[] aryBys, bool isIosAryBys = false);

		bool CheckTimeStamp(int iTimeStamp);

		void DoParseAll();
	}
}
