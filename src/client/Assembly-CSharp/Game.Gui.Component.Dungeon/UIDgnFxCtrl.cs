using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Dungeon;
using UnityEngine;

namespace Game.Gui.Component.Dungeon
{
	public class UIDgnFxCtrl : MonoBehaviour
	{
		[SerializeField]
		private GameObject _activeObj;

		[SerializeField]
		private List<int> _sectionIds = new List<int>();

		[SerializeField]
		private bool _flag = true;

		private void Awake()
		{
			base.enabled = _activeObj;
		}

		private void Start()
		{
		}

		private void OnEnable()
		{
			_flag = true;
		}

		private void Update()
		{
			if (!_flag)
			{
				return;
			}
			for (int i = 0; i < _sectionIds.Count; i++)
			{
				if (_sectionIds[i] == SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo.SectionId)
				{
					SetActiveObj(value: true);
					return;
				}
			}
			SetActiveObj(value: false);
		}

		private void SetActiveObj(bool value)
		{
			_activeObj.SetActive(value);
			_flag = false;
		}
	}
}
