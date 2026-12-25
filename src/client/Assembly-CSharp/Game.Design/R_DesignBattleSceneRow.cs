using System.Collections.Generic;
using Defines;
using Game.Battle;
using Game.Core.Design;

namespace Game.Design
{
	public struct R_DesignBattleSceneRow : IDesignRTRow
	{
		private const string DATA_ROOT = "battle/board/data";

		private BytesString _ground;

		private BytesString _filename;

		private int _winMusic;

		private int _loseMusic;

		private int _normalLayout;

		private int _normalMusic;

		private int _enemyLayout;

		private int _enemyMusic;

		private int _boss1Layout;

		private int _boss1Music;

		private int _boss2Layout;

		private int _boss2Music;

		private int _boss3Layout;

		private int _boss3Music;

		private int _boss4Layout;

		private int _boss4Music;

		private int _boss5Layout;

		private int _boss5Music;

		private int _id;

		public string Path;

		public string WinBgm;

		public string LoseBgm;

		public Dictionary<int, SceneSet> SceneSetTable;

		private bool _mbIsAvailable;

		public string Ground => _ground.ToString();

		public string Filename => _filename.ToString();

		public int Id => _id;

		public string Folder => "battle/board/data";

		public R_DesignBattleSceneRow(byte[] aryBys, ref int iPos)
		{
			_ground = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_filename = DesignUtil.PosRead_StringBytes(aryBys, ref iPos);
			_winMusic = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_loseMusic = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_normalLayout = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_normalMusic = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_enemyLayout = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_enemyMusic = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_boss1Layout = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_boss1Music = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_boss2Layout = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_boss2Music = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_boss3Layout = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_boss3Music = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_boss4Layout = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_boss4Music = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_boss5Layout = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_boss5Music = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			_id = DesignUtil.PosRead_Int32(aryBys, ref iPos);
			Path = null;
			WinBgm = null;
			LoseBgm = null;
			SceneSetTable = null;
			_mbIsAvailable = true;
		}

		public bool IsAvailable()
		{
			return _mbIsAvailable;
		}

		public static int GetIDAndPos(byte[] aryBys, ref int iPos)
		{
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_StringBytes(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			DesignUtil.PosCalc_Int32(aryBys, ref iPos);
			return DesignUtil.PosRead_Int32(aryBys, ref iPos);
		}

		public void OnParsed()
		{
			Path = $"{Folder}/{Filename}";
			WinBgm = GetBgm(_winMusic);
			LoseBgm = GetBgm(_loseMusic);
			SceneSetTable = new Dictionary<int, SceneSet>(7);
			SceneSetTable.Add(0, GetSceneSet(0, _normalLayout, _normalMusic));
			SceneSetTable.Add(1, GetSceneSet(1, _enemyLayout, _enemyMusic));
			SceneSetTable.Add(2, GetSceneSet(2, _boss1Layout, _boss1Music));
			SceneSetTable.Add(3, GetSceneSet(3, _boss2Layout, _boss2Music));
			SceneSetTable.Add(4, GetSceneSet(4, _boss3Layout, _boss3Music));
			SceneSetTable.Add(5, GetSceneSet(5, _boss4Layout, _boss4Music));
			SceneSetTable.Add(6, GetSceneSet(6, _boss5Layout, _boss5Music));
		}

		public void Dispose()
		{
			_ground.Dispose();
			_filename.Dispose();
			if (SceneSetTable == null || SceneSetTable.Count <= 0)
			{
				return;
			}
			foreach (SceneSet value in SceneSetTable.Values)
			{
				value.Dispose();
			}
			SceneSetTable.Clear();
			SceneSetTable = null;
		}

		private SceneSet GetSceneSet(int id, int layout, int audioID)
		{
			SceneSet sceneSet = new SceneSet();
			sceneSet.BattleKind = id;
			sceneSet.Layout = layout;
			sceneSet.AudioPath = GetBgm(audioID);
			return sceneSet;
		}

		private string GetBgm(int id)
		{
			if (RTDesignUtil.BgmForm.HasRow(id))
			{
				return RTDesignUtil.BgmForm.GetRow(id).BgmName;
			}
			return string.Empty;
		}
	}
}
