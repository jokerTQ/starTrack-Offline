using System;
using System.Collections.Generic;
using Game.Res.Common;
using UnityEngine;

namespace Game.Battle.Skill.Cinematic.Util
{
	public static class BscUtil
	{
		public static float FrameToTime(int frame)
		{
			return (float)frame * (1f / 30f);
		}

		public static int TimeToFrame(float t)
		{
			return Mathf.RoundToInt(t * 30f);
		}

		public static Vector3 SphericalToCartesian(float radius, float polar, float elevation)
		{
			polar = (180f - polar % 360f) / 180f * (float)Math.PI;
			elevation = (180f - elevation % 360f) / 180f * (float)Math.PI;
			float num = radius * Mathf.Cos(elevation);
			float x = num * Mathf.Cos(polar);
			float y = radius * Mathf.Sin(elevation);
			float z = num * Mathf.Sin(polar);
			return new Vector3(x, y, z);
		}

		public static AnimationCurve CopyAnimationCurve(AnimationCurve curve)
		{
			Keyframe[] array = new Keyframe[curve.keys.Length];
			for (int i = 0; i < array.Length; i++)
			{
				Keyframe keyframe = curve.keys[i];
				ref Keyframe reference = ref array[i];
				reference = new Keyframe(keyframe.time, keyframe.value, keyframe.inTangent, keyframe.outTangent);
			}
			return new AnimationCurve(array);
		}

		public static bool TryGetTransform(object obj, out Transform tran)
		{
			bool result = true;
			if (obj is GameObject)
			{
				tran = ((GameObject)obj).transform;
			}
			else if (obj is Component)
			{
				tran = ((Component)obj).gameObject.transform;
			}
			else
			{
				tran = null;
				result = false;
			}
			return result;
		}

		public static bool TryGetTransform(object obj, string hpName, out Transform tran)
		{
			if (!TryGetTransform(obj, out tran))
			{
				return false;
			}
			if (!string.IsNullOrEmpty(hpName))
			{
				Hardpoint hardpoint = TryGetHardpoint(obj, hpName);
				if (hardpoint != null)
				{
					tran = hardpoint.Hp;
				}
			}
			return true;
		}

		public static bool TryGetPosition(object obj, out Vector3 pos)
		{
			bool result = true;
			if (obj is GameObject && obj as GameObject != null)
			{
				pos = ((GameObject)obj).transform.position;
			}
			else if (obj is Component && obj as Component != null)
			{
				pos = ((Component)obj).gameObject.transform.position;
			}
			else if (obj is Vector3)
			{
				pos = (Vector3)obj;
			}
			else
			{
				pos = Vector3.zero;
				result = false;
			}
			return result;
		}

		public static bool TryGetPosition(object obj, string hpName, out Vector3 pos)
		{
			if (!TryGetPosition(obj, out pos))
			{
				return false;
			}
			if (!string.IsNullOrEmpty(hpName))
			{
				Hardpoint hardpoint = TryGetHardpoint(obj, hpName);
				if (hardpoint != null)
				{
					pos = hardpoint.Hp.position;
				}
			}
			return true;
		}

		public static bool TryGetRotation(object obj, out Vector3 rot)
		{
			bool result = true;
			if (obj is GameObject)
			{
				rot = ((GameObject)obj).transform.eulerAngles;
			}
			else if (obj is Component)
			{
				rot = ((Component)obj).gameObject.transform.eulerAngles;
			}
			else if (obj is Vector3)
			{
				rot = (Vector3)obj;
			}
			else
			{
				rot = Vector3.zero;
				result = false;
			}
			return result;
		}

		public static bool TryGetRotation(object obj, string hpName, out Vector3 rot)
		{
			if (!TryGetRotation(obj, out rot))
			{
				return false;
			}
			if (!string.IsNullOrEmpty(hpName))
			{
				Hardpoint hardpoint = TryGetHardpoint(obj, hpName);
				if (hardpoint != null)
				{
					rot = hardpoint.Hp.eulerAngles;
				}
			}
			return true;
		}

		public static Component TryGetComponent(object obj, Type type)
		{
			GameObject gameObject = TryGetGameObject(obj);
			return (!(gameObject != null)) ? null : gameObject.GetComponent(type);
		}

		public static T TryGetComponent<T>(object obj) where T : Component
		{
			GameObject gameObject = TryGetGameObject(obj);
			return (!(gameObject != null)) ? ((T)null) : gameObject.GetComponent<T>();
		}

		public static void TryGetRootComponentsInChildren<T>(object obj, List<T> components) where T : Component
		{
			GameObject gameObject = TryGetGameObject(obj);
			if (gameObject == null)
			{
				return;
			}
			T component = gameObject.GetComponent<T>();
			if (component != null)
			{
				components.Add(component);
				return;
			}
			for (int i = 0; i < gameObject.transform.childCount; i++)
			{
				Transform child = gameObject.transform.GetChild(i);
				TryGetRootComponentsInChildren(child.gameObject, components);
			}
		}

		public static Hardpoint TryGetHardpoint(object obj, string hpName)
		{
			Hardpoint result = null;
			if (obj != null)
			{
				HardpointCtrlBase hardpointCtrlBase = TryGetComponent<HardpointCtrlBase>(obj);
				if (hardpointCtrlBase != null && hardpointCtrlBase.HasHp(hpName))
				{
					result = hardpointCtrlBase.GetHp(hpName);
				}
			}
			return result;
		}

		public static List<string> TryGetHardpointNames(object obj)
		{
			List<string> list = new List<string>();
			if (obj != null)
			{
				HardpointConfBase hardpointConfBase = TryGetComponent<HardpointConfBase>(obj);
				if (hardpointConfBase != null)
				{
					using (Dictionary<string, Hardpoint>.Enumerator enumerator = hardpointConfBase.IEnuHps())
					{
						while (enumerator.MoveNext())
						{
							list.Add(enumerator.Current.Key);
						}
					}
				}
			}
			return list;
		}

		public static GameObject TryGetGameObject(object obj)
		{
			if (obj is GameObject)
			{
				return (GameObject)obj;
			}
			if (obj is Component)
			{
				Component component = (Component)obj;
				return (!(component != null)) ? null : component.gameObject;
			}
			return null;
		}

		public static void TryActiveGameObject(object obj, bool active)
		{
			GameObject gameObject = TryGetGameObject(obj);
			if (gameObject != null)
			{
				gameObject.SetGoActive(active);
			}
		}

		public static GameObject TryCloneGameObject(object obj)
		{
			GameObject gameObject = TryGetGameObject(obj);
			return (!(gameObject != null)) ? null : ((GameObject)UnityEngine.Object.Instantiate(gameObject));
		}

		public static void TryDestroyGameObject(object obj)
		{
			if (obj != null)
			{
				GameObject gameObject = TryGetGameObject(obj);
				if (gameObject != null)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
		}
	}
}
