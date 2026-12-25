using System;
using System.Collections.Generic;
using Game.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.RewardReport;
using Game.Gui.Dungeon.Complete;
using Game.Player.Currency;
using Game.Player.Dungeon;
using MovementEffects;
using UnityEngine;

namespace Game.Gui.Component.Dungeon.Complete
{
	public class UICompleteRecord : MonoBehaviour
	{
		private const float _MOTION_TIME_INTERVAL = 0.4f;

		[SerializeField]
		private UIGrid _recordGrid;

		[SerializeField]
		private UIbgRecordPart _labelKill;

		[SerializeField]
		private UIbgRecordPart _labelTreasure;

		[SerializeField]
		private UIbgRecordPart _labelQuest;

		[SerializeField]
		private UIbgRecordPart _labelTimeLimit;

		[SerializeField]
		private UIbgRecordPart _labelNoCasualty;

		[SerializeField]
		private UIbgRecordPart _labelNoContinue;

		[SerializeField]
		private UIbgRecordPart _labelTrapInteract;

		[SerializeField]
		private ResultObtainResourceItem _obtainResourceItemPrefab;

		[SerializeField]
		private UIGrid _obtainResourceItemGrid;

		[SerializeField]
		private GameObject _noObtainResourceFlag;

		[SerializeField]
		private UIClick _infoBtn;

		private RewardHolder _rewardHolder;

		private ResultData _resultData;

		private float _countTime;

		private UIPlayTween[] _queuePlay;

		private int _queuePlayCount;

		private List<RRewardReport> _rankRewardItems;

		private List<ResultObtainResourceItem> _obtainResources = new List<ResultObtainResourceItem>();

		public Action PlayEnd { get; set; }

		public RewardHolder ResultHolder
		{
			get
			{
				return _rewardHolder;
			}
			set
			{
				_rewardHolder = value;
				InitRecord();
			}
		}

		private void OnEnable()
		{
			_infoBtn.Event.AddListener(1, OnClickInfoBtn);
		}

		private void OnDisable()
		{
			_infoBtn.Event.RemoveListener(1, OnClickInfoBtn);
		}

		private void OnDestroy()
		{
			CleanList();
		}

		public void PlayReport()
		{
			_countTime = 9999f;
			_queuePlayCount = 0;
			Timing.RunCoroutine(PlayBattleReport());
		}

		private void OnClickInfoBtn(UIClickEvent evt)
		{
			if (_rankRewardItems != null)
			{
				RewardUtil.ShowRewards(_rankRewardItems, string.Empty, ReportType.AchievementAllReceive);
			}
		}

		private void InitRecord()
		{
			_resultData = _rewardHolder.Data;
			_rankRewardItems = _rewardHolder.RankGiftInfo.GetReportItems();
			_infoBtn.gameObject.SetActive(_rankRewardItems.Count > 0);
			SetRecordPartInt(_labelKill, _resultData.Mob);
			SetRecordPartInt(_labelTreasure, _resultData.Salvage);
			SetRecordPartInt(_labelQuest, _resultData.Quest);
			SetRecordPartInt(_labelTimeLimit, _resultData.Boss);
			SetRecordPartText(_labelNoCasualty, _resultData.Perfect);
			SetRecordPartText(_labelNoContinue, _resultData.Continue);
			SetRecordPartOnlyCount(_labelTrapInteract, _resultData.TrapInteract);
			_queuePlay = GetComponentsInChildren<UIPlayTween>();
			for (int i = 0; i < _queuePlay.Length; i++)
			{
				UILabel component = _queuePlay[i].GetComponent<UILabel>();
				if (component != null)
				{
					component.color = new Color(component.color.r, component.color.g, component.color.g, 0f);
				}
			}
			_recordGrid.repositionNow = true;
			InitObtainResourceList();
		}

		private void SetRecordPartOnlyCount(UIbgRecordPart uiRecordPart, List<int> count)
		{
			if (count != null)
			{
				if (count[0] == 0)
				{
					uiRecordPart.gameObject.SetActive(value: false);
					return;
				}
				uiRecordPart.gameObject.SetActive(value: true);
				uiRecordPart.LabelValue.text = count[1].ToString();
				uiRecordPart.LabelValue.color = ((count[1] != 0 && count[0] != 0) ? LabelSpriteColor.DARK_RED : LabelSpriteColor.GRAY_BLUE);
			}
			else
			{
				uiRecordPart.gameObject.SetActive(value: false);
			}
		}

		private void SetRecordPartInt(UIbgRecordPart uiRecordPart, List<int> count)
		{
			if (count != null)
			{
				uiRecordPart.gameObject.SetActive(value: true);
				uiRecordPart.LabelValue.text = count[1] + "/" + count[0];
				if (count[1] < count[0])
				{
					uiRecordPart.LabelValue.color = LabelSpriteColor.DARK_RED;
				}
				else
				{
					uiRecordPart.LabelValue.color = LabelSpriteColor.GRAY_BLUE;
				}
			}
			else
			{
				uiRecordPart.gameObject.SetActive(value: false);
			}
		}

		private void SetRecordPartText(UIbgRecordPart uiRecordPart, List<int> count)
		{
			if (count != null)
			{
				uiRecordPart.gameObject.SetActive(value: true);
				if (count[1] < count[0])
				{
					uiRecordPart.LabelValue.text = RTDesignUtil.TextForm.GetText(699999);
					uiRecordPart.LabelValue.color = LabelSpriteColor.DARK_RED;
				}
				else
				{
					uiRecordPart.LabelValue.text = RTDesignUtil.TextForm.GetText(699998);
					uiRecordPart.LabelValue.color = LabelSpriteColor.GRAY_BLUE;
				}
			}
			else
			{
				uiRecordPart.gameObject.SetActive(value: false);
			}
		}

