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
	/// GM 控制台的一页「存档 / 读档」：三个固定槽位，把当前账号在服务端的整份存档（save 库里的
	/// aggregate）拍成 save_snapshot 里的 mark，之后可以一键读回那个时刻。
	///
	/// 官方 Prefab（ngui_ConsoleManager）里没有这一页，所以整页是运行时拼的：页根自己挂一个 UIPanel
	/// （官方每页根节点都带 UIPanel+layer 9，缺了它 NGUI 控件找不到 panel 就整页空白），背景拷
	/// 7 ServerConsole/Sprite_bg，按钮拷 1 TitanConsole/Console/enter_btn，标题/说明/状态文字也用
	/// 同一个按钮克隆，把 UIButton、UISprite、BoxCollider 关掉，只留它下面那个 UILabel。
	///
	/// 服务端协议是 GM 通道的 `save list / save put &lt;槽位&gt; / save load &lt;槽位&gt;`（见
	/// StarTrack.Server 的 GmChannel.cs 与 GameSession.Gm.cs），回复走 S2C_PlayerGm，客户端由
	/// PlayerGm.OnRecvServerGmCmd 派发 GmEvent(type=2)，这一页监听它刷新文字。
	/// 读档成功后服务端已经是回滚后的状态，客户端数据是旧的，所以这里等一小会儿再
	/// CommonUtil.RestartGame() 回登录页重新进入。
	/// </summary>
	public class UISaveConsole : MonoBehaviour
	{
		public const int SlotCount = 3;

		private const string GmCommand = "save";
		private const string SlotPrefix = "槽位";
		private const float RequestTimeout = 8f;
		private const float RestartDelay = 1.5f;
		private const float NoticeSeconds = 6f;

		private UILabel _title;
		private UILabel _hint;
		private UILabel _status;
		private readonly UILabel[] _slotInfo = new UILabel[SlotCount];

		private readonly Dictionary<string, MarkRow> _marks = new Dictionary<string, MarkRow>();
		private bool _subscribed;
		private bool _listRequested;
		private bool _busy;
		private float _busyDeadline;
		private bool _restartPending;
		private float _restartAt;
		private float _noticeUntil;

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
			ui.Build(bgTemplate, buttonTemplate);
			return ui;
		}

		private void Build(GameObject bgTemplate, GameObject buttonTemplate)
		{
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

			_title = MakeText(buttonTemplate, "Title", new Vector3(0f, 262f, 0f), 720, 34, 24,
				NGUIText.Alignment.Center, "存档 / 读档", Color.white);
			_hint = MakeText(buttonTemplate, "Hint", new Vector3(0f, 226f, 0f), 720, 46, 15,
				NGUIText.Alignment.Center,
				"点「存档」把当前账号进度存进槽位（再存会覆盖）；点「读档」回到那个时刻，之后自动回登录页重新进入\n" +
				"导出/导入文件在 Android/data/com.bilibili.xzgj.offline/files/StartTrackSaves（导入取最新一份）",
				new Color(0.85f, 0.9f, 1f));

			for (int i = 0; i < SlotCount; i++)
			{
				float y = 166f - i * 78f;
				_slotInfo[i] = MakeText(buttonTemplate, "Slot" + (i + 1), new Vector3(-340f, y, 0f), 420, 34, 18,
					NGUIText.Alignment.Left, string.Empty, Color.white);

				int slot = i;
				if (_slotInfo[i] != null)
				{
					_slotInfo[i].text = SlotPrefix + (slot + 1) + "：…";
				}

				GameObject saveGo = MakeButton(buttonTemplate, "Save" + (i + 1), new Vector3(180f, y, 0f), "存档" + (slot + 1));
				UIButton saveBtn = saveGo.GetComponent<UIButton>();
				if (saveBtn != null)
				{
					EventDelegate.Add(saveBtn.onClick, delegate
					{
						OnClickSave(slot);
					});
				}

				GameObject loadGo = MakeButton(buttonTemplate, "Load" + (i + 1), new Vector3(305f, y, 0f), "读档" + (slot + 1));
				UIButton loadBtn = loadGo.GetComponent<UIButton>();
				if (loadBtn != null)
				{
					EventDelegate.Add(loadBtn.onClick, delegate
					{
						OnClickLoad(slot);
					});
				}
			}

			GameObject exportGo = MakeButton(buttonTemplate, "Export", new Vector3(-85f, -46f, 0f), "导出存档", 150f);
			UIButton exportBtn = exportGo.GetComponent<UIButton>();
			if (exportBtn != null)
			{
				EventDelegate.Add(exportBtn.onClick, delegate
				{
					OnClickExport();
				});
			}

			GameObject importGo = MakeButton(buttonTemplate, "Import", new Vector3(85f, -46f, 0f), "导入存档", 150f);
			UIButton importBtn = importGo.GetComponent<UIButton>();
			if (importBtn != null)
			{
				EventDelegate.Add(importBtn.onClick, delegate
				{
					OnClickImport();
				});
			}

			_status = MakeText(buttonTemplate, "Status", new Vector3(0f, -112f, 0f), 720, 80, 16,
				NGUIText.Alignment.Center, string.Empty, new Color(1f, 0.95f, 0.6f));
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

		private GameObject MakeButton(GameObject buttonTemplate, string name, Vector3 pos, string text, float width = 100f)
		{
			GameObject go = Instantiate(buttonTemplate) as GameObject;
			go.name = name;
			go.transform.SetParent(transform, worldPositionStays: false);
			go.transform.localPosition = pos;
			UISprite sprite = go.GetComponent<UISprite>();
			if (sprite != null)
			{
				sprite.width = (int)width;
				sprite.height = 34;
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
				label.height = 34;
				label.fontSize = 18;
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

		private void OnEnable()
		{
			// 每次亮出来都向服务端要一次最新的槽位列表。
			_listRequested = false;
			_busy = false;
			_restartPending = false;
		}

		private void Update()
		{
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
				if (_status != null)
				{
					_status.text = string.Empty;
				}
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

		private void OnClickSave(int slot)
		{
			if (_busy)
			{
				Notice("上一个操作还在处理，请稍等");
				return;
			}
			string label = SlotPrefix + (slot + 1);
			_busy = true;
			_busyDeadline = Time.unscaledTime + RequestTimeout;
			Notice("正在把当前进度存到 " + label + " …");
			Send("put", label);
		}

		private void OnClickLoad(int slot)
		{
			if (_busy)
			{
				Notice("上一个操作还在处理，请稍等");
				return;
			}
			string label = SlotPrefix + (slot + 1);
			MarkRow row;
			if (!_marks.TryGetValue(label, out row) || row == null)
			{
				Notice(label + " 还没有存档，先点「存档" + (slot + 1) + "」");
				return;
			}
			_busy = true;
			_busyDeadline = Time.unscaledTime + RequestTimeout;
			Notice("正在读档 " + label + " …");
			Send("load", label);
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
				for (int i = 0; i < outputs.Count; i++)
				{
					MarkRow row = ParseMark(outputs[i]);
					if (row != null)
					{
						_marks[row.Label] = row;
					}
				}
				RefreshSlots();
			}
			else if (sub == "put")
			{
				_busy = false;
				MarkRow row = outputs.Count > 0 ? ParseMark(outputs[0]) : null;
				if (recv.Success && row != null)
				{
					_marks[row.Label] = row;
					RefreshSlots();
					Notice("已存档到 " + arg + "（" + FormatTime(row.CreatedAt) + "）");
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
				else if (recv.Inputs != null && recv.Inputs.Count > 1)
				{
					_marks.Remove(recv.Inputs[1]);
					RefreshSlots();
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

		private void RefreshSlots()
		{
			for (int i = 0; i < SlotCount; i++)
			{
				if (_slotInfo[i] == null)
				{
					continue;
				}
				string label = SlotPrefix + (i + 1);
				MarkRow row;
				if (_marks.TryGetValue(label, out row) && row != null && row.Readable)
				{
					_slotInfo[i].text = label + "：" + FormatTime(row.CreatedAt) + "   Lv." + row.Level +
						"   任务" + row.Quests;
				}
				else
				{
					_slotInfo[i].text = label + "：空（点右侧「存档" + (i + 1) + "」保存当前进度）";
				}
			}
		}

		private void Notice(string message, float seconds = NoticeSeconds)
		{
			if (_status != null)
			{
				_status.text = message;
			}
			_noticeUntil = Time.unscaledTime + seconds;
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