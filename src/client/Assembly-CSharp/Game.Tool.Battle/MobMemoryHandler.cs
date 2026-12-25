using System.Collections.Generic;
using Game.Core.Res;
using Game.Design;
using Game.Res;
using MovementEffects;
using UnityEngine;

namespace Game.Tool.Battle
{
	public class MobMemoryHandler : MonoBehaviour
	{
		private const string PLAYER_PREF_KEY = "MobMemoryColorTag";

		[SerializeField]
		private float _waitUnload = 2f;

		[SerializeField]
		private ColorTagHandler _tagHandler;

		private ResAgent _resAgent;

		private string _inputStr = string.Empty;

		private R_DesignRoleForm RoleFrom => RTDesignUtil.RoleForm;

		private bool IsExecuting { get; set; }

		private List<int> Ids { get; set; }

		private List<ResMemoryInfo> Infos { get; set; }

		private void Start()
		{
			EditorEventer.AddNotExistListener(2, delegate(EditorEvent e)
			{
				OnGetResMemory((EditorSendMemoryEvent)e);
			});
			Infos = new List<ResMemoryInfo>();
			_tagHandler = ColorTagHandler.GetByPlayerPref("MobMemoryColorTag");
		}

		private void OnDisable()
		{
			ColorTagHandler.SetPlayerPref(_tagHandler, "MobMemoryColorTag");
			EditorEventer.ClearListeners();
		}

		private void OnGUI()
		{
			GUI.enabled = !IsExecuting;
			_inputStr = GUI.TextField(new Rect(50f, 50f, 300f, 100f), _inputStr);
			GUI.enabled = !IsExecuting && _inputStr != string.Empty;
			if (GUI.Button(new Rect(50f, 180f, 100f, 50f), "Clear"))
			{
				_inputStr = string.Empty;
			}
			if (GUI.Button(new Rect(250f, 180f, 100f, 50f), "Load"))
			{
				StartLoad(ParseInput(_inputStr));
			}
			GUI.enabled = true;
			float totalInfos = GetTotalInfos();
			GUI.color = _tagHandler.GetColor(totalInfos);
			GUI.Label(new Rect(400f, 50f, 200f, 200f), $"Total Expected {totalInfos:0.00} MB");
			GUI.color = Color.white;
		}

		private void StartLoad(List<int> ids)
		{
			if (ids.Count != 0 && !IsExecuting)
			{
				IsExecuting = true;
				Ids = ids;
				Infos.Clear();
				PopToLoad();
			}
		}

		private void PopToLoad()
		{
			int index = 0;
			int id = Ids[index];
			Ids.RemoveAt(index);
			Load(id);
		}

		private void Load(int id)
		{
			float profiler = GetTotalAllocatedMemory();
			_resAgent = new GameObject(id.ToString()).AddComponent<ResAgent>();
			_resAgent.CallBack = delegate
			{
				float num = GetTotalAllocatedMemory() - profiler;
				num /= 1048576f;
				EditorEventer.Dispatch(new EditorGetMemoryEvent(id, num, _resAgent));
			};
			BattleMobMemoryUtil.OrderMobs(_resAgent, id);
			_resAgent.ExecuteAllCmd(0f);
		}

		private void OnGetResMemory(EditorSendMemoryEvent e)
		{
			Infos.Add(e.Info);
			Timing.RunCoroutine(UnLoad());
		}

		private IEnumerator<float> UnLoad()
		{
			Object.Destroy(_resAgent.gameObject);
			_resAgent = null;
			yield return Timing.WaitForSeconds(_waitUnload);
			BR.GResMgr.UnloadUnusedResources(new ResManager.ResUnloadSetting
			{
				gcEnabled = true
			});
			yield return Timing.WaitForSeconds(_waitUnload);
			if (Ids.Count > 0)
			{
				PopToLoad();
			}
			else
			{
				EndLoad();
			}
		}

		private void EndLoad()
		{
			IsExecuting = false;
		}

		private float GetTotalAllocatedMemory()
		{
			return Profiler.GetTotalAllocatedMemory();
		}

		private List<int> ParseInput(string input)
		{
			List<int> list = new List<int>();
			string[] array = input.Split('\t', ' ', ',');
			int result = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out result) && RoleFrom.HasRow(result) && !list.Contains(result))
				{
					list.Add(result);
				}
			}
			return list;
		}

		private float GetTotalInfos()
		{
			float num = 0f;
			for (int i = 0; i < Infos.Count; i++)
			{
				num += Infos[i].Profiler;
			}
			return num;
		}
	}
}
