using System.Collections.Generic;
using System.Linq;
using Game.Battle.Skill;
using Game.Design;
using Game.Gui.UIBasse;
using UnityEngine;

namespace Game.Gui.Component.Orbment.Common
{
	public class UIArtsInfo : UICustomListBase
	{
		private struct ArtInfo
		{
			internal int artId;

			internal SkillInfo skillInfo;

			internal UIArtsInfoItem.ArtsStatus artsStatus;

			internal ArtInfo(int iId, SkillInfo info, UIArtsInfoItem.ArtsStatus status)
			{
				artId = iId;
				skillInfo = info;
				artsStatus = status;
			}
		}

		private List<int> _arts;

		private List<int> _artsToDiff;

		private List<ArtInfo> _artInfo;

		public List<int> Arts
		{
			get
			{
				return _arts;
			}
			set
			{
				if (value == null || !IsIdentical(Arts, value))
				{
					_arts = value;
					RegisterRefreshArts();
				}
			}
		}

		public List<int> ArtsToDiff
		{
			get
			{
				return _artsToDiff;
			}
			set
			{
				if (value == null || !IsIdentical(ArtsToDiff, value))
				{
					_artsToDiff = value;
					RegisterRefreshArts();
				}
			}
		}

		private void Awake()
		{
			_artInfo = new List<ArtInfo>();
		}

		protected override void OnDestroy()
		{
			if (_artInfo != null)
			{
				_artInfo.Clear();
			}
			_artInfo = null;
			base.OnDestroy();
		}

		private void RegisterRefreshArts()
		{
			if (!IsInvoking("UpdateArts"))
			{
				Invoke("UpdateArts", 0.2f);
			}
		}

		public void UpdateArts()
		{
			if (Arts != null)
			{
				_artInfo.Clear();
				List<int> arts = new List<int>();
				List<int> arts2 = new List<int>();
				List<int> list = new List<int>();
				if (ArtsToDiff != null)
				{
					arts = ArtsToDiff.Except(Arts).ToList();
					arts2 = Arts.Except(ArtsToDiff).ToList();
					list = Arts.Intersect(ArtsToDiff).ToList();
				}
				else
				{
					list = Arts;
				}
				AppendArtsItems(arts, UIArtsInfoItem.ArtsStatus.Gain);
				AppendArtsItems(arts2, UIArtsInfoItem.ArtsStatus.Loss);
				AppendArtsItems(list, UIArtsInfoItem.ArtsStatus.Normal);
				ShowData(_artInfo.Count, 8);
			}
		}

		private void AppendArtsItems(List<int> arts, UIArtsInfoItem.ArtsStatus status)
		{
			R_DesignSkillForm skillForm = RTDesignUtil.SkillForm;
			for (int i = 0; i < arts.Count; i++)
			{
				int num = arts[i];
				if (!skillForm.HasRow(num))
				{
					Debug.LogError("魔法ID不存在");
					continue;
				}
				ArtInfo item = new ArtInfo(num, skillForm.GetSkillInfo(num), status);
				_artInfo.Add(item);
			}
		}

		private bool IsIdentical(List<int> a, List<int> b)
		{
			if (a == b)
			{
				return true;
			}
			if (a == null || b == null)
			{
				return false;
			}
			return false;
		}

		protected override void OnItemActive(int idx, UICustomScrollViewItem scrollViewItem)
		{
			UIArtsInfoItem component = scrollViewItem.GetComponent<UIArtsInfoItem>();
			component.Info = _artInfo[idx].skillInfo;
			component.Status = _artInfo[idx].artsStatus;
		}
	}
}
