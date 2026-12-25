using System.Collections.Generic;
using UnityEngine;

namespace Game.Common.Effect.ImageEffects
{
	public class FXTransparentObscuredObject : MonoBehaviour
	{
		private sealed class hitToObject
		{
			public GameObject obj;

			public bool hitTo;

			private UnityEngine.Material _material;

			private UnityEngine.Material _hitMaterial;

			private Color _color;

			private Color _hitToColor;

			private float _alphaStart;

			private float _alphaEnd;

			public hitToObject(GameObject obj, Shader shader)
			{
				this.obj = obj;
				hitTo = true;
				if (this.obj.renderer.material.HasProperty("_Color"))
				{
					_color = this.obj.renderer.material.GetColor("_Color");
					_hitToColor = _color;
					_alphaStart = _hitToColor.a;
					_alphaEnd = _hitToColor.a / 2f;
					ChangeMaterial(shader);
				}
				else
				{
					_hitToColor = new Color(0.8f, 0.8f, 0.8f, 0.8f);
					_alphaStart = _hitToColor.a;
					_alphaEnd = _hitToColor.a / 2f;
					ChangeMaterial(shader);
				}
			}

			public void ChangeMaterial(Shader shader)
			{
				_material = obj.renderer.material;
				_hitMaterial = new UnityEngine.Material(shader);
				_hitMaterial.SetTexture("_MainTex", _material.GetTexture("_MainTex"));
				_hitMaterial.color = _hitToColor;
				obj.renderer.material = _hitMaterial;
			}

			public void ReturnMaterial()
			{
				obj.renderer.material = _material;
				if (obj.renderer.material.HasProperty("_Color"))
				{
					obj.renderer.material.SetColor("_Color", _color);
				}
			}

			public bool UpdateStatus(float rate)
			{
				if (_alphaEnd < _hitToColor.a && hitTo)
				{
					_hitToColor.a -= rate;
					_hitMaterial.color = _hitToColor;
				}
				else if (_alphaStart > _hitToColor.a && !hitTo)
				{
					_hitToColor.a += rate;
					_hitMaterial.color = _hitToColor;
					if (_alphaStart <= _hitToColor.a)
					{
						ReturnMaterial();
						return true;
					}
				}
				hitTo = false;
				return false;
			}
		}

		public List<GameObject> directionObjects = new List<GameObject>();

		public float graduallyRate = 0.03f;

		private List<hitToObject> _hitToObject = new List<hitToObject>();

		private Shader _hitToShader;

		[SerializeField]
		private Shader _specialShaderSelect;

		[SerializeField]
		private List<Shader> _specialShaderChecking;

		public void SetAddGameObject(GameObject obj)
		{
			directionObjects.Add(obj);
		}

		public void SetGameObjects(List<GameObject> objs)
		{
			directionObjects = objs;
		}

		public void ReleaseObject(GameObject obj)
		{
			for (int i = 0; i < directionObjects.Count; i++)
			{
				if (directionObjects[i] == obj)
				{
					directionObjects.RemoveAt(i);
					break;
				}
			}
		}

		public void ReleaseObjects()
		{
			directionObjects = new List<GameObject>();
		}

		private bool NeedSpecialShader(GameObject obj)
		{
			for (int i = 0; i < _specialShaderChecking.Count; i++)
			{
				if (!(_specialShaderChecking[i] == null) && !(obj.renderer == null) && !obj.renderer.material && obj.renderer.material.shader.name == _specialShaderChecking[i].name)
				{
					return true;
				}
			}
			return false;
		}

		private void Start()
		{
			_hitToShader = Shader.Find("Transparent/Diffuse");
		}

		private void Update()
		{
			for (int i = 0; i < _hitToObject.Count; i++)
			{
				if (_hitToObject[i].UpdateStatus(graduallyRate))
				{
					_hitToObject.RemoveAt(i);
				}
			}
		}

		private void LateUpdate()
		{
			if (!(base.gameObject != null))
			{
				return;
			}
			for (int i = 0; i < directionObjects.Count; i++)
			{
				RaycastHit[] array = Physics.RaycastAll(directionObjects[i].transform.position, base.gameObject.transform.position - directionObjects[i].transform.position);
				for (int j = 0; j < array.Length; j++)
				{
					bool flag = false;
					for (int k = 0; k < _hitToObject.Count; k++)
					{
						if (_hitToObject[k].obj == array[j].transform.gameObject)
						{
							_hitToObject[k].hitTo = true;
							flag = true;
						}
					}
					if (flag)
					{
						continue;
					}
					GameObject gameObject = array[j].transform.gameObject;
					if (NeedSpecialShader(gameObject))
					{
						if (gameObject.renderer == null)
						{
							return;
						}
						hitToObject item = new hitToObject(gameObject, _specialShaderSelect);
						_hitToObject.Add(item);
					}
					else
					{
						if (gameObject.renderer == null)
						{
							return;
						}
						hitToObject item2 = new hitToObject(gameObject, _hitToShader);
						_hitToObject.Add(item2);
					}
				}
			}
		}
	}
}
