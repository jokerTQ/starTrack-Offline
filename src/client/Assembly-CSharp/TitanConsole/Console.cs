#define LOG_DEBUG
using System;
using System.Collections.Generic;
using System.Text;
using Game.Utility;
using TitanUtil;
using UnityEngine;

namespace TitanConsole
{
	public class Console : MonoBehaviour
	{
		public delegate void ConsoleListener(string line);

		private const int c_old_json_key_num = 3;

		private const string c_old_json_key_1 = "[\"";

		private const string c_old_json_key_2 = "\",\"";

		private const string c_old_json_key_3 = "\"]";

		private const string c_split_key = ";|;";

		private const string commandHistoryPrefsKey = "ConsoleCommandHistory";

		public static Console instance;

		[SerializeField]
		private bool defaultHide = true;

		[SerializeField]
		private bool defaultOpenable = true;

		[SerializeField]
		private bool includeThreadedLogs;

		[SerializeField]
		private bool saveCommandHistory = true;

		[SerializeField]
		private int commandHistoryLimit = 20;

		[SerializeField]
		private Color32 logDebugColor = new Color32(41, byte.MaxValue, 87, 0);

		[SerializeField]
		private Color32 logWarningColor = new Color32(byte.MaxValue, 222, 36, 0);

		[SerializeField]
		private Color32 logErrorColor = new Color32(248, 15, 251, 0);

		[SerializeField]
		private Color32 logAssertColor = new Color32(byte.MaxValue, 0, 0, 0);

		[SerializeField]
		private Color32 logExceptionColor = new Color32(byte.MaxValue, 77, 24, 0);

		[SerializeField]
		private Color32 logUnknownColor = new Color32(204, 204, 204, 0);

		private bool allowEmptyOutput;

		private bool newlineAfterCommandOutput;

		private static Dictionary<string, ConsoleCommand> commands = new Dictionary<string, ConsoleCommand>();

		private static List<string> commandHistory = null;

		private static int commandHistoryPosition = -1;

		private static string MsgInvalidCommand;

		private static string MsgCommandNotFound;

		private static string LabelDebug;

		private static string LabelWarning;

		private static string LabelError;

		private static string LabelAssert;

		private static string LabelException;

		private static string LabelUnknown;

		private static int commandHistoryCount => commandHistory.Count;

		private static bool isCommandHistoryEmpty => commandHistory.Count == 0;

		public bool isDefaultHide => defaultHide;

		public bool isOpenable => defaultOpenable;

		public static event ConsoleListener OnOutput;

		public void SetOpenable(bool openable)
		{
			defaultOpenable = openable;
		}

		private void Awake()
		{
			instance = this;
			UnityEngine.Object.DontDestroyOnLoad(this);
			commandHistory = new List<string>(commandHistoryLimit);
			MsgInvalidCommand = Color("Invalid command", "58ACFA");
			MsgCommandNotFound = Color("Command not found", "58ACFA");
			LabelDebug = Color("DEBUG ", Color2Hex(logDebugColor));
			LabelWarning = Color("WARN  ", Color2Hex(logWarningColor));
			LabelError = Color("ERROR ", Color2Hex(logErrorColor));
			LabelAssert = Color("ASSERT ", Color2Hex(logAssertColor));
			LabelException = Color("EXCEPTION ", Color2Hex(logExceptionColor));
			LabelUnknown = Color("UNKNOWN ", Color2Hex(logUnknownColor));
			MgrConsole.SetToUnity(this, HandleUnityLog, includeThreadedLogs);
			if (saveCommandHistory)
			{
				LoadHistory();
			}
		}

		private void OnDestroy()
		{
			MgrConsole.DelFromUnity(this);
			if (saveCommandHistory)
			{
				SaveHistory();
			}
		}

		private void HandleUnityLog(string logString, string backtrace, LogType logType)
		{
			StringBuilder stringBuilder = null;
			switch (logType)
			{
			case LogType.Log:
				stringBuilder = new StringBuilder(LabelDebug);
				stringBuilder.Append(logString);
				break;
			case LogType.Warning:
				stringBuilder = new StringBuilder(LabelWarning);
				stringBuilder.Append(logString);
				break;
			case LogType.Error:
				stringBuilder = new StringBuilder(LabelError);
				stringBuilder.Append(logString);
				stringBuilder.Append("\n");
				stringBuilder.Append(backtrace);
				break;
			case LogType.Assert:
				stringBuilder = new StringBuilder(LabelAssert);
				stringBuilder.Append(logString);
				stringBuilder.Append("\n");
				stringBuilder.Append(backtrace);
				break;
			case LogType.Exception:
				stringBuilder = new StringBuilder(LabelException);
				stringBuilder.Append(logString);
				break;
			default:
				stringBuilder = new StringBuilder(LabelUnknown);
				stringBuilder.Append(logString);
				break;
			}
			Print(stringBuilder.ToString());
		}

