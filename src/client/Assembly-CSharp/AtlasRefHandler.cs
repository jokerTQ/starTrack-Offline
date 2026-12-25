using System;
using System.Collections.Generic;
using System.IO;
using Game.Core.Common;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Res.Atlas;
using Game.Utility;
using UnityEngine;

public class AtlasRefHandler : SingletonBase<AtlasRefHandler>
{
	private const int c_knowed_atlas_num = 2050;

	private const int c_knowed_lang_num = 3;

	private const int c_default_create_num = 1;

	private List<string> _mtAtlasLst;

	private Dictionary<string, Dictionary<int, List<int[]>>> _mtAllContainerMap;

	private int _miBase2Idx = -1;

	private Dictionary<string, List<int[]>> _mtBase2Map;

	private int _miBase3Idx = -1;

	private Dictionary<string, List<int[]>> _mtBase3Map;

	private List<int> _mtPicTextIdxs;

	private Dictionary<string, List<int[]>> _mtPicTextMap;

	private bool _mbReadDone;

	private static string[] _SPL = new string[1] { "/" };

	public bool MappingFileReady => _mbReadDone;

	private bool ReadGUIDMap(WWW dnlObj)
	{
		try
		{
			TextAsset textAsset = (TextAsset)dnlObj.assetBundle.Load("all_atlas_mapping", typeof(TextAsset));
			if (!textAsset)
			{
				return false;
			}
			_mtAtlasLst = new List<string>(2050);
			string s = RTDesignUtil.DesignTextToString(textAsset, bIsReadBytes: true);
			using (StringReader stringReader = new StringReader(s))
			{
				while (stringReader.Peek() != -1)
				{
					string text = stringReader.ReadLine();
					_mtAtlasLst.Add(text);
					if (text.Contains("main_base2"))
					{
						_miBase2Idx = _mtAtlasLst.IndexOf(text);
					}
					else if (text.Contains("main_base3"))
					{
						_miBase3Idx = _mtAtlasLst.IndexOf(text);
					}
					else if (text.Contains("main_text"))
					{
						if (_mtPicTextIdxs == null)
						{
							_mtPicTextIdxs = new List<int>(3);
						}
						_mtPicTextIdxs.Add(_mtAtlasLst.IndexOf(text));
					}
				}
			}
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message + ex.StackTrace);
			return false;
		}
	}

	private static int[] RelationStrToInt(string strFileName, string strRelation)
	{
		string[] array = strRelation.Split(_SPL, StringSplitOptions.RemoveEmptyEntries);
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (!int.TryParse(array[i], out array2[i]))
			{
				if (BR.GDeveLog)
				{
					Debug.LogError("讀取 " + strFileName + " 的atlas第 " + i + " 層發生無法轉換層數的錯誤!");
				}
				return null;
			}
		}
		return array2;
	}

	private void subProcCommAtlasRef(string strFileName, ref Dictionary<string, List<int[]>> tarMap, string strRelation)
	{
		int[] array = RelationStrToInt(strFileName, strRelation);
		if (array != null && array.Length > 0)
		{
			if (tarMap == null)
			{
				tarMap = new Dictionary<string, List<int[]>>(1);
			}
			if (!tarMap.ContainsKey(strFileName))
			{
				tarMap.Add(strFileName, new List<int[]>(1));
			}
			tarMap[strFileName].Add(array);
		}
	}

	private void ReadOnePrefabLine(string strFileName, string strLine, int iLineNum)
	{
		string s = GlobalFunc.CutStrAfterKey(ref strLine, ";;").Trim();
		int result = -1;
		if (!int.TryParse(s, out result))
		{
			if (BR.GDeveLog)
			{
				Debug.LogWarning("讀取" + strFileName + "第" + iLineNum + "發生無法轉換Atlas Index的錯誤!");
			}
			return;
		}
		if (result == _miBase2Idx)
		{
			subProcCommAtlasRef(strFileName, ref _mtBase2Map, strLine);
			return;
		}
		if (result == _miBase3Idx)
		{
			subProcCommAtlasRef(strFileName, ref _mtBase3Map, strLine);
			return;
		}
		if (_mtPicTextIdxs.Contains(result))
		{
			subProcCommAtlasRef(strFileName, ref _mtPicTextMap, strLine);
			return;
		}
		int[] array = RelationStrToInt(strFileName, strLine);
		if (array != null && array.Length > 0)
		{
			if (!_mtAllContainerMap.ContainsKey(strFileName))
			{
				_mtAllContainerMap.Add(strFileName, new Dictionary<int, List<int[]>>(1));
			}
			Dictionary<int, List<int[]>> dictionary = _mtAllContainerMap[strFileName];
			if (!dictionary.ContainsKey(result))
			{
				dictionary.Add(result, new List<int[]>(1));
			}
			dictionary[result].Add(array);
		}
	}

	public void ReadAll(string strWWWName, WWW dnlObj)
	{
		if (!ReadGUIDMap(dnlObj))
		{
			Debug.LogError(strWWWName + " lak main map file all_atlas_mapping !!");
			return;
		}
		UnityEngine.Object[] array = dnlObj.assetBundle.LoadAll(typeof(TextAsset));
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].name;
			if (text.Equals("all_atlas_mapping"))
			{
				continue;
			}
			TextAsset textAsset = (TextAsset)array[i];
			if (!textAsset)
			{
				if (BR.GDeveLog)
				{
					Debug.LogWarning("AtlasRefHandler read file " + text + " not TextAsset error !");
				}
				continue;
			}
			string s = RTDesignUtil.DesignTextToString(textAsset, bIsReadBytes: true);
			if (_mtAllContainerMap == null)
			{
				_mtAllContainerMap = new Dictionary<string, Dictionary<int, List<int[]>>>(array.Length - 1);
			}
			int num = -1;
			using (StringReader stringReader = new StringReader(s))
			{
				while (stringReader.Peek() != -1)
				{
					ReadOnePrefabLine(text, stringReader.ReadLine(), ++num);
				}
			}
		}
		_mbReadDone = _mtAtlasLst != null && (_mtBase2Map != null || _mtBase3Map != null || _mtPicTextMap != null);
		if (_mbReadDone && BR.GDeveLog)
		{
			Debug.Log("所有Atlas+容器索引資訊下載&讀取完畢!!");
		}
	}

	private static Transform subGetChild(Transform trStart, int[] aryRelation)
	{
		Transform transform = trStart;
		for (int i = 0; i < aryRelation.Length; i++)
		{
			transform = transform.GetChild(aryRelation[i]);
			if (!transform)
			{
				break;
			}
		}
		return transform;
	}

	private static void subLinkOneAtlasPrefab(UIAtlas commAtlas, List<int[]> relationList, GameObject oTarPrefab)
	{
		if (!commAtlas || relationList == null || relationList.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < relationList.Count; i++)
		{
			Transform transform = subGetChild(oTarPrefab.transform, relationList[i]);
			if (!transform)
			{
				continue;
			}
			UISprite component = transform.GetComponent<UISprite>();
			if ((bool)component && component.atlas == null)
			{
				component.atlas = commAtlas;
				continue;
			}
			UICustomSlicedSprite component2 = transform.GetComponent<UICustomSlicedSprite>();
			if ((bool)component2 && component2.atlas == null)
			{
				component2.atlas = commAtlas;
			}
			UIPopupList component3 = transform.GetComponent<UIPopupList>();
			if ((bool)component3 && component3.atlas == null)
			{
				component3.atlas = commAtlas;
			}
		}
	}

	public void LinkPrefabReferenceAtlas(GameObject oPrefab)
	{
		if (!oPrefab)
		{
			return;
		}
		string text = oPrefab.name;
		try
		{
			if (_mtBase2Map != null && _mtBase2Map.ContainsKey(text))
			{
				subLinkOneAtlasPrefab(AtlasLoader.GMainBase2, _mtBase2Map[text], oPrefab);
			}
			if (_mtBase3Map != null && _mtBase3Map.ContainsKey(text))
			{
				subLinkOneAtlasPrefab(AtlasLoader.GMainBase3, _mtBase3Map[text], oPrefab);
			}
			if (_mtPicTextMap != null && _mtPicTextMap.ContainsKey(text))
			{
				subLinkOneAtlasPrefab(BR.GAtlasMainText, _mtPicTextMap[text], oPrefab);
			}
			List<UILabel> tList = null;
			GlobalFunc.GetAllComponentsWithChildren(oPrefab.transform, ref tList);
			if (tList != null)
			{
				for (int i = 0; i < tList.Count; i++)
				{
					tList[i].font = BR.GDefaultFont;
				}
			}
			List<UIPopupList> tList2 = null;
			GlobalFunc.GetAllComponentsWithChildren(oPrefab.transform, ref tList2);
			if (tList2 != null)
			{
				for (int j = 0; j < tList2.Count; j++)
				{
					tList2[j].bitmapFont = BR.GDefaultFont;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(text + " link prefab Err : " + ex.Message + ex.StackTrace);
		}
	}

	public void LinkClonedReferencesAtlas(GameObject resObj)
	{
		if (!resObj)
		{
			return;
		}
		string text = resObj.name.Replace("(Clone)", string.Empty);
		try
		{
			Dictionary<int, List<int[]>> value = null;
			if (!_mtAllContainerMap.TryGetValue(text, out value))
			{
				return;
			}
			Transform trStart = resObj.transform;
			using (Dictionary<int, List<int[]>>.Enumerator enumerator = value.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					int key = enumerator.Current.Key;
					if (key < 0 || key >= _mtAtlasLst.Count || _mtAtlasLst[key].Equals("deleted", StringComparison.Ordinal))
					{
						continue;
					}
					string pathWithFileName = _mtAtlasLst[key];
					List<int[]> value2 = enumerator.Current.Value;
					for (int i = 0; i < value2.Count; i++)
					{
						Transform transform = subGetChild(trStart, value2[i]);
						if ((bool)transform)
						{
							UISprite component = transform.GetComponent<UISprite>();
							if ((bool)component && component.atlas == null)
							{
								AtlasUtil.LoadAtlas(pathWithFileName, component.spriteName, component);
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(text + " link clone Err : " + ex.Message + ex.StackTrace);
		}
	}
}
