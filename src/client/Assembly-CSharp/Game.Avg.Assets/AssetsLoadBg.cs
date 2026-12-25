using System;
using System.Collections.Generic;
using Game.Core.Design;
using Game.Design;
using Game.Res.Atlas;
using TitanUtil;

namespace Game.Avg.Assets
{
	public class AssetsLoadBg : AssetsLoadBase
	{
		private struct AssetBgInfo
		{
			private string _mstrAtlasPathName;

			private AtlasResCmd _mCmd;

			public string bgName
			{
				get
				{
					if (_mstrAtlasPathName == null)
					{
						return string.Empty;
					}
					return _mstrAtlasPathName.Replace("single_atlases/", string.Empty);
				}
			}

			internal AtlasResCmd AtlasCmd => _mCmd;

			internal AssetBgInfo(R_DesignBackgroundRow rRow)
			{
				_mstrAtlasPathName = "single_atlases/" + rRow.BgName;
				_mCmd = new AtlasResCmd(_mstrAtlasPathName, 2, acceptFailure: true);
			}
		}

		private const string c_atlas_uri_base_path = "single_atlases/";

		private Dictionary<string, AssetBgInfo> _pool = new Dictionary<string, AssetBgInfo>();

		public AssetsLoadBg(int[] ids, IDesignRTForm tbl, string nameProperty, params object[] args)
			: base(ids, tbl, nameProperty, args)
		{
		}

		public override void Dispose()
		{
			if (_pool != null && _pool.Count > 0)
			{
				_pool.Clear();
			}
			_pool = null;
			base.Dispose();
		}

		protected override bool OnInit(string rowKey, int id, IDesignRTForm tbl, string nameProperty)
		{
			if (id == 0)
			{
				return false;
			}
			R_DesignBackgroundForm r_DesignBackgroundForm = (R_DesignBackgroundForm)tbl;
			if (!r_DesignBackgroundForm.HasRow(id))
			{
				Log.Error("Background id {0} doesn't exist in BackgroundForm", id);
				return false;
			}
			R_DesignBackgroundRow row = r_DesignBackgroundForm.GetRow(id);
			if (string.IsNullOrEmpty(row.BgName))
			{
				return false;
			}
			AssetBgInfo value = new AssetBgInfo(row);
			_pool.Add(rowKey, value);
			return true;
		}

		protected override void OnLoad(string rowKey)
		{
			if (!_resAgent.HasObject(_pool[rowKey].AtlasCmd.Spec))
			{
				_resAgent.AddCommand(_pool[rowKey].AtlasCmd);
			}
		}

		protected override object OnGetAsset(string rowKey)
		{
			UIAtlas @object = _resAgent.GetObject<UIAtlas>(_pool[rowKey].AtlasCmd.Spec);
			if ((bool)@object)
			{
				return @object;
			}
			return null;
		}

		public bool IsSameBgName(int iBgRowId, string strCompareTarget)
		{
			string rowKey = GetRowKey(iBgRowId);
			if (!_pool.TryGetValue(rowKey, out var value))
			{
				return false;
			}
			return value.bgName.Equals(strCompareTarget, StringComparison.Ordinal);
		}
	}
}