		private IEnumerator<float> PlayBattleReport()
		{
			while (_queuePlayCount < _queuePlay.Length)
			{
				if (_countTime > 0.4f)
				{
					UIPlayTween playTween = _queuePlay[_queuePlayCount];
					TweenPosition tp = playTween.GetComponent<TweenPosition>();
					if (tp != null)
					{
						tp.from.y = playTween.transform.localPosition.y;
						tp.to.y = playTween.transform.localPosition.y;
					}
					playTween.Play(forward: true);
					_countTime = 0f;
					_queuePlayCount++;
				}
				else
				{
					_countTime += Time.deltaTime;
				}
				yield return Timing.WaitForOneFrame;
			}
			if (PlayEnd != null)
			{
				PlayEnd();
			}
		}

		private void InitObtainResourceList()
		{
			_noObtainResourceFlag.SetActive(value: false);
			CleanList();
			CreateObtainResourceList();
			if (_obtainResources.Count <= 0)
			{
				_noObtainResourceFlag.SetActive(value: true);
			}
			_obtainResourceItemGrid.Reposition();
		}

		private void CreateObtainResourceList()
		{
			CreateCurrencyList();
			CreateItemList();
			CreateRoleList();
		}

		private void CreateCurrencyList()
		{
			SortedDictionary<int, int> sortedDictionary = new SortedDictionary<int, int>(_resultData.Currencies);
			if (sortedDictionary == null || sortedDictionary.Count <= 0)
			{
				return;
			}
			Array values = Enum.GetValues(typeof(CurrencyType));
			for (int i = 0; i < values.Length; i++)
			{
				object value = values.GetValue(i);
				int key = (int)value;
				if (_resultData.Currencies.ContainsKey(key) && _resultData.Currencies[key] > 0)
				{
					string currencyTextString = CommonUtil.GetCurrencyTextString((CurrencyType)(int)value);
					ResultObtainResourceItem resultObtainResourceItem = (ResultObtainResourceItem)UnityEngine.Object.Instantiate(_obtainResourceItemPrefab);
					resultObtainResourceItem.gameObject.SetActive(value: true);
					resultObtainResourceItem.SetName(currencyTextString);
					resultObtainResourceItem.SetValue(_resultData.Currencies[key]);
					CurrencyUtil.SetCurrencySprite((CurrencyType)(int)value, resultObtainResourceItem.GetSprite());
					_obtainResourceItemGrid.AddChild(resultObtainResourceItem.transform, sort: true);
					resultObtainResourceItem.transform.position = Vector3.zero;
					resultObtainResourceItem.transform.localScale = Vector3.one;
					_obtainResources.Add(resultObtainResourceItem);
				}
			}
		}

		private void CreateItemList()
		{
			Dictionary<int, int> items = _resultData.Items;
			if (items == null || items.Count <= 0)
			{
				return;
			}
			using (Dictionary<int, int>.Enumerator enumerator = items.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value > 0 && RTDesignUtil.ItemForm.HasRow(enumerator.Current.Key))
					{
						R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(enumerator.Current.Key);
						string itemName = row.ItemName;
						ResultObtainResourceItem resultObtainResourceItem = (ResultObtainResourceItem)UnityEngine.Object.Instantiate(_obtainResourceItemPrefab);
						resultObtainResourceItem.gameObject.SetActive(value: true);
						resultObtainResourceItem.SetName(itemName);
						resultObtainResourceItem.SetValue(enumerator.Current.Value);
						resultObtainResourceItem.SetSprite(row.Icon);
						_obtainResourceItemGrid.AddChild(resultObtainResourceItem.transform, sort: true);
						resultObtainResourceItem.transform.position = Vector3.zero;
						resultObtainResourceItem.transform.localScale = Vector3.one;
						_obtainResources.Add(resultObtainResourceItem);
					}
				}
			}
		}

		private void CreateRoleList()
		{
			Dictionary<int, int> roles = _resultData.Roles;
			if (roles == null || roles.Count <= 0)
			{
				return;
			}
			using (Dictionary<int, int>.Enumerator enumerator = roles.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Value > 0 && RTDesignUtil.RoleForm.HasRow(enumerator.Current.Key))
					{
						string text = RTDesignUtil.RoleForm.GetRow(enumerator.Current.Key).Name;
						ResultObtainResourceItem resultObtainResourceItem = (ResultObtainResourceItem)UnityEngine.Object.Instantiate(_obtainResourceItemPrefab);
						resultObtainResourceItem.gameObject.SetActive(value: true);
						resultObtainResourceItem.SetName(text);
						resultObtainResourceItem.SetValue(enumerator.Current.Value);
						resultObtainResourceItem.SetSprite(96);
						_obtainResourceItemGrid.AddChild(resultObtainResourceItem.transform, sort: true);
						resultObtainResourceItem.transform.position = Vector3.zero;
						resultObtainResourceItem.transform.localScale = Vector3.one;
						_obtainResources.Add(resultObtainResourceItem);
					}
				}
			}
		}

		private void CleanList()
		{
			if (_obtainResources.Count > 0)
			{
				for (int i = 0; i < _obtainResources.Count; i++)
				{
					UnityEngine.Object.Destroy(_obtainResources[i].gameObject);
				}
				_obtainResources.Clear();
			}
		}
	}
}
