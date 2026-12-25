using System;
using System.Collections.Generic;
using System.IO;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Player.Battle;
using Game.Player.Dungeon;
using Game.Player.Role;
using Game.Res;
using Game.Res.Audio;
using Game.Res.Character;
using Game.Res.Cutin;
using Game.Res.Item;
using Game.Utility;
using MovementEffects;
using UnityEngine;

namespace Dungeon2
{
	public class ResHolder
	{
		public ResAgent _agent;

		public Action OnLoadFinish { get; set; }

		public Action<float> OnLoadResourceProgressUpdated { get; set; }

		public ResHolder()
		{
			_agent = new GameObject("DungeonResAgent").AddComponent<ResAgent>();
			_agent.transform.parent = SingletonBase<DungeonManager>.Instance.transform;
		}

		public void Release()
		{
			_agent.ReleaseAllRes();
			GlobalFunc.DestroyAndGC(_agent.gameObject);
			_agent = null;
			OnLoadFinish = null;
			OnLoadResourceProgressUpdated = null;
		}

		public GameObject GetResource(ResType type, string key)
		{
			return _agent.GetClone<GameObject>(type, key);
		}

		public T GetObject<T>(ResType type, string key) where T : UnityEngine.Object
		{
			return _agent.GetObject<T>(type, key);
		}

		public void Load()
		{
			string nowFloorName = SingletonBase<PlayerDungeon>.Instance.GetNowFloorName();
			DebugTool.Log("@Phase1: Load stage txt: {0}", nowFloorName);
			TextResCmd cmd = new TextResCmd(DungeonDefine.DATA_FLOOR_PATH, nowFloorName, OnStageTxtDataLoadFinish);
			_agent.AddCommand(ResType.Text, nowFloorName, cmd);
			_agent.CallBack = OnPhase1Finish;
			_agent.ResetProgress();
			_agent.ExecuteAllCmd(0f);
		}

		private void OnPhase1Finish()
		{
			DebugTool.Log("#Phase1: Load Floor Data Done..............");
			LoadResources();
		}

		private void LoadResources()
		{
			DebugTool.Log("@Phase2: Load Resources");
			AddArtModels();
			AddPanels();
			_agent.CallBack = OnAllResourceLoadFinish;
			_agent.ResetProgress();
			_agent.ExecuteAllCmd(0f);
			Timing.RunCoroutine(_UpdateLoadResourceProgress(), "_UpdateLoadResourceProgress");
		}

		private void OnAllResourceLoadFinish()
		{
			DebugTool.Log("#All: Done..........");
			OnLoadFinish.SafeInvoke();
			Timing.KillCoroutines("_UpdateLoadResourceProgress");
		}

		private IEnumerator<float> _UpdateLoadResourceProgress()
		{
			while (_agent.Progress < 1f)
			{
				OnLoadResourceProgressUpdated.SafeInvoke(_agent.Progress);
				yield return Timing.WaitForOneFrame;
			}
			OnLoadResourceProgressUpdated.SafeInvoke(1f);
		}

		private void OnStageTxtDataLoadFinish(string text)
		{
			DebugTool.Log("FloorData txt load finish......");
			FloorDataConverter floorDataConverter = new FloorDataConverter();
			floorDataConverter.StartParse(text);
			FloorData floorData = (FloorData)floorDataConverter.Get();
			floorData = ImportDynamicObjs(floorData);
			floorData = UpdateBreakBoxMobModel(floorData);
			SingletonBase<DungeonManager>.Instance.SetFloorData(floorData);
		}

		private FloorData ImportDynamicObjs(FloorData floorData)
		{
			if (SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo != SectionFloorInfo.Empty)
			{
				InteractCollector interactCollector = new InteractCollector(floorData);
				Dictionary<string, InteractData> dynamicObjs = SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo.DynamicObjs;
				List<InteractCollectorData> kindList = interactCollector.GetKindList(InteractiveKind.DynamicAnchor);
				int count = kindList.Count;
				for (int i = 0; i < count; i++)
				{
					InteractCollectorData interactCollectorData = kindList[i];
					string uid = interactCollectorData.roomNodeData.Interact.Uid;
					if (!dynamicObjs.ContainsKey(uid))
					{
						continue;
					}
					FloorNodeData nodeData = floorData.GetNodeData(interactCollectorData.floorNodeId);
					NodeData nodeData2 = nodeData.Room.GetNodeData(interactCollectorData.roomNodeData.KeyName);
					nodeData2.Interact = dynamicObjs[uid];
					nodeData.Room.SetNodeData(interactCollectorData.roomNodeData.KeyName, nodeData2);
					floorData.SetNodeData(interactCollectorData.floorNodeId, nodeData);
					if (nodeData2.Interact.Kind == InteractiveKind.Mob)
					{
						R_DesignMobGroupForm mobGroupForm = RTDesignUtil.MobGroupForm;
						R_DesignMobGroupRow row = mobGroupForm.GetRow(nodeData2.Interact.Sid);
						if (row.Skin != string.Empty)
						{
							floorData.AddModel("$Model_Char", row.Skin);
						}
					}
					else if (nodeData2.Interact.Kind == InteractiveKind.Salvage)
					{
						R_DesignSalvageGroupForm salvageGroupForm = RTDesignUtil.SalvageGroupForm;
						R_DesignSalvageGroupRow row2 = salvageGroupForm.GetRow(nodeData2.Interact.Sid);
						if (row2.Skin != string.Empty)
						{
							floorData.AddModel("$Model_Item", row2.Skin);
						}
					}
				}
			}
			return floorData;
		}

