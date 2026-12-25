using System;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Core.Util;
using Game.Design;
using Game.Player.Trigger;
using Newtonsoft.Json;
using UnityEngine;

namespace Game.Player.Achievement
{
	public sealed class AchievementModel
	{
		[JsonObject(MemberSerialization.OptIn)]
		public class RawInitData
		{
			[JsonObject(MemberSerialization.OptIn)]
			public class AchievedInfo
			{
				[JsonProperty("id")]
				public int id { get; set; }

				[JsonProperty("time")]
				public int time { get; set; }
			}

			[JsonObject(MemberSerialization.OptIn)]
			public class PercentageInfo
			{
				[JsonProperty("id")]
				public int id { get; set; }

				[JsonProperty("per")]
				public int per { get; set; }
			}

			[JsonObject(MemberSerialization.OptIn)]
			public class ExpirationInfo
			{
				[JsonProperty("type")]
				public int type { get; set; }

				[JsonProperty("time")]
				public int time { get; set; }

				[JsonProperty("is_cyclic")]
				public int isCyclic { get; set; }
			}

			[JsonProperty("flag")]
			public int flag;

			[JsonProperty("point")]
			public int point;

			[JsonProperty("achieved")]
			public List<AchievedInfo> achieved;

			[JsonProperty("reward")]
			public List<int> reward;

			[JsonProperty("percentage")]
			public List<PercentageInfo> percentage;

			[JsonProperty("expiration")]
			public List<ExpirationInfo> expiration;
		}

		[JsonObject(MemberSerialization.OptIn)]
		public class RawResult
		{
			[JsonObject(MemberSerialization.OptIn)]
			public class RawResultData
			{
				[JsonProperty("id")]
				public int id { get; set; }

				[JsonProperty("v1")]
				public int v1 { get; set; }

				[JsonProperty("v2")]
				public int v2 { get; set; }
			}

			[JsonProperty("type")]
			public ResultTypes type;

			[JsonProperty("data")]
			public RawResultData data;
		}

		[JsonObject(MemberSerialization.OptIn)]
		public class AllRewardReceivingResult
		{
			[JsonProperty("all_success")]
			public int allSuccess;

			[JsonProperty("list")]
			public List<int> list;
		}

		[JsonObject(MemberSerialization.OptIn)]
		public class RoleExchangeData
		{
			[JsonProperty("id")]
			public int id;

			[JsonProperty("amount")]
			public int amount;
		}

		private int _point;

		private Dictionary<int, Achievement> _achievements = new Dictionary<int, Achievement>();

		private Dictionary<int, SortedList<int, Achievement>> _groupedParentAchievementList = new Dictionary<int, SortedList<int, Achievement>>();

		private Dictionary<int, AchievementExpiration> _expiration = new Dictionary<int, AchievementExpiration>();

		private Queue<AchievementResult> _resultQueue = new Queue<AchievementResult>();

		private Dictionary<int, int> _roleExchangeData = new Dictionary<int, int>();

		private Dictionary<int, int> _notificationLookupTable = new Dictionary<int, int>();

		private R_DesignAchievementForm _design;

		private bool _isDesignLoaded;

		private bool _isInitDataLoaded;

		private bool mbLogWait;

		public bool IsReady => _isDesignLoaded && _isInitDataLoaded;

		private R_DesignAchievementForm GetDesignTable()
		{
			if (_design == null)
			{
				_design = RTDesignUtil.AchievementForm;
			}
			return _design;
		}

		private Achievement CreateAndGetAchievement(int id)
		{
			if (!_achievements.ContainsKey(id))
			{
				R_DesignAchievementForm designTable = GetDesignTable();
				if (!designTable.HasRow(id))
				{
					return null;
				}
				R_DesignAchievementRow row = designTable.GetRow(id);
				if (row.AchvType == 1 || row.AchvType == 2)
				{
					return null;
				}
				Achievement achievement = new Achievement();
				achievement.ID = id;
				Achievement achievement2 = achievement;
				_achievements[id] = achievement2;
				if (row.AchvType == 3)
				{
					if (!_groupedParentAchievementList.ContainsKey(achievement2.Design.AchvParent))
					{
						_groupedParentAchievementList[achievement2.Design.AchvParent] = new SortedList<int, Achievement>();
					}
					SortedList<int, Achievement> sortedList = _groupedParentAchievementList[achievement2.Design.AchvParent];
					sortedList.Add(id, achievement2);
					_groupedParentAchievementList[achievement2.Design.AchvParent] = sortedList;
				}
				int achvNotification = achievement2.Design.AchvNotification;
				if (achvNotification != 0)
				{
					if (!_notificationLookupTable.ContainsKey(achvNotification))
					{
						_notificationLookupTable.Add(achvNotification, achievement2.ID);
					}
					else
					{
						Debug.LogWarning($"AchievementModel:CreateAndGetAchievement: Same notification detected !! achv ID {_notificationLookupTable[achvNotification]} and {achievement2.ID} has same notification ID {achvNotification}");
					}
				}
			}
			return _achievements[id];
		}

