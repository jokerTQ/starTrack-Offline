using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Design;
using Game.Player.Gm;
using TitanStack;
using UnityEngine;

namespace Game.Console.Gacha
{
	/// <summary>
	/// GM 控制台「卡池」页：滚动查看可用卡池并切换三态（自动 / 常开 / 关闭）。
	/// 数据和开关都在服务端，协议是 GM 通道的 `gacha list | gacha set &lt;id&gt; &lt;auto|pin|block&gt; | gacha reset`
	/// （见 StarTrack.Server 的 GameSession.Gm.cs），回复走 S2C_PlayerGm，由 PlayerGm 派发 GmEvent(type=2)。
	/// 剧情招募（gacha_type 1）不在列表里：它需要推进相关剧情解锁。
	///
	/// 页签同样在运行时拼：根节点 UIPanel + 拷贝 7 ServerConsole/Sprite_bg 与 1 TitanConsole/Console/enter_btn；
	/// 列表再挂一层带 SoftClip 的 UIPanel + UIScrollView，每行是一个按钮克隆，点击循环切换状态。
	/// </summary>
	public class UIGachaConsole : MonoBehaviour
	{
		private const string GmCommand = "gacha";
		private const float RequestTimeout = 8f;
		private const float NoticeSeconds = 5f;
		private const float RowWidth = 740f;
		private const float RowHeight = 54f;
		private const float RowStep = 58f;
		private const float ListWidth = 756f;
		private const float ListHeight = 330f;
		private const float ListCenterY = 26f;

		private static readonly Color AutoColor = new Color(0.86f, 0.9f, 1f);
		private static readonly Color PinColor = new Color(0.5f, 1f, 0.62f);
		private static readonly Color BlockColor = new Color(1f, 0.62f, 0.5f);

		private UILabel _title;
		private UILabel _hint;
		private UILabel _status;
		private UIPanel _listPanel;
		private UIScrollView _scroll;
		private GameObject _buttonTemplate;

		private readonly List<BoxRow> _boxes = new List<BoxRow>();
		private readonly List<RowView> _rows = new List<RowView>();
		private readonly Dictionary<GameObject, int> _rowIndex = new Dictionary<GameObject, int>();

		private bool _subscribed;
		private bool _listRequested;
		private bool _busy;
		private float _busyDeadline;
		private float _noticeUntil;
		private bool _resetScrollNextFrame;
		private int _pendingIndex = -1;
		private int _pendingState;
		private string _notice = string.Empty;
		private string _summary = "正在读取卡池列表…";

		/// <summary>服务端 gacha list 的一行：id|state|auto|open；state 0 自动 / 1 常开 / 2 关闭。</summary>
		private sealed class BoxRow
		{
			public int Id;
			public int State;
			public bool AutoOpen;
			public bool Open;
		}

		private sealed class RowView
		{
			public GameObject Go;
			public UILabel Label;
			public UISprite Sprite;
		}

		/// <summary>由 ConsoleManager 调用：建面板、拼控件，先关着，等用户点页签。</summary>
		public static UIGachaConsole Create(Transform parent, GameObject bgTemplate, GameObject buttonTemplate, UIPanel panelTemplate)
		{
			GameObject go = new GameObject("9 GachaConsole");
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
			UIGachaConsole ui = go.AddComponent<UIGachaConsole>();
			ui.Build(bgTemplate, buttonTemplate, panelTemplate);
			return ui;
		}

		private void Build(GameObject bgTemplate, GameObject buttonTemplate, UIPanel panelTemplate)
		{
			_buttonTemplate = buttonTemplate;
			GameObject bg = Instantiate(bgTemplate) as GameObject;
			bg.name = "Sprite_bg";
			bg.transform.SetParent(transform, worldPositionStays: false);
			bg.transform.localPosition = bgTemplate.transform.localPosition;
			UISprite bgSprite = bg.GetComponent<UISprite>();
			if (bgSprite != null)
			{
				bgSprite.depth = 0;
			}

			_title = MakeText(buttonTemplate, "Title", new Vector3(0f, 264f, 0f), 740, 34, 30,
				NGUIText.Alignment.Center, "卡池开关", Color.white);
			_hint = MakeText(buttonTemplate, "Hint", new Vector3(0f, 220f, 0f), 740, 48, 16,
				NGUIText.Alignment.Center,
				"上下拖动列表滚动；点击卡池行切换：自动 → 常开 → 关闭\n" +
				"常开不会自动关闭，关闭后不显示也不可抽；剧情招募需推进剧情解锁，不在此页。修改后重进招募页生效。",
				new Color(0.85f, 0.9f, 1f));

			BuildList(panelTemplate);

			GameObject refreshGo = MakeButton(buttonTemplate, "Refresh", new Vector3(-115f, -172f, 0f), "刷新", 140f);
			UIButton refreshBtn = refreshGo.GetComponent<UIButton>();
			if (refreshBtn != null)
			{
				EventDelegate.Add(refreshBtn.onClick, OnClickRefresh);
			}

			GameObject resetGo = MakeButton(buttonTemplate, "Reset", new Vector3(85f, -172f, 0f), "全部恢复自动", 200f);
			UIButton resetBtn = resetGo.GetComponent<UIButton>();
			if (resetBtn != null)
			{
				EventDelegate.Add(resetBtn.onClick, OnClickReset);
			}

			_status = MakeText(buttonTemplate, "Status", new Vector3(0f, -220f, 0f), 740, 46, 17,
				NGUIText.Alignment.Center, string.Empty, new Color(1f, 0.95f, 0.6f));
			RefreshStatus();
		}

