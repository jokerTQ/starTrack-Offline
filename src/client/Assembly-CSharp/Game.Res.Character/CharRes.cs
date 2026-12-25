using System.Collections.Generic;
using Game.Core.Extension;
using UnityEngine;

namespace Game.Res.Character
{
	public class CharRes : MonoBehaviour
	{
		private Dictionary<CharPartType, GameObject> _parts;

		public CharHardpointCtrl HardpointCtrl { get; private set; }

		public bool Contains(CharPartType partType)
		{
			return _parts.ContainsKey(partType);
		}

		public GameObject GetPart(CharPartType partType)
		{
			return _parts[partType];
		}

		public IEnumerable<KeyValuePair<CharPartType, T>> IteratePartComponents<T>() where T : Component
		{
			using (Dictionary<CharPartType, GameObject>.Enumerator tEnu = _parts.GetEnumerator())
			{
				while (tEnu.MoveNext())
				{
					T comp = tEnu.Current.Value.GetComponent<T>();
					if (comp != null)
					{
						yield return new KeyValuePair<CharPartType, T>(tEnu.Current.Key, comp);
					}
				}
			}
		}

		public CharMaterialCtrl GetMaterialCtrl(CharPartType partType)
		{
			GameObject gameObject = _parts[partType];
			return (!(gameObject != null)) ? null : gameObject.GetComponent<CharMaterialCtrl>();
		}

		public IEnumerable<KeyValuePair<CharPartType, CharMaterialCtrl>> IterateMaterialCtrls()
		{
			return IteratePartComponents<CharMaterialCtrl>();
		}

		private void Awake()
		{
			HardpointCtrl = base.gameObject.GetOrAddComponent<CharHardpointCtrl>();
			_parts = new Dictionary<CharPartType, GameObject>(CharPartTypeComparer.CommInst);
			CharPartConf[] componentsInChildren = GetComponentsInChildren<CharPartConf>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				CharPartType partType = componentsInChildren[i].PartType;
				GameObject gameObject = componentsInChildren[i].gameObject;
				gameObject.GetOrAddComponent<CharMaterialCtrl>();
				_parts[partType] = gameObject;
			}
		}

		private void OnDestroy()
		{
			_parts.Clear();
			_parts = null;
		}
	}
}
