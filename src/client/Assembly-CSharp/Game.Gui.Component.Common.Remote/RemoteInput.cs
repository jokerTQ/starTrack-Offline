using System.Collections.Generic;
using UnityEngine;

namespace Game.Gui.Component.Common.Remote
{
	public static class RemoteInput
	{
		private class KeyData
		{
			public RemoteKey RemoteKey { get; private set; }

			public KeyCode KeyCode { get; private set; }

			public string String { get; private set; }

			public KeyData(RemoteKey rKey, KeyCode key, string str = "")
			{
				RemoteKey = rKey;
				KeyCode = key;
				String = ((!(str == string.Empty)) ? str : RemoteKey.ToString());
			}
		}

		private static Dictionary<RemoteKey, KeyData> LookUp;

		private static List<RemoteKey> _keys;

		private static List<RemoteKey> Blockers;

		public static List<RemoteKey> RemoteKeys
		{
			get
			{
				if (_keys == null)
				{
					_keys = new List<RemoteKey>(LookUp.Keys);
				}
				return _keys;
			}
		}

		public static string[] RemoteKeysName { get; private set; }

		private static bool IsBlock => Blockers.Count > 0;

		static RemoteInput()
		{
			LookUp = new Dictionary<RemoteKey, KeyData>(RemoteKeyComparer.CommInst);
			Blockers = new List<RemoteKey>();
			LookUp.Add(RemoteKey.None, new KeyData(RemoteKey.None, KeyCode.None, "   "));
			LookUp.Add(RemoteKey.Key1, new KeyData(RemoteKey.Key1, KeyCode.Return, "○\t(Enter)"));
			LookUp.Add(RemoteKey.Key2, new KeyData(RemoteKey.Key2, KeyCode.B, "△\t(B)"));
			LookUp.Add(RemoteKey.Key3, new KeyData(RemoteKey.Key3, KeyCode.Z, "□\t(Z)"));
			LookUp.Add(RemoteKey.Key4, new KeyData(RemoteKey.Key4, KeyCode.Mouse1, "x\t(MouseR)"));
			LookUp.Add(RemoteKey.L1, new KeyData(RemoteKey.L1, KeyCode.X, "L1\t(X)"));
			LookUp.Add(RemoteKey.R1, new KeyData(RemoteKey.R1, KeyCode.C, "R1\t(C)"));
			LookUp.Add(RemoteKey.Up, new KeyData(RemoteKey.Up, KeyCode.UpArrow, "↑\t(Up)"));
			LookUp.Add(RemoteKey.Down, new KeyData(RemoteKey.Down, KeyCode.DownArrow, "↓\t(Down)"));
			LookUp.Add(RemoteKey.Left, new KeyData(RemoteKey.Left, KeyCode.LeftArrow, "←\t(Left)"));
			LookUp.Add(RemoteKey.Right, new KeyData(RemoteKey.Right, KeyCode.RightArrow, "→\t(Right)"));
			LookUp.Add(RemoteKey.Select, new KeyData(RemoteKey.Select, KeyCode.P, "Select\t(P)"));
			LookUp.Add(RemoteKey.Start, new KeyData(RemoteKey.Start, KeyCode.O, "Start\t(O)"));
			LookUp.Add(RemoteKey.MouseL, new KeyData(RemoteKey.MouseL, KeyCode.Mouse0, "○\t(MouseL)"));
			RemoteKeysName = new string[LookUp.Count];
			Dictionary<RemoteKey, KeyData>.ValueCollection.Enumerator enumerator = LookUp.Values.GetEnumerator();
			while (enumerator.MoveNext())
			{
				RemoteKeysName[(int)enumerator.Current.RemoteKey] = enumerator.Current.String;
			}
			enumerator.Dispose();
		}

		public static bool GetKeyUp(RemoteKey key, RemoteKey complex = RemoteKey.None)
		{
			if (CheckIsBlock())
			{
				return false;
			}
			bool flag = false;
			bool flag2 = ((complex != 0) ? ((Input.GetKeyUp(Convert(key)) || flag) && Input.GetKey(Convert(complex))) : ((Input.GetKeyUp(Convert(key)) || flag) && CheckNoneComplex(key)));
			if (flag2)
			{
				ActiveBlock();
			}
			return flag2;
		}

		public static bool GetKeyDown(RemoteKey key, RemoteKey complex = RemoteKey.None)
		{
			if (complex == RemoteKey.None)
			{
				return Input.GetKeyDown(Convert(key)) && CheckNoneComplex(key);
			}
			return Input.GetKeyDown(Convert(key)) && Input.GetKey(Convert(complex));
		}

		public static bool GetKey(RemoteKey key, RemoteKey complex = RemoteKey.None)
		{
			if (complex == RemoteKey.None)
			{
				return Input.GetKey(Convert(key)) && CheckNoneComplex(key);
			}
			return Input.GetKey(Convert(key)) && Input.GetKey(Convert(complex));
		}

		public static bool GetKey(RemoteKey key, List<RemoteKey> exceptKeys)
		{
			if (!exceptKeys.Contains(key))
			{
				exceptKeys = new List<RemoteKey>(exceptKeys);
				exceptKeys.Add(key);
			}
			return Input.GetKey(Convert(key)) && CheckNoneComplex(exceptKeys.ToArray());
		}

		private static void ActiveBlock()
		{
			RemoteKey remoteKey = RemoteKey.None;
			for (int i = 0; i < RemoteKeys.Count; i++)
			{
				remoteKey = RemoteKeys[i];
				if (GetKey(remoteKey) || KeyUp(remoteKey))
				{
					AddBlocker(remoteKey);
				}
			}
		}

		private static bool CheckIsBlock()
		{
			if (IsBlock)
			{
				bool flag = false;
				RemoteKey remoteKey = RemoteKey.None;
				List<RemoteKey> list = new List<RemoteKey>(Blockers);
				for (int i = 0; i < list.Count; i++)
				{
					remoteKey = list[i];
					if (!GetKey(remoteKey) && !KeyUp(remoteKey))
					{
						Blockers.Remove(remoteKey);
						flag = true;
					}
				}
				if (flag)
				{
					return flag;
				}
			}
			return IsBlock;
		}

		private static bool KeyUp(RemoteKey key)
		{
			return Input.GetKeyUp(Convert(key)) && CheckNoneComplex(key);
		}

		private static void AddBlocker(RemoteKey key)
		{
			if (!Blockers.Contains(key))
			{
				Blockers.Add(key);
			}
		}

		private static bool CheckNoneComplex(params RemoteKey[] exceptKey)
		{
			List<KeyCode> list = new List<KeyCode>();
			for (int i = 0; i < exceptKey.Length; i++)
			{
				list.Add(Convert(exceptKey[i]));
			}
			return CheckNoneComplex(list);
		}

		private static bool CheckNoneComplex(List<KeyCode> exceptKey)
		{
			foreach (KeyData value in LookUp.Values)
			{
				if (exceptKey.Contains(value.KeyCode) || !Input.GetKey(value.KeyCode))
				{
					continue;
				}
				return false;
			}
			return true;
		}

		private static KeyCode Convert(RemoteKey key)
		{
			return LookUp[key].KeyCode;
		}
	}
}