		private void BuildList(UIPanel panelTemplate)
		{
			GameObject listGo = new GameObject("List");
			listGo.layer = 9;
			listGo.transform.SetParent(transform, worldPositionStays: false);
			listGo.transform.localPosition = new Vector3(0f, ListCenterY, 0f);
			listGo.transform.localRotation = Quaternion.identity;
			listGo.transform.localScale = Vector3.one;
			_listPanel = listGo.AddComponent<UIPanel>();
			_listPanel.depth = panelTemplate != null ? panelTemplate.depth + 1 : UIPanel.nextUnusedDepth;
			_listPanel.clipping = UIDrawCall.Clipping.SoftClip;
			_listPanel.baseClipRegion = new Vector4(0f, 0f, ListWidth, ListHeight);
			_listPanel.clipSoftness = new Vector2(0f, 0f);
			_scroll = listGo.AddComponent<UIScrollView>();
			_scroll.movement = UIScrollView.Movement.Vertical;
			_scroll.dragEffect = UIScrollView.DragEffect.MomentumAndSpring;
			_scroll.restrictWithinPanel = true;
			_scroll.disableDragIfFits = true;
			_scroll.smoothDragStart = true;
			_scroll.contentPivot = UIWidget.Pivot.TopLeft;
			_scroll.momentumAmount = 35f;
		}
		private void OnEnable()
		{
			// UIScrollView.Awake reads its legacy serialized `scale` field (default 1,0,0 for a
			// runtime-added component) and overwrites `movement` with Horizontal. The page is built
			// inactive, so its Awake runs when the tab is first opened -- re-assert Vertical here.
			if (_scroll != null)
			{
				_scroll.movement = UIScrollView.Movement.Vertical;
				_scroll.contentPivot = UIWidget.Pivot.TopLeft;
			}
			_listRequested = false;
			_busy = false;
		}

		private void Update()
		{
			// UIScrollView.Awake rewrites `movement` from its legacy serialized scale field; keep the
			// vertical axis authoritative after activation regardless of Awake/OnEnable order.
			if (_scroll != null && _scroll.movement != UIScrollView.Movement.Vertical)
			{
				_scroll.movement = UIScrollView.Movement.Vertical;
			}
			if (!_subscribed)
			{
				PlayerGm gm = SingletonBase<PlayerGm>.FInstanced;
				if (gm != null && gm.Event != null)
				{
					gm.Event.AddNotExistListener(2, OnGmEvent);
					_subscribed = true;
				}
			}

			if (!_listRequested && _subscribed)
			{
				_listRequested = true;
				RequestList(false);
			}

			if (_busy && Time.unscaledTime >= _busyDeadline)
			{
				_busy = false;
				SetNotice("服务器没有回应，请再试一次");
			}

			if (_noticeUntil > 0f && Time.unscaledTime >= _noticeUntil)
			{
				_noticeUntil = 0f;
				_notice = string.Empty;
				RefreshStatus();
			}

			if (_resetScrollNextFrame)
			{
				_resetScrollNextFrame = false;
				ResetScroll();
			}
		}

		private void RequestList(bool silent)
		{
			_busy = true;
			_busyDeadline = Time.unscaledTime + RequestTimeout;
			if (!silent)
			{
				_summary = "正在读取卡池列表…";
				RefreshStatus();
			}
			Send("list");
		}

