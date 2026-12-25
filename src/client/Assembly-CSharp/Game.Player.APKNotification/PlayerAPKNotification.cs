using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Player;
using Game.PushNotification;

namespace Game.Player.APKNotification
{
	public sealed class PlayerAPKNotification : PlayerBase<PlayerAPKNotification>
	{
		public void OnClientCmdReceived(NotiRpcClientCmd cmd, List<int> intargs, List<string> strargs)
		{
			if (cmd == NotiRpcClientCmd.update_noti_data)
			{
				SetNotiTime(intargs, strargs);
			}
		}

		private void SetNotiTime(List<int> intargs, List<string> strargs)
		{
			NotiTimeData notiTimeData = new NotiTimeData();
			notiTimeData.notiID = intargs[0];
			notiTimeData.spanSec = intargs[1];
			notiTimeData.title = strargs[0];
			notiTimeData.subtitle = strargs[1];
			notiTimeData.tickerText = strargs[2];
			notiTimeData.extraData = strargs[3];
			SingletonBase<PushNotificationManager>.Instance.NotifyAfter(notiTimeData.spanSec, notiTimeData.title, notiTimeData.subtitle, notiTimeData.tickerText, notiTimeData.extraData, notiTimeData.notiID);
		}
	}
}
