using System.Collections.Generic;
using Game.Common;
using Game.Core.Extension;
using Game.Core.Res;
using Game.Core.Util;
using Game.Design;
using Game.Res;
using Game.Res.Audio;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.BgmGallery
{
	public class UIBgmGalleryMenu : MonoBehaviour
	{
		[SerializeField]
		private UIBgmGalleryItem[] _items;

		[SerializeField]
		private UIButton _btnNext;

		[SerializeField]
		private UIButton _btnPrevious;

		[SerializeField]
		private UILabel _lbPage;

		[SerializeField]
		private UILabel _lbDesc;

		private ResAgent _resAgent;

		private IResSpec _bgmSpec;

		private int _curPage = 1;

		private List<R_DesignBgmRow> _bgmIDList;

		private void OnEnable()
		{
			Init();
			ShowContent();
		}

		private void OnDisable()
		{
			if (_resAgent != null)
			{
				_resAgent.ReleaseAllRes();
				Object.Destroy(_resAgent.gameObject);
				_resAgent = null;
			}
		}

		private void ButtonNextOnClickAction(GameObject go)
		{
			if (_curPage < GetMaxPage())
			{
				_curPage++;
				ShowContent();
			}
		}

		private void ButtonPreviousOnClickAction(GameObject go)
		{
			if (_curPage > 1)
			{
				_curPage--;
				ShowContent();
			}
		}

		private void GalleryItemOnClickAction(R_DesignBgmRow row)
		{
			if (row.IsAvailable() && row.IsGalleryTriggerPass())
			{
				PlayBgm(row.Id);
			}
		}

		private void GalleryItemOnHoverAction(R_DesignBgmRow row)
		{
			SetDescription(row.IsAvailable() ? row.Id : 0);
		}

		private void Init()
		{
			_resAgent = GameObjectUtil.CreateAndAddComponent<ResAgent>("UIBgmGalleryMenuResObj");
			_btnNext.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonNextOnClickAction;
			_btnPrevious.gameObject.GetOrAddComponent<UIEventListener>().onClick = ButtonPreviousOnClickAction;
			for (int i = 0; i < _items.Length; i++)
			{
				_items[i].SetOnClickAction(GalleryItemOnClickAction);
				_items[i].SetOnHoverAction(GalleryItemOnHoverAction);
			}
		}

		private void ShowContent()
		{
			_bgmIDList = GetBgmList();
			for (int i = 0; i < _items.Length; i++)
			{
				int num = i + (_curPage - 1) * _items.Length;
				if (num >= _bgmIDList.Count)
				{
					_items[i].gameObject.SetGoActive(bActive: false);
					continue;
				}
				_items[i].gameObject.SetGoActive(bActive: true);
				_items[i].SetBgmRowData(_bgmIDList[num]);
			}
			_lbPage.gameObject.SetGoActive(bActive: true);
			_lbPage.text = $"{_curPage}/{GetMaxPage()}";
			_btnNext.gameObject.SetGoActive(_curPage < GetMaxPage());
			_btnPrevious.gameObject.SetGoActive(_curPage > 1);
		}

		private static int FBgmRowCompare(R_DesignBgmRow xRow, R_DesignBgmRow yRow)
		{
			if (xRow.GalleryOrder < yRow.GalleryOrder)
			{
				return -1;
			}
			if (xRow.GalleryOrder == yRow.GalleryOrder)
			{
				return xRow.Id.CompareTo(yRow.Id);
			}
			return 1;
		}

		private List<R_DesignBgmRow> GetBgmList()
		{
			List<R_DesignBgmRow> list = new List<R_DesignBgmRow>();
			foreach (R_DesignBgmRow value in RTDesignUtil.BgmForm.Rows.Values)
			{
				if (value.GalleryEnable)
				{
					list.Add(value);
				}
			}
			list.Sort(FBgmRowCompare);
			return list;
		}

		private int GetMaxPage()
		{
			if (_bgmIDList == null || _bgmIDList.Count <= 0)
			{
				return 1;
			}
			return _bgmIDList.Count / _items.Length + ((_bgmIDList.Count % _items.Length > 0) ? 1 : 0);
		}

		private void SetDescription(int bgmID)
		{
			if (bgmID == 0)
			{
				_lbDesc.text = string.Empty;
			}
			else if (!RTDesignUtil.BgmForm.HasRow(bgmID))
			{
				Log.Warn("Invalid bgm ID {0} detected", bgmID);
			}
			else
			{
				R_DesignBgmRow row = RTDesignUtil.BgmForm.GetRow(bgmID);
				_lbDesc.text = CommonUtil.GetText((!row.IsGalleryTriggerPass()) ? row.GalleryUnlockTip : row.GalleryDesc);
			}
		}

		private void PlayBgm(int bgmID)
		{
			if (_resAgent.IsAgentExecuting)
			{
				Log.Warn("Bgm is loading");
				return;
			}
			if (!RTDesignUtil.BgmForm.HasRow(bgmID))
			{
				Log.Warn("Invalid BGM ID {0} to play", bgmID);
				return;
			}
			R_DesignBgmRow row = RTDesignUtil.BgmForm.GetRow(bgmID);
			if (row.IsGalleryTriggerPass())
			{
				ResAgentCmdBase resAgentCmdBase = new AudioResCmd(row.BgmName, Game.Res.Audio.AudioType.Bgm);
				_bgmSpec = resAgentCmdBase.Spec;
				_resAgent.AddCommand(resAgentCmdBase);
				_resAgent.Progress = 0f;
				_resAgent.CallBack = BGMLoaded;
				_resAgent.ExecuteAllCmd(0f);
			}
		}

		private void BGMLoaded()
		{
			AudioRes @object = _resAgent.GetObject<AudioRes>(_bgmSpec);
			@object.PlayCtrl.Loop = true;
			@object.PlayCtrl.Play();
			_resAgent.CallBack = null;
		}
	}
}
