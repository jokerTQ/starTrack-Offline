namespace Game.Player.Mail
{
	public enum MailRpcCmd
	{
		MailListReq = 1,
		MailListRply,
		UnreadMailCountReq,
		UnreadMailCountRply,
		ReceiveReq,
		ReceiveRply,
		ReceiveAllReq,
		ReceiveAllRply,
		DeleteReq,
		DeleteRply,
		DeleteAllReq,
		DeleteAllRply
	}
}
