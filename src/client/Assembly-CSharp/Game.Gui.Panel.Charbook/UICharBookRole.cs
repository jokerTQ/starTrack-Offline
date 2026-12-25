using UnityEngine;

namespace Game.Gui.Panel.Charbook
{
	public class UICharBookRole : MonoBehaviour
	{
		[SerializeField]
		private int _charID;

		private UIMaskedSprite _charSprite;

		public int CharID => _charID;

		private void Awake()
		{
			_charSprite = GetComponent<UIMaskedSprite>();
		}

		public void SetColor(Color displayColor)
		{
			_charSprite.color = displayColor;
		}

		public void SetDepth(int depth)
		{
			_charSprite.depth = depth;
		}
	}
}
