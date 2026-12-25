using System;
using System.Collections;
using System.Collections.Generic;
using Game.Core.Common;
using Game.Gui.Panel;
using Game.Player.Camping;
using Game.Player.Role;
using MovementEffects;
using TitanUtil;
using UnityEngine;

namespace Game.Camping
{
	public class CampingPlayerMove : MonoBehaviour
	{
		private const float _PATH_CHECK_MAX_HEIGHT = 0.1f;

		private const float _CLICK_MAX_INTERVAL = 0.5f;

		private const int _GRIDMAX = 35;

		private const int _GRIDCENTER = 17;

		private const float _GRIDSIZE = 0.5f;

		private const float _NPCRANGE_BASE = 3f;

		private const float _NPCRANGE_BASE_2 = 20f;

		private const float _NPCRANGE = 9f;

		private const float _NPCRANGE_2 = 400f;

		private bool _notInited = true;

		private Transform _myTrans;

		private Animator _antor;

		private Transform _camTrans;

		private Camera _cam3D;

		private Camera _camUI;

		private CampingTracePos _camFollower;

		private CampingCamEffect _camEffect;

		private Dictionary<string, CampingObjectInfo> _charInfo;

		private string[] _charKey;

		private Dictionary<string, CampingObjectInfo> _objInfo;

		private string[] _objKey;

		private bool _dontMove;

		private bool _campingEnd;

		private float _clickInterval = 0.5f;

		private Ray _clickRay;

		private RaycastHit _clickHit;

		private float _velocity = 3f;

		private bool _doMove;

		private Vector3 _curPos = Vector3.zero;

		private CampingGrid[,] grids;

		private CampingGrid _destGrid;

		private List<CampingGrid> _curPath = new List<CampingGrid>();

		private bool _showAllTriggerDone;

		private bool _npcEventInited;

		private CampingPanel _campPanel;

		private bool DoMove
		{
			get
			{
				return _doMove;
			}
			set
			{
				if (value)
				{
					if (!_doMove && _antor != null)
					{
						_antor.SetTrigger("Walk");
					}
				}
				else if (_doMove && _antor != null)
				{
					_antor.SetTrigger("Idle");
				}
				_doMove = value;
			}
		}

		public void Housekeep()
		{
			_notInited = true;
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(5, EnterAVG);
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(6, LeaveAVG);
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(7, LeaveAVGandEndCamping);
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(16, UIOpened);
			SingletonBase<PlayerCamping>.Instance.Event.RemoveExistListener(26, UIClosed);
		}

		private void Housekeep2()
		{
			_myTrans = null;
			_antor = null;
			_camTrans = null;
			_cam3D = null;
			UnityEngine.Object.Destroy(_camFollower);
			_camUI = null;
			if (_charInfo != null)
			{
				_charInfo.Clear();
			}
			_charKey = null;
			if (_objInfo != null)
			{
				_objInfo.Clear();
			}
			_objKey = null;
		}

		private void OnDestroy()
		{
			Housekeep2();
		}

		private void EnterAVG(CampingEvent evt)
		{
			_dontMove = true;
		}

		private void LeaveAVG(CampingEvent evt)
		{
			NPCtrigger();
			_dontMove = false;
		}

		private void UIOpened(CampingEvent evt)
		{
			_dontMove = true;
		}

		private void UIClosed(CampingEvent evt)
		{
			NPCtrigger();
			_dontMove = false;
		}

		private void LeaveAVGandEndCamping(CampingEvent evt)
		{
			Timing.RunCoroutine(EndCamping());
		}