		public bool RemoveCommand(string command)
		{
			if (commands.ContainsKey(command))
			{
				commands.Remove(command);
				return true;
			}
			return false;
		}

		public static bool AddCommand(string command, string description, Func<string, string> method, string helpText)
		{
			if (string.IsNullOrEmpty(command))
			{
				Log.Warn("command is empty, ignored");
				return false;
			}
			if (commands.ContainsKey(command))
			{
				Log.Debug("overwrite exists command '{0}'", command);
				commands.Remove(command);
			}
			ConsoleCommand value = new ConsoleCommand(description, method, helpText);
			commands.Add(command, value);
			return true;
		}

		public static string Eval(string command)
		{
			string empty = string.Empty;
			Print("> " + Color(command, "AADDFF"));
			if (string.IsNullOrEmpty(command))
			{
				empty = MsgInvalidCommand;
				return Print(empty);
			}
			string[] array = command.Split(' ');
			string text = array[0];
			if (!commands.ContainsKey(text))
			{
				empty = MsgCommandNotFound;
				return Print(empty);
			}
			string arg = ExtractParameters(command, text);
			try
			{
				empty = commands[text].method(arg);
			}
			catch (Exception ex)
			{
				empty = LabelException + ex.Message;
			}
			if (instance.newlineAfterCommandOutput)
			{
				empty += "\n";
			}
			return Print(empty);
		}

		public static void resetHistoryPosition()
		{
			commandHistoryPosition = -1;
		}

		public static string GetPreviousHistory()
		{
			if (isCommandHistoryEmpty)
			{
				return string.Empty;
			}
			if (commandHistoryPosition < 0)
			{
				commandHistoryPosition = commandHistoryCount;
			}
			else
			{
				commandHistoryPosition--;
				if (commandHistoryPosition < 1)
				{
					commandHistoryPosition = commandHistoryCount;
				}
			}
			return commandHistory[commandHistoryPosition - 1];
		}

		public static string GetNextHistory()
		{
			if (isCommandHistoryEmpty)
			{
				return string.Empty;
			}
			if (commandHistoryPosition < 0)
			{
				commandHistoryPosition = 1;
			}
			else
			{
				commandHistoryPosition++;
				if (commandHistoryPosition > commandHistoryCount)
				{
					commandHistoryPosition = 1;
				}
			}
			return commandHistory[commandHistoryPosition - 1];
		}

		public static void AddHistory(string cmd)
		{
			if (!string.IsNullOrEmpty(cmd))
			{
				if (isCommandHistoryEmpty || commandHistory[commandHistoryCount - 1] != cmd)
				{
					commandHistory.Add(cmd);
				}
				resetHistoryPosition();
			}
		}

		public static void LoadHistory()
		{
			string strText = PlayerPrefs.GetString("ConsoleCommandHistory", string.Empty);
			if (string.IsNullOrEmpty(strText))
			{
				return;
			}
			commandHistory.Clear();
			if (strText.Contains("[\"") && strText.Contains("\"]"))
			{
				string[] array = strText.Split(new string[3] { "[\"", "\",\"", "\"]" }, StringSplitOptions.RemoveEmptyEntries);
				if (array != null || array.Length > 1)
				{
					commandHistory.AddRange(array);
					return;
				}
			}
			do
			{
				string text = GlobalFunc.CutStrBeforeKey(ref strText, ";|;");
				if (!string.IsNullOrEmpty(text))
				{
					commandHistory.Add(text);
				}
			}
			while (commandHistory.Count < instance.commandHistoryLimit && !string.IsNullOrEmpty(strText));
		}

		public static void SaveHistory()
		{
			if (commandHistoryCount > instance.commandHistoryLimit)
			{
				commandHistory.RemoveRange(0, commandHistoryCount - instance.commandHistoryLimit);
			}
			string value = GlobalFunc.CombineStr(commandHistory, ";|;");
			PlayerPrefs.SetString("ConsoleCommandHistory", value);
		}

		private static string ExtractParameters(string command, string root)
		{
			string text = ((command.Length <= root.Length) ? string.Empty : command.Substring(root.Length + 1, command.Length - (root.Length + 1)));
			return text.Trim();
		}

		public static string Color(string text, string colorCode)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			stringBuilder.Append(colorCode);
			stringBuilder.Append("]");
			stringBuilder.Append(text);
			stringBuilder.Append("[-]");
			return stringBuilder.ToString();
		}

		private static string Color2Hex(Color32 color)
		{
			return color.r.ToString("X2") + color.g.ToString("X2") + color.b.ToString("X2");
		}

		private static string SendOutputToListeners(string output)
		{
			if (Console.OnOutput != null)
			{
				Console.OnOutput(output);
			}
			return output;
		}

		public static string Print(string text)
		{
			if (text == null)
			{
				return string.Empty;
			}
			if (instance.allowEmptyOutput && text == string.Empty)
			{
				return string.Empty;
			}
			SendOutputToListeners(text);
			return text;
		}

		public static string print(string text)
		{
			return Print(text);
		}
	}
}
