using System.Collections.Generic;
using Dungeon2;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Core.Scene;
using Game.Player.Dungeon;
using Game.Utility;
using UnityEngine;

namespace Game.Scene
{
	public class SubSceneFloor : SubSceneBase
	{
		[SerializeField]
		private PlaneInputer _inputer;

		[SerializeField]
		private DungeonCameraCtrl _cameraCtrl;

		[SerializeField]
		private TargetCursor _cursor;

		[SerializeField]
		private Light _light;

		private int _worldSize = 84;

		private GameObject _resGo;

		public override string SceneName => "floor";

		protected override void OnSceneAwake()
		{
			_resGo = new GameObject("Res_Root");
			_resGo.transform.position = Vector3.zero;
			_resGo.transform.rotation = Quaternion.Euler(Vector3.zero);
			_resGo.transform.parent = base.transform;
			SingletonBase<DungeonManager>.Instance.WorldSize = _worldSize;
			_inputer.InputCamera = _cameraCtrl.camera;
			_inputer.Size = _worldSize;
			_inputer.LeftClick = OnTargetClick;
			_inputer.LeftPress = OnTargetClick;
			SingletonBase<DungeonManager>.Instance.CameraCtrl = _cameraCtrl;
		}

		protected override void OnSceneStart()
		{
		}

		protected override void OnSceneUpdate()
		{
		}

		protected override void OnSceneEnabled()
		{
			LaunchScene();
			DungeonManager.AddListener(10, OnMemberMoveFinished);
			DungeonManager.AddListener(11, OnPlayerAct);
			PlayerDungeon.AddListener(4, OnRewardResultReceiev);
			PlayerDungeon.AddListener(1, OnInteractReply);
			PlayerDungeon.AddListener(48, OnBreakBoxReply);
			PlayerDungeon.AddListener(17, OnRemoveInteract);
			PlayerDungeon.AddListener(17, OnRemoveInteract);
			ApplyRoomSetting();
			SingletonBase<PlayerDungeon>.Instance.SceneFloorStatusFlag = 0;
		}

		protected override void OnSceneDisabled()
		{
			DungeonManager.RemoveListener(10, OnMemberMoveFinished);
			DungeonManager.RemoveListener(11, OnPlayerAct);
			PlayerDungeon.RemoveListener(4, OnRewardResultReceiev);
			PlayerDungeon.RemoveListener(1, OnInteractReply);
			PlayerDungeon.RemoveListener(48, OnBreakBoxReply);
			PlayerDungeon.RemoveListener(17, OnRemoveInteract);
			SingletonBase<PlayerDungeon>.Instance.IsMobMove = false;
		}