		private void Send(string sub, params string[] extra)
		{
			List<string> args = new List<string>();
			args.Add(sub);
			if (extra != null)
			{
				for (int i = 0; i < extra.Length; i++)
				{
					args.Add(extra[i]);
				}
			}
			ServerRpc.PlayerGmServerCmd(GmCommand, args);
		}

		private void OnClickRefresh()
		{
			if (_busy)
			{
				SetNotice("上一个操作还在处理，请稍等");
				return;
			}
			RequestList(false);
		}

		private void OnClickReset()
		{
			if (_busy)
			{
				SetNotice("上一个操作还在处理，请稍等");
				return;
			}
			_busy = true;
			_busyDeadline = Time.unscaledTime + RequestTimeout;
			SetNotice("正在恢复全部卡池为自动…");
			Send("reset");
		}

		private void OnRowPress(GameObject go, bool pressed)
		{
			if (_scroll != null) _scroll.Press(pressed);
		}

		private void OnRowDrag(GameObject go, Vector2 delta)
		{
			if (_scroll != null) _scroll.Drag();
		}

		private void OnRowScroll(GameObject go, float delta)
		{
			if (_scroll != null) _scroll.Scroll(delta);
		}

		private void OnRowClick(GameObject go)
		{
			if (_busy)
			{
				SetNotice("上一个操作还在处理，请稍等");
				return;
			}
			int index;
			if (go == null || !_rowIndex.TryGetValue(go, out index) || index < 0 || index >= _boxes.Count)
			{
				return;
			}
			BoxRow row = _boxes[index];
			int next = row.State == 0 ? 1 : (row.State == 1 ? 2 : 0);
			string stateName = next == 1 ? "pin" : (next == 2 ? "block" : "auto");
			_pendingIndex = index;
			_pendingState = next;
			_busy = true;
			_busyDeadline = Time.unscaledTime + RequestTimeout;
			SetNotice("正在设置卡池 " + row.Id + " → " + StateNameOf(next) + " …");
			Send("set", row.Id.ToString(), stateName);
		}

		private void OnGmEvent(GmEvent evt)
		{
			ServerGmCmdRecvEventArgs recv = evt != null ? evt.EventArgs as ServerGmCmdRecvEventArgs : null;
			if (recv == null || recv.Cmd != GmCommand)
			{
				return;
			}
			List<string> outputs = recv.Outputs ?? new List<string>();
			string sub = recv.Inputs != null && recv.Inputs.Count > 0 ? recv.Inputs[0] : string.Empty;
			if (sub == "list")
			{
				_busy = false;
				if (!recv.Success)
				{
					SetNotice("读取卡池列表失败：" + Join(outputs));
					return;
				}
				List<BoxRow> parsed = new List<BoxRow>();
				for (int i = 0; i < outputs.Count; i++)
				{
					string[] lines = (outputs[i] ?? string.Empty).Split('\n');
					for (int j = 0; j < lines.Length; j++)
					{
						BoxRow row = ParseRow(lines[j].Trim());
						if (row != null)
						{
							parsed.Add(row);
						}
					}
				}
				ApplyList(parsed);
			}
			else if (sub == "set" || sub == "reset")
			{
				_busy = false;
				if (!recv.Success)
				{
					_pendingIndex = -1;
					SetNotice("操作失败：" + Join(outputs));
					return;
				}
				if (sub == "set")
				{
					int index = _pendingIndex;
					int state = _pendingState;
					_pendingIndex = -1;
					if (index >= 0 && index < _boxes.Count)
					{
						BoxRow row = _boxes[index];
						row.State = state;
						row.Open = state == 1 ? true : (state == 2 ? false : row.AutoOpen);
						UpdateRowVisual(index);
						RecomputeSummary();
					}
					SetNotice("已切换：" + Join(outputs));
				}
				else
				{
					for (int i = 0; i < _boxes.Count; i++)
					{
						BoxRow row = _boxes[i];
						row.State = 0;
						row.Open = row.AutoOpen;
						UpdateRowVisual(i);
					}
					RecomputeSummary();
					SetNotice("已全部恢复自动");
				}
			}
		}

		private void ApplyList(List<BoxRow> parsed)
		{
			bool rebuild = !SameOrder(parsed);
			_boxes.Clear();
			_boxes.AddRange(parsed);
			if (rebuild)
			{
				RebuildRows();
			}
			for (int i = 0; i < _boxes.Count; i++)
			{
				UpdateRowVisual(i);
			}
			RecomputeSummary();
		}

