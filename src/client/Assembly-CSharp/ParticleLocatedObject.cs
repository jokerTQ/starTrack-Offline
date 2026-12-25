using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class ParticleLocatedObject : MonoBehaviour
{
	public enum RotationMode
	{
		None,
		AngleAxis,
		AlignVelocity
	}

	[SerializeField]
	private GameObject prefab;

	[SerializeField]
	private RotationMode rotationMode;

	[SerializeField]
	private Vector3 rotation;

	private ParticleSystem thisParticleSystem;

	private int m_MaxParticles = -1;

	private GameObject m_Prefab;

	private GameObject m_DummyParent;

	private Dictionary<uint, GameObject> m_MappedObject = new Dictionary<uint, GameObject>();

	private ParticleSystem.Particle[] m_Particles;

	private List<GameObject> m_RecycleBin = new List<GameObject>();

	private void LateUpdate()
	{
		SetupParticleSystem();
		if (!thisParticleSystem)
		{
			return;
		}
		int particles = thisParticleSystem.GetParticles(m_Particles);
		if (m_DummyParent != null)
		{
			m_DummyParent.transform.position = base.transform.position;
			m_DummyParent.transform.rotation = base.transform.rotation;
			m_DummyParent.transform.localScale = base.transform.lossyScale;
		}
		bool worldSpace = thisParticleSystem.simulationSpace == ParticleSystemSimulationSpace.World;
		for (int i = 0; i < particles; i++)
		{
			GameObject gameObject = null;
			if (m_MappedObject.ContainsKey(m_Particles[i].randomSeed))
			{
				gameObject = m_MappedObject[m_Particles[i].randomSeed];
			}
			else
			{
				gameObject = CreateObject();
				m_MappedObject.Add(m_Particles[i].randomSeed, gameObject);
			}
			SetParticle(m_Particles[i], gameObject, worldSpace);
		}
	}

	private void SetParticle(ParticleSystem.Particle particle, GameObject obj, bool worldSpace)
	{
		if (particle.lifetime < Mathf.Max(Time.deltaTime * 2f, 0.05f))
		{
			ClearTrail(obj);
			AddToRecycleBin(obj, particle.randomSeed);
			return;
		}
		if (!obj.activeSelf)
		{
			obj.SetActive(value: true);
		}
		if (worldSpace)
		{
			obj.transform.position = particle.position;
		}
		else
		{
			obj.transform.position = base.transform.TransformPoint(particle.position);
		}
		if (rotationMode == RotationMode.AlignVelocity)
		{
			if (particle.velocity != Vector3.zero)
			{
				Quaternion quaternion = Quaternion.LookRotation(particle.velocity) * Quaternion.AngleAxis(particle.rotation, Vector3.forward) * Quaternion.Euler(rotation);
				SetRotation(obj.transform, worldSpace, quaternion);
			}
		}
		else if (rotationMode == RotationMode.AngleAxis)
		{
			Quaternion quaternion2 = Quaternion.AngleAxis(particle.rotation, particle.axisOfRotation) * Quaternion.Euler(rotation);
			SetRotation(obj.transform, worldSpace, quaternion2);
		}
		else
		{
			SetRotation(obj.transform, worldSpace, Quaternion.Euler(rotation));
		}
	}

	private void SetRotation(Transform trans, bool worldSpace, Quaternion rotation)
	{
		if (worldSpace)
		{
			trans.rotation = rotation;
		}
		else
		{
			trans.localRotation = rotation;
		}
	}

	private void Awake()
	{
		ClearObjects(immediately: true);
	}

	private void OnDisable()
	{
		ClearObjects(!Application.isPlaying);
	}

	private void OnDestroy()
	{
		ClearObjects(immediately: true);
	}

	private void AddToRecycleBin(GameObject go, uint randomSeed)
	{
		EnabledParticles(go, val: false);
		EnabledMeshRenderer(go, val: false);
		go.transform.SetParent(null, worldPositionStays: true);
		m_MappedObject.Remove(randomSeed);
		m_RecycleBin.Add(go);
	}

	private GameObject GetObjectFromRecycleBin()
	{
		GameObject gameObject = m_RecycleBin.Find(delegate(GameObject go)
		{
			if (go == null)
			{
				return false;
			}
			ParticleSystem[] componentsInChildren = go.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].particleCount > 0)
				{
					return false;
				}
			}
			return true;
		});
		if (gameObject != null)
		{
			m_RecycleBin.Remove(gameObject);
			return gameObject;
		}
		return null;
	}

	private void ForeachDictionary<T, U>(Dictionary<T, U> dict, Action<KeyValuePair<T, U>> kvpAction)
	{
		foreach (KeyValuePair<T, U> item in dict)
		{
			kvpAction(item);
		}
	}

	private void ClearObjects(bool immediately)
	{
		if (immediately)
		{
			ForeachDictionary(m_MappedObject, delegate(KeyValuePair<uint, GameObject> kvp)
			{
				UnityEngine.Object.DestroyImmediate(kvp.Value);
			});
			m_RecycleBin.ForEach(delegate(GameObject o)
			{
				UnityEngine.Object.DestroyImmediate(o);
			});
		}
		else
		{
			ForeachDictionary(m_MappedObject, delegate(KeyValuePair<uint, GameObject> kvp)
			{
				PrettyDestroyObject(kvp.Value);
			});
			m_RecycleBin.ForEach(delegate(GameObject o)
			{
				PrettyDestroyObject(o);
			});
		}
		m_MappedObject.Clear();
		m_RecycleBin.Clear();
		m_MaxParticles = -1;
		m_Particles = null;
		UnityEngine.Object.DestroyImmediate(m_DummyParent);
	}

	private void PrettyDestroyObject(GameObject go)
	{
		if (go == null)
		{
			return;
		}
		Transform[] componentsInChildren = go.GetComponentsInChildren<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!(componentsInChildren[i] == null))
			{
				componentsInChildren[i].SetParent(null, worldPositionStays: true);
				ParticleSystem component = componentsInChildren[i].GetComponent<ParticleSystem>();
				if (component == null)
				{
					UnityEngine.Object.DestroyImmediate(componentsInChildren[i].gameObject);
					continue;
				}
				component.enableEmission = false;
				UnityEngine.Object.Destroy(componentsInChildren[i].gameObject, component.startLifetime);
			}
		}
	}

	private bool ActiveTemporary(GameObject go)
	{
		bool activeSelf = go.activeSelf;
		if (!base.active)
		{
			go.SetActive(value: true);
		}
		return activeSelf;
	}

	private void ReleaseActiveTemporary(bool originState, GameObject go)
	{
		if (originState != go.activeSelf)
		{
			go.SetActive(originState);
		}
	}

	private void EnabledParticles(GameObject go, bool val)
	{
		go.transform.SetParent(null, worldPositionStays: true);
		SetHideFlags(go);
		bool originState = ActiveTemporary(go);
		Transform[] componentsInChildren = go.GetComponentsInChildren<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			ParticleSystem component = componentsInChildren[i].GetComponent<ParticleSystem>();
			if (component != null)
			{
				component.enableEmission = val;
			}
		}
		ReleaseActiveTemporary(originState, go);
	}

	private void EnabledMeshRenderer(GameObject go, bool val)
	{
		go.transform.SetParent(null, worldPositionStays: true);
		SetHideFlags(go);
		bool originState = ActiveTemporary(go);
		Transform[] componentsInChildren = go.GetComponentsInChildren<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			MeshRenderer component = componentsInChildren[i].GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.enabled = val;
			}
		}
		ReleaseActiveTemporary(originState, go);
	}

	private void SetupParticleSystem()
	{
		if (!thisParticleSystem)
		{
			thisParticleSystem = GetComponent<ParticleSystem>();
		}
		if ((bool)thisParticleSystem)
		{
			if (m_MaxParticles != thisParticleSystem.maxParticles)
			{
				m_MaxParticles = thisParticleSystem.maxParticles;
				m_Particles = new ParticleSystem.Particle[m_MaxParticles];
			}
			if (m_DummyParent == null)
			{
				m_DummyParent = new GameObject("ParticleLocatedObjectDummyParent");
				SetHideFlags(m_DummyParent);
			}
			if (m_Prefab != prefab)
			{
				m_Prefab = prefab;
				ClearObjects(immediately: true);
			}
		}
	}

	private GameObject CreateObject()
	{
		if (m_Prefab == null)
		{
			return null;
		}
		GameObject gameObject = GetObjectFromRecycleBin();
		if (gameObject == null)
		{
			gameObject = (GameObject)UnityEngine.Object.Instantiate(prefab);
		}
		else
		{
			EnabledParticles(gameObject, val: true);
			EnabledMeshRenderer(gameObject, val: true);
		}
		if (gameObject.activeSelf)
		{
			gameObject.SetActive(value: false);
		}
		gameObject.transform.SetParent(m_DummyParent.transform);
		return gameObject;
	}

	private void ClearTrail(GameObject go)
	{
		bool originState = ActiveTemporary(go);
		TrailRenderer[] componentsInChildren = go.GetComponentsInChildren<TrailRenderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].Reset(this);
		}
		ReleaseActiveTemporary(originState, go);
	}

	private void SetHideFlags(GameObject go)
	{
		bool originState = ActiveTemporary(go);
		Transform[] componentsInChildren = go.GetComponentsInChildren<Transform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.hideFlags = (Application.isPlaying ? HideFlags.HideInHierarchy : HideFlags.HideAndDontSave);
		}
		ReleaseActiveTemporary(originState, go);
	}
}
