using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Player.Gm;
using TitanStack;
using UnityEngine;

namespace Game.Console.Save
{
	/// <summary>
	/// GM 控制台的一页「存档 / 读档」：把当前账号在服务端的整份存档（save 库里的 aggregate）拍成
	/// save_snapshot 里的 mark，之后可以一键读回那个时刻。档位数量不限：列表是一个可上下拖动的
	/// 滚动区，服务端 save list 返回多少条就显示多少条；底部「新建存档」自动取下一个空着的「槽位N」。
	///
	/// 官方 Prefab（ngui_ConsoleManager）里没有这一页，所以整页是运行时拼的：页根自己挂一个 UIPanel
	/// （官方每页根节点都带 UIPanel+layer 9，缺了它 NGUI 控件找不到 panel 就整页空白），背景拷
	/// 7 ServerConsole/Sprite_bg，按钮拷 1 TitanConsole/Console/enter_btn，标题/说明/状态文字也用
	/// 同一个按钮克隆，把 UIButton、UISprite、BoxCollider 关掉，只留它下面那个 UILabel。
	///
	/// 服务端协议是 GM 通道的 `save list / save put &lt;槽位&gt; / save load &lt;槽位&gt; / save del &lt;槽位&gt;`
	/// （见 StarTrack.Server 的 GmChannel.cs 与 GameSession.Gm.cs），回复走 S2C_PlayerGm，客户端由
	/// PlayerGm.OnRecvServerGmCmd 派发 GmEvent(type=2)，这一页监听它刷新列表。
	/// 读档成功后服务端已经是回滚后的状态，客户端数据是旧的，所以这里等一小会儿再
	/// CommonUtil.RestartGame() 回登录页重新进入。
	/// </summary>
	public class UISaveConsole : MonoBehaviour
	{
		private const string GmCommand = "save";
		private const string SlotPrefix = "槽位";
		private const float RequestTimeout = 8f;
		private const float RestartDelay = 1.5f;
		private const float NoticeSeconds = 6f;
		private const float DeleteConfirmSeconds = 3f;
		private const float RowWidth = 740f;
		private const float RowHeight = 46f;
		private const float RowStep = 50f;
		private const float ListWidth = 756f;
		private const float ListHeight = 322f;
		private const float ListCenterY = 30f;

		private UILabel _title;
		private UILabel _hint;
		private UILabel _status;
		private UILabel _empty;
		private UIPanel _listPanel;
		private UIScrollView _scroll;
		private GameObject _buttonTemplate;

		private readonly Dictionary<string, MarkRow> _marks = new Dictionary<string, MarkRow>();
		private readonly List<string> _order = new List<string>();
		private readonly List<GameObject> _rowObjects = new List<GameObject>();

		private bool _subscribed;
		private bool _listRequested;
		private bool _busy;
		private float _busyDeadline;
		private bool _restartPending;
		private float _restartAt;
		private float _noticeUntil;
		private string _notice = string.Empty;
		private string _summary = "正在读取存档列表…";
		private bool _resetScrollNextFrame;
		private string _pendingDeleteLabel = string.Empty;
		private float _pendingDeleteUntil;

		/// <summary>一条 mark 的客户端样子，字段顺序对应服务端 GmSaveWire 的 #id|label|... 行。</summary>
		private sealed class MarkRow
		{
			public long Id;
			public string Label = string.Empty;
			public long CreatedAt;
			public int Level;
			public int Quests;
			public bool Readable;
		}

