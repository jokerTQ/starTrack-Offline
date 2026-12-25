using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Event;
using Game.Core.Player;
using Game.Player.General;
using TitanConsole;
using TitanStack;
using TitanUtil;
using UnityEngine;

namespace Game.Player.Gm
{
	public sealed class PlayerGm : PlayerBase<PlayerGm>
	{
		public EventDispatcher<GmEvent> Event { get; private set; }

		public string SendServerGmCmd(string input)
		{
			if (SingletonBase<PlayerGeneral>.Instance.GmEnabled && NormalizeInput(input, out var cmd, out var args))
			{
				ServerGmCmdSendEventArgs serverGmCmdSendEventArgs = new ServerGmCmdSendEventArgs();
				serverGmCmdSendEventArgs.Cmd = cmd;
				serverGmCmdSendEventArgs.Inputs = args;
				GmEvent evt = new GmEvent(serverGmCmdSendEventArgs);
				Event.Dispatch(1, evt);
				ServerRpc.PlayerGmServerCmd(cmd, args);
			}
			return null;
		}

		public string ExecClientGmCmd(string input)
		{
			if (SingletonBase<PlayerGeneral>.Instance.GmEnabled && NormalizeInput(input, out var cmd, out var args))
			{
				ClientGmCmdExecEventArgs clientGmCmdExecEventArgs = new ClientGmCmdExecEventArgs();
				clientGmCmdExecEventArgs.Cmd = cmd;
				clientGmCmdExecEventArgs.Inputs = args;
				GmEvent evt = new GmEvent(clientGmCmdExecEventArgs);
				Event.Dispatch(255, evt);
			}
			return null;
		}

		private void Awake()
		{
			Event = new EventDispatcher<GmEvent>();
			TitanConsole.Console.AddCommand("/", string.Empty, OnHandleServerGmCmd, string.Empty);
			TitanConsole.Console.AddCommand("#", string.Empty, OnHandleClientGmCmd, string.Empty);
		}

		public void OnRecvServerGmCmd(string cmd, uint ret, List<string> inputs, List<string> outputs)
		{
			bool flag = ret != 0;
			string text;
			string colorCode;
			if (flag)
			{
				text = "COMMAND SUCCESS";
				colorCode = "FFFF00";
			}
			else
			{
				text = "COMMAND FAILURE";
				colorCode = "FF0000";
			}
			string text2 = string.Join(" | ", outputs.ToArray());
			CopyToClipboard(text2);
			text2 = ((!string.IsNullOrEmpty(text2)) ? $"{text}: {text2}" : text);
			Log.Info("{0}", text2);
			text2 = TitanConsole.Console.Color(text2, colorCode);
			TitanConsole.Console.Print(text2);
			ServerGmCmdRecvEventArgs serverGmCmdRecvEventArgs = new ServerGmCmdRecvEventArgs();
			serverGmCmdRecvEventArgs.Cmd = cmd;
			serverGmCmdRecvEventArgs.Success = flag;
			serverGmCmdRecvEventArgs.Inputs = inputs;
			serverGmCmdRecvEventArgs.Outputs = outputs;
			GmEvent evt = new GmEvent(serverGmCmdRecvEventArgs);
			Event.Dispatch(2, evt);
		}

		private string OnHandleServerGmCmd(string input)
		{
			SendServerGmCmd(input);
			return null;
		}

		private string OnHandleClientGmCmd(string input)
		{
			ExecClientGmCmd(input);
			return null;
		}

		private bool NormalizeInput(string input, out string cmd, out List<string> args)
		{
			cmd = null;
			args = null;
			if (string.IsNullOrEmpty(input))
			{
				return false;
			}
			args = new List<string>(input.Split(' '));
			if (args.Count == 0)
			{
				return false;
			}
			cmd = args[0];
			args.RemoveAt(0);
			return true;
		}

		private void CopyToClipboard(string text)
		{
			TextEditor textEditor = new TextEditor();
			textEditor.content = new GUIContent(text);
			textEditor.SelectAll();
			textEditor.Copy();
		}
	}
}
