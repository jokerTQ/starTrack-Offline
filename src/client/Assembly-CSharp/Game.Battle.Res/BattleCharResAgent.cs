using System.Collections.Generic;
using Game.Core.Res;
using Game.Player.Role;
using Game.Res;
using Game.Utility;
using UnityEngine;

namespace Game.Battle.Res
{
	public class BattleCharResAgent : ResAgent
	{
		private static BattleCharResAgent _instance;

		private Dictionary<string, List<string>> _mtCharSpecMap;

		private List<string> _tmpKeyList;

		public static BattleCharResAgent GetInstance()
		{
			if (!_instance || !_instance.gameObject)
			{
				GameObject gameObject = GameObject.Find("GBattleCharResAgent");
				if (!gameObject)
				{
					gameObject = new GameObject("GBattleCharResAgent");
					Object.DontDestroyOnLoad(gameObject);
				}
				_instance = GlobalFunc.GetComponent<BattleCharResAgent>(gameObject, bAddOnMissing: true);
			}
			return _instance;
		}

		public static void ClearStaticRef()
		{
			if ((bool)_instance)
			{
				Object.Destroy(_instance.gameObject);
				_instance = null;
			}
		}

		protected override void OnAwake()
		{
			GetLibraryObj();
			_mtCharSpecMap = new Dictionary<string, List<string>>();
		}

		protected override void OnAgentDestroy()
		{
			ReleaseCharPartRes();
			_mtCharSpecMap = null;
		}

		public void ReleaseCharPartRes()
		{
			_mtCharSpecMap.Clear();
		}

		private void ReleaseOneCharRes(string strCharUId)
		{
			if (_mtCharSpecMap == null || _mtCharSpecMap.Count <= 0)
			{
				return;
			}
			List<string> value = null;
			if (!_mtCharSpecMap.TryGetValue(strCharUId, out value))
			{
				return;
			}
			if (value != null && value.Count > 0)
			{
				for (int i = 0; i < value.Count; i++)
				{
					ReleaseRes(value[i]);
				}
			}
			_mtCharSpecMap.Remove(strCharUId);
		}

		public override void AddCommand(Game.Res.ResType type, object name, ResAgentCmdBase cmd)
		{
			base.AddCommand(type, name, cmd);
			if (_tmpKeyList != null)
			{
				string item = FmtStr(type, name);
				if (!_tmpKeyList.Contains(item))
				{
					_tmpKeyList.Add(item);
				}
			}
		}

		private void RegOneCharRes(RoleData cRole)
		{
			if (!_mtCharSpecMap.ContainsKey(cRole.uid))
			{
				_tmpKeyList = new List<string>();
				_mtCharSpecMap.Add(cRole.uid, _tmpKeyList);
				BattleResUtil.OrderOnePlayreHumRes(this, cRole, 0f);
				_tmpKeyList = null;
			}
		}

		public void ForceDoSyncChars(List<RoleData> tRoleLst)
		{
			Dictionary<string, List<string>>.KeyCollection.Enumerator enumerator = _mtCharSpecMap.Keys.GetEnumerator();
			List<string> list = new List<string>();
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				list.Add(current);
			}
			for (int i = 0; i < list.Count; i++)
			{
				ReleaseOneCharRes(list[i]);
			}
			for (int j = 0; j < tRoleLst.Count; j++)
			{
				RegOneCharRes(tRoleLst[j]);
			}
			ExecuteAllCmd(0f);
		}

		public void DoSyncChars(List<RoleData> tRoleLst)
		{
			if (tRoleLst == null || tRoleLst.Count <= 0)
			{
				return;
			}
			bool[] array = new bool[tRoleLst.Count];
			if (_mtCharSpecMap.Count > 0)
			{
				List<string> list = new List<string>();
				foreach (string key in _mtCharSpecMap.Keys)
				{
					bool flag = false;
					for (int i = 0; i < tRoleLst.Count; i++)
					{
						if (!array[i])
						{
							if (tRoleLst[i] == null)
							{
								flag = true;
							}
							if (tRoleLst[i].uid == key)
							{
								flag = true;
								array[i] = true;
								break;
							}
						}
					}
					if (!flag)
					{
						list.Add(key);
					}
				}
				if (list.Count > 0)
				{
					for (int j = 0; j < list.Count; j++)
					{
						ReleaseOneCharRes(list[j]);
					}
				}
			}
			if (_mtCharSpecMap.Count == tRoleLst.Count)
			{
				return;
			}
			for (int k = 0; k < tRoleLst.Count; k++)
			{
				if (!array[k])
				{
					RegOneCharRes(tRoleLst[k]);
				}
			}
			ExecuteAllCmd(0f);
		}
	}
}