		public void CampPlayerMoveInit(Camera curcam, GameObject unseencol, CampingCamEffect cameffect)
		{
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(5, EnterAVG);
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(6, LeaveAVG);
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(7, LeaveAVGandEndCamping);
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(16, UIOpened);
			SingletonBase<PlayerCamping>.Instance.Event.AddNotExistListener(26, UIClosed);
			if (!_notInited)
			{
				return;
			}
			_camEffect = cameffect;
			_antor = GetComponent<Animator>();
			if (_antor == null)
			{
				Log.Warn("player <" + base.name + "> has no animator");
				base.enabled = false;
				return;
			}
			_myTrans = base.transform;
			_curPos = _myTrans.position;
			_cam3D = curcam;
			_camTrans = _cam3D.transform;
			_camFollower = _camTrans.gameObject.AddComponent<CampingTracePos>();
			CameraStartFollow();
			_camUI = NGUITools.FindCameraForLayer(8);
			grids = new CampingGrid[35, 35];
			float num = 1f / 6f;
			Vector3[] array = new Vector3[7]
			{
				Vector3.zero,
				new Vector3(0f - num, 0f, 0f - num),
				new Vector3(0f - num, 0f, num),
				new Vector3(num, 0f, 0f - num),
				new Vector3(num, 0f, num),
				new Vector3(0.25f, 0f, 0f),
				new Vector3(0f, 0f, 0.25f)
			};
			for (int i = 0; i < 35; i++)
			{
				for (int j = 0; j < 35; j++)
				{
					CampingGrid campingGrid = new CampingGrid();
					grids[i, j] = campingGrid;
					campingGrid.x = i;
					campingGrid.y = j;
					campingGrid.pos = new Vector3((float)(i - 17) * 0.5f, 0f, (float)(j - 17) * 0.5f);
					Vector3 pos = campingGrid.pos;
					pos.y = 10f;
					float distance = pos.y - 0.2f;
					int num2 = 0;
					for (int k = 0; k < array.Length; k++)
					{
						Vector3 origin = pos + array[k];
						if (!Physics.Raycast(origin, Vector3.down, out _clickHit, distance) || _clickHit.collider.name.ToLower().Contains("walkcollider"))
						{
							continue;
						}
						num2++;
						if (num2 >= 2)
						{
							campingGrid.walkable = false;
							if (unseencol != null && _clickHit.collider != null && !CampingNPC.Instance.allheader.Contains(_clickHit.collider.name.Split('_')[0]))
							{
								GameObject gameObject = UnityEngine.Object.Instantiate(unseencol) as GameObject;
								gameObject.layer = 0;
								Transform transform = gameObject.transform;
								transform.position = campingGrid.pos;
								transform.localScale = new Vector3(0.5f, 1f, 0.5f);
								transform.name = "block(" + campingGrid.x + "," + campingGrid.y + ")";
								transform.parent = _clickHit.collider.transform;
							}
							break;
						}
					}
				}
			}
			CampingNPC.Instance.ClearMeshCollider();
			_notInited = false;
		}

		public void CameraStartFollow()
		{
			_camFollower.CampTracePosInit(_myTrans, dofacing: false);
		}

		private void Update()
		{
			if (_notInited)
			{
				return;
			}
			if (_npcEventInited)
			{
				ShowNPCui(_charKey, _charInfo, iscampobj: false);
				ShowNPCui(_objKey, _objInfo, iscampobj: true);
			}
			if (!_dontMove && !_campingEnd)
			{
				if (Input.GetMouseButtonDown(0) && (UICamera.hoveredObject == null || UICamera.hoveredObject.GetComponent<UIButton>() == null) && _clickInterval < 0f)
				{
					_clickInterval = 0.5f;
					ClickToMove();
				}
				if (_doMove)
				{
					_myTrans.position = Pathing(Time.deltaTime);
				}
				_curPos = _myTrans.position;
				if (_clickInterval > 0f)
				{
					_clickInterval -= Time.deltaTime;
				}
			}
		}

		private void ClickToMove()
		{
			V3toGrid(_curPos, out var col, out var row);
			if (!grids[col, row].walkable)
			{
				return;
			}
			_clickRay = _cam3D.ScreenPointToRay(Input.mousePosition);
			if (!Physics.Raycast(_clickRay, out _clickHit, 100f, CampingDefine.LAYER_CLICKABLE_MASK))
			{
				return;
			}
			Collider collider = _clickHit.collider;
			if (collider.name.ToLower().Contains("walkcollider"))
			{
				V3toGrid(_clickHit.point, out var col2, out var row2);
				if (grids[col2, row2].walkable)
				{
					_destGrid = grids[col2, row2];
					DoMove = PathFind(_destGrid);
					_camFollower.DoBounce = DoMove;
				}
			}
			else if (CampingNPC.Instance.allheader.Contains(collider.name.Split('_')[0]))
			{
				Vector3 point = _clickHit.point;
				V3toGrid(point, out var col3, out var row3);
				int num = 4;
				Vector3 position = _camTrans.position;
				position.y = grids[col3, row3].pos.y;
				position = (position - grids[col3, row3].pos).normalized * 0.5f;
				while (num > 0 && !grids[col3, row3].walkable)
				{
					point += position;
					V3toGrid(point, out col3, out row3);
					num--;
				}
				if (grids[col3, row3].walkable)
				{
					_destGrid = grids[col3, row3];
					DoMove = PathFind(_destGrid);
					_camFollower.DoBounce = DoMove;
				}
			}
			else
			{
				V3toGrid(_clickHit.point, out var col4, out var row4);
				if (!grids[col4, row4].walkable)
				{
					V3toGrid(_clickHit.point - _clickRay.direction, out col4, out row4);
				}
				if (grids[col4, row4].walkable)
				{
					_destGrid = grids[col4, row4];
					DoMove = PathFind(_destGrid);
					_camFollower.DoBounce = DoMove;
				}
			}
		}

