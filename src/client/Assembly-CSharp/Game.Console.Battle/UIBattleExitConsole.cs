using System;
using Game.Common;
using Game.Core.Common;
using Game.Player.Gm;
using UnityEngine;

namespace Game.Console.Battle
{
	/// <summary>
	/// GM 控制台「退出」页：测试时战斗卡死（例如资源缺失导致 FSM 停住）的应急出口。
	/// 点击后向服务端发 `battle exit` 放弃当前战斗并清掉恢复记录，随后客户端自动重启回登录页，
	/// 避免重新登录又进入同一场卡死的战斗。正常游玩不会打开 GM 控制台，此页仅测试使用。
	/// </summary>
	public class UIBattleExitConsole : MonoBehaviour
	{
		private UILabel _status;
		private float _restartAt = -1f;
		private bool _busy;

		public static UIBattleExitConsole Create(Transform parent, GameObject bgTemplate, GameObject buttonTemplate, UIPanel panelTemplate)
		{
			GameObject go = new GameObject("10 BattleExitConsole");
			go.layer = bgTemplate != null ? bgTemplate.layer : 9;
			go.transform.SetParent(parent, worldPositionStays: false);
			go.transform.localPosition = Vector3.zero;
			go.transform.localRotation = Quaternion.identity;
			go.transform.localScale = Vector3.one;
			UIPanel panel = go.AddComponent<UIPanel>();
			if (panelTemplate != null)
			{
				panel.depth = panelTemplate.depth;
				panel.clipping = panelTemplate.clipping;
				panel.alpha = panelTemplate.alpha;
				panel.sortingOrder = panelTemplate.sortingOrder;
			}
			else
			{
				panel.depth = UIPanel.nextUnusedDepth;
			}
			go.SetActive(false);
			UIBattleExitConsole ui = go.AddComponent<UIBattleExitConsole>();
			ui.Build(bgTemplate, buttonTemplate);
			return ui;
		}

		private void Build(GameObject bgTemplate, GameObject buttonTemplate)
		{
			GameObject bg = Instantiate(bgTemplate) as GameObject;
			bg.name = "Sprite_bg";
			bg.transform.SetParent(transform, worldPositionStays: false);
			bg.transform.localPosition = bgTemplate.transform.localPosition;
			UISprite bgSprite = bg.GetComponent<UISprite>();
			if (bgSprite != null)
			{
				bgSprite.depth = 0;
			}

			MakeText(buttonTemplate, "Title", new Vector3(0f, 264f, 0f), 740, 34, 30,
				NGUIText.Alignment.Center, "战斗工具", Color.white);
			MakeText(buttonTemplate, "Hint", new Vector3(0f, 210f, 0f), 740, 60, 17,
				NGUIText.Alignment.Center,
				"测试时战斗卡死/无法继续：点下方按钮强制退出当前战斗\n服务端会放弃当前战斗并清理恢复记录，客户端随后自动回登录页",
				new Color(0.85f, 0.9f, 1f));

			GameObject button = MakeButton(buttonTemplate, transform, "ForceExit", new Vector3(0f, 20f, 0f),
				"强制退出战斗", 360f, 64f, 26);
			UIButton uiButton = button.GetComponent<UIButton>();
			if (uiButton != null)
			{
				EventDelegate.Add(uiButton.onClick, OnClickForceExit);
			}

			_status = MakeText(buttonTemplate, "Status", new Vector3(0f, -110f, 0f), 740, 48, 19,
				NGUIText.Alignment.Center, "仅用于测试：放弃当前战斗，不结算奖励", new Color(1f, 0.95f, 0.6f));
		}

		private void OnClickForceExit()
		{
			if (_busy)
			{
				return;
			}
			_busy = true;
			if (_status != null)
			{
				_status.text = "正在强制退出战斗…";
			}
			try
			{
				SingletonBase<PlayerGm>.Instance.SendServerGmCmd("battle exit");
			}
			catch (Exception ex)
			{
				Debug.LogWarning("battle exit: send failed: " + ex);
			}
			_restartAt = Time.unscaledTime + 1.5f;
		}

		private void Update()
		{
			if (_restartAt > 0f && Time.unscaledTime >= _restartAt)
			{
				_restartAt = -1f;
				Time.timeScale = 1f;
				CommonUtil.RestartGame();
			}
		}

		private static UILabel FindLabel(GameObject root)
		{
			if (root == null)
			{
				return null;
			}
			UILabel label = root.GetComponent<UILabel>();
			if (label != null)
			{
				return label;
			}
			Transform tr = root.transform;
			for (int i = 0; i < tr.childCount; i++)
			{
				label = FindLabel(tr.GetChild(i).gameObject);
				if (label != null)
				{
					return label;
				}
			}
			return null;
		}

		private GameObject MakeButton(GameObject buttonTemplate, Transform parent, string name, Vector3 pos, string text,
			float width, float height, int fontSize)
		{
			GameObject go = Instantiate(buttonTemplate) as GameObject;
			go.name = name;
			go.transform.SetParent(parent, worldPositionStays: false);
			go.transform.localPosition = pos;
			go.transform.localRotation = Quaternion.identity;
			go.transform.localScale = Vector3.one;
			UISprite sprite = go.GetComponent<UISprite>();
			if (sprite != null)
			{
				sprite.width = (int)width;
				sprite.height = (int)height;
				sprite.depth = 5;
				NGUITools.UpdateWidgetCollider(go, considerInactive: true);
			}
			UILabel label = FindLabel(go);
			if (label != null)
			{
				label.overflowMethod = UILabel.Overflow.ClampContent;
				label.pivot = UIWidget.Pivot.Center;
				label.transform.localPosition = Vector3.zero;
				label.alignment = NGUIText.Alignment.Center;
				label.width = (int)width;
				label.height = (int)height;
				label.fontSize = fontSize;
				label.depth = 6;
				label.text = text;
			}
			return go;
		}

		private UILabel MakeText(GameObject buttonTemplate, string name, Vector3 pos, int width, int height,
			int fontSize, NGUIText.Alignment alignment, string text, Color color)
		{
			GameObject go = Instantiate(buttonTemplate) as GameObject;
			go.name = name;
			go.transform.SetParent(transform, worldPositionStays: false);
			go.transform.localPosition = pos;
			UIButton button = go.GetComponent<UIButton>();
			if (button != null)
			{
				button.enabled = false;
			}
			UISprite sprite = go.GetComponent<UISprite>();
			if (sprite != null)
			{
				sprite.enabled = false;
			}
			Collider collider = go.GetComponent<Collider>();
			if (collider != null)
			{
				collider.enabled = false;
			}
			UILabel label = FindLabel(go);
			if (label == null)
			{
				Debug.LogWarning("battle exit console: label template missing on " + buttonTemplate.name);
				return null;
			}
			label.overflowMethod = UILabel.Overflow.ClampContent;
			label.pivot = alignment == NGUIText.Alignment.Left ? UIWidget.Pivot.Left : UIWidget.Pivot.Center;
			label.transform.localPosition = Vector3.zero;
			label.alignment = alignment;
			label.width = width;
			label.height = height;
			label.fontSize = fontSize;
			label.color = color;
			label.depth = 10;
			label.text = text;
			return label;
		}
	}
}
