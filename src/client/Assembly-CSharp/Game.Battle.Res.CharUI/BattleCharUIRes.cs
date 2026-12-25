using Game.Core.Extension;
using Game.Utility;
using UnityEngine;

namespace Game.Battle.Res.CharUI
{
	public class BattleCharUIRes : MonoBehaviour
	{
		[SerializeField]
		private GameObject _cutIn;

		[SerializeField]
		private GameObject _sbreak;

		private bool _mbManualDestroy;

		public GameObject CutIn
		{
			get
			{
				return _cutIn;
			}
			protected set
			{
				_cutIn = value;
			}
		}

		public GameObject SBreak
		{
			get
			{
				return _sbreak;
			}
			protected set
			{
				_sbreak = value;
			}
		}

		public void ResInit(GameObject cutIn, GameObject sbreak, bool bManualDel)
		{
			base.transform.AddChild(cutIn.transform);
			base.transform.AddChild(sbreak.transform);
			_mbManualDestroy = bManualDel;
			CutIn = cutIn;
			SBreak = sbreak;
		}

		public void ResetCutIn()
		{
			CutIn.transform.SetParent(base.transform, worldPositionStays: false);
		}

		public void ResetSBreak()
		{
			SBreak.transform.SetParent(base.transform, worldPositionStays: false);
		}

		private void OnDestroy()
		{
			if (_mbManualDestroy)
			{
				if ((bool)_cutIn)
				{
					GlobalFunc.KillGameObjMaterials(_cutIn);
				}
				if ((bool)_sbreak)
				{
					GlobalFunc.KillGameObjMaterials(_sbreak);
				}
			}
		}
	}
}