		private void RecomputeSummary()
		{
			int pin = 0;
			int block = 0;
			int open = 0;
			for (int i = 0; i < _boxes.Count; i++)
			{
				BoxRow row = _boxes[i];
				if (row.State == 1) pin++;
				else if (row.State == 2) block++;
				if (row.Open) open++;
			}
			_summary = "共 " + _boxes.Count + " 个卡池 · 开放 " + open + "（常开 " + pin + "，关闭 " + block + "）";
			RefreshStatus();
		}

		private bool SameOrder(List<BoxRow> parsed)
		{
			if (_boxes.Count != parsed.Count) return false;
			for (int i = 0; i < parsed.Count; i++)
			{
				if (_boxes[i].Id != parsed[i].Id) return false;
			}
			return true;
		}

		private void RebuildRows()
		{
			ClearRows();
			for (int i = 0; i < _boxes.Count; i++)
			{
				RowView view = CreateRow(i);
				_rows.Add(view);
				if (view.Go != null)
				{
					_rowIndex[view.Go] = i;
				}
			}
			_resetScrollNextFrame = true;
			ResetScroll();
		}

		private void ClearRows()
		{
			for (int i = 0; i < _rows.Count; i++)
			{
				if (_rows[i] != null && _rows[i].Go != null)
				{
					_rows[i].Go.SetActive(false);
					Destroy(_rows[i].Go);
				}
			}
			_rows.Clear();
			_rowIndex.Clear();
		}

		private RowView CreateRow(int index)
		{
			GameObject go = Instantiate(_buttonTemplate) as GameObject;
			go.name = "Row_" + index;
			go.SetActive(true);
			go.transform.SetParent(_listPanel.transform, worldPositionStays: false);
			go.transform.localScale = Vector3.one;
			go.transform.localPosition = new Vector3(0f, ListHeight * 0.5f - RowHeight * 0.5f - index * RowStep, 0f);
			UISprite sprite = go.GetComponent<UISprite>();
			if (sprite != null)
			{
				sprite.width = (int)RowWidth;
				sprite.height = (int)RowHeight;
				sprite.depth = 1;
				NGUITools.UpdateWidgetCollider(go, considerInactive: true);
			}
			UILabel label = FindLabel(go);
			if (label != null)
			{
				label.overflowMethod = UILabel.Overflow.ClampContent;
				label.pivot = UIWidget.Pivot.Center;
				label.alignment = NGUIText.Alignment.Left;
				label.transform.localPosition = Vector3.zero;
				label.width = (int)(RowWidth - 20f);
				label.height = (int)RowHeight - 4;
				label.fontSize = 17;
				label.depth = 2;
				label.color = AutoColor;
				label.text = string.Empty;
			}
			UIEventListener listener = UIEventListener.Get(go);
			listener.onClick = OnRowClick;
			listener.onPress = OnRowPress;
			listener.onDrag = OnRowDrag;
			listener.onScroll = OnRowScroll;
			RowView view = new RowView();
			view.Go = go;
			view.Label = label;
			view.Sprite = sprite;
			return view;
		}

		private void UpdateRowVisual(int index)
		{
			if (index < 0 || index >= _rows.Count || index >= _boxes.Count) return;
			RowView view = _rows[index];
			BoxRow row = _boxes[index];
			if (view == null || view.Label == null) return;
			string timeText = TimeText(row.Id);
			view.Label.text = BaseText(row.Id) + " · " + StateText(row) +
				(string.IsNullOrEmpty(timeText) ? string.Empty : "\n" + timeText);
			view.Label.color = row.State == 1 ? PinColor : (row.State == 2 ? BlockColor : AutoColor);
		}

		private void ResetScroll()
		{
			if (_scroll != null && NGUITools.GetActive(_scroll.gameObject))
			{
				_scroll.InvalidateBounds();
				_scroll.ResetPosition();
			}
		}

		private void RefreshStatus()
		{
			if (_status == null) return;
			_status.text = !string.IsNullOrEmpty(_notice) ? _notice + "\n" + _summary : _summary;
		}

		private void SetNotice(string message)
		{
			_notice = message ?? string.Empty;
			_noticeUntil = Time.unscaledTime + NoticeSeconds;
			RefreshStatus();
		}

		private static BoxRow ParseRow(string line)
		{
			if (string.IsNullOrEmpty(line)) return null;
			string[] parts = line.Split('|');
			if (parts.Length != 4) return null;
			int id;
			int state;
			int auto;
			int open;
			if (!int.TryParse(parts[0], out id) || !int.TryParse(parts[1], out state) ||
			    !int.TryParse(parts[2], out auto) || !int.TryParse(parts[3], out open) || id <= 0)
			{
				return null;
			}
			BoxRow row = new BoxRow();
			row.Id = id;
			row.State = state;
			row.AutoOpen = auto != 0;
			row.Open = open != 0;
			return row;
		}

