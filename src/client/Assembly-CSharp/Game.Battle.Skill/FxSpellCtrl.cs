using System;
using System.Collections.Generic;
using Game.Common;
using Game.Player.Common;
using UnityEngine;

namespace Game.Battle.Skill
{
	public class FxSpellCtrl : MonoBehaviour
	{
		[Serializable]
		private class SpellData
		{
			public ElementType _element = ElementType.Earth;

			[SerializeField]
			private GameObject _smallSize;

			[SerializeField]
			private GameObject _mediumSize;

			[SerializeField]
			private GameObject _largeSize;

			public GameObject GetSpellObject(BodyType type)
			{
				switch (type)
				{
				case BodyType.Small:
					return _smallSize;
				case BodyType.Medium:
					return _mediumSize;
				case BodyType.Large:
					return _largeSize;
				default:
					return null;
				}
			}
		}

		[SerializeField]
		private List<SpellData> _spells = new List<SpellData>();

		private Dictionary<ElementType, SpellData> _elementDic;

		public ObjectFollow GetSpellFx(ElementType element, BodyType type)
		{
			ListConvertToDictionary();
			SpellData value = null;
			if (!_elementDic.TryGetValue(element, out value))
			{
				return null;
			}
			GameObject spellObject = value.GetSpellObject(type);
			if (!spellObject)
			{
				return null;
			}
			spellObject = (GameObject)UnityEngine.Object.Instantiate(spellObject);
			spellObject.transform.parent = base.transform.parent;
			spellObject.SetGoActive(bActive: true);
			return spellObject.GetComponent<ObjectFollow>();
		}

		private void ListConvertToDictionary()
		{
			if (_elementDic == null)
			{
				_elementDic = new Dictionary<ElementType, SpellData>(ElementTypeComparer.CommInst);
				for (int i = 0; i < _spells.Count; i++)
				{
					_elementDic.Add(_spells[i]._element, _spells[i]);
				}
			}
		}
	}
}