		private FloorData UpdateBreakBoxMobModel(FloorData floorData)
		{
			if (SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo != SectionFloorInfo.Empty)
			{
				Dictionary<string, InteractData> breakBoxMobs = SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo.BreakBoxMobs;
				R_DesignMobGroupForm mobGroupForm = RTDesignUtil.MobGroupForm;
				if (breakBoxMobs != null)
				{
					foreach (KeyValuePair<string, InteractData> item in breakBoxMobs)
					{
						R_DesignMobGroupRow row = mobGroupForm.GetRow(item.Value.Sid);
						if (row.Skin != string.Empty)
						{
							floorData.AddModel("$Model_Char", row.Skin);
						}
					}
				}
			}
			return floorData;
		}

		private void AddArtModels()
		{
			AddRoomModel();
			AddItemModel();
			AddNonPlayerRoleModel();
			AddPlayerRoleModel();
			AddRoleCutIn();
			AddBgm();
			AddSfxCmd("bat_utility_walk.ogg");
			AddSfxCmd("se/other_7007.ogg");
			AddSfxCmd("se/fight_6024.ogg");
			AddSfxCmd("se/fight_6031.ogg");
		}

		private void AddRoomModel()
		{
			List<string> list = new List<string>();
			foreach (KeyValuePair<int, FloorNodeData> room in SingletonBase<DungeonManager>.Instance.FloorData.Rooms)
			{
				string modelName = room.Value.Room.ModelName;
				if (!list.Contains(modelName))
				{
					list.Add(modelName);
					DebugTool.Log("****** Room art model name Load: {0}", modelName);
					_agent.AddCommand(ResType.DungeonRoom, modelName, new RoomResCmd(modelName));
				}
			}
		}

		private void AddItemModel()
		{
			List<string> list = new List<string>();
			FloorData floorData = SingletonBase<DungeonManager>.Instance.FloorData;
			if (floorData.Models != null && floorData.Models.ContainsKey("$Model_Item"))
			{
				list = floorData.Models["$Model_Item"];
				for (int i = 0; i < list.Count; i++)
				{
					string text = list[i];
					_agent.AddCommand(ResType.Item, text, new ItemResCmd(text + "/" + text));
				}
			}
		}

		private void AddNonPlayerRoleModel()
		{
			FloorData floorData = SingletonBase<DungeonManager>.Instance.FloorData;
			if (floorData.Models != null && floorData.Models.ContainsKey("$Model_Char"))
			{
				List<string> list = floorData.Models["$Model_Char"];
				for (int i = 0; i < list.Count; i++)
				{
					string text = list[i];
					string modelPath = $"{text}/{text}";
					string controllerPath = string.Format("{0}_00/{0}_controller_dgn", text.Split('_')[0]);
					_agent.AddCommand(ResType.Char, text, new CharResCmd(modelPath, controllerPath, string.Empty));
				}
			}
		}

		private void AddPlayerRoleModel()
		{
			List<RoleData> list = SingletonBase<PlayerBattle>.Instance.TeamRoles[0];
			for (int i = 0; i < list.Count; i++)
			{
				string battleModel = list[i].BattleModel;
				string battleAct = list[i].BattleAct;
				_agent.AddCommand(ResType.Char, battleModel, new CharResCmd(battleModel, battleAct, string.Empty));
			}
		}

		private void AddRoleCutIn()
		{
			List<RoleData> list = SingletonBase<PlayerBattle>.Instance.TeamRoles[0];
			for (int i = 0; i < list.Count; i++)
			{
				_agent.AddCommand(ResType.CutIn, list[i].BattleFacePortrait.ToString(), new CutInResCmd(GetDesignAtlas(list[i].BattleFacePortrait)));
			}
			if (SingletonBase<PlayerBattle>.Instance.TeamRoles.Length > 1 && SingletonBase<PlayerBattle>.Instance.TeamRoles[1] != null && SingletonBase<PlayerBattle>.Instance.TeamRoles[1].Count > 0)
			{
				list = SingletonBase<PlayerBattle>.Instance.TeamRoles[1];
				for (int j = 0; j < list.Count; j++)
				{
					_agent.AddCommand(ResType.CutIn, list[j].BattleFacePortrait.ToString(), new CutInResCmd(GetDesignAtlas(list[j].BattleFacePortrait)));
				}
			}
		}

		private void AddBgm()
		{
			int sectionId = SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo.SectionId;
			R_DesignDgnSectionRow row = RTDesignUtil.DungeonSectionForm.GetRow(sectionId);
			if (!(row.Music == string.Empty))
			{
				AudioResCmd cmd = new AudioResCmd(row.Music, '.' + row.MusicExtension, Game.Res.Audio.AudioType.Bgm);
				_agent.AddCommand(ResType.Audio, row.Music, cmd);
			}
		}

		private void AddSfxCmd(string sfx)
		{
			AudioResCmd cmd = CreateAudioResCmd(sfx);
			_agent.AddCommand(ResType.Audio, sfx, cmd);
		}

		private AudioResCmd CreateAudioResCmd(string sfxName)
		{
			string text = string.Format("{0}/{1}", "sfx", sfxName);
			string extension = Path.GetExtension(text);
			text = text.Substring(text.IndexOf("/") + 1);
			return new AudioResCmd(text, extension, Game.Res.Audio.AudioType.Sfx);
		}

		private static string GetDesignAtlas(int id)
		{
			return (!RTDesignUtil.SpriteForm.HasRow(id)) ? string.Empty : RTDesignUtil.SpriteForm.GetRow(id).Atlas;
		}

		private void AddPanels()
		{
			for (int i = 0; i < DungeonDefine.PANEL_LIST.Length; i++)
			{
				string text = DungeonDefine.PANEL_LIST[i];
				DebugTool.Log("add Panel:{0}", text);
				_agent.AddCommand(ResType.Panel, text, new PanelResCmd(text));
			}
		}
	}
}