		private static string StateText(BoxRow row)
		{
			if (row.State == 1) return "常开";
			if (row.State == 2) return "关闭";
			return row.AutoOpen ? "自动·开放中" : "自动·未开放";
		}

		private static string StateNameOf(int state)
		{
			if (state == 1) return "常开";
			if (state == 2) return "关闭";
			return "自动";
		}

		private static string Join(List<string> outputs)
		{
			if (outputs == null || outputs.Count == 0) return "无返回信息";
			return string.Join(" | ", outputs.ToArray());
		}

		private static string BaseText(int boxId)
		{
			if (RTDesignUtil.GachaBoxForm == null || !RTDesignUtil.GachaBoxForm.HasRow(boxId))
			{
				return "#" + boxId;
			}
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			if (row.Id != boxId || !row.IsAvailable())
			{
				return "#" + boxId;
			}
			List<string> roles = new List<string>();
			int[] targets = row.GachaTarget;
			if (targets != null)
			{
				for (int i = 0; i < targets.Length && roles.Count < 2; i++)
				{
					int roleId = targets[i];
					if (roleId == 0) continue;
					string name = RoleName(roleId);
					if (!roles.Contains(name))
					{
						roles.Add(name);
					}
				}
			}
			string targetText = roles.Count > 0 ? " " + string.Join("/", roles.ToArray()) : string.Empty;
			return boxId + " " + TypeName(row.GachaType) + targetText;
		}

		private static string TimeText(int boxId)
		{
			if (RTDesignUtil.GachaBoxForm == null || !RTDesignUtil.GachaBoxForm.HasRow(boxId))
			{
				return string.Empty;
			}
			R_DesignGachaBoxRow row = RTDesignUtil.GachaBoxForm.GetRow(boxId);
			if (row.Id != boxId || !row.IsAvailable())
			{
				return string.Empty;
			}
			return ShortTime(row.StartTime) + " ~ " + ShortTime(row.EndTime);
		}

		private static string RoleName(int roleId)
		{
			if (RTDesignUtil.RoleForm != null && RTDesignUtil.RoleForm.HasRow(roleId))
			{
				R_DesignRoleRow row = RTDesignUtil.RoleForm.GetRow(roleId);
				if (row.Id == roleId && !string.IsNullOrEmpty(row.Name))
				{
					return row.Name;
				}
			}
			return "#" + roleId;
		}

		private static string TypeName(int type)
		{
			switch (type)
			{
				case 1: return "剧情";
				case 2: return "游击士币";
				case 3: return "一般";
				case 4: return "新手";
				default: return "类型" + type;
			}
		}

		private static string ShortTime(string raw)
		{
			if (string.IsNullOrEmpty(raw) || raw.Length < 12) return raw ?? string.Empty;
			return raw.Substring(2, 2) + "-" + raw.Substring(4, 2) + "-" + raw.Substring(6, 2) + " " +
			       raw.Substring(8, 2) + ":" + raw.Substring(10, 2);
		}

		private static UILabel FindLabel(GameObject root)
		{
			if (root == null) return null;
			UILabel label = root.GetComponent<UILabel>();
			if (label != null) return label;
			Transform tr = root.transform;
			for (int i = 0; i < tr.childCount; i++)
			{
				label = FindLabel(tr.GetChild(i).gameObject);
				if (label != null) return label;
			}
			return null;
		}

		private GameObject MakeButton(GameObject buttonTemplate, string name, Vector3 pos, string text, float width)
		{
			GameObject go = Instantiate(buttonTemplate) as GameObject;
			go.name = name;
			go.transform.SetParent(transform, worldPositionStays: false);
			go.transform.localPosition = pos;
			UISprite sprite = go.GetComponent<UISprite>();
			if (sprite != null)
			{
				sprite.width = (int)width;
				sprite.height = 38;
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
				label.height = 38;
				label.fontSize = 21;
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
			if (button != null) button.enabled = false;
			UISprite sprite = go.GetComponent<UISprite>();
			if (sprite != null) sprite.enabled = false;
			Collider collider = go.GetComponent<Collider>();
			if (collider != null) collider.enabled = false;
			UILabel label = FindLabel(go);
			if (label == null)
			{
				Debug.LogWarning("gacha console: label template missing on " + buttonTemplate.name);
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
