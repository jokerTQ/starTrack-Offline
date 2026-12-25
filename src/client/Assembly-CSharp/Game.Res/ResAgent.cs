using System;
using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core.Res;
using TitanUtil;
using UnityEngine;

namespace Game.Res
{
	public class ResAgent : ResAgentBase
	{
		internal enum LoadingState : byte
		{
			NotStart,
			Loading,
			Complete
		}

		private class Define
		{
			public const string FORMAT = "{1}.{0}";
		}

		private Dictionary<string, IResSpec> _specTable = new Dictionary<string, IResSpec>();

		private List<ResAgent> _sharedCmdAgents;

		protected override string LibraryName => "Library";

		internal LoadingState LoadingStatus { get; private set; }

		protected bool HasShared => _sharedCmdAgents != null && _sharedCmdAgents.Count > 0;

		protected bool IsAnySharedExecuting
		{
			get
			{
				if (!HasShared)
				{
					return false;
				}
				for (int i = 0; i < _sharedCmdAgents.Count; i++)
				{
					if (!(_sharedCmdAgents[i] == this) && _sharedCmdAgents[i].IsAgentExecuting)
					{
						return true;
					}
				}
				return false;
			}
		}

		protected float SharedsProgress
		{
			get
			{
				if (_sharedCmdAgents == null || _sharedCmdAgents.Count <= 0)
				{
					return 0f;
				}
				float num = 0f;
				for (int i = 0; i < _sharedCmdAgents.Count; i++)
				{
					if (!(_sharedCmdAgents[i] == this))
					{
						num += _sharedCmdAgents[i].Progress;
					}
				}
				return num / (float)_sharedCmdAgents.Count;
			}
		}

		public bool ShowErrorMsgAndReturnInit { get; set; }

		public override bool ExecuteAllCmd(float interval = 0f)
		{
			LoadingStatus = LoadingState.Loading;
			return base.ExecuteAllCmd(interval);
		}

		public bool HasObject(ResType type, object name)
		{
			string key = FmtStr(type, name);
			return HasObject(key);
		}

		public T GetClone<T>(ResType type, object name) where T : UnityEngine.Object
		{
			string key = FmtStr(type, name);
			T val = (T)null;
			if (HasObject(key))
			{
				val = GetClone<T>(_specTable[key]);
			}
			if (!val && HasShared)
			{
				for (int num = _sharedCmdAgents.Count - 1; num >= 0; num--)
				{
					if (!_sharedCmdAgents[num])
					{
						_sharedCmdAgents.RemoveAt(num);
					}
					else
					{
						val = _sharedCmdAgents[num].GetClone<T>(type, name);
						if ((bool)val)
						{
							break;
						}
					}
				}
			}
			return val;
		}

		public T GetObject<T>(ResType type, object name) where T : UnityEngine.Object
		{
			string key = FmtStr(type, name);
			T val = (T)null;
			if (HasObject(key))
			{
				val = GetObject<T>(_specTable[key]);
			}
			if (!val && HasShared)
			{
				for (int num = _sharedCmdAgents.Count - 1; num >= 0; num--)
				{
					if (!_sharedCmdAgents[num])
					{
						_sharedCmdAgents.RemoveAt(num);
					}
					else
					{
						val = _sharedCmdAgents[num].GetObject<T>(type, name);
						if ((bool)val)
						{
							break;
						}
					}
				}
			}
			return val;
		}

		public bool HasCommand(ResType type, object name)
		{
			string key = FmtStr(type, name);
			return _specTable.ContainsKey(key);
		}

		public virtual void AddCommand(ResType type, object name, ResAgentCmdBase cmd)
		{
			if (HasShared)
			{
				for (int num = _sharedCmdAgents.Count - 1; num >= 0; num--)
				{
					if (!_sharedCmdAgents[num])
					{
						_sharedCmdAgents.RemoveAt(num);
					}
					else if (_sharedCmdAgents[num].HasCommand(type, name))
					{
						return;
					}
				}
			}
			string key = FmtStr(type, name);
			if (!_specTable.ContainsKey(key))
			{
				_specTable.Add(key, cmd.Spec);
				AddCommand(cmd);
			}
		}

		public void ReleaseRes(ResType type, object name)
		{
			string strSpecKey = FmtStr(type, name);
			ReleaseRes(strSpecKey);
		}

		public void ReleaseRes(string strSpecKey)
		{
			if (_specTable.ContainsKey(strSpecKey))
			{
				ReleaseRes(_specTable[strSpecKey]);
				_specTable.Remove(strSpecKey);
			}
		}

		public override void ReleaseAllRes()
		{
			_specTable.Clear();
			base.ReleaseAllRes();
		}

		public void Stop(Action StoppedCb = null)
		{
			StopExecution(StoppedCb);
			List<string> list = new List<string>();
			using (Dictionary<string, IResSpec>.Enumerator enumerator = _specTable.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!HasObject(enumerator.Current.Value))
					{
						list.Add(enumerator.Current.Key);
					}
				}
			}
			for (int i = 0; i < list.Count; i++)
			{
				_specTable.Remove(list[i]);
			}
		}

		public void RegisterShareAgent(ResAgent cShare)
		{
			if ((bool)cShare)
			{
				if (_sharedCmdAgents == null)
				{
					_sharedCmdAgents = new List<ResAgent>();
				}
				if (!_sharedCmdAgents.Contains(cShare))
				{
					_sharedCmdAgents.Add(cShare);
				}
			}
		}

		protected override void OnAwake()
		{
			LoadingStatus = LoadingState.NotStart;
			ShowErrorMsgAndReturnInit = true;
		}

		protected override void OnAgentDestroy()
		{
			if (_sharedCmdAgents != null)
			{
				_sharedCmdAgents.Clear();
			}
			_sharedCmdAgents = null;
			_specTable.Clear();
			LoadingStatus = LoadingState.NotStart;
		}

		protected override void OnComplete()
		{
			LoadingStatus = LoadingState.Complete;
		}

		protected override void OnUncomplete(List<ResAgentCmdBase> failureCmds)
		{
			for (int i = 0; i < failureCmds.Count; i++)
			{
				Log.Error("{0}", failureCmds[i].Exception.Message);
				RemoveFailureKey(failureCmds[i]);
			}
			if (ShowErrorMsgAndReturnInit)
			{
				CommonUtil.ShowErrorMsgAndReturnInit(124);
			}
		}

		private bool HasObject(string key)
		{
			IResSpec value = null;
			if (!_specTable.TryGetValue(key, out value))
			{
				return false;
			}
			return HasObject(value);
		}

		private void RemoveFailureKey(ResAgentCmdBase cmd)
		{
			string text = string.Empty;
			using (Dictionary<string, IResSpec>.Enumerator enumerator = _specTable.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value == cmd.Spec)
					{
						text = enumerator.Current.Key;
					}
				}
			}
			if (text != string.Empty)
			{
				_specTable.Remove(text);
			}
		}

		protected string FmtStr(ResType type, object nameObj)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(type);
			stringBuilder.Append('.');
			stringBuilder.Append(nameObj);
			return stringBuilder.ToString();
		}
	}
}