		private bool PathFind(CampingGrid destGrid)
		{
			InitFind();
			V3toGrid(_curPos, out var col, out var row);
			CampingGrid campingGrid = grids[col, row];
			_curPath.Clear();
			FindIt(campingGrid, destGrid, 0f, _curPath);
			List<CampingGrid> list = new List<CampingGrid>(_curPath);
			ReverseCheck(campingGrid, list);
			List<CampingGrid> list2 = new List<CampingGrid>(_curPath);
			list2.Remove(destGrid);
			list2.Add(campingGrid);
			ForwardCheck(destGrid, list2, list2.Count - 1);
			list2.Remove(campingGrid);
			list2.Insert(0, destGrid);
			_curPath = ((list.Count >= list2.Count) ? list2 : list);
			return _curPath.Count != 0;
		}

		private Vector3 Pathing(float dtime)
		{
			float num = dtime * _velocity;
			CampingGrid campingGrid = _curPath[_curPath.Count - 1];
			Vector3 vector = campingGrid.pos - _curPos;
			float magnitude = vector.magnitude;
			Vector3 vector2 = vector / magnitude;
			Vector3 zero = Vector3.zero;
			if (magnitude <= num)
			{
				_curPath.Remove(campingGrid);
				if (_curPath.Count == 0)
				{
					_myTrans.forward = vector2;
					DoMove = false;
				}
				zero = _curPos + vector;
			}
			else
			{
				zero = _curPos + num * vector2;
			}
			if (magnitude > 0f)
			{
				float num2 = Vector3.Angle(_myTrans.forward, vector2);
				if (num2 == 0f)
				{
					_myTrans.forward = vector2;
				}
				else
				{
					float t = dtime * 1440f / (180f - num2);
					_myTrans.rotation = Quaternion.Lerp(_myTrans.rotation, Quaternion.LookRotation(vector2), t);
				}
			}
			NPCtrigger();
			return zero;
		}

		private KeyValuePair<bool, CampingGrid> FindIt(CampingGrid org, CampingGrid dest, float level, List<CampingGrid> path)
		{
			SortedList sortedList = new SortedList();
			for (int i = -1; i <= 1; i++)
			{
				int num = org.x + i;
				if (num < 0 || num >= 35)
				{
					continue;
				}
				for (int j = -1; j <= 1; j++)
				{
					int num2 = org.y + j;
					if (num2 < 0 || num2 >= 35)
					{
						continue;
					}
					CampingGrid campingGrid = grids[num, num2];
					if (campingGrid != org)
					{
						if (campingGrid == dest)
						{
							path.Add(campingGrid);
							return new KeyValuePair<bool, CampingGrid>(key: true, campingGrid);
						}
						float sqrMagnitude = (campingGrid.pos - dest.pos).sqrMagnitude;
						if (!sortedList.ContainsKey(sqrMagnitude))
						{
							sortedList.Add(sqrMagnitude, new List<CampingGrid>());
						}
						List<CampingGrid> list = (List<CampingGrid>)sortedList[sqrMagnitude];
						list.Add(campingGrid);
					}
				}
			}
			for (int k = 0; k < sortedList.Count; k++)
			{
				List<CampingGrid> list2 = (List<CampingGrid>)sortedList.GetByIndex(k);
				for (int l = 0; l < list2.Count; l++)
				{
					CampingGrid campingGrid2 = list2[l];
					if (campingGrid2 == null || campingGrid2.passed || !campingGrid2.walkable)
					{
						continue;
					}
					campingGrid2.passed = true;
					if (level == 0f)
					{
						List<CampingGrid> list3 = new List<CampingGrid>();
						if (FindIt(campingGrid2, dest, level + 1f, list3).Key)
						{
							list3.Add(campingGrid2);
							if (path.Count == 0 || list3.Count < path.Count)
							{
								path.Clear();
								path.AddRange(list3);
							}
						}
					}
					else
					{
						KeyValuePair<bool, CampingGrid> result = FindIt(campingGrid2, dest, level + 1f, path);
						if (result.Key)
						{
							path.Add(campingGrid2);
							return result;
						}
					}
				}
			}
			return new KeyValuePair<bool, CampingGrid>(key: false, org);
		}

