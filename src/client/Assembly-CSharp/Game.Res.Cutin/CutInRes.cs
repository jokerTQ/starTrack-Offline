using Game.Battle.Res.CharUI;
using Game.Core.Extension;
using Game.Design;
using UnityEngine;

namespace Game.Res.Cutin
{
	public class CutInRes : MonoBehaviour
	{
		[SerializeField]
		private UIAtlas _atlas;

		[SerializeField]
		private GameObject _cutIn;

		[SerializeField]
		private GameObject _sbreak;

		[SerializeField]
		private GameObject _bscCutIn;

		private BattleCharUIRes _battleCharUIRes;

		public UIAtlas Atlas => _atlas;

		public GameObject CutIn => _cutIn;

		public GameObject Sbreak => _sbreak;

		public GameObject BscCutIn => _bscCutIn;

		public BattleCharUIRes BattleCharUI => _battleCharUIRes;

		public void Init()
		{
			GameObject gameObject = new GameObject(base.gameObject.name);
			gameObject.SetGoActive(bActive: false);
			base.transform.AddChild(gameObject.transform);
			GameObject cutIn = (GameObject)Object.Instantiate(_cutIn);
			GameObject sbreak = (GameObject)Object.Instantiate(_sbreak);
			_battleCharUIRes = gameObject.AddComponent<BattleCharUIRes>();
			_battleCharUIRes.ResInit(cutIn, sbreak, bManualDel: true);
		}

		public BattleCharUIRes GetBattleCharUIClone()
		{
			return (BattleCharUIRes)Object.Instantiate(BattleCharUI);
		}

		public void SpriteSetAtlas(UISprite sprite, int id)
		{
			if ((bool)sprite && RTDesignUtil.SpriteForm.HasRow(id))
			{
				sprite.atlas = Atlas;
				sprite.spriteName = RTDesignUtil.SpriteForm.GetRow(id).Sprite;
			}
		}
	}
}
