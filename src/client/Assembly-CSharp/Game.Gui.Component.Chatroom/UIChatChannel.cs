using System;
using Game.Design;
using Game.Gui.Panel;
using UnityEngine;

namespace Game.Gui.Component.Chatroom
{
	public class UIChatChannel : MonoBehaviour
	{
		public const int CHANNEL_WORLD = 190;

		public const int CHANNEL_WISHPER = 191;

		public const int CHANNEL_GUILD = 192;

		public const int CHANNEL_RAID = 200010905;

		[SerializeField]
		private UILabel[] mRoonNames;

		[SerializeField]
		private GameObject[] mBtnPageSwitchs;

		[SerializeField]
		private GameObject[] mBtnChannelSwitchs;

		[SerializeField]
		private PanelChat uiPanel;

		public void Init()
		{
			refreshBtnChannel();
			chkCurrentTog();
		}

		private void refreshBtnChannel()
		{
			int count = uiPanel.ChannelList.Count;
			string empty = string.Empty;
			for (int i = 0; i < mBtnChannelSwitchs.Length; i++)
			{
				if (i < count)
				{
					switch (uiPanel.ChannelList[i])
					{
					case "global":
						mRoonNames[i].text = RTDesignUtil.TextForm.GetText(190);
						break;
					case "private":
						mRoonNames[i].text = RTDesignUtil.TextForm.GetText(191);
						break;
					case "guild":
						mRoonNames[i].text = RTDesignUtil.TextForm.GetText(192);
						break;
					case "raid":
						mRoonNames[i].text = RTDesignUtil.TextForm.GetText(200010905);
						break;
					}
					mBtnChannelSwitchs[i].SetGoActive(bActive: true);
				}
				else
				{
					mBtnChannelSwitchs[i].SetGoActive(bActive: false);
				}
			}
		}

		private void chkCurrentTog()
		{
			for (int i = 0; i < mBtnChannelSwitchs.Length; i++)
			{
				if (i == uiPanel.CurrentIndex)
				{
					mBtnChannelSwitchs[i].GetComponent<UIToggle>().Set(state: true);
				}
				else
				{
					mBtnChannelSwitchs[i].GetComponent<UIToggle>().Set(state: false);
				}
			}
		}

		private void onClick_ChannelSwitch(GameObject go)
		{
			int index = Array.IndexOf(mBtnChannelSwitchs, go);
			uiPanel.OnSwitch_Channel(index);
		}

		private void Awake()
		{
			for (int i = 0; i < mBtnChannelSwitchs.Length; i++)
			{
				UIEventListener.Get(mBtnChannelSwitchs[i]).onClick = onClick_ChannelSwitch;
			}
		}
	}
}
