using System.Collections.Generic;
using Game.Camping.Edit;
using MovementEffects;
using UnityEngine;

namespace Game.Camping
{
	public class CampingNPC : MonoBehaviour
	{
		public CampingNPCdata npcData = new CampingNPCdata();

		public readonly HashSet<string> allheader = new HashSet<string>(CampingDefine.alltype);

		private Dictionary<string, string> _campObjNames = new Dictionary<string, string>
		{
			{ "obj103_01", "conn" },
			{ "obj104_01", "fish" },
			{ "obj100_01", "tent" },
			{ "obj101_01", "fire" }
		};

		private Dictionary<string, List<GameObject>> _campObjects = new Dictionary<string, List<GameObject>>();

		private Transform _myTrans;

		private List<BoxCollider> _mcColliders = new List<BoxCollider>();

		public static CampingNPC Instance { get; private set; }

		private void Awake()
		{
			Instance = this;
			_myTrans = base.transform;
		}

		private void OnDestroy()
		{
			if (_myTrans.gameObject != null)
			{
				Object.Destroy(_myTrans.gameObject);
			}
		}

		public Dictionary<string, Transform> CampSetup(NPCeditSet npcset, Object npcmarker, Dictionary<string, Transform> npctrans, GameObject scnroot)
		{
			GenerateAnchorsFromData(npcset, npcmarker);
			if (npctrans.TryGetValue("player", out var value))
			{
				Allignment(npcData.player, value);
				if (npcData.player.anchor != null)
				{
					npcData.player.anchor.gameObject.SetGoActive(bActive: false);
					Object.Destroy(npcData.player.anchor.gameObject);
				}
			}
			Dictionary<string, Transform> dictionary = new Dictionary<string, Transform>();
			if (scnroot != null)
			{
				Transform[] componentsInChildren = scnroot.GetComponentsInChildren<Transform>();
				foreach (Transform transform in componentsInChildren)
				{
					if (SetupCampObject(transform.gameObject))
					{
						dictionary.Add(transform.name, transform);
					}
					else
					{
						if (transform.collider != null)
						{
							continue;
						}
						MeshRenderer[] components = transform.GetComponents<MeshRenderer>();
						if (components == null || components.Length == 0)
						{
							continue;
						}
						bool flag = true;
						foreach (MeshRenderer meshRenderer in components)
						{
							Vector3 size = meshRenderer.bounds.size;
							if (size.x > 4f || size.y > 4f || size.z > 4f)
							{
								flag = false;
								break;
							}
							for (int k = 0; k < meshRenderer.materials.Length; k++)
							{
								Material material = meshRenderer.materials[k];
								if (material.shader.renderQueue > 2500)
								{
									flag = false;
									break;
								}
							}
						}
						if (flag)
						{
							_mcColliders.Add(transform.gameObject.AddComponent<BoxCollider>());
						}
					}
				}
			}
			for (int l = 0; l < npcData.teams.Length; l++)
			{
				if (npctrans.TryGetValue("team_" + (l + 1), out value))
				{
					SetupOtherNPC(npcData.teams[l], value);
				}
				else
				{
					npcData.teams[l].anchor.gameObject.SetGoActive(bActive: false);
				}
			}
			if (npctrans.TryGetValue("trade", out value))
			{
				SetupOtherNPC(npcData.trade, value);
			}
			if (npctrans.TryGetValue("capua", out value))
			{
				SetupOtherNPC(npcData.capua, value);
			}
			return dictionary;
		}

		private void GenerateAnchorsFromData(NPCeditSet npcset, Object npcmarker)
		{
			npcData = new CampingNPCdata();
			GenerateOneAnchor(ref npcData.player, npcset.player, npcmarker, "player");
			npcData.teams = new CampingSingleNPC[8];
			for (int i = 0; i < 8; i++)
			{
				GenerateOneAnchor(ref npcData.teams[i], npcset.teamMembers[i], npcmarker, "team_" + i);
			}
		}

