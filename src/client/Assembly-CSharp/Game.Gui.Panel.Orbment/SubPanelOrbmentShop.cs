using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Shop;
using Game.Player.Exploration;
using Game.Player.Shop;
using UnityEngine;

namespace Game.Gui.Panel.Orbment
{
	public sealed class SubPanelOrbmentShop : MonoBehaviour
	{
		[SerializeField]
		private UIShopBuy _uiShopBuy;

		[SerializeField]
		private UILabel _hintEmpty;

		[SerializeField]
		private UIPlayTween _exitMenu;

		[SerializeField]
		private PanelOrbment _panelOrbment;

		private readonly int tweenPlayEnterShop = 41;

		private Dictionary<int, UIPlayTween> _uiTweens;

		private void Awake()
		{
			InitUiTweens();
		}

		private void OnEnable()
		{
			SingletonBase<PlayerShop>.Instance.Event.AddNotExistListener(1, OnOpenShop);
			_hintEmpty.text = string.Empty;
		}

		private void OnDisable()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				SingletonBase<PlayerShop>.Instance.Event.RemoveExistListener(1, OnOpenShop);
				_hintEmpty.text = string.Empty;
			}
		}

		private void OnDestroy()
		{
			if (_uiTweens != null)
			{
				_uiTweens.Clear();
			}
			_uiTweens = null;
		}

		public void OpenShop()
		{
			int num = 1;
			int lastCityID = SingletonBase<PlayerExploration>.Instance.LastCityID;
			if (RTDesignUtil.StoreForm.ShopIds.ContainsKey(lastCityID) && RTDesignUtil.StoreForm.ShopIds[lastCityID].ContainsKey(2))
			{
				num = RTDesignUtil.StoreForm.ShopIds[lastCityID][2];
				SingletonBase<PlayerShop>.Instance.OpenShop(num);
			}
			else
			{
				Debug.LogError("not has orbment shop in city " + lastCityID);
			}
		}

		private void InitUiTweens()
		{
			if (_uiTweens != null)
			{
				return;
			}
			_uiTweens = new Dictionary<int, UIPlayTween>();
			UIPlayTween[] componentsInChildren = _panelOrbment.gameObject.GetComponentsInChildren<UIPlayTween>(includeInactive: true);
			foreach (UIPlayTween uIPlayTween in componentsInChildren)
			{
				if (!_uiTweens.ContainsKey(uIPlayTween.tweenGroup))
				{
					uIPlayTween.resetOnPlay = false;
					uIPlayTween.resetIfDisabled = true;
					_uiTweens[uIPlayTween.tweenGroup] = uIPlayTween;
				}
			}
		}

		private void OnOpenShop(ShopEvent evt)
		{
			int shop = (int)evt.EventArgs;
			_uiShopBuy.SetShop(shop);
			if (_exitMenu != null)
			{
				_exitMenu.Play(forward: true);
			}
			if (_uiTweens.ContainsKey(tweenPlayEnterShop))
			{
				_uiTweens[tweenPlayEnterShop].Play(forward: true);
			}
		}
	}
}
