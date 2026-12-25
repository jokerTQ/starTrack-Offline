using System;
using System.Collections.Generic;
using UnityEngine;

public class COneStream : CBaseSmallObj
{
	private WWW FMainWWW;

	private List<UnityEngine.Object> mtAliveBasis;

	private AssetBundle FBundle;

	private bool mbUnloadFlag = true;

	internal WWW WholeWWW => FMainWWW;

	internal int AliveCount => (mtAliveBasis != null) ? mtAliveBasis.Count : 0;

	internal bool ManualUnloadAll
	{
		get
		{
			return mbUnloadFlag;
		}
		set
		{
			mbUnloadFlag = value;
		}
	}

	internal static COneStream Create(WWW cMain)
	{
		if (cMain == null)
		{
			return null;
		}
		COneStream cOneStream = ScriptableObject.CreateInstance<COneStream>();
		cOneStream.FMainWWW = cMain;
		cOneStream.FBundle = cMain.assetBundle;
		return cOneStream;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
	}

	protected override void OnDestroy()
	{
		DoFreeWWW();
		if (mtAliveBasis != null)
		{
			mtAliveBasis.Clear();
			mtAliveBasis = null;
		}
		base.OnDestroy();
	}

	internal void OnReplace(WWW _wwwNew)
	{
		DoFreeWWW();
		if (mtAliveBasis != null)
		{
			mtAliveBasis.Clear();
			mtAliveBasis = null;
		}
		FMainWWW = _wwwNew;
	}

	private void DoFreeWWW()
	{
		if (FBundle != null)
		{
			FBundle.Unload(unloadAllLoadedObjects: true);
		}
		FBundle = null;
		if (FMainWWW != null)
		{
			FMainWWW.Dispose();
		}
		FMainWWW = null;
	}

	internal void ManualFreeWWW()
	{
		if (FBundle != null)
		{
			FBundle.Unload(mbUnloadFlag);
		}
		FBundle = null;
		if (FMainWWW != null)
		{
			FMainWWW.Dispose();
		}
		FMainWWW = null;
	}

	internal void AddAliveBase(UnityEngine.Object oBase)
	{
		if (!(oBase == null))
		{
			if (mtAliveBasis == null)
			{
				mtAliveBasis = new List<UnityEngine.Object>();
			}
			if (!mtAliveBasis.Contains(oBase))
			{
				mtAliveBasis.Add(oBase);
			}
		}
	}

	internal void AddAliveBase(List<UnityEngine.Object> objLst)
	{
		if (objLst != null && objLst.Count > 0)
		{
			for (int i = 0; i < objLst.Count; i++)
			{
				AddAliveBase(objLst[i]);
			}
		}
	}

	internal void RemoveAliveBase(UnityEngine.Object oBase)
	{
		if (!(oBase == null) && mtAliveBasis != null && mtAliveBasis.Contains(oBase))
		{
			mtAliveBasis.Remove(oBase);
		}
	}

	internal bool RefreshAliveBase()
	{
		if (mtAliveBasis == null || mtAliveBasis.Count <= 0)
		{
			return true;
		}
		for (int num = mtAliveBasis.Count - 1; num >= 0; num--)
		{
			if (mtAliveBasis[num].Equals(null))
			{
				mtAliveBasis.RemoveAt(num);
			}
		}
		return mtAliveBasis.Count <= 0;
	}

	internal bool Contains(string strObjName)
	{
		bool result = false;
		if (FBundle != null)
		{
			result = FBundle.Contains(strObjName);
		}
		return result;
	}

	internal T LoadTObject<T>(string strObjectName, UnityEngine.Object oAliveBase) where T : UnityEngine.Object
	{
		if (FBundle == null)
		{
			return (T)null;
		}
		T val = (T)null;
		if (FBundle.Contains(strObjectName))
		{
			val = (T)FBundle.Load(strObjectName, typeof(T));
			if ((bool)val && oAliveBase != null)
			{
				AddAliveBase(oAliveBase);
			}
		}
		return val;
	}

	internal UnityEngine.Object LoadObject(string strObjectName, Type type, UnityEngine.Object oAliveBase)
	{
		if (FBundle == null)
		{
			return null;
		}
		UnityEngine.Object @object = null;
		if (FBundle.Contains(strObjectName))
		{
			@object = FBundle.Load(strObjectName, type);
			if ((bool)@object && oAliveBase != null)
			{
				AddAliveBase(oAliveBase);
			}
		}
		return @object;
	}

	internal AssetBundle GetBundle(UnityEngine.Object oAliveBase)
	{
		if (FBundle != null)
		{
			AddAliveBase(oAliveBase);
		}
		return FBundle;
	}
}
