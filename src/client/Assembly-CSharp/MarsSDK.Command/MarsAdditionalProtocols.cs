using System;
using System.Collections.Generic;
using MarsSDK.Command.Extended;
using UnityEngine;

namespace MarsSDK.Command
{
	public class MarsAdditionalProtocols
	{
		private static Dictionary<eNetCmd_Extended, Action<string[]>> replyAction = new Dictionary<eNetCmd_Extended, Action<string[]>>();

		public static void OnReplyRegister(eNetCmd_Extended cmd, Action<string[]> action)
		{
			if (!replyAction.ContainsKey(cmd))
			{
				Debug.Log(string.Concat("Added new command ", cmd, ", action ", action.ToString()));
				replyAction.Add(cmd, action);
			}
			else if (action != replyAction[cmd])
			{
				Debug.Log(string.Concat("command ", cmd, "override action from ", replyAction[cmd].ToString(), " to ", action.ToString()));
				replyAction[cmd] = action;
			}
		}

		public static void ReplyDispatcher(int cmd_reply, string[] args)
		{
			if (!Enum.IsDefined(typeof(eNetCmd_Extended), cmd_reply))
			{
				Debug.LogError("Reply command " + cmd_reply + " is not defined in eNetCmd_Extended");
				return;
			}
			if (replyAction.ContainsKey((eNetCmd_Extended)cmd_reply))
			{
				replyAction[(eNetCmd_Extended)cmd_reply](args);
				return;
			}
			Debug.LogError("Reply command " + cmd_reply + " is not registed any actions (Maybe not Additional protocal?)");
			Debug.LogError("If not additional protocal, please add Subject on MarsCmdManager _construct!");
		}
	}
}