		protected override void OnSceneDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				GlobalFunc.DestroyAndGC(_resGo.gameObject, bUseDestroyImmediate: true);
			}
		}

		protected override void OnScenePreload()
		{
			SingletonBase<DungeonManager>.Instance.LoadStageResources(OnResourceProgressUpdated, OnResourceLoadFinish);
		}

		private void OnTargetClick(Vector3 pos)
		{
			if (!SingletonBase<DungeonManager>.Instance.IsInputEnable())
			{
				return;
			}
			SingletonBase<DungeonManager>.Instance.UpdateSelectedUnit(pos);
			if (!SingletonBase<DungeonManager>.Instance.IsCaptainCanInteractWithTarget())
			{
				DebugTool.Log(10, "!!!!Start Find Path");
				Vector3 target = pos;
				if (!SingletonBase<DungeonManager>.Instance.HaveSelectTarget())
				{
					DebugTool.Log(10, "Do not have select target get round pos");
					target = SingletonBase<DungeonManager>.Instance.GetRoundValidPos(pos);
				}
				if (!SingletonBase<DungeonManager>.Instance.AvgCtrl.IsPlaying)
				{
					if (SingletonBase<DungeonManager>.Instance.MovePlayer(target))
					{
						_cursor.Show(target);
					}
					else
					{
						SingletonBase<DungeonManager>.Instance.CaptainLookAt(target);
					}
				}
			}
			else
			{
				Debug.Log($"OnTargetClick interact:{SingletonBase<DungeonManager>.Instance.HaveSelectTarget()}, input{SingletonBase<DungeonManager>.Instance.IsInputEnable()}, pos{pos}");
			}
			int num = 1;
			if (num != (SingletonBase<PlayerDungeon>.Instance.SceneFloorStatusFlag & num))
			{
				SingletonBase<PlayerDungeon>.Instance.IsMobMove = true;
				Debug.Log("Set Mob Movable - SubSceneFloor");
			}
		}

		private void OnPlayerAttack(Vector3 pos)
		{
			SingletonBase<DungeonManager>.Instance.CaptainLookAt(pos);
			SingletonBase<DungeonManager>.Instance.PlayerAttack();
		}

		private void OnPlayerAct(DungeonEvent evt)
		{
			if (evt.HasIntValue() && evt.HasStrValue())
			{
				DebugTool.Log("Player interact: {0}", IListExtension.ToString(evt.Strargs));
				int x = evt.Intargs[0];
				int y = evt.Intargs[1];
				int unitType = evt.Intargs[2];
				SingletonBase<PlayerDungeon>.Instance.Interact(x, y, unitType, evt.Strargs);
			}
		}

		private void OnMemberMoveFinished(DungeonEvent evt)
		{
			if (evt.HasIntValue() && evt.Intargs[0] == 0)
			{
				_cursor.Hide();
			}
		}

		private void OnRoleHurt(DungeonEvent evt)
		{
		}

		private void OnInteractReply(PlayerDungeonEvent evt)
		{
			if (evt.Code == 0)
			{
				ReplyInteractEvent content = evt.GetContent<ReplyInteractEvent>();
				if (content == null)
				{
					return;
				}
				List<InteractArgument> interactArgsList = content.InteractArgsList;
				if (interactArgsList != null)
				{
					for (int i = 0; i < interactArgsList.Count; i++)
					{
						InteractArgument interactArgument = interactArgsList[i];
						if (interactArgument.UnitType != 1)
						{
							SingletonBase<DungeonManager>.Instance.UpdateInteract(interactArgument.UnitType, interactArgument.Uid, interactArgument.Status, interactArgument.IsLcok);
						}
					}
				}
				else
				{
					DebugTool.Log("Interact Reply List is null");
				}
			}
			else
			{
				StringArgContent content2 = evt.GetContent<StringArgContent>();
				if (content2.Args != null && content2.Args.Count > 0)
				{
					string key = content2.Args[0];
					SingletonBase<DungeonManager>.Instance.UnlockInput(key);
				}
			}
		}

		private void OnBreakBoxReply(PlayerDungeonEvent evt)
		{
			ReplyBreakBoxContent content = evt.GetContent<ReplyBreakBoxContent>();
			InteractArgument argument = content.Argument;
			if (evt.Code == 1)
			{
				SingletonBase<DungeonManager>.Instance.UpdateInteract(argument.UnitType, argument.Uid, argument.Status, argument.IsLcok);
			}
			else
			{
				SingletonBase<DungeonManager>.Instance.UnlockInput(argument.Uid);
			}
		}

		private void OnRemoveInteract(PlayerDungeonEvent evt)
		{
			ReplyInteractEvent content = evt.GetContent<ReplyInteractEvent>();
			List<InteractArgument> interactArgsList = content.InteractArgsList;
			for (int i = 0; i < interactArgsList.Count; i++)
			{
				int unitType = interactArgsList[i].UnitType;
				if (unitType == 1)
				{
					SingletonBase<DungeonManager>.FInstanced.RemoveRole(1, interactArgsList[i].Uid);
				}
			}
		}

		private void OnRewardResultReceiev(PlayerDungeonEvent evt)
		{
			DebugTool.Log("On Reward .......... {0}", SingletonBase<PlayerDungeon>.Instance.RewardHolder.ToString());
			int gameType = SingletonBase<PlayerDungeon>.Instance.RewardHolder.GameType;
			if (gameType == 4)
			{
				SingletonBase<PlayerDungeon>.Instance.ExitGame();
			}
			else
			{
				BR.GCorePanelMgr.AddAfterEnableDo("panel_dungeon_complete", SingletonBase<DungeonManager>.Instance.GetCompeletePanel);
				BR.GCorePanelMgr.LaunchPanel("panel_dungeon_complete", PanelControlOption.ActivePanel);
				SingletonBase<DungeonManager>.Instance.ReleaseInput();
			}
			SingletonBase<PlayerDungeon>.Instance.IsMobMove = false;
		}

		private void OnResourceProgressUpdated(float progress)
		{
			base.ProgressRecoder.Progress = progress;
		}

		private void OnResourceLoadFinish()
		{
			base.ProgressRecoder.Progress = 1f;
		}

		public void BuildStage()
		{
			FloorBuilder floorBuilder = new FloorBuilder(_resGo);
			floorBuilder.OnBuildFinish = InitGame;
			floorBuilder.Build();
		}

		private void InitGame()
		{
			if (SingletonBase<PlayerDungeon>.Instance.IsReconnect)
			{
				BuildRecoonectInfo();
			}
			ApplyRoomSetting();
			SingletonBase<PlayerDungeon>.Instance.BeginTrigger();
		}

		private void BuildRecoonectInfo()
		{
			ReconnectBuilder reconnectBuilder = new ReconnectBuilder();
			reconnectBuilder.Build();
			SingletonBase<PlayerDungeon>.Instance.ReplyGameStart(SingletonBase<PlayerDungeon>.Instance.IsReconnect);
		}

		private void ApplyRoomSetting()
		{
			IDungeonUnit memberDoll = SingletonBase<DungeonManager>.Instance.GetMemberDoll(0);
			if (memberDoll != null)
			{
				Vector3 position = memberDoll.GetPosition();
				RoomDefine roomDefine = RoomDefine.FindRoomDefine((int)position.x, (int)position.z);
				GameObject room = SingletonBase<DungeonManager>.Instance.GetRoom(roomDefine.BuildingId);
				if (room != null)
				{
					DungeonArtEnvSetting component = room.GetComponent<DungeonArtEnvSetting>();
					component.Apply(_cameraCtrl.camera, _light);
				}
			}
			SingletonBase<DungeonManager>.Instance.SetData();
			SingletonBase<DungeonManager>.Instance.StartBgm();
		}
	}
}
