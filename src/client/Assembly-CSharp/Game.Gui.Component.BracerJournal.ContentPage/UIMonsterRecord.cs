using System.Collections.Generic;
using Game.Core.Common;
using Game.Core.Res;
using Game.Design;
using Game.Gui.Component.Battle.Watch;
using Game.Player.MonsterBook;
using Game.Player.Role;
using Game.Res;
using Game.Res.Character;
using UnityEngine;

namespace Game.Gui.Component.BracerJournal.ContentPage
{
	public class UIMonsterRecord : MonoBehaviour
	{
		private class CmdData
		{
			public string Name;

			public ResAgentCmdBase Cmd;

			public CmdData(string name, ResAgentCmdBase cmd)
			{
				Name = name;
				Cmd = cmd;
			}
		}

		[SerializeField]
		private ViewportCtrl _viewport;

		[SerializeField]
		private UISepithCard _sepithCard;

		[SerializeField]
		private UIItemCard _itemCard;

		[SerializeField]
		private UIArtAddCard _artAddCard;

		[SerializeField]
		private UIResistanceCard _resistanceCard;

		[SerializeField]
		private UIMobInfoCard _mobInfoCard;

		private GameObject _nowModel;

		private string _nowModelName;

		private List<CmdData> _cmdQueue = new List<CmdData>();

		private bool NoneModel => _nowModelName != string.Empty && !_nowModel;

		private ResAgent ResAgent { get; set; }

		private Game.Res.ResType ResType => Game.Res.ResType.Char;

		public float MonsterSize { get; set; }

		public void SetRecord(int monsterId, int meet)
		{
			int levelManual = RTDesignUtil.RoleForm.GetRow(monsterId).LevelManual;
			RoleData mobClone = SingletonBase<PlayerRole>.Instance.GetMobClone(monsterId, levelManual);
			bool show = false;
			if (SingletonBase<PlayerMonsterBook>.Instance.IsWatched(monsterId))
			{
				show = true;
			}
			else if (meet == 1 && SingletonBase<PlayerMonsterBook>.Instance.IsMeeted(monsterId, 1))
			{
				show = true;
			}
			SetRecord(mobClone, show);
		}

		public void SetRecord(RoleData role, bool show)
		{
			HandelModel(role);
			_sepithCard.SetData(role, show);
			_itemCard.SetData(role, show);
			_itemCard.Refresh();
			_artAddCard.SetData(role, show);
			_resistanceCard.SetData(role, show);
			_resistanceCard.Refresh();
			_mobInfoCard.SetData(role, show);
		}

		private void Awake()
		{
			GameObject gameObject = new GameObject("MonsterBookAgent");
			gameObject.transform.position = Vector3.zero;
			ResAgent = gameObject.AddComponent<ResAgent>();
			ResAgent.CallBack = OnAgentFinished;
			ResAgent.ShowErrorMsgAndReturnInit = false;
			_viewport.Layer = LayerMask.NameToLayer("MonsterBook");
		}

		private void OnDisable()
		{
			RevertModel();
		}

		private void OnAgentFinished()
		{
			if (_cmdQueue.Count > 0)
			{
				for (int i = 0; i < _cmdQueue.Count; i++)
				{
					ResAgent.AddCommand(ResType, _cmdQueue[i].Name, _cmdQueue[i].Cmd);
				}
				ResAgent.ResetProgress();
				ResAgent.ExecuteAllCmd(0f);
				_cmdQueue.Clear();
			}
			if (NoneModel && ResAgent.HasObject(ResType, _nowModelName))
			{
				SetModel();
			}
		}

		private void HandelModel(RoleData role)
		{
			RevertModel();
			_nowModelName = role.BattleModel;
			if (ResAgent.HasObject(ResType, _nowModelName))
			{
				SetModel();
			}
			else
			{
				AsyncSetModel(role);
			}
		}

		private void RevertModel()
		{
			if ((bool)_nowModel)
			{
				Object.Destroy(_nowModel);
			}
			_nowModelName = string.Empty;
			_nowModel = null;
			_viewport.ViewTarget(_nowModel, 1f);
		}

		private void SetModel()
		{
			_nowModel = ResAgent.GetClone<GameObject>(ResType, _nowModelName);
			_nowModel.SetGoActive(bActive: true);
			_viewport.ViewTarget(_nowModel, MonsterSize);
		}

		private void AsyncSetModel(RoleData role)
		{
			if (!ResAgent.HasCommand(ResType, role.BattleModel))
			{
				CharResCmd cmd = new CharResCmd(role.BattleModel, role.BattleAct, string.Empty);
				if (ResAgent.IsAgentExecuting)
				{
					_cmdQueue.Add(new CmdData(role.BattleModel, cmd));
					return;
				}
				ResAgent.AddCommand(ResType, role.BattleModel, cmd);
				ResAgent.ResetProgress();
				ResAgent.ExecuteAllCmd(0f);
			}
		}
	}
}
