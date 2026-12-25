using System;
using Game.Gui.UIBasse;
using UnityEngine;

namespace Game.Gui.Component.Common
{
	public class UISelectEffect : MonoBehaviour
	{
		private const string EFFECT_OBJ_ON_NAME = "on";

		private const string EFFECT_OBJ_OFF_NAME = "off";

		[SerializeField]
		private GameObject _onEffect;

		[SerializeField]
		private GameObject _offEffect;

		[SerializeField]
		private Transform _effectListParent;

		[SerializeField]
		private GameObject _ctrlPanel;

		private UISelectPanelBase _uISelectPanelBase;

		[SerializeField]
		private SelectEffectType selectEffectType;

		[SerializeField]
		private bool _defaultActive;

		private bool _nowEffectState;

		private UISelectEffect[] _effects;

		private bool _isInit;

		private void Awake()
		{
			Init();
		}

		private void Init()
		{
			if (!_isInit)
			{
				_isInit = true;
				AutoFindEffectObj(ref _onEffect, "on");
				AutoFindEffectObj(ref _offEffect, "off");
				UIEventListener uIEventListener = UIEventListener.Get(base.gameObject);
				uIEventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uIEventListener.onClick, new UIEventListener.VoidDelegate(OnOwnButtonClick));
				if (_ctrlPanel != null)
				{
					_uISelectPanelBase = _ctrlPanel.GetComponent<UISelectPanelBase>();
				}
				TurnOwnEffect(_defaultActive);
			}
		}

		public bool ChangeEffect()
		{
			TurnEffect(!_nowEffectState);
			return _nowEffectState;
		}

		public void TurnEffect(bool isOn)
		{
			Init();
			if (_effectListParent == null)
			{
				_effectListParent = base.transform.parent.parent;
			}
			_effects = _effectListParent.GetComponentsInChildren<UISelectEffect>();
			if (selectEffectType == SelectEffectType.CloseOthers)
			{
				for (int i = 0; i < _effects.Length; i++)
				{
					_effects[i].TurnOwnEffect(isOn: false);
				}
			}
			TurnOwnEffect(isOn);
		}

		private void TurnOwnEffect(bool isOn)
		{
			Init();
			_onEffect.SetActive(isOn);
			_offEffect.SetActive(!isOn);
			_nowEffectState = isOn;
			if (_ctrlPanel == null)
			{
				return;
			}
			if (_uISelectPanelBase != null)
			{
				if (isOn)
				{
					_uISelectPanelBase.ShowPanel();
				}
				else
				{
					_uISelectPanelBase.ClosePanel();
				}
			}
			else
			{
				_ctrlPanel.SetActive(isOn);
			}
		}

		private void OnOwnButtonClick(GameObject go)
		{
			TurnEffect(isOn: true);
		}

		public bool GetState()
		{
			return _nowEffectState;
		}

		private void AutoFindEffectObj(ref GameObject effectObj, string effectObjName)
		{
			if (effectObj == null)
			{
				Transform transform = base.transform.FindChild(effectObjName);
				if (transform == null)
				{
					Debug.LogError("錯誤!!，請設定效果 name = " + effectObjName);
				}
				else
				{
					effectObj = transform.gameObject;
				}
			}
		}
	}
}
