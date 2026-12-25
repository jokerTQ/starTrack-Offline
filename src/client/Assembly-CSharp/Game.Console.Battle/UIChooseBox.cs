using System.Collections.Generic;
using UnityEngine;

namespace Game.Console.Battle
{
	public class UIChooseBox : MonoBehaviour
	{
		[SerializeField]
		private UIButton _buttonPrefab;

		[SerializeField]
		private UISprite _bg;

		[SerializeField]
		private UIChooseBoxMask _mask;

		private List<UIButton> _used = new List<UIButton>();

		private int _bgBasicHeight;

		private UIPanel _panel;

		private int BgBasicHeight
		{
			get
			{
				if (_bgBasicHeight == 0)
				{
					_bgBasicHeight = _bg.height;
				}
				return _bgBasicHeight;
			}
		}

		private UIPanel Panel
		{
			get
			{
				if (!_panel)
				{
					_panel = GetComponent<UIPanel>();
				}
				return _panel;
			}
		}

		public Vector3 StartPosition { get; private set; }

		public void Show(params ChooseData[] datas)
		{
			Show(new List<ChooseData>(datas));
		}

		public void Show(List<ChooseData> datas)
		{
			Panel.alpha = 1f;
			Clean();
			for (int i = 0; i < datas.Count; i++)
			{
				UIButton btn = GetBtn(datas[i]);
				btn.transform.localPosition = new Vector3(0f, -35 * i, 0f);
				if (datas[i].IsMask)
				{
					_mask.MaskData = datas[i];
				}
			}
			_bg.height = BgBasicHeight + (datas.Count - 1) * 35;
			_mask.ResetPosition();
		}

		public void Hide()
		{
			Panel.alpha = 0f;
		}

		private void Awake()
		{
			StartPosition = base.transform.position;
		}

		private void Start()
		{
			Hide();
		}

		private void Clean()
		{
			for (int i = 0; i < _used.Count; i++)
			{
				Object.Destroy(_used[i].gameObject);
			}
			_used.Clear();
			_mask.MaskData = null;
		}

		private UIButton GetBtn(ChooseData data)
		{
			UIButton uIButton = (UIButton)Object.Instantiate(_buttonPrefab);
			uIButton.transform.SetParent(base.transform, worldPositionStays: false);
			uIButton.gameObject.SetGoActive(bActive: true);
			UILabel componentInChildren = uIButton.GetComponentInChildren<UILabel>();
			componentInChildren.text = data.Text;
			EventDelegate.Add(uIButton.onClick, data.OnCb);
			_used.Add(uIButton);
			return uIButton;
		}
	}
}
