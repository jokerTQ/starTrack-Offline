using Game.Common;
using Game.Player.Role;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class UITowerelectClassIcon : MonoBehaviour
	{
		[SerializeField]
		private UISprite _spriteLimitJob;

		[SerializeField]
		private UILabel _spriteLimitJobLabel;

		public void SetClassIcon(ClassType job)
		{
			switch (job)
			{
			case ClassType.DefencePhysical:
				AtlasUtil.LoadAtlas(200010102, _spriteLimitJob);
				_spriteLimitJobLabel.text = CommonUtil.GetText(200011707);
				break;
			case ClassType.AttackPhysical:
				AtlasUtil.LoadAtlas(200010101, _spriteLimitJob);
				_spriteLimitJobLabel.text = CommonUtil.GetText(200011707);
				break;
			case ClassType.SupportPhysical:
				AtlasUtil.LoadAtlas(200010103, _spriteLimitJob);
				_spriteLimitJobLabel.text = CommonUtil.GetText(200011707);
				break;
			case ClassType.DefenceMagical:
				AtlasUtil.LoadAtlas(200010102, _spriteLimitJob);
				_spriteLimitJobLabel.text = CommonUtil.GetText(200011708);
				break;
			case ClassType.AttackMagical:
				AtlasUtil.LoadAtlas(200010101, _spriteLimitJob);
				_spriteLimitJobLabel.text = CommonUtil.GetText(200011708);
				break;
			case ClassType.SupportMagical:
				AtlasUtil.LoadAtlas(200010103, _spriteLimitJob);
				_spriteLimitJobLabel.text = CommonUtil.GetText(200011708);
				break;
			}
		}
	}
}
