using System.Collections.Generic;
using Game.Core.Design;
using Game.Core.Res;
using Game.Design;
using Game.Res;
using Game.Res.CharacterBust;
using TitanUtil;
using UnityEngine;

namespace Game.Avg.Assets
{
	public class AssetsLoadChar : AssetsLoadBase
	{
		private struct AssetCharInfo
		{
			private AvgTemplate _meTemplate;

			private string _mstrPrefabName;

			private string _mstrSpriteName;

			private ResAgentCmd<GameObject> _mCmd;

			private float _mfScale;

			private float _mfXPos;

			internal ResAgentCmd<GameObject> GameObjCmd => _mCmd;

			internal string SpriteName => _mstrSpriteName;

			internal AvgTemplate Template => _meTemplate;

			internal string PrefabName => _mstrPrefabName;

			internal float scale => _mfScale;

			internal float xPostion => _mfXPos;

			internal AssetCharInfo(R_DesignAvgRoleRow rowRole, R_DesignAvgFaceRow rowFace, AvgTemplate etmp)
			{
				_meTemplate = etmp;
				string folderName = rowRole.FolderName;
				_mstrSpriteName = folderName + "_" + rowFace.FaceName;
				_mstrPrefabName = folderName;
				switch (_meTemplate)
				{
				case AvgTemplate.Template1:
					_mstrPrefabName += "_half";
					break;
				case AvgTemplate.Template2:
					_mstrPrefabName += "_head";
					break;
				}
				_mCmd = new ResAgentCmd<GameObject>(2, acceptFailure: true);
				_mCmd.Spec = new ChatacterBustSpec(folderName, _mstrPrefabName);
				_mfScale = rowRole.RoleScale;
				_mfXPos = rowRole.XPosition;
			}
		}

		private Dictionary<string, AssetCharInfo> _pool = new Dictionary<string, AssetCharInfo>();

		public AssetsLoadChar(int[] ids, IDesignRTForm tbl, string nameProperty, params object[] args)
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

		protected override bool OnInit(string rowKey, int id, int exId, AvgTemplate template, IDesignRTForm tbl, IDesignRTForm tbl2)
		{
			if (id == 0)
			{
				return false;
			}
			R_DesignAvgRoleForm r_DesignAvgRoleForm = (R_DesignAvgRoleForm)tbl;
			R_DesignAvgFaceForm r_DesignAvgFaceForm = (R_DesignAvgFaceForm)tbl2;
			if (r_DesignAvgRoleForm == null || r_DesignAvgFaceForm == null)
			{
				return false;
			}
			if (!r_DesignAvgRoleForm.HasRow(id))
			{
				Log.Error("AvgRole id {0} doesn't exist in AvgRoleForm", id);
				return false;
			}
			R_DesignAvgRoleRow row = r_DesignAvgRoleForm.GetRow(id);
			if (string.IsNullOrEmpty(row.FolderName))
			{
				return false;
			}
			if (!r_DesignAvgFaceForm.HasRow(exId))
			{
				Log.Error("Face id {0} doesn't exist in AvgFaceForm", exId);
				return false;
			}
			AssetCharInfo value = new AssetCharInfo(row, r_DesignAvgFaceForm.GetRow(exId), template);
			_pool.Add(rowKey, value);
			return true;
		}

		protected override void OnLoad(string rowKey)
		{
			if (_pool.TryGetValue(rowKey, out var value) && !_resAgent.HasObject(value.GameObjCmd.Spec))
			{
				_resAgent.AddCommand(Game.Res.ResType.CharBust, value.PrefabName, value.GameObjCmd);
				_resAgent.AddCommand(value.GameObjCmd);
			}
		}

		protected override object OnGetAsset(string rowKey)
		{
			if (!_pool.TryGetValue(rowKey, out var value))
			{
				Log.Error("try to load character no exist rowkey {0}", rowKey);
				return null;
			}
			return _resAgent.GetObject<GameObject>(Game.Res.ResType.CharBust, value.PrefabName);
		}

		public float GetXPosition(int id, int expression)
		{
			string key = id + "_" + expression;
			return _pool[key].xPostion;
		}

		public float GetRoleScale(int id, int expression)
		{
			string key = id + "_" + expression;
			return _pool[key].scale;
		}

		public string GetSpriteName(int id, int expression)
		{
			string key = id + "_" + expression;
			return _pool[key].SpriteName;
		}

		public AvgTemplate GetTemplate(int id, int expression)
		{
			string key = id + "_" + expression;
			return _pool[key].Template;
		}
	}
}
