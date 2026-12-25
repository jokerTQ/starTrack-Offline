using Game.Core.Common;
using Game.Design;
using Game.Player.Battle;
using UnityEngine;

namespace Game.Gui.Component.Battle.Common
{
	public class UIFxCtrl : MonoBehaviour
	{
		[SerializeField]
		private bool _flag = true;

		[SerializeField]
		private GameObject _snow;

		[SerializeField]
		private GameObject _sakura;

		[SerializeField]
		private GameObject _balloon;

		[SerializeField]
		private GameObject _ribbon;

		[SerializeField]
		private GameObject _rain;

		[SerializeField]
		private GameObject _bat;

		[SerializeField]
		private GameObject _micey;

		private GameObject _activeObj;

		private void Awake()
		{
		}

		private void OnEnable()
		{
			InitFestival();
			_flag = true;
		}

		private void Update()
		{
			if (_flag)
			{
				string ground = RTDesignUtil.BattleSceneForm.GetGround(SingletonBase<PlayerBattle>.Instance.BattleSceneID);
				ground = ground.Split('/')[0];
				bool bActive = RTDesignUtil.SystemSwitcherForm.IsFestivalScene(ground);
				_activeObj.SetGoActive(bActive);
				_flag = false;
			}
		}

		private void InitFestival()
		{
			if (RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("Festival"))
			{
				switch (RTDesignUtil.SystemSwitcherForm.GetRow(49).Params[0].ToString())
				{
				case "0":
					break;
				case "1":
					_activeObj = _snow;
					break;
				case "2":
					break;
				case "3":
					_activeObj = _sakura;
					break;
				case "4":
					_activeObj = _rain;
					break;
				case "5":
					break;
				case "6":
					break;
				case "7":
					_activeObj = _bat;
					break;
				case "8":
					_activeObj = _balloon;
					break;
				case "51":
					_activeObj = _snow;
					break;
				case "52":
					_activeObj = _ribbon;
					break;
				case "53":
					_activeObj = _rain;
					break;
				case "54":
					_activeObj = _bat;
					break;
				case "55":
					_activeObj = _micey;
					break;
				case "56":
					_activeObj = _balloon;
					break;
				case "57":
					_activeObj = _sakura;
					break;
				}
			}
		}
	}
}
