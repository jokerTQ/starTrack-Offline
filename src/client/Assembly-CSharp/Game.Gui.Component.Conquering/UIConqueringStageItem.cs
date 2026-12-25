using System;
using Game.Core.Extension;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Conquering
{
	public class UIConqueringStageItem : MonoBehaviour
	{
		[SerializeField]
		private BoxCollider _boxCollider;

		[SerializeField]
		private UISprite _spStage;

		[SerializeField]
		private GameObject _goComplete;

		public bool Cleared
		{
			set
			{
				_goComplete.SetActive(value);
			}
		}

		public int StageID { get; set; }

		public int StageIconID
		{
			set
			{
				SetStageIcon(value);
			}
		}

		public Action<UIConqueringStageItem> OnClick { get; set; }

		private void Awake()
		{
			_boxCollider.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonOnclickAction;
		}

		private void ButtonOnclickAction(GameObject go)
		{
			if (OnClick != null)
			{
				OnClick(this);
			}
		}

		private void SetStageIcon(int iconID)
		{
			if (!(_spStage == null))
			{
				AtlasUtil.LoadAtlas(iconID, _spStage);
			}
		}
	}
}