		private void ReverseCheck(CampingGrid org, List<CampingGrid> path, int startidx = 0)
		{
			if (startidx >= path.Count - 1)
			{
				return;
			}
			CampingGrid campingGrid = path[startidx];
			Vector3 orgpos = campingGrid.pos + Vector3.up * 0.1f;
			Vector3 orgpos2 = org.pos + Vector3.up * 0.1f;
			List<CampingGrid> list = new List<CampingGrid>();
			for (int i = startidx + 1; i < path.Count; i++)
			{
				CampingGrid campingGrid2 = path[i];
				Vector3 detectVec = campingGrid2.pos - campingGrid.pos;
				if (CollideWithWidth(orgpos, detectVec, detectVec.magnitude, 0.25f))
				{
					ReverseCheck(org, path, i);
					break;
				}
				if (i < path.Count - 1)
				{
					Vector3 detectVec2 = campingGrid2.pos - org.pos;
					if (!CollideWithWidth(orgpos2, detectVec2, detectVec2.magnitude, 0.25f))
					{
						path.RemoveRange(i + 1, path.Count - (i + 1));
						break;
					}
				}
				list.Add(campingGrid2);
			}
			for (int j = 0; j < list.Count; j++)
			{
				path.Remove(list[j]);
			}
		}

		private void ForwardCheck(CampingGrid dest, List<CampingGrid> path, int startidx)
		{
			if (startidx >= path.Count || startidx <= 0)
			{
				return;
			}
			CampingGrid campingGrid = path[startidx];
			Vector3 orgpos = campingGrid.pos + Vector3.up * 0.1f;
			Vector3 orgpos2 = dest.pos + Vector3.up * 0.1f;
			Vector3 detectVec = campingGrid.pos - dest.pos;
			if (!CollideWithWidth(orgpos2, detectVec, detectVec.magnitude, 0.25f))
			{
				path.RemoveRange(0, startidx - 1);
				return;
			}
			List<CampingGrid> list = new List<CampingGrid>();
			for (int num = startidx - 1; num >= 0; num--)
			{
				CampingGrid campingGrid2 = path[num];
				Vector3 detectVec2 = campingGrid2.pos - campingGrid.pos;
				if (CollideWithWidth(orgpos, detectVec2, detectVec2.magnitude, 0.25f))
				{
					ForwardCheck(dest, path, num);
					break;
				}
				if (num > 0)
				{
					detectVec = campingGrid2.pos - dest.pos;
					if (!CollideWithWidth(orgpos2, detectVec, detectVec.magnitude, 0.25f))
					{
						path.RemoveRange(0, num - 1);
						break;
					}
				}
				list.Add(campingGrid2);
			}
			for (int i = 0; i < list.Count; i++)
			{
				path.Remove(list[i]);
			}
		}

		private void V3toGrid(Vector3 pos, out int col, out int row)
		{
			col = Math.Max(Math.Min((int)(pos.x / 0.5f) + 17, 35), 0);
			row = Math.Max(Math.Min((int)(pos.z / 0.5f) + 17, 35), 0);
		}

		private void InitFind()
		{
			for (int i = 0; i < 35; i++)
			{
				for (int j = 0; j < 35; j++)
				{
					CampingGrid campingGrid = grids[i, j];
					campingGrid.passed = false;
				}
			}
		}

		private bool CollideWithWidth(Vector3 orgpos, Vector3 detectVec, float detectDist, float width)
		{
			bool flag = false;
			if (Physics.Raycast(orgpos, detectVec, detectDist))
			{
				return true;
			}
			float num = 57.29578f * Mathf.Atan(width / detectDist);
			Vector3 direction = Quaternion.Euler(0f, num, 0f) * detectVec;
			if (Physics.Raycast(orgpos, direction, detectDist))
			{
				return true;
			}
			direction = Quaternion.Euler(0f, 0f - num, 0f) * detectVec;
			if (Physics.Raycast(orgpos, direction, detectDist))
			{
				return true;
			}
			return false;
		}