		private void AddAchieved(int id, int time)
		{
			Achievement achievement = CreateAndGetAchievement(id);
			if (achievement != null)
			{
				achievement.IsAchieved = true;
				achievement.AchievedDate = EpochTime.ToDateTime(time);
				achievement.Percentage = 100;
			}
		}

		private void RemoveAchieved(int id)
		{
			Achievement achievement = CreateAndGetAchievement(id);
			if (achievement != null)
			{
				achievement.IsAchieved = false;
				achievement.Percentage = 0;
			}
		}

		private void AddHasReward(int id)
		{
			Achievement achievement = CreateAndGetAchievement(id);
			if (achievement != null && achievement.Design.RewardType != 0)
			{
				achievement.IsUnrewarded = true;
			}
		}

		private void RemoveHasReward(int id)
		{
			Achievement achievement = CreateAndGetAchievement(id);
			if (achievement != null)
			{
				achievement.IsUnrewarded = false;
			}
		}

		private void LoadFromDesign()
		{
			R_DesignAchievementForm designTable = GetDesignTable();
			foreach (int key in designTable.Rows.Keys)
			{
				CreateAndGetAchievement(key);
			}
			foreach (Achievement value in _achievements.Values)
			{
				int achvParent = value.Design.AchvParent;
				if (!designTable.HasRow(achvParent))
				{
					continue;
				}
				R_DesignAchievementRow row = designTable.GetRow(achvParent);
				if (row.AchvType == 1 || row.AchvType == 2)
				{
					continue;
				}
				if (!_achievements.ContainsKey(value.Design.AchvParent))
				{
					Debug.LogError($"AchievementModel:LoadFromDesign: achievement {value.ID}: parent/child setting mismatch");
					continue;
				}
				Achievement achievement = _achievements[value.Design.AchvParent];
				achievement.InsertChild(value);
				int achvPreceding = value.Design.AchvPreceding;
				if (achvPreceding != 0 && !_achievements.ContainsKey(achvPreceding))
				{
					Debug.LogError($"AchievementModel:LoadFromDesign: achievement {value.ID}: invalid preceding achievement ID {achvPreceding}");
				}
			}
		}

		private void ResultEnqueue(ResultTypes type, int id)
		{
			R_DesignAchievementForm designTable = GetDesignTable();
			if (!designTable.HasRow(id))
			{
				Debug.LogWarning($"AchievementModel:ResultEnqueue: result type {type} invalid id {id}");
				return;
			}
			_resultQueue.Enqueue(new AchievementResult
			{
				ResultType = type,
				ID = id
			});
		}

		private void UpdatePoint(int old_point, int new_point)
		{
			if (_point == old_point)
			{
				_point = new_point;
			}
		}

		private void UpdatePercentage(int id, int per)
		{
			Achievement achievement = CreateAndGetAchievement(id);
			if (achievement != null)
			{
				achievement.Percentage = per;
			}
		}

		private void UpdateExpiration(int type, int time, int isCyclic)
		{
			DateTime nextExpiration = EpochTime.ToDateTime(time);
			if (!_expiration.ContainsKey(type))
			{
				AchievementExpiration achievementExpiration = new AchievementExpiration();
				achievementExpiration.NextExpiration = nextExpiration;
				achievementExpiration.isCyclic = isCyclic == 1;
				AchievementExpiration value = achievementExpiration;
				_expiration.Add(type, value);
			}
			else
			{
				_expiration[type].NextExpiration = nextExpiration;
				_expiration[type].isCyclic = isCyclic == 1;
			}
		}

		private static bool HasInitDataFlag(int testValue, InitDataFlag checkFlag)
		{
			return ((int)((uint)testValue & (uint)checkFlag) > 0) ? true : false;
		}

		private bool HasAnyUnrewardInParentTab(int parentTabID)
		{
			R_DesignAchievementForm designTable = GetDesignTable();
			if (!designTable.ParentTabData.ContainsKey(parentTabID))
			{
				return false;
			}
			AchievementTabInfo achievementTabInfo = designTable.ParentTabData[parentTabID];
			if (achievementTabInfo.Trigger != 0 && TriggerUtil.IsTriggerable(achievementTabInfo.Trigger))
			{
				return false;
			}
			for (int i = 0; i < achievementTabInfo.Children.Count; i++)
			{
				if (HasAnyUnrewardInChildTab(achievementTabInfo.Children[i]))
				{
					return true;
				}
			}
			return false;
		}

