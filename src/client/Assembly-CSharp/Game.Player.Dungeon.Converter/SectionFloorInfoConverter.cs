#define LOG_DEBUG
using System;
using System.Collections.Generic;
using Dungeon2;
using Game.Core.Common;
using Game.Core.Common.Json;
using Game.Design;
using Game.Player.Battle;
using Game.Player.Role;
using Newtonsoft.Json.Linq;
using TitanUtil;

namespace Game.Player.Dungeon.Converter
{
	public class SectionFloorInfoConverter : JsonCreationConverter<SectionFloorInfo>
	{
		protected override SectionFloorInfo Create(Type objectType, JObject jsonObject)
		{
			SectionFloorInfo sectionFloorInfo = new SectionFloorInfo();
			sectionFloorInfo.SectionId = int.Parse(jsonObject["1"].ToString());
			sectionFloorInfo.FloorId = int.Parse(jsonObject["2"].ToString());
			sectionFloorInfo.FloorName = jsonObject["3"].ToString();
			sectionFloorInfo.BattleGroup = int.Parse(jsonObject["4"].ToString());
			sectionFloorInfo.IsFinalFloor = jsonObject["12"].ToString() == "1";
			Log.Debug("is final floor = {0}", sectionFloorInfo.IsFinalFloor);
			JArray jArray = (JArray)jsonObject["7"];
			List<int> preLoadMobIDs = jArray.ToObject<List<int>>();
			SingletonBase<PlayerBattle>.Instance.PreLoadMobIDs = preLoadMobIDs;
			SingletonBase<PlayerBattle>.Instance.BattleSceneID = sectionFloorInfo.BattleGroup;
			JArray arr = (JArray)jsonObject["6"];
			sectionFloorInfo.DynamicObjs = ParseInteractObjs(arr);
			if (jsonObject.TryGetValue("99", out var value))
			{
				sectionFloorInfo.BornPlaceUid = value.ToString();
			}
			else
			{
				DebugTool.LogError("player born uid not exist");
			}
			sectionFloorInfo.BreakBoxMobs = ParseBreakBoxObjs((JArray)jsonObject["38"]);
			return sectionFloorInfo;
		}

		private RoleData ParseHelper(string str)
		{
			if (str == "[]")
			{
				return null;
			}
			RoleData obj = null;
			JsonSerializationUtil.DeserializeObject(str, ref obj);
			return obj;
		}

		private Dictionary<string, InteractData> ParseInteractObjs(JArray arr)
		{
			Dictionary<string, InteractData> dictionary = new Dictionary<string, InteractData>();
			for (int i = 0; i < arr.Count; i++)
			{
				JObject jObject = (JObject)arr[i];
				string uid = jObject["21"].ToString();
				int sid = int.Parse(jObject["22"].ToString());
				int kind = int.Parse(jObject["23"].ToString());
				string key = jObject["24"].ToString();
				InteractData interactData = CreateInteractiveObject(sid, kind);
				interactData.Uid = uid;
				dictionary.Add(key, interactData);
			}
			return dictionary;
		}

		private InteractData CreateInteractiveObject(int sid, int kind)
		{
			InteractData interactData = new InteractData();
			string empty = string.Empty;
			interactData.Sid = sid;
			interactData.Kind = (InteractiveKind)kind;
			switch (interactData.Kind)
			{
			case InteractiveKind.Mob:
				empty = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignMobGroupForm>().GetRow(sid).Skin;
				interactData.ModelName = empty;
				break;
			case InteractiveKind.Salvage:
				empty = SingletonBase<RTDesignManager>.Instance.GetBinForm<R_DesignSalvageGroupForm>().GetRow(sid).Skin;
				interactData.ModelName = empty;
				interactData.Params = new string[1] { "0" };
				break;
			}
			return interactData;
		}

		private Dictionary<string, InteractData> ParseBreakBoxObjs(JArray arr)
		{
			Dictionary<string, InteractData> dictionary = new Dictionary<string, InteractData>();
			if (arr == null)
			{
				return dictionary;
			}
			for (int i = 0; i < arr.Count; i++)
			{
				JArray jArray = (JArray)arr[i];
				string key = jArray[0].ToString();
				string uid = jArray[1].ToString();
				int sid = int.Parse(jArray[2].ToString());
				InteractData interactData = CreateInteractiveObject(sid, 1);
				interactData.Uid = uid;
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, interactData);
				}
			}
			return dictionary;
		}
	}
}
