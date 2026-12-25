using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle.Skill
{
	public class AreaColorCtrl : MonoBehaviour
	{
		[Serializable]
		private class ColorData
		{
			public EnKind kind;

			public Color color = Color.black;
		}

		[SerializeField]
		private List<ColorData> _colors;

		[SerializeField]
		private GameObject _model;

		private Dictionary<EnKind, Color> _kindTables;

		public EnKind Kind;

		private EnKind _lastKind;

		public void SetColor(EnKind kind)
		{
			ListConvertToDictionary();
			_model.renderer.material.SetColor("_TintColor", _kindTables[kind]);
		}

		private void Update()
		{
			if (_lastKind != Kind)
			{
				SetColor(Kind);
				_lastKind = Kind;
			}
		}

		private void ListConvertToDictionary()
		{
			if (_kindTables == null)
			{
				_kindTables = new Dictionary<EnKind, Color>(EnKindComparer.CommInst);
				for (int i = 0; i < _colors.Count; i++)
				{
					_kindTables.Add(_colors[i].kind, _colors[i].color);
				}
			}
		}
	}
}