		public void NPCeventInit(Dictionary<string, Transform> allchar, Dictionary<string, Transform> campobj, Dictionary<string, RoleData> teamroledict, CampingPanel campingpanel)
		{
			_charInfo = new Dictionary<string, CampingObjectInfo>();
			using (Dictionary<string, Transform>.Enumerator enumerator = allchar.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					CampingObjectInfo campingObjectInfo = new CampingObjectInfo();
					_charInfo.Add(enumerator.Current.Key, campingObjectInfo);
					campingObjectInfo.trans = enumerator.Current.Value;
				}
			}
			_objInfo = new Dictionary<string, CampingObjectInfo>();
			using (Dictionary<string, Transform>.Enumerator enumerator2 = campobj.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					_objInfo.Add(enumerator2.Current.Key, new CampingObjectInfo());
					_objInfo[enumerator2.Current.Key].trans = enumerator2.Current.Value;
				}
			}
			_charInfo.Remove("player");
			_charKey = new string[_charInfo.Count];
			_charInfo.Keys.CopyTo(_charKey, 0);
			for (int i = 0; i < _charInfo.Count; i++)
			{
				string key = _charKey[i];
				Transform transform = _charInfo[key].trans.Find("hp_top");
				if (!(transform == null))
				{
					_charInfo[key].trans = transform;
				}
			}
			_objKey = new string[_objInfo.Count];
			_objInfo.Keys.CopyTo(_objKey, 0);
			for (int j = 0; j < _charKey.Length; j++)
			{
				string key2 = _charKey[j];
				SetShowUI(_charInfo[key2], key2, b: true);
				_charInfo[_charKey[j]].workableUI = false;
			}
			for (int k = 0; k < _objKey.Length; k++)
			{
				string key3 = _objKey[k];
				SetShowUI(_objInfo[key3], key3, b: true);
				_objInfo[_objKey[k]].workableUI = false;
			}
			_campPanel = campingpanel;
			Timing.RunCoroutine(InitUI(teamroledict));
		}

		private IEnumerator<float> InitUI(Dictionary<string, RoleData> teamroledict)
		{
			if (_campPanel == null)
			{
				yield break;
			}
			if (_campPanel.UIFakeHalo != null)
			{
				_campPanel.UIFakeHalo.SetGoActive(bActive: true);
			}
			for (int j = 0; j < _charKey.Length; j++)
			{
				string charkey = _charKey[j];
				CampingObjectInfo info2 = _charInfo[charkey];
				if (charkey.StartsWith("team"))
				{
					info2.uiGO = GainUI(_campPanel.UITeamMember);
					info2.uiTrans = info2.uiGO.transform;
					info2.campingType = 0;
					info2.roleData = teamroledict[charkey];
					if (CampingDefine.IsNPClegit(charkey))
					{
						SetButtonEvent(info2, "DoTeam", charkey);
					}
				}
				else if (charkey.StartsWith("capua"))
				{
					info2.uiGO = GainUI(_campPanel.UICapua);
					info2.uiTrans = info2.uiGO.transform;
					info2.campingType = 6;
					if (CampingDefine.IsNPClegit(charkey))
					{
						SetButtonEvent(info2, "DoCapua", charkey);
					}
				}
				else if (charkey.StartsWith("trade"))
				{
					info2.uiGO = GainUI(_campPanel.UITrade);
					info2.uiTrans = info2.uiGO.transform;
					info2.campingType = 5;
					if (CampingDefine.IsNPClegit(charkey))
					{
						SetButtonEvent(info2, "DoTrade", charkey);
					}
				}
				yield return Timing.WaitForOneFrame;
			}
			for (int i = 0; i < _objKey.Length; i++)
			{
				string objkey = _objKey[i];
				CampingObjectInfo info = _objInfo[objkey];
				if (objkey.StartsWith("tent"))
				{
					info.uiGO = GainUI(_campPanel.UITent);
					info.uiTrans = info.uiGO.transform;
					info.campingType = 1;
					if (CampingDefine.IsNPClegit(objkey))
					{
						SetButtonEvent(info, "DoTent", objkey);
					}
				}
				else if (objkey.StartsWith("fire"))
				{
					info.uiGO = GainUI(_campPanel.UIFire);
					info.uiTrans = info.uiGO.transform;
					info.campingType = 2;
					if (CampingDefine.IsNPClegit(objkey))
					{
						SetButtonEvent(info, "DoFire", objkey);
					}
				}
				else if (objkey.StartsWith("conn"))
				{
					info.uiGO = GainUI(_campPanel.UIConn);
					info.uiTrans = info.uiGO.transform;
					info.campingType = 3;
					if (CampingDefine.IsNPClegit(objkey))
					{
						SetButtonEvent(info, "DoConn", objkey);
					}
				}
				else if (objkey.StartsWith("fish"))
				{
					info.uiGO = GainUI(_campPanel.UIFish);
					info.uiTrans = info.uiGO.transform;
					info.campingType = 4;
					if (CampingDefine.IsNPClegit(objkey))
					{
						SetButtonEvent(info, "DoFish", objkey);
					}
				}
				yield return Timing.WaitForOneFrame;
			}
			_npcEventInited = true;
			Timing.RunCoroutine(WaitClearAllTrigger(2f));
		}

		private void SetButtonEvent(CampingObjectInfo info, string funcname, string para)
		{
			UIButton[] componentsInChildren = info.uiGO.GetComponentsInChildren<UIButton>(includeInactive: true);
			if (componentsInChildren != null && componentsInChildren.Length > 0)
			{
				EventDelegate eventDelegate = new EventDelegate(this, funcname);
				eventDelegate.parameters[0].value = para;
				componentsInChildren[0].onClick.Add(eventDelegate);
			}
			info.iconPlay = info.uiGO.GetComponent<CampingIconPlay>();
		}

		private GameObject GainUI(GameObject uigo)
		{
			if (uigo == null)
			{
				return null;
			}
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(uigo);
			gameObject.transform.parent = uigo.transform.parent;
			return gameObject;
		}

		private IEnumerator<float> WaitClearAllTrigger(float sec)
		{
			yield return Timing.WaitForSeconds(sec);
			ClearAllShowTrigger(keeptent: true);
			SetAllWorkTrigger(b: true);
			_showAllTriggerDone = true;
		}

		private void SetShowUI(CampingObjectInfo info, string key, bool b)
		{
			info.showUI = b && CampingDefine.IsNPClegit(key);
		}

		private void ClearAllShowTrigger(bool keeptent = false)
		{
			for (int i = 0; i < _charKey.Length; i++)
			{
				string key = _charKey[i];
				SetShowUI(_charInfo[key], key, b: false);
			}
			for (int j = 0; j < _objKey.Length; j++)
			{
				string text = _objKey[j];
				if (!keeptent || !text.StartsWith("tent"))
				{
					SetShowUI(_objInfo[text], text, b: false);
				}
			}
		}

		private void SetAllWorkTrigger(bool b)
		{
			for (int i = 0; i < _charKey.Length; i++)
			{
				_charInfo[_charKey[i]].workableUI = b;
			}
			for (int j = 0; j < _objKey.Length; j++)
			{
				_objInfo[_objKey[j]].workableUI = b;
			}
		}

		private void NPCtrigger()
		{
			if (_showAllTriggerDone)
			{
				NPCtringerSub(_charKey, _charInfo);
				NPCtringerSub(_objKey, _objInfo);
			}
		}

		private void NPCtringerSub(string[] keys, Dictionary<string, CampingObjectInfo> infos)
		{
			if (keys == null)
			{
				return;
			}
			foreach (string text in keys)
			{
				CampingObjectInfo campingObjectInfo = infos[text];
				Vector3 position = campingObjectInfo.trans.position;
				position.y = _curPos.y;
				float num = ((!text.StartsWith("tent")) ? 9f : 400f);
				if (num < (position - _curPos).sqrMagnitude)
				{
					SetShowUI(campingObjectInfo, text, b: false);
				}
				else
				{
					SetShowUI(campingObjectInfo, text, b: true);
				}
			}
		}

		private IEnumerator<float> EndCamping(Action gobackcb = null)
		{
			_campingEnd = true;
			float endtime = 0.5f;
			float curtime = 0f;
			while (curtime < endtime)
			{
				curtime += Time.deltaTime;
				float r = Mathf.Lerp(0f, 1000f, Mathf.Pow(curtime / endtime, 2f));
				_camEffect.Fade(r);
				if (r > 1f && _campPanel != null && _campPanel.UIFakeHalo.activeInHierarchy)
				{
					_campPanel.UIFakeHalo.SetGoActive(bActive: false);
				}
				yield return Timing.WaitForOneFrame;
			}
			if (gobackcb != null)
			{
				gobackcb();
			}
			else
			{
				SingletonBase<PlayerCamping>.Instance.Event.Dispatch(4, new CampingEvent());
			}
		}

		private void ShowNPCui(string[] keys, Dictionary<string, CampingObjectInfo> infos, bool iscampobj)
		{
			for (int i = 0; i < keys.Length; i++)
			{
				CampingObjectInfo campingObjectInfo = infos[keys[i]];
				if (!campingObjectInfo.showUI)
				{
					if (!(campingObjectInfo.iconPlay != null) || campingObjectInfo.iconPlay.IconHided)
					{
						continue;
					}
					campingObjectInfo.iconPlay.ShowIcon(b: false);
				}
				Vector3 position = campingObjectInfo.trans.position;
				if (iscampobj)
				{
					if (keys[i].StartsWith("tent"))
					{
						position += Vector3.up;
					}
				}
				else
				{
					position -= Vector3.up;
				}
				Vector3 position2 = _camUI.ScreenToWorldPoint(_cam3D.WorldToScreenPoint(position));
				position2.z = 0f;
				campingObjectInfo.uiTrans.position = position2;
				if (campingObjectInfo.showUI)
				{
					if (!campingObjectInfo.uiGO.activeInHierarchy)
					{
						campingObjectInfo.uiGO.SetGoActive(bActive: true);
					}
					if (campingObjectInfo.iconPlay != null)
					{
						campingObjectInfo.iconPlay.ShowIcon(b: true);
					}
				}
			}
		}

		private CampingObjectInfo GetCharInfo(string charkey)
		{
			CampingObjectInfo value = null;
			if (_charInfo.TryGetValue(charkey, out value) && value.workableUI)
			{
				return value;
			}
			return null;
		}

		private void DoTeam(string charkey)
		{
			CampingObjectInfo charInfo = GetCharInfo(charkey);
			if (charInfo != null)
			{
				ClearAllShowTrigger();
				SingletonBase<PlayerCamping>.Instance.CampingPartnerTalkBegin(charInfo.roleData);
			}
		}

		private void DoCapua(string charkey)
		{
			CampingObjectInfo charInfo = GetCharInfo(charkey);
			if (charInfo != null)
			{
				ClearAllShowTrigger();
				SingletonBase<PlayerCamping>.Instance.CampingObjectTrigger(charInfo.campingType);
			}
		}

		private void DoTrade(string charkey)
		{
			CampingObjectInfo charInfo = GetCharInfo(charkey);
			if (charInfo != null)
			{
				ClearAllShowTrigger();
				SingletonBase<PlayerCamping>.Instance.CampingObjectTrigger(charInfo.campingType);
			}
		}

		private CampingObjectInfo GetObjectInfo(string objkey)
		{
			CampingObjectInfo value = null;
			if (_objInfo.TryGetValue(objkey, out value) && value.workableUI)
			{
				return value;
			}
			return null;
		}

		private void DoTent(string objkey)
		{
			CampingObjectInfo objectInfo = GetObjectInfo(objkey);
			if (objectInfo != null)
			{
				ClearAllShowTrigger();
				SingletonBase<PlayerCamping>.Instance.CampingObjectTrigger(objectInfo.campingType);
			}
		}

		private void DoFire(string objkey)
		{
			CampingObjectInfo charInfo = GetCharInfo(objkey);
			if (charInfo != null)
			{
				ClearAllShowTrigger();
				SingletonBase<PlayerCamping>.Instance.CampingObjectTrigger(charInfo.campingType);
			}
		}

		private void DoConn(string objkey)
		{
			CampingObjectInfo charInfo = GetCharInfo(objkey);
			if (charInfo != null)
			{
				ClearAllShowTrigger();
				SingletonBase<PlayerCamping>.Instance.CampingObjectTrigger(charInfo.campingType);
			}
		}

		private void DoFish(string objkey)
		{
			CampingObjectInfo charInfo = GetCharInfo(objkey);
			if (charInfo != null)
			{
				ClearAllShowTrigger();
				SingletonBase<PlayerCamping>.Instance.CampingObjectTrigger(charInfo.campingType);
			}
		}
	}
}
