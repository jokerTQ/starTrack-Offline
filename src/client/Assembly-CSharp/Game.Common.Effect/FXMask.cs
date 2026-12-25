using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Common.Effect
{
	[ExecuteInEditMode]
	public class FXMask : MonoBehaviour
	{
		[Serializable]
		public class ActionRecordQueue
		{
			public Renderer[] renderer;
		}

		public int renderQueue = 5000;

		[SerializeField]
		public GameObject[] showObject;

		[SerializeField]
		private List<ActionRecordQueue> _actRecordQueue = new List<ActionRecordQueue>();

		private UnityEngine.Material _genedMat;

		public void ShowMask()
		{
			ChangeActionRecordQueueSize();
			ReadRecordQueueToAction();
			ChangeObjectRecordQueue();
		}

		public void HideMask()
		{
			OnDisable();
		}

		public void SetColor(Color color)
		{
			base.renderer.sharedMaterial.SetColor("_Color", color);
		}

		private void Start()
		{
			InitPlaneMask();
		}

		private void OnDisable()
		{
			if (_actRecordQueue != null)
			{
				for (int i = 0; i < _actRecordQueue.Count; i++)
				{
					ReturnObjectRecordQueue(_actRecordQueue[i]);
				}
			}
		}

		private void ChangeActionRecordQueueSize()
		{
			if (_actRecordQueue.Count > showObject.Length)
			{
				int num = _actRecordQueue.Count - showObject.Length;
				for (int i = 0; i < num; i++)
				{
					int index = _actRecordQueue.Count - 1;
					ReturnObjectRecordQueue(_actRecordQueue[index]);
					_actRecordQueue.RemoveAt(index);
				}
			}
			else if (_actRecordQueue.Count < showObject.Length)
			{
				int num = showObject.Length - _actRecordQueue.Count;
				for (int j = 0; j < num; j++)
				{
					ActionRecordQueue item = new ActionRecordQueue();
					_actRecordQueue.Add(item);
				}
			}
		}

		private void ReadRecordQueueToAction()
		{
			for (int i = 0; i < showObject.Length; i++)
			{
				ActionRecordQueue actionRecordQueue = _actRecordQueue[i];
				ReturnObjectRecordQueue(actionRecordQueue);
				if (showObject[i] != null)
				{
					actionRecordQueue.renderer = showObject[i].GetComponentsInChildren<Renderer>(includeInactive: true);
				}
				else
				{
					actionRecordQueue.renderer = null;
				}
			}
		}

		private void ChangeObjectRecordQueue()
		{
			for (int i = 0; i < showObject.Length; i++)
			{
				Renderer[] array = _actRecordQueue[i].renderer;
				if (array != null)
				{
					for (int j = 0; j < array.Length; j++)
					{
						array[j].material.renderQueue += renderQueue + 1;
					}
				}
			}
		}

		private void ReturnObjectRecordQueue(ActionRecordQueue ATQType)
		{
			if (ATQType.renderer == null)
			{
				return;
			}
			for (int i = 0; i < ATQType.renderer.Length; i++)
			{
				if (ATQType.renderer[i] != null)
				{
					ATQType.renderer[i].sharedMaterial.renderQueue = -1;
				}
			}
		}

		private void InitPlaneMask()
		{
			if (base.gameObject.GetComponent<MeshFilter>() == null)
			{
				base.gameObject.AddComponent<MeshFilter>();
			}
			if (base.gameObject.GetComponent<MeshFilter>().sharedMesh == null)
			{
				Vector3[] vertices = new Vector3[4]
				{
					new Vector3(-1f, 0f, 1f),
					new Vector3(1f, 0f, 1f),
					new Vector3(-1f, 0f, -1f),
					new Vector3(1f, 0f, -1f)
				};
				Vector2[] uv = new Vector2[4]
				{
					new Vector2(0f, 1f),
					new Vector2(1f, 1f),
					new Vector2(0f, 0f),
					new Vector2(1f, 0f)
				};
				int[] triangles = new int[6] { 0, 1, 2, 2, 1, 3 };
				Mesh mesh = new Mesh();
				mesh.name = "PlaneMask";
				mesh.vertices = vertices;
				mesh.uv = uv;
				mesh.triangles = triangles;
				base.gameObject.GetComponent<MeshFilter>().mesh = mesh;
			}
			if (base.gameObject.GetComponent<MeshRenderer>() == null)
			{
				base.gameObject.AddComponent<MeshRenderer>();
			}
			_genedMat = new UnityEngine.Material(Shader.Find("Special/Limit"));
			_genedMat.renderQueue = renderQueue;
			UnityEngine.Material sharedMaterial = base.gameObject.GetComponent<MeshRenderer>().sharedMaterial;
			Color color = new Color(0f, 0f, 0f, 1f);
			if (sharedMaterial != null)
			{
				color = sharedMaterial.GetColor("_Color");
			}
			base.gameObject.GetComponent<MeshRenderer>().sharedMaterial = _genedMat;
			SetColor(color);
		}

		private void OnDestroy()
		{
			if ((bool)base.renderer && (bool)base.renderer.sharedMaterial)
			{
				UnityEngine.Object.DestroyImmediate(base.renderer.sharedMaterial);
				base.renderer.sharedMaterial = null;
			}
			if (_genedMat != null)
			{
				UnityEngine.Object.DestroyImmediate(_genedMat);
				_genedMat = null;
			}
			MeshFilter component = base.gameObject.GetComponent<MeshFilter>();
			if ((bool)component && (bool)component.mesh)
			{
				UnityEngine.Object.Destroy(component.mesh);
			}
		}
	}
}
