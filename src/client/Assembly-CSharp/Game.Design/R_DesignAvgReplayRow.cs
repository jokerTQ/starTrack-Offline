using System.Collections.Generic;
using Defines;
using Game.Core.Design;
using TitanUtil;

namespace Game.Design
{
	public struct R_DesignAvgReplayRow : IDesignRTRow
	{
		private int _group;

		private int _subGroup;

		private int _order;

		private int _unlockId;

		private BytesString _avgId;

		private BytesString _avgName;

		private BytesString _avgInfo;

		private int _id;

		private List<int> _avgIds;

		private List<string> _avgNames;

		private List<string> _avgInfos;

		public List<AvgReplayData> AvgReplayDatas;

		private bool _mbIsAvailable;

		public int Group => _group;

		public int SubGroup => _subGroup;

		public int UnlockId => _unlockId;

		public int Id => _id;

		public int SubOrder => _order;

		public int Order => SubOrder - SubOrder % 1000;

		public R_DesignAvgReplayRow(byte[] aryBys, ref int iPos)
		{
			_group = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_subGroup = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_order = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_unlockId = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_avgId = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_avgName = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_avgInfo = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_avgIds = null;
			_avgNames = null;
			_avgInfos = null;
			AvgReplayDatas = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			ParseGroup();
			ParseSubGroup();
			ParseUnlockId();
			ParseAvgIds();
			ParseAvgNames();
			ParseAvgInfos();
			ParseAvgReplayData();
		}

		private void clearList<T>(ref List<T> tLst)
		{
			if (tLst != null)
			{
				tLst.Clear();
			}
			tLst = null;
		}

		public void Dispose()
		{
			_avgId.Dispose();
			_avgName.Dispose();
			_avgInfo.Dispose();
			clearList(ref _avgIds);
			clearList(ref _avgNames);
			clearList(ref _avgInfos);
		}

		private void ParseGroup()
		{
			if (!RTDesignUtil.TextForm.HasRow(_group))
			{
				Log.Error("Row:{0} {1} doesn't exist:{2}", Id, "group : TextRow", _group);
			}
		}

		private void ParseSubGroup()
		{
			if (!RTDesignUtil.TextForm.HasRow(_subGroup))
			{
				Log.Error("Row:{0} {1} doesn't exist:{2}", Id, "subGroup : TextRow", _subGroup);
			}
		}

		private void ParseUnlockId()
		{
			if (!RTDesignUtil.QuestForm.HasRow(_unlockId))
			{
				Log.Error("Row:{0} {1} doesn't exist:{2}", Id, "unlockId : QuestRow", _unlockId);
			}
		}

		private void ParseAvgIds()
		{
			_avgIds = new List<int>();
			string[] array = _avgId.ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					_avgIds.Add(result);
					continue;
				}
				Log.Error("Row:{0} {1} is not a numbers:{2}", Id, "avgId", array[i]);
			}
		}

		private void ParseAvgNames()
		{
			_avgNames = new List<string>();
			string[] array = _avgName.ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					if (RTDesignUtil.TextForm.HasRow(result))
					{
						_avgNames.Add(RTDesignUtil.TextForm.GetText(result));
						continue;
					}
					Log.Error("Row:{0} {1} doesn't exist:{2}", Id, "avgName : TextRow", result);
				}
				else
				{
					Log.Error("Row:{0} {1} is not a numbers:{2}", Id, "avgName", array[i]);
				}
			}
		}

		private void ParseAvgInfos()
		{
			_avgInfos = new List<string>();
			string[] array = _avgInfo.ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					if (RTDesignUtil.TextForm.HasRow(result))
					{
						_avgInfos.Add(RTDesignUtil.TextForm.GetText(result));
						continue;
					}
					Log.Error("Row:{0} {1} doesn't exist:{2}", Id, "avgInfo : TextRow", result);
				}
				else
				{
					Log.Error("Row:{0} {1} is not a numbers:{2}", Id, "avgInfo", array[i]);
				}
			}
		}

		private void ParseAvgReplayData()
		{
			if (_avgIds.Count != _avgNames.Count || _avgIds.Count != _avgInfos.Count)
			{
				Log.Error("Row:{0} avg data not match - Id:{1} Name:{2} Info:{3}", Id, _avgIds.Count, _avgNames.Count, _avgInfos.Count);
			}
			AvgReplayDatas = new List<AvgReplayData>();
			for (int i = 0; i < _avgIds.Count; i++)
			{
				AvgReplayDatas.Add(new AvgReplayData(_avgIds[i], _avgNames[i], _avgInfos[i]));
			}
			_avgIds = null;
			_avgNames = null;
			_avgInfos = null;
		}
	}
}