		private bool HasAnyUnrewardInChildTab(int childTabID)
		{
			R_DesignAchievementForm designTable = GetDesignTable();
			if (!designTable.ChildTabData.ContainsKey(childTabID))
			{
				return false;
			}
			AchievementTabInfo achievementTabInfo = designTable.ChildTabData[childTabID];
			if (achievementTabInfo.Trigger != 0 && TriggerUtil.IsTriggerable(achievementTabInfo.Trigger))
			{
				return false;
			}
			for (int i = 0; i < achievementTabInfo.Children.Count; i++)
			{
				Achievement achievement = GetAchievement(achievementTabInfo.Children[i]);
				if (achievement == null)
				{
					continue;
				}
				if (achievement.IsUnrewarded && achievement.IsTriggerPass)
				{
					return true;
				}
				if (achievement.Children == null)
				{
					continue;
				}
				for (int j = 0; j < achievement.Children.Count; j++)
				{
					if (achievement.Children[j].IsUnrewarded && achievement.Children[j].IsTriggerPass)
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool ProcessJsonInitData(string jsonInitData)
		{
			RawInitData obj = null;
			if (!JsonSerializationUtil.DeserializeObject(jsonInitData, ref obj))
			{
				Debug.LogError("AchievementModel:ProcessJsonInitData: Achievement init data deserializing error");
				return false;
			}
			if (!_isDesignLoaded)
			{
				LoadFromDesign();
				_isDesignLoaded = true;
			}
			if (HasInitDataFlag(obj.flag, InitDataFlag.HasPoint))
			{
				UpdatePoint(0, obj.point);
			}
			if (HasInitDataFlag(obj.flag, InitDataFlag.HasAchieved))
			{
				for (int i = 0; i < obj.achieved.Count; i++)
				{
					int id = obj.achieved[i].id;
					int time = obj.achieved[i].time;
					AddAchieved(id, time);
				}
			}
			if (HasInitDataFlag(obj.flag, InitDataFlag.HasReward))
			{
				for (int j = 0; j < obj.reward.Count; j++)
				{
					int id2 = obj.reward[j];
					AddHasReward(id2);
				}
			}
			if (HasInitDataFlag(obj.flag, InitDataFlag.HasPercentage))
			{
				for (int k = 0; k < obj.percentage.Count; k++)
				{
					UpdatePercentage(obj.percentage[k].id, obj.percentage[k].per);
				}
			}
			if (HasInitDataFlag(obj.flag, InitDataFlag.HasExpiration))
			{
				for (int l = 0; l < obj.expiration.Count; l++)
				{
					UpdateExpiration(obj.expiration[l].type, obj.expiration[l].time, obj.expiration[l].isCyclic);
				}
			}
			if (HasInitDataFlag(obj.flag, InitDataFlag.More))
			{
				if (!mbLogWait && BR.GDeveLog)
				{
					Debug.Log("AchievementModel:ProcessJsonInitData: wait for subsequent init data ...");
				}
				mbLogWait = true;
			}
			else
			{
				_isInitDataLoaded = true;
				if (BR.GDeveLog)
				{
					Debug.Log("AchievementModel:ProcessJsonInitData: all init data processed, system is ready");
				}
			}
			return true;
		}

		public bool ProcessJsonResult(string jsonResult)
		{
			if (!IsReady)
			{
				Debug.LogWarning("AchievementModel:ProcessJsonResult: init data is not yet ready");
				return false;
			}
			List<RawResult> obj = null;
			if (!JsonSerializationUtil.DeserializeObject(jsonResult, ref obj))
			{
				Debug.LogError("AchievementModel:ProcessJsonResult: Achievement result data deserializing error");
				return false;
			}
			for (int i = 0; i < obj.Count; i++)
			{
				RawResult rawResult = obj[i];
				switch (rawResult.type)
				{
				case ResultTypes.Gained:
				{
					int id5 = rawResult.data.id;
					int v4 = rawResult.data.v1;
					AddAchieved(id5, v4);
					AddHasReward(id5);
					ResultEnqueue(rawResult.type, id5);
					break;
				}
				case ResultTypes.PointIncreased:
					UpdatePoint(rawResult.data.v1, rawResult.data.v2);
					break;
				case ResultTypes.PercentageChanged:
				{
					int id4 = rawResult.data.id;
					int v3 = rawResult.data.v1;
					UpdatePercentage(id4, v3);
					break;
				}
				case ResultTypes.Expired:
				{
					int id3 = rawResult.data.id;
					RemoveAchieved(id3);
					RemoveHasReward(id3);
					break;
				}
				case ResultTypes.ExpirationChanged:
				{
					int id2 = rawResult.data.id;
					int v = rawResult.data.v1;
					int v2 = rawResult.data.v2;
					UpdateExpiration(id2, v, v2);
					break;
				}
				case ResultTypes.RewardReceived:
				{
					int id = rawResult.data.id;
					RemoveHasReward(id);
					break;
				}
				default:
					Debug.LogWarning($"AchievementModel:ProcessJsonResult: unknown result type: {rawResult.type}");
					break;
				}
			}
			return true;
		}

		public int ProcessJsonReward(string jsonReward)
		{
			int obj = 0;
			if (!JsonSerializationUtil.DeserializeObject(jsonReward, ref obj))
			{
				Debug.LogError("AchievementModel:ProcessJsonReward: Achievement reward data deserializing error");
				return obj;
			}
			RemoveHasReward(obj);
			return obj;
		}

		public AllRewardReceivingResult ProcessJsonAllReward(string jsonRewardList)
		{
			AllRewardReceivingResult obj = new AllRewardReceivingResult();
			if (!JsonSerializationUtil.DeserializeObject(jsonRewardList, ref obj))
			{
				Debug.LogError("AchievementModel:ProcessJsonAllReward: Achievement all reward data deserializing error");
				return obj;
			}
			for (int i = 0; i < obj.list.Count; i++)
			{
				int id = obj.list[i];
				RemoveHasReward(id);
			}
			return obj;
		}

		public bool ProccessJsonRoleExchangeData(string jsonInfo)
		{
			List<RoleExchangeData> obj = new List<RoleExchangeData>();
			_roleExchangeData = new Dictionary<int, int>();
			if (!JsonSerializationUtil.DeserializeObject(jsonInfo, ref obj))
			{
				Debug.LogError("AchievementModel:ProccessJsonRoleExchangeData: Achievement role exchange data deserializing error");
				return false;
			}
			for (int i = 0; i < obj.Count; i++)
			{
				if (!_roleExchangeData.ContainsKey(obj[i].id))
				{
					_roleExchangeData[obj[i].id] = obj[i].amount;
					continue;
				}
				Dictionary<int, int> roleExchangeData;
				Dictionary<int, int> dictionary = (roleExchangeData = _roleExchangeData);
				int id;
				int key = (id = obj[i].id);
				id = roleExchangeData[id];
				dictionary[key] = id + obj[i].amount;
			}
			return true;
		}

		public int GetPoint()
		{
			return _point;
		}

		public List<Achievement> GetParentAchievmentListByTab(int tabID)
		{
			if (!_groupedParentAchievementList.ContainsKey(tabID))
			{
				return new List<Achievement>();
			}
			return new List<Achievement>(_groupedParentAchievementList[tabID].Values);
		}

		public AchievementResult GetNextResult()
		{
			if (_resultQueue.Count == 0)
			{
				return null;
			}
			return _resultQueue.Dequeue();
		}

		public bool HasNormalUnrewarded()
		{
			R_DesignAchievementForm designTable = GetDesignTable();
			IList<int> keys = designTable.ParentTabData.Keys;
			for (int i = 0; i < keys.Count; i++)
			{
				int parentTabID = keys[i];
				if (HasAnyUnrewardInParentTab(parentTabID))
				{
					return true;
				}
			}
			return false;
		}

		public bool HasAnyTutorialProceeding()
		{
			R_DesignAchievementForm designTable = GetDesignTable();
			List<int> tutorialList = designTable.TutorialList;
			for (int i = 0; i < tutorialList.Count; i++)
			{
				Achievement achievement = SingletonBase<PlayerAchievement>.Instance.GetAchievement(tutorialList[i]);
				if (!achievement.IsAchieved || achievement.IsUnrewarded)
				{
					return true;
				}
			}
			return false;
		}

		public bool IsAchieved(int id)
		{
			if (!_achievements.ContainsKey(id))
			{
				Debug.LogWarning("AchievementModel:IsAchieved: invalid achieved id = " + id);
				return false;
			}
			return _achievements[id].IsAchieved;
		}

		public Achievement GetAchievement(int id)
		{
			if (!_achievements.ContainsKey(id))
			{
				Debug.LogWarning("invalid achieved id " + id);
				return null;
			}
			return _achievements[id];
		}

		public bool HasExpiration(int type)
		{
			return _expiration.ContainsKey(type);
		}

		public AchievementExpiration GetExpiration(int type)
		{
			if (!HasExpiration(type))
			{
				return null;
			}
			return _expiration[type];
		}

		public Dictionary<int, int> GetRoleExchangeData()
		{
			return _roleExchangeData;
		}
	}
}
