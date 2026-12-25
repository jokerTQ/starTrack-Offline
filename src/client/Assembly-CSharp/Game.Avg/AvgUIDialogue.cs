using System;
using Game.Core.Res;
using Game.Design;
using Game.Res;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Avg
{
	public sealed class AvgUIDialogue : MonoBehaviour
	{
		[SerializeField]
		private UILabel _leftNameLbl;

		[SerializeField]
		private UILabel _rightNameLbl;

		[SerializeField]
		private UILabel _dialogueLbl;

		[SerializeField]
		private UILabel _dialogueItem;

		[SerializeField]
		private UILabel _dialogueItemTip;

		[SerializeField]
		private UISprite _itemSprite;

		[SerializeField]
		private UISprite _leftNameLblBg;

		public Action TypingFinishCallBack;

		private bool _initDone;

		private ResAgent _resAgent;

		private IResSpec _itemIConSpec;

		private TypewriterEffect _typeWriter;

		public string LeftCharName
		{
			get
			{
				return _leftNameLbl.text;
			}
			set
			{
				SetText(_leftNameLbl, value);
			}
		}

		public string RightCharName
		{
			get
			{
				return _rightNameLbl.text;
			}
			set
			{
				SetText(_rightNameLbl, value);
			}
		}

		public string DialogueString
		{
			get
			{
				return _dialogueLbl.text;
			}
			private set
			{
				_typeWriter = _dialogueLbl.GetComponent<TypewriterEffect>();
				SetText(_dialogueLbl, value);
				_typeWriter.ResetToBeginning();
			}
		}

		public bool IsTyping
		{
			get
			{
				return !(_typeWriter == null) && _typeWriter.isActive;
			}
			private set
			{
			}
		}

		public void FinishTyping()
		{
			if (_typeWriter != null)
			{
				_typeWriter.Finish();
			}
		}

		private void OnEnable()
		{
			Init();
		}

		private void OnDestroy()
		{
			UnInit();
		}

		private void Init()
		{
			if (!_initDone)
			{
				_initDone = true;
				LeftCharName = string.Empty;
				SetText(_dialogueLbl, string.Empty);
				_dialogueItem.gameObject.SetGoActive(bActive: false);
				_dialogueItemTip.gameObject.SetGoActive(bActive: false);
				_itemSprite.gameObject.SetGoActive(bActive: false);
				if (_rightNameLbl != null)
				{
					RightCharName = string.Empty;
					_rightNameLbl.gameObject.SetGoActive(bActive: false);
				}
			}
		}

		private void UnInit()
		{
			if (_initDone)
			{
				_initDone = false;
			}
		}

		public void SetActiveRightName(bool active)
		{
			if (_rightNameLbl != null)
			{
				_rightNameLbl.gameObject.SetGoActive(active);
			}
		}

		public void SetActiveLefttName(bool active)
		{
			if (_leftNameLbl != null)
			{
				_leftNameLbl.gameObject.SetGoActive(active);
			}
		}

		private void modiNGUIFont(UILabel cLab, int iSize)
		{
			if (!cLab || iSize <= 0)
			{
				return;
			}
			if (cLab.bitmapFont != null)
			{
				iSize = Mathf.RoundToInt((float)iSize * 1.5f);
				if (cLab.overflowMethod == UILabel.Overflow.ShrinkContent || cLab.overflowMethod == UILabel.Overflow.ClampContent)
				{
					int num = iSize;
					num = (cLab.useFloatSpacing ? (Mathf.RoundToInt((float)iSize + cLab.floatSpacingY) * 2) : ((iSize + cLab.spacingY) * 2));
					if (cLab.height < num)
					{
						cLab.height = num;
					}
				}
			}
			cLab.fontSize = iSize;
		}

		public void SetNameTextFontSize(int size)
		{
			modiNGUIFont(_leftNameLbl, size);
			modiNGUIFont(_rightNameLbl, size);
		}

		public void SetNameTextColor(Color color)
		{
			if (_leftNameLbl != null)
			{
				_leftNameLbl.color = color;
			}
			if (_rightNameLbl != null)
			{
				_rightNameLbl.color = color;
			}
		}

		public void SetContentFontSize(int size)
		{
			modiNGUIFont(_dialogueLbl, size);
		}

		public void SetContentTextColor(Color color)
		{
			if (_dialogueLbl != null)
			{
				_dialogueLbl.color = color;
			}
		}

		private void SetText(UILabel lbl, string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				lbl.text = string.Empty;
			}
			else
			{
				lbl.text = text;
			}
			if (lbl.gameObject.activeInHierarchy)
			{
				lbl.gameObject.SetGoActive(bActive: true);
			}
		}

		public void RestDialogue()
		{
			LeftCharName = string.Empty;
			DialogueString = string.Empty;
			if (_rightNameLbl != null)
			{
				RightCharName = string.Empty;
				_rightNameLbl.gameObject.SetGoActive(bActive: false);
			}
		}

		public void SetItemAndDialogue(DialogueFrame df)
		{
			SetActiveLefttName(active: false);
			SetActiveRightName(active: false);
			_dialogueItem.gameObject.SetGoActive(bActive: true);
			_dialogueLbl.gameObject.SetGoActive(bActive: false);
			_dialogueItemTip.gameObject.SetGoActive(bActive: true);
			_itemSprite.gameObject.SetGoActive(bActive: true);
			_dialogueItem.text = GetItemName(df.itemID);
			SetItemIconSprite(df.itemIconID);
			DialogueString = _dialogueItem.text + " " + _dialogueItemTip.text;
			FinishTyping();
		}

		public void SetCharAndDialogue(int charID, int dialogueID, DialogueFrame df, bool switchLang, AvgUILog avgUILog = null)
		{
			Init();
			_dialogueLbl.gameObject.SetGoActive(bActive: true);
			if (_leftNameLblBg != null)
			{
				if (charID == 0)
				{
					_leftNameLblBg.gameObject.SetGoActive(bActive: false);
				}
				else
				{
					_leftNameLblBg.gameObject.SetGoActive(bActive: true);
				}
			}
			if (_dialogueItem != null)
			{
				_dialogueItem.gameObject.SetGoActive(bActive: false);
				_dialogueItemTip.gameObject.SetGoActive(bActive: false);
				_itemSprite.gameObject.SetGoActive(bActive: false);
			}
			if (df.charPos == AvgCharPos.Left || _rightNameLbl == null)
			{
				SetActiveLefttName(active: true);
				LeftCharName = ((charID <= 0) ? string.Empty : GetCharFullName(charID));
				SetActiveRightName(active: false);
			}
			else
			{
				SetActiveRightName(active: true);
				RightCharName = ((charID <= 0) ? string.Empty : GetCharFullName(charID));
				SetActiveLefttName(active: false);
			}
			if (charID == 0)
			{
				DialogueString = ((dialogueID <= 0) ? string.Empty : ("[33FF99]" + GetDialogue(dialogueID, switchLang)));
			}
			else
			{
				DialogueString = ((dialogueID <= 0) ? string.Empty : GetDialogue(dialogueID, switchLang));
			}
			if (avgUILog != null)
			{
				avgUILog.AddLog((charID <= 0) ? string.Empty : GetCharFullName(charID), (dialogueID <= 0) ? string.Empty : (((charID != 0) ? string.Empty : "[33FF99]") + GetDialogue(dialogueID, switchLang)));
			}
		}

		public void OnTypingFinish()
		{
			if (TypingFinishCallBack != null)
			{
				TypingFinishCallBack();
			}
		}

		private string GetCharFullName(int charID)
		{
			R_DesignAvgRoleRow row = RTDesignUtil.AvgRoleForm.GetRow(charID);
			if (row.IsAvailable())
			{
				return row.RoleName;
			}
			return string.Empty;
		}

		private void SetItemIconSprite(int itemID)
		{
			if (RTDesignUtil.ItemForm.HasRow(itemID))
			{
				AtlasUtil.LoadAtlas(RTDesignUtil.ItemForm.GetRow(itemID).AvgIcon, _itemSprite);
			}
		}

		private string GetItemName(int itemID)
		{
			R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(itemID);
			if (row.IsAvailable())
			{
				return row.ItemName;
			}
			return string.Empty;
		}

		public string GetDialogue(int dialogueID, bool switchLang)
		{
			string empty = string.Empty;
			if (switchLang)
			{
				return RTDesignUtil.TextForm.GetText(dialogueID);
			}
			return RTDesignUtil.TextForm.GetText(dialogueID);
		}

		private void CBItemIcon()
		{
			if (_itemSprite != null)
			{
				_itemSprite.atlas = _resAgent.GetObject<UIAtlas>(_itemIConSpec);
			}
			_itemSprite.gameObject.SetGoActive(bActive: false);
		}

		private void LoadItemIcon()
		{
			GameObject gameObject = GameObject.Find("DialogueResAgent");
			if (gameObject == null)
			{
				_resAgent = new GameObject("DialogueResAgent").AddComponent<ResAgent>();
			}
			else
			{
				_resAgent = GameObject.Find("DialogueResAgent").GetComponent<ResAgent>();
			}
			ResAgent resAgent = _resAgent;
			resAgent.CallBack = (Action)Delegate.Combine(resAgent.CallBack, new Action(CBItemIcon));
			string path = "item/ui_item";
			AtlasResCmd atlasResCmd = new AtlasResCmd(path);
			_itemIConSpec = atlasResCmd.Spec;
			if (!_resAgent.IsAgentExecuting)
			{
				_resAgent.AddCommand(atlasResCmd);
				_resAgent.ExecuteAllCmd(0f);
			}
		}
	}
}