		private void GenerateOneAnchor(ref CampingSingleNPC npc, NPCeditData data, Object marker, string markername)
		{
			if (npc == null)
			{
				npc = new CampingSingleNPC();
			}
			npc.anchor = ((GameObject)Object.Instantiate(marker)).transform;
			npc.anchor.name = markername;
			npc.anchor.position = new Vector3(data.position.x, 0f, data.position.y);
			npc.anchor.rotation = Quaternion.AngleAxis(data.facing, Vector3.up);
			npc.pos = npc.anchor.position;
			npc.fwd = npc.anchor.forward;
			npc.anchor.parent = _myTrans;
		}

		private void SetupOtherNPC(CampingSingleNPC npc, Transform npctrans)
		{
			Allignment(npc, npctrans);
			if (npc.anchor != null)
			{
				npc.anchor.gameObject.layer = CampingDefine.LAYER_CLICKABLE;
				Renderer[] componentsInChildren = npc.anchor.GetComponentsInChildren<Renderer>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].enabled = false;
				}
			}
			Animator component = npctrans.GetComponent<Animator>();
			if (component != null)
			{
				component.SetTrigger("Rest");
				Timing.RunCoroutine(cbAdjustNPCcollider(npc, npctrans, component));
			}
		}

		private IEnumerator<float> cbAdjustNPCcollider(CampingSingleNPC npc, Transform npctrans, Animator antor)
		{
			int hash = Animator.StringToHash("Base Layer.nrm_rest");
			float maxWaitTime = 1f;
			while (!CheckAnimatorState(antor, hash, 0.1f) && maxWaitTime > 0f)
			{
				maxWaitTime -= Time.deltaTime;
				yield return Timing.WaitForOneFrame;
			}
			AdjustNPCcollider(npc, npctrans);
		}

		private void AdjustNPCcollider(CampingSingleNPC npc, Transform npctrans)
		{
			if (!(npc.anchor.collider is BoxCollider))
			{
				return;
			}
			Transform transform = npctrans.Find("hp_eff_head");
			if (transform != null)
			{
				BoxCollider boxCollider = (BoxCollider)npc.anchor.collider;
				float num = ((!(npc.anchor.localScale.y > 0f)) ? 1f : npc.anchor.localScale.y);
				float num2 = transform.position.y / num;
				if (num2 > 0f)
				{
					float num3 = Mathf.Min(num, 1f / num2);
					boxCollider.size = new Vector3(num3, num2 * 2f, num3);
				}
			}
		}

		public bool CheckAnimatorState(Animator anim, int animhash, float threshold, int stateLayer = 0)
		{
			AnimatorStateInfo currentAnimatorStateInfo = anim.GetCurrentAnimatorStateInfo(stateLayer);
			if (currentAnimatorStateInfo.nameHash == animhash)
			{
				return currentAnimatorStateInfo.normalizedTime >= threshold;
			}
			return false;
		}

		private bool SetupCampObject(GameObject campobj)
		{
			string value = string.Empty;
			if (!_campObjNames.TryGetValue(campobj.name, out value))
			{
				return false;
			}
			if (!_campObjects.TryGetValue(value, out var value2))
			{
				value2 = new List<GameObject>();
				_campObjects.Add(value, value2);
			}
			campobj.name = value + "_" + value2.Count;
			value2.Add(campobj);
			SetCollider(campobj);
			return true;
		}

		public void ClearMeshCollider()
		{
			if (_mcColliders != null)
			{
				for (int i = 0; i < _mcColliders.Count; i++)
				{
					Object.Destroy(_mcColliders[i]);
				}
				_mcColliders.Clear();
			}
		}

		private void SetCollider(GameObject npcgo)
		{
			if (npcgo.collider != null)
			{
				Object.Destroy(npcgo.collider);
			}
			npcgo.layer = CampingDefine.LAYER_CLICKABLE;
			BoxCollider boxCollider = npcgo.AddComponent<BoxCollider>();
			if (!npcgo.name.StartsWith("tent"))
			{
				boxCollider.size += new Vector3(0f, 0f, -0.5f);
				boxCollider.center += new Vector3(0f, 0f, -0.25f);
			}
		}

		private void Allignment(CampingSingleNPC dest, Transform tr)
		{
			if (!(dest.fwd == Vector3.zero))
			{
				tr.position = dest.pos;
				tr.forward = dest.fwd;
			}
		}
	}
}