		/// <summary>由 ConsoleManager 调用：建面板、拼控件，先关着，等用户点页签。</summary>
		public static UISaveConsole Create(Transform parent, GameObject bgTemplate, GameObject buttonTemplate, UIPanel panelTemplate)
		{
			GameObject go = new GameObject("8 SaveConsole");
			// 官方每个控制台页（7 ServerConsole / 1 TitanConsole 等）的根节点都自带一个 UIPanel 且 layer=9(UI)。
			// NGUI 的 UISprite/UILabel 只把顶点填进「最近的祖先 UIPanel」：本页是运行时新建的，
			// 若不补 UIPanel，UIWidget.CreatePanel() 会走到 UIPanel.Find(createIfMissing:true)
			// 跑到 UI Root 下抓一个不相干的 panel（或另建 UI Root/Camera），结果页签在、内容全画不出来（空白页）。
			go.layer = bgTemplate != null ? bgTemplate.layer : 9;
			go.transform.SetParent(parent, worldPositionStays: false);
			go.transform.localPosition = Vector3.zero;
			go.transform.localRotation = Quaternion.identity;
			go.transform.localScale = Vector3.one;
			UIPanel panel = go.AddComponent<UIPanel>();
			if (panelTemplate != null)
			{
				// 跟其它控制台页的 panel 同级同参（各页互斥显示，同 depth 不会打架）
				panel.depth = panelTemplate.depth;
				panel.clipping = panelTemplate.clipping;
				panel.alpha = panelTemplate.alpha;
				panel.sortingOrder = panelTemplate.sortingOrder;
			}
			else
			{
				panel.depth = UIPanel.nextUnusedDepth;
			}
			// 先在 inactive 状态下拼控件再整体亮出来：这页根节点默认是关着的（等用户点页签才 SetActive(true)），
			// 克隆模板也在 inactive 层级下，所以找 UILabel 走 FindLabel() 递归遍历（老版 Unity 的 GetComponentInChildren 找不到 inactive 对象）。
			go.SetActive(false);
			UISaveConsole ui = go.AddComponent<UISaveConsole>();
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
			// 模板是从别的页签拷来的，深度值不一定还保序；本页显式分层：底图 0 < 按钮 5/6 < 文字 10。
			UISprite bgSprite = bg.GetComponent<UISprite>();
			if (bgSprite != null)
			{
				bgSprite.depth = 0;
			}

			_title = MakeText(buttonTemplate, "Title", new Vector3(0f, 264f, 0f), 740, 34, 30,
				NGUIText.Alignment.Center, "存档 / 读档", Color.white);
			_hint = MakeText(buttonTemplate, "Hint", new Vector3(0f, 220f, 0f), 740, 48, 16,
				NGUIText.Alignment.Center,
				"点「新建存档」保存当前进度（档位数量不限）；每行可读档、覆盖或删除，读档后自动回登录页重新进入\n" +
				"导出/导入文件在 Android/data/com.bilibili.xzgj.offline/files/StartTrackSaves（导入取最新一份）",
				new Color(0.85f, 0.9f, 1f));

			BuildList(panelTemplate);

			_empty = MakeText(buttonTemplate, "Empty", new Vector3(0f, ListCenterY, 0f), 740, 44, 19,
				NGUIText.Alignment.Center, "还没有存档，点下方「新建存档」保存当前进度",
				new Color(0.85f, 0.9f, 1f));
			if (_empty != null)
			{
				_empty.gameObject.SetActive(false);
			}

			AddBottomButton("NewSave", new Vector3(-190f, -154f, 0f), "新建存档", 170f, OnClickNewSave);
			AddBottomButton("Export", new Vector3(0f, -154f, 0f), "导出存档", 170f, OnClickExport);
			AddBottomButton("Import", new Vector3(190f, -154f, 0f), "导入存档", 170f, OnClickImport);

			_status = MakeText(buttonTemplate, "Status", new Vector3(0f, -208f, 0f), 740, 66, 18,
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

		private void AddBottomButton(string name, Vector3 pos, string text, float width, Action onClick)
		{
			GameObject go = MakeButton(transform, name, pos, text, width, 38f, 21);
			UIButton btn = go.GetComponent<UIButton>();
			if (btn != null)
			{
				EventDelegate.Add(btn.onClick, delegate
				{
					if (onClick != null)
					{
						onClick();
					}
				});
			}
		}

		/// <summary>递归找根节点或其子节点的 UILabel；不依赖 GetComponentInChildren 的 active 限制（本页此时是 inactive 的）。</summary>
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

		private GameObject MakeButton(Transform parent, string name, Vector3 pos, string text, float width, float height, int fontSize)
		{
			GameObject go = Instantiate(_buttonTemplate) as GameObject;
			go.name = name;
			go.transform.SetParent(parent, worldPositionStays: false);
			go.transform.localPosition = pos;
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
				// 模板 enter_btn 的 Label 用的是 ResizeFreely（宽度文字一变就被重算成文字宽度，UILabel 此时
				// 被当成“水平/垂直锚定”，改 width/height 走 NGUIMath.AdjustWidget 顺手挪 transform，文字就会漂）。
				// 这里改成固定尺寸框：先定 overflow，再定 pivot / 位置 / 尺寸，文字就按坐标严丝合缝排版。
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

			// 只借它下面的 UILabel：按钮、贴图、点击碰撞都关掉，免得挡住别的控件或响应点击。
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

			// 本页根节点此刻是 SetActive(false) 状态，克隆出来的模板也在 inactive 层级下：老版 Unity 的
			// GetComponentInChildren 只找 active 对象会直接返回 null（还没有 includeInactive 重载），
			// 后面 label.pivot 就抛 NullReferenceException，整个 InstallSaveConsole 中断，
			// 第 8 个页签根本不会被挂上去（上一版“页签消失”就是这么来的）。所以用 FindLabel 递归找。
			UILabel label = FindLabel(go);
			if (label == null)
			{
				Debug.LogWarning("save console: label template missing on " + buttonTemplate.name);
				return null;
			}
			// 同样：模板 Label 是 ResizeFreely，不改它的话设 width 会把 transform 挪走、text= 又把宽度缩回文字宽，
			// 标题/说明/槽位文字就整片漂到面板外。改成固定框 + ClampContent。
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

		private void CreateRows()
		{
			ClearRows();
			bool empty = _order.Count == 0;
			if (_empty != null)
			{
				_empty.gameObject.SetActive(empty);
			}
			for (int i = 0; i < _order.Count; i++)
			{
				_rowObjects.Add(CreateRow(i, _marks[_order[i]]));
			}
			_summary = empty ? "还没有存档，点「新建存档」保存当前进度" : ("共 " + _order.Count + " 个存档");
			RefreshStatus();
			_resetScrollNextFrame = true;
			ResetScroll();
		}

		private void ClearRows()
		{
			for (int i = 0; i < _rowObjects.Count; i++)
			{
				if (_rowObjects[i] != null)
				{
					_rowObjects[i].SetActive(false);
					Destroy(_rowObjects[i]);
				}
			}
			_rowObjects.Clear();
		}

		private GameObject CreateRow(int index, MarkRow row)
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
			UIButton rowButton = go.GetComponent<UIButton>();
			if (rowButton != null)
			{
				rowButton.enabled = false;
			}
			AttachScroll(go);
			UILabel label = FindLabel(go);
			if (label != null)
			{
				label.overflowMethod = UILabel.Overflow.ClampContent;
				label.pivot = UIWidget.Pivot.Left;
				label.alignment = NGUIText.Alignment.Left;
				label.width = 380;
				label.height = (int)RowHeight - 2;
				label.transform.localPosition = new Vector3(-RowWidth * 0.5f + 8f, 0f, 0f);
				label.fontSize = 20;
				label.depth = 2;
				label.color = Color.white;
				label.text = RowText(row);
			}
			string rowLabel = row.Label;
			CreateRowButton(go, "Load", new Vector3(82f, 0f, 0f), "读档", delegate
			{
				OnClickLoad(rowLabel);
			});
			CreateRowButton(go, "Save", new Vector3(177f, 0f, 0f), "覆盖", delegate
			{
				OnClickOverwrite(rowLabel);
			});
			CreateRowButton(go, "Del", new Vector3(272f, 0f, 0f), "删除", delegate
			{
				OnClickDelete(rowLabel);
			});
			return go;
		}

		private void CreateRowButton(GameObject rowGo, string name, Vector3 pos, string text, Action onClick)
		{
			GameObject go = MakeButton(rowGo.transform, name, pos, text, 90f, 36f, 18);
			AttachScroll(go);
			UIButton btn = go.GetComponent<UIButton>();
			if (btn != null)
			{
				EventDelegate.Add(btn.onClick, delegate
				{
					if (onClick != null)
					{
						onClick();
					}
				});
			}
		}

		private static string RowText(MarkRow row)
		{
			if (row == null)
			{
				return string.Empty;
			}
			if (!row.Readable)
			{
				return row.Label + "  （不可读）";
			}
			return row.Label + "  " + FormatTime(row.CreatedAt) + "   Lv." + row.Level + "  任务" + row.Quests;
		}

		private void AttachScroll(GameObject go)
		{
			UIEventListener listener = UIEventListener.Get(go);
			listener.onPress = OnScrollPress;
			listener.onDrag = OnScrollDrag;
			listener.onScroll = OnScrollScroll;
		}

		private void OnScrollPress(GameObject go, bool pressed)
		{
			if (_scroll != null)
			{
				_scroll.Press(pressed);
			}
		}

		private void OnScrollDrag(GameObject go, Vector2 delta)
		{
			if (_scroll != null)
			{
				_scroll.Drag();
			}
		}

		private void OnScrollScroll(GameObject go, float delta)
		{
			if (_scroll != null)
			{
				_scroll.Scroll(delta);
			}
		}

		private void ResetScroll()
		{
			if (_scroll != null && NGUITools.GetActive(_scroll.gameObject))
			{
				_scroll.InvalidateBounds();
				_scroll.ResetPosition();
			}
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
			// 每次亮出来都向服务端要一次最新的存档列表。
			_listRequested = false;
			_busy = false;
			_restartPending = false;
			_pendingDeleteLabel = string.Empty;
			_resetScrollNextFrame = true;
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
				_summary = "正在读取存档列表…";
				RefreshStatus();
				Send("list");
			}

			if (_busy && Time.unscaledTime >= _busyDeadline)
			{
				_busy = false;
				Notice("服务器没有回应，请再试一次");
			}

			if (_restartPending && Time.unscaledTime >= _restartAt)
			{
				_restartPending = false;
				CommonUtil.RestartGame();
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

		private void Send(string sub, string arg = null)
		{
			List<string> args = new List<string>();
			args.Add(sub);
			if (arg != null)
			{
				args.Add(arg);
			}
			ServerRpc.PlayerGmServerCmd(GmCommand, args);
		}

		private string NextSlotLabel()
		{
			for (int n = 1; n < 10000; n++)
			{
				string label = SlotPrefix + n;
				if (!_marks.ContainsKey(label))
				{
					return label;
				}
			}
			return SlotPrefix + DateTime.Now.ToString("HHmmss");
		}

		private void OnClickNewSave()
		{
			if (_busy)
			{
				Notice("上一个操作还在处理，请稍等");
				return;
			}
			string label = NextSlotLabel();
			_busy = true;
			_busyDeadline = Time.unscaledTime + RequestTimeout;
			Notice("正在把当前进度存到 " + label + " …");
			Send("put", label);
		}

		private void OnClickOverwrite(string label)
		{
			if (_busy)
			{
				Notice("上一个操作还在处理，请稍等");
				return;
			}
			_busy = true;
			_busyDeadline = Time.unscaledTime + RequestTimeout;
			Notice("正在覆盖 " + label + " …");
			Send("put", label);
		}

		private void OnClickLoad(string label)
		{
			if (_busy)
			{
				Notice("上一个操作还在处理，请稍等");
				return;
			}
			MarkRow row;
			if (!_marks.TryGetValue(label, out row) || row == null)
			{
				Notice(label + " 还没有存档");
				return;
			}
			if (!row.Readable)
			{
				Notice(label + " 存档格式不可读，无法读档");
				return;
			}
			_busy = true;
			_busyDeadline = Time.unscaledTime + RequestTimeout;
			Notice("正在读档 " + label + " …");
			Send("load", label);
		}

		private void OnClickDelete(string label)
		{
			if (_busy)
			{
				Notice("上一个操作还在处理，请稍等");
				return;
			}
			if (_pendingDeleteLabel != label || Time.unscaledTime > _pendingDeleteUntil)
			{
				_pendingDeleteLabel = label;
				_pendingDeleteUntil = Time.unscaledTime + DeleteConfirmSeconds;
				Notice("再点一次「删除」确认删除 " + label);
				return;
			}
			_pendingDeleteLabel = string.Empty;
			_busy = true;
			_busyDeadline = Time.unscaledTime + RequestTimeout;
			Notice("正在删除 " + label + " …");
			Send("del", label);
		}

		private void OnClickExport()
		{
			if (_busy)
			{
				Notice("上一个操作还在处理，请稍等");
				return;
			}
			_busy = true;
			_busyDeadline = Time.unscaledTime + RequestTimeout;
			Notice("正在导出当前存档…");
			Send("export");
		}

		private void OnClickImport()
		{
			if (_busy)
			{
				Notice("上一个操作还在处理，请稍等");
				return;
			}
			_busy = true;
			_busyDeadline = Time.unscaledTime + RequestTimeout;
			Notice("正在导入最新的导出文件…");
			Send("import");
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
			string arg = recv.Inputs != null && recv.Inputs.Count > 1 ? recv.Inputs[1] : string.Empty;

			if (sub == "list")
			{
				_marks.Clear();
				_order.Clear();
				for (int i = 0; i < outputs.Count; i++)
				{
					MarkRow row = ParseMark(outputs[i]);
					if (row != null && !_marks.ContainsKey(row.Label))
					{
						_marks[row.Label] = row;
						_order.Add(row.Label);
					}
				}
				CreateRows();
			}
			else if (sub == "put")
			{
				_busy = false;
				MarkRow row = outputs.Count > 0 ? ParseMark(outputs[0]) : null;
				if (recv.Success && row != null)
				{
					_marks[row.Label] = row;
					_order.Remove(row.Label);
					_order.Insert(0, row.Label);
					CreateRows();
					Notice("已存档到 " + row.Label + "（" + FormatTime(row.CreatedAt) + "）");
				}
				else
				{
					Notice("存档失败：" + Join(outputs));
				}
			}
			else if (sub == "load")
			{
				_busy = false;
				if (recv.Success)
				{
					Notice("读档成功（" + arg + "），即将回到登录页…");
					_restartPending = true;
					_restartAt = Time.unscaledTime + RestartDelay;
				}
				else
				{
					Notice("读档失败：" + Join(outputs));
				}
			}
			else if (sub == "del")
			{
				_busy = false;
				if (!recv.Success)
				{
					Notice("删除失败：" + Join(outputs));
				}
				else
				{
					_marks.Remove(arg);
					_order.Remove(arg);
					CreateRows();
					Notice("已删除 " + arg);
				}
			}
			else if (sub == "export")
			{
				_busy = false;
				if (recv.Success)
				{
					Notice("已导出：" + Join(outputs), 12f);
				}
				else
				{
					Notice("导出失败：" + Join(outputs), 12f);
				}
			}
			else if (sub == "import")
			{
				_busy = false;
				if (recv.Success)
				{
					Notice("导入成功（" + Join(outputs) + "），即将回到登录页…", 12f);
					_restartPending = true;
					_restartAt = Time.unscaledTime + RestartDelay;
				}
				else
				{
					Notice("导入失败：" + Join(outputs), 12f);
				}
			}
		}

		private void RefreshStatus()
		{
			if (_status == null)
			{
				return;
			}
			if (!string.IsNullOrEmpty(_notice) && !string.IsNullOrEmpty(_summary))
			{
				_status.text = _notice + "\n" + _summary;
			}
			else
			{
				_status.text = !string.IsNullOrEmpty(_notice) ? _notice : _summary;
			}
		}

		private void Notice(string message, float seconds = NoticeSeconds)
		{
			_notice = message ?? string.Empty;
			_noticeUntil = Time.unscaledTime + seconds;
			RefreshStatus();
		}

		private static MarkRow ParseMark(string text)
		{
			if (string.IsNullOrEmpty(text) || text[0] != '#')
			{
				return null;
			}
			string[] parts = text.Substring(1).Split('|');
			if (parts.Length < 7)
			{
				return null;
			}
			MarkRow row = new MarkRow();
			if (!long.TryParse(parts[0], out row.Id))
			{
				return null;
			}
			row.Label = parts[1];
			long.TryParse(parts[2], out row.CreatedAt);
			int.TryParse(parts[3], out row.Level);
			int.TryParse(parts[4], out row.Quests);
			row.Readable = parts[6] == "1";
			return row;
		}

		private static string Join(List<string> outputs)
		{
			return outputs != null && outputs.Count > 0 ? string.Join(" | ", outputs.ToArray()) : "无返回";
		}

		private static string FormatTime(long unixSeconds)
		{
			if (unixSeconds <= 0)
			{
				return "-";
			}
			DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			return epoch.AddSeconds(unixSeconds).ToLocalTime().ToString("MM-dd HH:mm");
		}
	}
}
