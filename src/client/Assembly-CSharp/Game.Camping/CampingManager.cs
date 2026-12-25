using System;
using System.Collections.Generic;
using Game.Camping.Edit;
using Game.Core.Asset;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Gui.Panel;
using Game.Player.Role;
using Game.Res;
using Game.Res.Character;
using Game.Res.Scene;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Camping
{
	public class CampingManager : MonoBehaviour
	{
		private const float _INITFADE = 1f;

		private const float _MIDFADE = 0.5f;

		private CampingResAgent _resAgentTry;

		private ResAgent _resAgent;

		private List<string> charResourceCheckList = new List<string>();

		private List<CharResCmd> charcmdResourceCheckList = new List<CharResCmd>();

		private SceneRes _sceneRes;

		private PanelRes _panelRes;

		private Dictionary<string, Transform> _allchar;

		private GameObject _camGO;

		private GameObject _walkCollider;

		private GameObject _npcMgr;

		private CampingPlayerMove _playerMove;

		private string _sceneID;

		private string _sceneName;

		private string[] _teamModelName;

		private RoleData[] _teamRoleData;

		private Dictionary<string, RoleData> _teamRoleDict;

		private Action<float> progressCB;

		private CampingEditData _npcData;

		public void CampingInit(string sceneid, string[] teammember, RoleData[] teamroledata, Action<float> progresscb)
		{
			_sceneID = sceneid;
			_teamModelName = teammember;
			_teamRoleData = teamroledata;
			progressCB = progresscb;
			if (_resAgentTry == null)
			{
				_resAgentTry = base.gameObject.AddComponent<CampingResAgent>();
			}
			if (_resAgent == null)
			{
				_resAgent = base.gameObject.AddComponent<ResAgent>();
			}
			_sceneName = "scene_c" + _sceneID;
			string path = "scene_b" + _sceneID + "/" + _sceneName;
			SceneResCmd cmd = new SceneResCmd(path);
			_resAgentTry.AddCommand(ResType.Scene, _sceneID, cmd);
			_resAgentTry.ExecuteAllCmd(0f);
			Timing.RunCoroutine(WaitResAgentTry(CampingInitStage2));
		}

		private IEnumerator<float> WaitResAgentTry(Action cb)
		{
			while (_resAgentTry.Progress < 1f)
			{
				if (_resAgentTry.LoadError)
				{
					Log.Error("scene_c{0} not exist! use scene_c{1} instead.", _sceneID, "08");
					_sceneID = "08";
					break;
				}
				yield return Timing.WaitForOneFrame;
			}
			cb?.Invoke();
		}

		private void CampingInitStage2()
		{
			_sceneName = "scene_c" + _sceneID;
			string path = "scene_b" + _sceneID + "/" + _sceneName;
			SceneResCmd cmd = new SceneResCmd(path);
			_resAgent.AddCommand(ResType.Scene, _sceneID, cmd);
			_resAgent.AddCommand(ResType.Char, "oc001_01", CampingCharCommander("oc001_01"));
			if (_teamModelName != null)
			{
				for (int i = 0; i < _teamModelName.Length; i++)
				{
					string text = _teamModelName[i];
					if (!string.IsNullOrEmpty(text) && !(text == "oc001_01") && !_resAgent.HasObject(ResType.Char, text))
					{
						_resAgent.AddCommand(ResType.Char, text, CampingCharCommander(text));
					}
				}
			}
			_resAgent.AddCommand(ResType.Char, "sc012_01", CampingCharCommander("sc012_01"));
			_resAgent.AddCommand(ResType.Char, "sc011_01", CampingCharCommander("sc011_01"));
			PanelResCmd cmd2 = new PanelResCmd("panel_camping");
			_resAgent.AddCommand(ResType.Panel, "panel_camping", cmd2);
			PanelResCmd cmd3 = new PanelResCmd("panel_camp_monitor");
			_resAgent.AddCommand(ResType.Panel, "panel_camp_monitor", cmd3);
			PanelResCmd cmd4 = new PanelResCmd("panel_shop");
			_resAgent.AddCommand(ResType.Panel, "panel_shop", cmd4);
			AssetUri asseturi = new AssetUri("data/camping", "camping_npc_data", AssetType.SCRIPTABLE_OBJECT);
			CampingDataResSpec campingDataResSpec = new CampingDataResSpec();
			campingDataResSpec.SetResUri(asseturi);
			BR.GResMgr.Acquire(campingDataResSpec, delegate(CampingEditData resObj, ExceptionBase resException, object[] acquireArgs)
			{
				if (resObj == null || resException != null)
				{
					if (resException != null)
					{
						Log.Error(resException.ToString());
					}
					Log.Error(string.Concat(asseturi, " cant be load"));
				}
				else
				{
					_npcData = resObj.Clone();
					NPCdataOK();
				}
			}, null);
		}

		private void NPCdataOK()
		{
			_resAgent.ExecuteAllCmd(0f);
			Timing.RunCoroutine(WaitResAgent());
		}

		private CharResCmd CampingCharCommander(string charname, bool needcheck = true)
		{
			string modelPath = string.Format("{0}/{0}", charname);
			string arg = charname.Split('_')[0];
			string controllerPath = string.Format("{0}_00/{0}_controller_adv", arg);
			CharResCmd charResCmd = new CharResCmd(modelPath, controllerPath, 3, acceptFailure: true);
			if (needcheck)
			{
				charResourceCheckList.Add(charname);
				charcmdResourceCheckList.Add(charResCmd);
			}
			return charResCmd;
		}

		private IEnumerator<float> WaitResAgent()
		{
			while (_resAgent.Progress < 1f)
			{
				progressCB(_resAgent.Progress);
				yield return Timing.WaitForOneFrame;
			}
			bool charEverFailed = false;
			for (int i = 0; i < charcmdResourceCheckList.Count; i++)
			{
				if (!_resAgent.HasObject(charcmdResourceCheckList[i].Spec))
				{
					Log.Error("CAMPING CHARACTER {0} load failed, use {1} instead", charResourceCheckList[i], "nm001_01");
					int idx = Array.FindIndex(_teamModelName, (string s) => s == charResourceCheckList[i]);
					if (idx >= 0)
					{
						_teamModelName[idx] = "nm001_01";
						charEverFailed = true;
					}
				}
			}
			if (charEverFailed)
			{
				_resAgent.ResetProgress();
				_resAgent.AddCommand(ResType.Char, "nm001_01", CampingCharCommander("nm001_01", needcheck: false));
				_resAgent.ExecuteAllCmd(0f);
				Timing.RunCoroutine(WaitResAgentCharFailed());
			}
			else
			{
				progressCB(1f);
			}
		}

		private IEnumerator<float> WaitResAgentCharFailed()
		{
			while (_resAgent.Progress < 1f)
			{
				progressCB(_resAgent.Progress);
				yield return Timing.WaitForOneFrame;
			}
			progressCB(1f);
		}

		public void StartCamping()
		{
			Timing.RunCoroutine(cbStartCamping());
		}

		public void EndCamping()
		{
			if (_sceneRes != null)
			{
				UnityEngine.Object.Destroy(_sceneRes.gameObject);
				_sceneRes = null;
			}
			if (_playerMove != null)
			{
				_playerMove.Housekeep();
				UnityEngine.Object.Destroy(_playerMove);
			}
			if (_allchar != null && _allchar.Count > 0)
			{
				using (Dictionary<string, Transform>.KeyCollection.Enumerator enumerator = _allchar.Keys.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						UnityEngine.Object.Destroy(_allchar[enumerator.Current].gameObject);
					}
				}
				_allchar.Clear();
				_allchar = null;
			}
			if (_camGO != null)
			{
				UnityEngine.Object.Destroy(_camGO);
				_camGO = null;
			}
			if (_walkCollider != null)
			{
				UnityEngine.Object.Destroy(_walkCollider);
				_walkCollider = null;
			}
			if (_npcMgr != null)
			{
				UnityEngine.Object.Destroy(_npcMgr);
				_npcMgr = null;
			}
			if (_panelRes != null)
			{
				UnityEngine.Object.Destroy(_panelRes.gameObject);
				_panelRes = null;
			}
		}

		public void DestroyCamping()
		{
			if (_npcData != null)
			{
				_npcData = null;
			}
		}

		private IEnumerator<float> cbStartCamping()
		{
			_sceneRes = _resAgent.GetClone<SceneRes>(ResType.Scene, _sceneID);
			_sceneRes.gameObject.SetGoActive(bActive: true);
			_sceneRes.transform.position = new Vector3(0f, -0.01f, 0f);
			_sceneRes.Apply();
			if (_npcData == null)
			{
				Log.Error("camping_npc_data not exist ");
				yield break;
			}
			if (!_npcData.sceneNameList.Contains(_sceneName))
			{
				Log.Error("scene_c{0} has not been edited", _sceneID);
			}
			_walkCollider = UnityEngine.Object.Instantiate(_npcData.walkCollider) as GameObject;
			_walkCollider.layer = CampingDefine.LAYER_CLICKABLE;
			_npcMgr = new GameObject("CampingNPCmgr");
			_npcMgr.AddComponent<CampingNPC>();
			CharRes charRes = _resAgent.GetClone<CharRes>(ResType.Char, "oc001_01");
			charRes.gameObject.SetGoActive(bActive: true);
			_playerMove = charRes.gameObject.AddComponent<CampingPlayerMove>();
			_allchar = new Dictionary<string, Transform>();
			_allchar.Add("player", charRes.transform);
			_teamRoleDict = new Dictionary<string, RoleData>();
			if (_teamModelName != null)
			{
				for (int i = 0; i < _teamModelName.Length; i++)
				{
					string tm = _teamModelName[i];
					if (!string.IsNullOrEmpty(tm))
					{
						charRes = _resAgent.GetClone<CharRes>(ResType.Char, tm);
						if (!(charRes == null) && !(charRes.gameObject == null))
						{
							charRes.gameObject.SetGoActive(bActive: true);
							string charkey = "team_" + (i + 1);
							_allchar.Add(charkey, charRes.transform);
							_teamRoleDict.Add(charkey, _teamRoleData[i]);
						}
					}
				}
			}
			NPCeditSet npcset = _npcData.GetOrAddNPCset(_sceneName);
			Dictionary<string, Transform> campObjs = CampingNPC.Instance.CampSetup(npcset, _npcData.npcMarker, _allchar, _sceneRes.gameObject);
			_camGO = UnityEngine.Object.Instantiate(_npcData.campingCamera) as GameObject;
			Camera theCam = _camGO.camera;
			theCam.backgroundColor = RenderSettings.fogColor / 2f;
			_panelRes = _resAgent.GetClone<PanelRes>(ResType.Panel, "panel_camping");
			Transform panelTrans = _panelRes.transform;
			panelTrans.parent = BR.GCorePanelMgr.GetAnchorTransform(PanelAnchor.Center).transform;
			panelTrans.localScale = Vector3.one;
			panelTrans.localPosition = Vector3.zero;
			_panelRes.gameObject.SetGoActive(bActive: true);
			CampingPanel camppanel = _panelRes.gameObject.GetComponent<CampingPanel>();
			Transform camTrans = theCam.transform;
			CampingCamEffect effect = camTrans.GetComponentInChildren<CampingCamEffect>();
			Vector3 camOrgPos = camTrans.position;
			Dictionary<Renderer, bool> npcrdrstate = null;
			IEnumerator<float> enu3 = CampingEntrance(_allchar["player"], camTrans, effect, delegate(Vector3 p)
			{
				camOrgPos = p;
			}, delegate(Dictionary<Renderer, bool> n)
			{
				npcrdrstate = n;
			});
			while (enu3.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			enu3 = EntranceZoomOut(camTrans, camOrgPos, effect, camppanel.UIFakeHalo, npcrdrstate);
			while (enu3.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			_playerMove.CampPlayerMoveInit(theCam, _walkCollider, effect);
			_playerMove.NPCeventInit(_allchar, campObjs, _teamRoleDict, camppanel);
			openCampMonitor();
		}

		private IEnumerator<float> WaitForNPCready(Action<Dictionary<Renderer, bool>> npcrdr)
		{
			List<Animator> npcAntor = new List<Animator>();
			List<Renderer[]> npcRdr = new List<Renderer[]>();
			List<bool> npcDone = new List<bool>();
			Dictionary<Renderer, bool> npcrdrstate = new Dictionary<Renderer, bool>();
			for (int j = 1; j <= _teamModelName.Length; j++)
			{
				if (!_allchar.TryGetValue("team_" + j, out var npcToWait) || npcToWait == null)
				{
					continue;
				}
				Animator antor = npcToWait.GetComponent<Animator>();
				if (!(antor == null))
				{
					npcAntor.Add(antor);
					Renderer[] rdrs = npcToWait.GetComponentsInChildren<Renderer>();
					npcRdr.Add(rdrs);
					for (int k = 0; k < rdrs.Length; k++)
					{
						npcrdrstate.Add(rdrs[k], rdrs[k].enabled);
						rdrs[k].enabled = false;
					}
					npcDone.Add(item: false);
				}
			}
			int npcHash = Animator.StringToHash("Base Layer.nrm_rest");
			bool notAllDone = true;
			float maxWaitTime = 2f;
			while (notAllDone && maxWaitTime > 0f)
			{
				maxWaitTime -= Time.deltaTime;
				notAllDone = false;
				for (int i = 0; i < npcAntor.Count; i++)
				{
					if (!npcDone[i])
					{
						if (!CampingNPC.Instance.CheckAnimatorState(npcAntor[i], npcHash, 0.2f))
						{
							notAllDone = true;
						}
						else
						{
							npcDone[i] = true;
						}
					}
				}
				yield return Timing.WaitForOneFrame;
			}
			npcrdr(npcrdrstate);
		}

		private IEnumerator<float> CampingEntrance(Transform playertrans, Transform camTrans, CampingCamEffect effect, Action<Vector3> camorgpos, Action<Dictionary<Renderer, bool>> npcrdrstate)
		{
			effect.Fade(1f);
			Vector3 cp = playertrans.position + camTrans.position;
			camTrans.parent = playertrans;
			camTrans.position = cp;
			camorgpos(camTrans.position);
			camTrans.parent = null;
			Vector3 lookTarget = playertrans.position + Vector3.up;
			camTrans.LookAt(lookTarget);
			Vector3 closeupPos = lookTarget - camTrans.forward * 3f;
			camTrans.position = closeupPos;
			Action<Dictionary<Renderer, bool>> npcrdrstate2 = default(Action<Dictionary<Renderer, bool>>);
			IEnumerator<float> enu2 = WaitForNPCready(delegate(Dictionary<Renderer, bool> n)
			{
				npcrdrstate2(n);
			});
			while (enu2.MoveNext())
			{
				yield return Timing.WaitForOneFrame;
			}
			camTrans.camera.enabled = true;
			float firstTimeMax = 0.5f;
			float firstTime = firstTimeMax;
			while (firstTime > 0f)
			{
				effect.Fade(Mathf.Lerp(0.5f, 1f, firstTime / firstTimeMax));
				firstTime -= Time.deltaTime;
				yield return Timing.WaitForOneFrame;
			}
			effect.Fade(0.5f);
			Animator pAntor = playertrans.GetComponent<Animator>();
			if (pAntor == null)
			{
				yield return Timing.WaitForSeconds(0.5f);
				yield break;
			}
			pAntor.SetTrigger("Camp");
			int hash2 = Animator.StringToHash("Base Layer.nrm_camp");
			while (!CampingNPC.Instance.CheckAnimatorState(pAntor, hash2, 0.1f))
			{
				yield return Timing.WaitForOneFrame;
			}
			hash2 = Animator.StringToHash("Base Layer.nrm_idle1");
			while (!CampingNPC.Instance.CheckAnimatorState(pAntor, hash2, 0.1f))
			{
				yield return Timing.WaitForOneFrame;
			}
		}

		private IEnumerator<float> EntranceZoomOut(Transform camTrans, Vector3 camOrgPos, CampingCamEffect effect, GameObject fakehalo, Dictionary<Renderer, bool> npcrdrstate)
		{
			using (Dictionary<Renderer, bool>.Enumerator tEnu = npcrdrstate.GetEnumerator())
			{
				while (tEnu.MoveNext())
				{
					tEnu.Current.Key.enabled = tEnu.Current.Value;
				}
			}
			float vel = 2f;
			float smoothtime = 1f / vel;
			Vector3 sv = Vector3.zero;
			float orgsqdist = (camTrans.position - camOrgPos).sqrMagnitude;
			float sqdist = orgsqdist;
			while (sqdist > 0.0025f)
			{
				camTrans.position = Vector3.SmoothDamp(camTrans.position, camOrgPos, ref sv, smoothtime);
				sqdist = (camTrans.position - camOrgPos).sqrMagnitude;
				float ratio = sqdist / orgsqdist;
				effect.Fade(0.5f * ratio);
				if (!fakehalo.activeInHierarchy && ratio < 0.2f)
				{
					fakehalo.SetGoActive(bActive: true);
				}
				yield return Timing.WaitForOneFrame;
			}
			camTrans.position = camOrgPos;
			effect.Fade(0f);
		}

		public void openCampMonitor()
		{
			PanelUtil.LaunchPanel("panel_camp_monitor_beta", PanelAnchor.Center, OnPanelCampMonitorLaunched, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
		}

		private void OnPanelCampMonitorLaunched(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			PanelCampMonitorBeta panel = BR.GCorePanelMgr.GetPanel<PanelCampMonitorBeta>();
			panel.ShowConsole();
		}
	}
}
