using System;
using System.Collections.Generic;
using Game.Common;
using Game.Core.Common;
using Game.Core.Extension;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.RewardReport;
using Game.Player.LoginBonus;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Panel
{
	public class PanelRewardReport : PanelBase
	{
		private const string c_cover_click_name = "_CoverClick";

		private const string c_bg_sprite_obj_name = "Sprite_bgFrame";

		private static Vector3 c_v3_cover_size = new Vector3(2400f, 2000f, 1f);

		[SerializeField]
		private UIButton _btnConfirm;

		[SerializeField]
		private UIPlayTween _ptEnter;

		[SerializeField]
		private UIPlayTween _ptLeave;

		[SerializeField]
		private List<ReportTypeSetting> _reportType;

		private Dictionary<ReportType, int> _reportTypeLookUp;

		private List<UIRewardReportItem> _rewardReportItemList;

		private Action _confirmCallback;

		private bool _isPlaying;

		private Queue<CReportData> _reportDataQueue = new Queue<CReportData>();

		protected override void OnPanelAwake()
		{
			UIEventListener uIEventListener = UIEventListener.Get(_btnConfirm.gameObject);
			if ((bool)uIEventListener)
			{
				uIEventListener.onClick = ConfirmButtonOnClick;
			}
			OnInitAddPassCover();
		}

		protected override void OnPanelStart()
		{
		}

		protected override void OnPanelEnable(object[] customParameters)
		{
		}

		protected override void OnPanelDisable()
		{
		}

		protected override void OnPanelDestroy()
		{
			if (!GameRuntime.IsShuttingDown)
			{
				ResetRewardReportItems();
				_rewardReportItemList = null;
			}
		}

		public void ShowRewardReport(CReportData reportData)
		{
			if (_isPlaying)
			{
				_reportDataQueue.Enqueue(reportData);
				return;
			}
			InitReportTypeSettings();
			_confirmCallback = reportData.ConfirmCallback;
			for (int i = 0; i < _reportType.Count; i++)
			{
				_reportType[i].board.gameObject.SetGoActive(bActive: false);
			}
			ShowRewardReportItems(reportData);
			_isPlaying = true;
			_ptEnter.Play(forward: true);
		}

		private void OnConfirmLeaveFinishDo()
		{
			if (_confirmCallback != null)
			{
				_confirmCallback.SafeInvoke();
				_confirmCallback = null;
			}
			_isPlaying = false;
			if (_reportDataQueue.Count == 0)
			{
				BR.GCorePanelMgr.ClosePanel("panel_reward_report");
			}
			else
			{
				ShowRewardReport(_reportDataQueue.Dequeue());
			}
		}

		private void ConfirmButtonOnClick(GameObject go)
		{
			EventDelegate.Add(_ptLeave.onFinished, OnConfirmLeaveFinishDo, oneShot: true);
			_ptLeave.Play(forward: true);
		}

		private void OnInitAddPassCover()
		{
			Transform transform = base.transform.FindChild("Sprite_bgFrame");
			UISprite uISprite = null;
			if ((bool)transform)
			{
				uISprite = transform.GetComponent<UISprite>();
			}
			if (!transform || !uISprite)
			{
				if (BR.GDeveLog)
				{
					Debug.LogWarning("背景物件沒找到(可能物件異動)，建立全畫面關閉遮罩失敗了");
				}
				return;
			}
			UIEventListener uIEventListener = null;
			Transform transform2 = base.transform.FindChild("_CoverClick");
			if (!transform2)
			{
				GameObject gameObject = new GameObject("_CoverClick");
				base.transform.AddChild(gameObject.transform, resetLocal: true);
				gameObject.SetLayer(base.gameObject.layer);
				BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
				boxCollider.isTrigger = true;
				boxCollider.size = c_v3_cover_size;
				boxCollider.enabled = true;
				UIWidget orAddComponent = gameObject.GetOrAddComponent<UIWidget>();
				orAddComponent.depth = uISprite.depth + 1;
				uIEventListener = gameObject.AddComponent<UIEventListener>();
			}
			else
			{
				uIEventListener = transform2.gameObject.GetOrAddComponent<UIEventListener>();
			}
			uIEventListener.onClick = ConfirmButtonOnClick;
		}

		private void ShowRewardReportItems(CReportData reportData)
		{
			ResetRewardReportItems();
			ReportTypeSetting reportTypeSetting = GetReportTypeSetting(reportData.Type);
			if (reportTypeSetting == null)
			{
				Log.Warn("Invalid report type setting with type {0}", reportData.Type);
				return;
			}
			reportTypeSetting.board.gameObject.SetGoActive(bActive: true);
			for (int i = 0; i < reportData.ItemList.Count; i++)
			{
				AddRewardDetailItem(reportTypeSetting, reportData.ItemList[i], reportData.id);
			}
			if (reportTypeSetting.board.lbMainTitle != null)
			{
				reportTypeSetting.board.lbMainTitle.text = CommonUtil.GetText(reportTypeSetting.mainTitleTextID);
			}
			if (reportTypeSetting.board.lbSubTitle != null)
			{
				reportTypeSetting.board.lbSubTitle.text = ((reportData.OverWriteSubTitle == null) ? CommonUtil.GetText(reportTypeSetting.subTitleTextID) : reportData.OverWriteSubTitle);
			}
			if (reportTypeSetting.board.lbNote != null)
			{
				if (reportTypeSetting.noteTextID != 0)
				{
					reportTypeSetting.board.lbNote.text = CommonUtil.GetText(reportTypeSetting.noteTextID);
				}
				reportTypeSetting.board.lbNote.gameObject.SetGoActive(reportTypeSetting.noteTextID != 0);
			}
			reportTypeSetting.board.grid.Reposition();
			reportTypeSetting.board.scrollView.ResetPosition();
		}

		private void ResetRewardReportItems()
		{
			if (_rewardReportItemList != null)
			{
				for (int i = 0; i < _rewardReportItemList.Count; i++)
				{
					_rewardReportItemList[i].gameObject.SetGoActive(bActive: false);
					UnityEngine.Object.Destroy(_rewardReportItemList[i].gameObject);
				}
				_rewardReportItemList.Clear();
			}
			_rewardReportItemList = new List<UIRewardReportItem>();
		}

		private void AddRewardDetailItem(ReportTypeSetting setting, RRewardReport item, int questID)
		{
			GameObject gameObject = setting.board.grid.gameObject.AddChild(setting.board.item.gameObject);
			UIRewardReportItem component = gameObject.GetComponent<UIRewardReportItem>();
			if (component == null)
			{
				Log.Warn("Can not find component 'UIRewardReportItem' in gameobject");
				return;
			}
			gameObject.SetGoActive(bActive: true);
			float num = 1f;
			R_DesignQuestRow row = RTDesignUtil.QuestForm.GetRow(questID);
			if (1020001 <= row.TriggerOnReward && row.TriggerOnReward <= 1021000)
			{
				if (SingletonBase<PlayerLoginBonus>.Instance.Vip1Enable())
				{
					num += 0.5f;
				}
				if (SingletonBase<PlayerLoginBonus>.Instance.Vip2Enable())
				{
					num += 0.5f;
				}
				if (SingletonBase<PlayerLoginBonus>.Instance.Vip3Enable())
				{
					num += 1f;
				}
			}
			component.SetInfo(item.Type, item.ID, item.Amount, num);
			_rewardReportItemList.Add(component);
		}

		private void InitReportTypeSettings()
		{
			_reportTypeLookUp = new Dictionary<ReportType, int>(ReportTypeComparer.CommInst);
			for (int i = 0; i < _reportType.Count; i++)
			{
				if (!_reportTypeLookUp.ContainsKey(_reportType[i].type))
				{
					_reportTypeLookUp.Add(_reportType[i].type, i);
					continue;
				}
				Log.Warn("Get repeatedly reward report type {0}", _reportType[i].type);
			}
		}

		private ReportTypeSetting GetReportTypeSetting(ReportType type)
		{
			int value = -1;
			if (_reportTypeLookUp.TryGetValue(type, out value))
			{
				return _reportType[value];
			}
			return null;
		}
	}
}
