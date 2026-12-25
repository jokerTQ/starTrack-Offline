namespace TitanStack
{
	public enum MessageError
	{
		SendNotConnected = 4097,
		SendEncode = 4098,
		SendLengthExceeded = 4099,
		SendSocketWrite = 4113,
		SendUnknown = 4249,
		RecvHeaderRead = 8193,
		RecvHeaderDecode = 8194,
		RecvBodyRead = 8195,
		RecvBodyDecode = 8196,
		RecvSocketRead = 8209,
		RecvUnknown = 8345
	}
}
