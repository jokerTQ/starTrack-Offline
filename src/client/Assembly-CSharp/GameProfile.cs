using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class GameProfile : MonoBehaviour
{
	private float _LastUpdateTick;

	private float _LastInputTick;

	private bool _Visible;

	private UnityTypeInfo[] ObjectTypes = new UnityTypeInfo[15];

	private string _MemoryInfo = string.Empty;

	private readonly int _PanelTop = 80;

	private readonly int _ObjectHeight = 20;

	private int _TraceTypeID = -1;

	private RenderTexture TraceRTexture;

	private int _CurrentSceneID;

	private SortKind _SortKind;

	public static bool EnableLog = true;

	private bool PrintDetail = true;

	public static bool Print_ObjectCount;

	private static GameProfile _Instance;

	private BackgroundInfo Background = default(BackgroundInfo);

	private Queue<byte[]> _RecordMessage = new Queue<byte[]>();

	public static string LineBreak = "\r\n";

	public static string TablChar = "\t";

	public static string MessageLogPath;

	public static PushMessageFunc MessageDelegate;

	private void Awake()
	{
		_Instance = base.gameObject.GetComponent<GameProfile>();
		Background.Image = new Texture2D(Screen.width, Screen.height);
		Background.Rectangle = new Rect(0f, 0f, Screen.width, Screen.height);
		Color[] pixels = Background.Image.GetPixels();
		for (int i = 0; i < pixels.Length; i++)
		{
			ref Color reference = ref pixels[i];
			reference = Color.gray;
			pixels[i].a = 0.5f;
		}
		Background.Image.SetPixels(pixels);
		Background.Image.Apply();
		ObjectTypes[0].TypeName = "UnityEngine.Object";
		ObjectTypes[0].ObjectType = typeof(UnityEngine.Object);
		ObjectTypes[1].TypeName = "Texture";
		ObjectTypes[1].ObjectType = typeof(Texture);
		ObjectTypes[2].TypeName = "AudioClip";
		ObjectTypes[2].ObjectType = typeof(AudioClip);
		ObjectTypes[3].TypeName = "Mesh";
		ObjectTypes[3].ObjectType = typeof(Mesh);
		ObjectTypes[4].TypeName = "Material";
		ObjectTypes[4].ObjectType = typeof(Material);
		ObjectTypes[5].TypeName = "GameObject";
		ObjectTypes[5].ObjectType = typeof(GameObject);
		ObjectTypes[6].TypeName = "Component";
		ObjectTypes[6].ObjectType = typeof(Component);
		ObjectTypes[7].TypeName = "AnimationClip";
		ObjectTypes[7].ObjectType = typeof(AnimationClip);
		ObjectTypes[8].TypeName = "ParticleSystem";
		ObjectTypes[8].ObjectType = typeof(ParticleSystem);
		ObjectTypes[9].TypeName = "ParticleEmitter";
		ObjectTypes[9].ObjectType = typeof(ParticleEmitter);
		ObjectTypes[10].TypeName = "AssetBundle";
		ObjectTypes[10].ObjectType = typeof(AssetBundle);
		ObjectTypes[11].TypeName = "MonoBehaviour";
		ObjectTypes[11].ObjectType = typeof(MonoBehaviour);
		ObjectTypes[12].TypeName = "RenderTexture";
		ObjectTypes[12].ObjectType = typeof(RenderTexture);
		ObjectTypes[13].TypeName = "ScriptableObject";
		ObjectTypes[13].ObjectType = typeof(ScriptableObject);
		ObjectTypes[14].TypeName = "Texture2D";
		ObjectTypes[14].ObjectType = typeof(Texture2D);
	}

	private void Start()
	{
		MessageLogPath = Application.dataPath + "/../MessageLog.dat";
	}

	private int GetResourceIndex(Type type)
	{
		for (int i = 0; i < ObjectTypes.Length; i++)
		{
			if (ObjectTypes[i].ObjectType == type)
			{
				return i;
			}
		}
		return -1;
	}

	private bool GetTempBufferInfo(ref int Count, ref long Size)
	{
		UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(typeof(Texture));
		Count = 0;
		Size = 0L;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null && array[i].name.Contains("TempBuffer"))
			{
				Count++;
				Size += Profiler.GetRuntimeMemorySize(array[i]);
			}
		}
		return true;
	}

	private void PrintObjectOfTypeInfo(Type type, ObjectMemoryInfo[] ObjectMem)
	{
	}

	private void PrintNoParentsObject()
	{
	}

	private long GetApplicationMemory()
	{
		long num = 0L;
		return num + ObjectTypes[0].MemoryUsed;
	}

	public static void SetCurrentSceneID(int SceneID)
	{
		if (!(_Instance == null))
		{
			_Instance._CurrentSceneID = SceneID;
		}
	}

	public static int GeCurrentSceneID()
	{
		if (_Instance == null)
		{
			return 0;
		}
		return _Instance._CurrentSceneID;
	}

	public static void PrintMemoryUsage(int SceneID)
	{
		if (EnableLog && !(_Instance == null))
		{
		}
	}

	private void PrintObjectCount(string FilePath, string Content)
	{
	}

	private void PrintObjectCount(string FilePath, int SceneID)
	{
	}

	private void PrintRoutineSession()
	{
	}

	public static void WriteContent(string FilePath, string Content)
	{
	}

	private void PrintGameObjectAndComponentInfo()
	{
		UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(typeof(GameObject));
		UnityEngine.Object[] array2 = Resources.FindObjectsOfTypeAll(typeof(Component));
		string[] array3 = new string[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = array[i] as GameObject;
			string text = gameObject.name;
			while ((bool)gameObject.transform.parent)
			{
				gameObject = gameObject.transform.parent.gameObject;
				text = gameObject.name + "<=" + text;
			}
			array3[i] = text;
		}
		string text2 = "yyyy/MM/dd";
		string text3 = DateTime.Now.ToString(text2).Replace("/", string.Empty);
		string text4 = Directory.GetCurrentDirectory() + "\\Profile\\" + text3 + "\\GameObjectInfo\\";
		text2 = "HH_mm_ss";
		string filePath = text4 + DateTime.Now.ToString(text2) + ".txt";
		if (!Directory.Exists(text4))
		{
			Directory.CreateDirectory(text4);
		}
		for (int j = 0; j < array3.Length; j++)
		{
			WriteContent(filePath, array3[j]);
		}
		WriteContent(filePath, $"Count={array3.Length}");
		text4 = Directory.GetCurrentDirectory() + "\\Profile\\" + text3 + "\\CompnentInfo\\";
		text2 = "HH_mm_ss";
		filePath = text4 + DateTime.Now.ToString(text2) + ".txt";
		if (!Directory.Exists(text4))
		{
			Directory.CreateDirectory(text4);
		}
		Dictionary<Type, int> dictionary = new Dictionary<Type, int>();
		for (int k = 0; k < array2.Length; k++)
		{
			Component component = array2[k] as Component;
			string content = ((!component.gameObject) ? component.GetType().UnderlyingSystemType.ToString() : $"{component.gameObject.name}<={component.GetType().UnderlyingSystemType}");
			WriteContent(filePath, content);
			Type underlyingSystemType = component.GetType().UnderlyingSystemType;
			if (dictionary.ContainsKey(underlyingSystemType))
			{
				Dictionary<Type, int> dictionary2;
				Dictionary<Type, int> dictionary3 = (dictionary2 = dictionary);
				Type key;
				Type key2 = (key = underlyingSystemType);
				int num = dictionary2[key];
				dictionary3[key2] = num + 1;
			}
			else
			{
				dictionary.Add(underlyingSystemType, 1);
			}
		}
		WriteContent(filePath, $"Count={array2.Length}");
		using (Dictionary<Type, int>.Enumerator enumerator = dictionary.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				WriteContent(filePath, $"Type={enumerator.Current.Key} Count={enumerator.Current.Value}");
			}
		}
	}

	private bool CompareStr(string Item1, string Item2)
	{
		return Item1.CompareTo(Item2) > 0;
	}

	private bool CompareGameObjectName(UnityEngine.Object Item1, UnityEngine.Object Item2)
	{
		return (Item1 as GameObject).name.CompareTo((Item2 as GameObject).name) > 0;
	}

	private bool CompareComponentAttachName(UnityEngine.Object Item1, UnityEngine.Object Item2)
	{
		Component component = Item1 as Component;
		Component component2 = Item2 as Component;
		string text = ((!component.gameObject) ? string.Empty : component.gameObject.name);
		string strB = ((!component2.gameObject) ? string.Empty : component2.gameObject.name);
		return text.CompareTo(strB) > 0;
	}

	private void PrintMemoryUsed(PrintCause cause, int SceneID)
	{
		if (EnableLog)
		{
		}
	}

	private void Update()
	{
		if (!(Time.realtimeSinceStartup - _LastInputTick < 0.3f) && Input.GetKey(KeyCode.F9) && Input.GetKey(KeyCode.RightAlt))
		{
			TriggerProfiler();
		}
	}

	public void TriggerProfiler()
	{
		_Visible = !_Visible;
		_LastInputTick = Time.realtimeSinceStartup;
	}

	public static string ConvertSize(long size)
	{
		string text = "BYTE";
		double num = size;
		if (num > 1024.0)
		{
			num /= 1024.0;
			text = "KB";
		}
		if (num > 1024.0)
		{
			num /= 1024.0;
			text = "MB";
		}
		if (num > 1024.0)
		{
			num /= 1024.0;
			text = "GB";
		}
		return num.ToString("f2") + text;
	}

	private void PrintTypeOverview()
	{
		Dictionary<Type, UsedTypeOverView> dictionary = new Dictionary<Type, UsedTypeOverView>();
		UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(typeof(UnityEngine.Object));
		for (int i = 0; i < array.Length; i++)
		{
			Type underlyingSystemType = array[i].GetType().UnderlyingSystemType;
			if (dictionary.TryGetValue(underlyingSystemType, out var value))
			{
				value.Count++;
				dictionary[underlyingSystemType] = value;
				continue;
			}
			value = default(UsedTypeOverView);
			value.type = underlyingSystemType;
			value.Count = 1L;
			dictionary.Add(underlyingSystemType, value);
		}
		string text = "yyyy/MM/dd";
		string text2 = DateTime.Now.ToString(text).Replace("/", string.Empty);
		string path = Directory.GetCurrentDirectory() + "\\Profile\\" + text2 + "\\";
		string text3 = string.Empty;
		UsedTypeOverView[] array2 = new UsedTypeOverView[dictionary.Count];
		dictionary.Values.CopyTo(array2, 0);
		for (int j = 0; j < array2.Length; j++)
		{
			text3 = text3 + $"Type={array2[j].type}    Count={array2[j].Count}" + LineBreak;
		}
		text3 = text3 + $"Total TypeCount={array2.Length}" + LineBreak;
		if (text3 != string.Empty)
		{
			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}
			text = "HH_mm_ss";
		}
	}

	private void ShowMemInfo()
	{
		string empty = string.Empty;
		int num = 0;
		long num2 = 0L;
		GUIStyle gUIStyle = new GUIStyle();
		num2 = Profiler.usedHeapSize;
		_MemoryInfo = "usedHeapSize: " + ConvertSize(num2);
		GUI.Label(new Rect(10f, _PanelTop + (ObjectTypes.Length + num) * _ObjectHeight, 300f, _ObjectHeight), _MemoryInfo);
		num++;
		gUIStyle.normal.textColor = Color.yellow;
		GUI.Label(new Rect(10f, _PanelTop + (ObjectTypes.Length + num) * _ObjectHeight, 1000f, _ObjectHeight), MethodMonitor.Instance.GetSimpleInfo(), gUIStyle);
		num++;
		if (_TraceTypeID >= 0)
		{
			ObjectMemoryInfo[] topCostObject = GetTopCostObject(ObjectTypes[_TraceTypeID].ObjectType, 30);
			if (topCostObject != null)
			{
				for (int i = 0; i < topCostObject.Length; i++)
				{
					if ((bool)topCostObject[i].Object)
					{
						_MemoryInfo = topCostObject[i].Object.name + ": " + ConvertSize(topCostObject[i].MemoryUsed);
						GUI.Label(new Rect(400f, _PanelTop + i * _ObjectHeight, 300f, _ObjectHeight), _MemoryInfo);
					}
				}
			}
			if ((bool)TraceRTexture)
			{
				GUI.DrawTexture(new Rect(600f, _PanelTop, TraceRTexture.width, TraceRTexture.height), TraceRTexture);
			}
			topCostObject = null;
		}
		for (int j = 0; j < ObjectTypes.Length; j++)
		{
			empty = ConvertSize(ObjectTypes[j].MemoryUsed);
			_MemoryInfo = ObjectTypes[j].TypeName + ": " + empty + " Count=" + ObjectTypes[j].ObjectCount;
			GUI.Label(new Rect(10f, _PanelTop + j * _ObjectHeight, 350f, _ObjectHeight), _MemoryInfo);
		}
		if (!(Time.realtimeSinceStartup - _LastUpdateTick < 0.5f))
		{
			GetMemoryUsed();
			_LastUpdateTick = Time.realtimeSinceStartup;
		}
	}

	private ObjectMemoryInfo[] GetObjectsInfo(Type type, ref int Count, ref long Size)
	{
		UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(type);
		ObjectMemoryInfo[] topCostObject = GetTopCostObject(type, array.Length);
		for (int i = 0; i < topCostObject.Length; i++)
		{
			string empty = string.Empty;
			if (empty == string.Empty)
			{
				empty = topCostObject[i].Object.name;
			}
			if (type == typeof(AssetBundle) && empty == string.Empty && array[i] is AssetBundle)
			{
				AssetBundle assetBundle = array[i] as AssetBundle;
				if ((bool)assetBundle.mainAsset)
				{
					empty = assetBundle.mainAsset.name;
				}
			}
			topCostObject[i].Object.name = empty;
		}
		return topCostObject;
	}

	private void GetMemoryUsed()
	{
		for (int i = 0; i < ObjectTypes.Length; i++)
		{
			ObjectTypes[i].MemoryUsed = GetMemorySize(ObjectTypes[i].ObjectType, ref ObjectTypes[i].ObjectCount);
			ObjectTypes[i].MaxMemoryUsed = Math.Max(ObjectTypes[i].MaxMemoryUsed, ObjectTypes[i].MemoryUsed);
		}
	}

	private long GetBundleSize(string RelatedPath)
	{
		return 0L;
	}

	private void PrintBundlePoolSize(int SceneID)
	{
	}

	private void ShowButton()
	{
		if (GUI.Button(new Rect(350f, _PanelTop - _ObjectHeight, 50f, _ObjectHeight), string.Empty))
		{
			_TraceTypeID = -1;
		}
		for (int i = 0; i < ObjectTypes.Length; i++)
		{
			if (GUI.Button(new Rect(350f, _PanelTop + i * _ObjectHeight, 50f, _ObjectHeight), i.ToString()))
			{
				_TraceTypeID = (byte)i;
				if (ObjectTypes[_TraceTypeID].ObjectType != typeof(RenderTexture))
				{
					TraceRTexture = null;
				}
			}
		}
	}

	private void ShowBackground()
	{
		if ((float)Screen.width != Background.Rectangle.width || (float)Screen.height != Background.Rectangle.height)
		{
			Background.Rectangle.width = Screen.width;
			Background.Rectangle.height = Screen.height;
		}
		GUI.DrawTexture(Background.Rectangle, Background.Image);
	}

	private void ShowToggle()
	{
		bool value = false;
		bool value2 = false;
		switch (_SortKind)
		{
		case SortKind.SortbySize:
			value = true;
			break;
		case SortKind.SortbyName:
			value2 = true;
			break;
		}
		if (GUI.Toggle(new Rect(410f, _PanelTop - _ObjectHeight, 100f, _ObjectHeight), value, "SortBySize"))
		{
			_SortKind = SortKind.SortbySize;
			value2 = false;
		}
		if (GUI.Toggle(new Rect(510f, _PanelTop - _ObjectHeight, 100f, _ObjectHeight), value2, "SortbByName"))
		{
			_SortKind = SortKind.SortbyName;
			value = false;
		}
	}

	private void OnGUI()
	{
		if (_Visible)
		{
			ShowBackground();
			ShowMemInfo();
			ShowButton();
			ShowToggle();
		}
	}

	private long GetMemorySize(Type type, ref int ObjectCount)
	{
		long num = 0L;
		ObjectCount = 0;
		UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(type);
		if (array == null || array.Length < 1)
		{
			return 0L;
		}
		ObjectCount = array.Length;
		for (int i = 0; i < array.Length; i++)
		{
			num += Profiler.GetRuntimeMemorySize(array[i]);
		}
		return num;
	}

	private ObjectMemoryInfo[] GetMemInfo(Type type)
	{
		ObjectMemoryInfo[] array = null;
		if (PrintDetail)
		{
			UnityEngine.Object[] array2 = null;
			array2 = Resources.FindObjectsOfTypeAll(type);
			array = new ObjectMemoryInfo[array2.Length];
			for (int i = 0; i < array2.Length; i++)
			{
				array[i].Object = array2[i];
				array[i].MemoryUsed = Profiler.GetRuntimeMemorySize(array2[i]);
				string empty = string.Empty;
				if (empty != string.Empty)
				{
					array[i].FilePath = empty;
				}
			}
		}
		return array;
	}

	private ObjectMemoryInfo[] GetTopCostObject(Type type, int TopCount)
	{
		UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(type);
		ObjectMemoryInfo[] array2 = new ObjectMemoryInfo[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i].Object = array[i];
			array2[i].MemoryUsed = Profiler.GetRuntimeMemorySize(array[i]);
			string empty = string.Empty;
			if (empty != string.Empty)
			{
				array2[i].Object.name = empty;
			}
		}
		switch (_SortKind)
		{
		default:
		{
			TopCount = Math.Min(TopCount, array2.Length);
			ObjectMemoryInfo[] array3 = new ObjectMemoryInfo[TopCount];
			for (int j = 0; j < TopCount; j++)
			{
				ref ObjectMemoryInfo reference = ref array3[j];
				reference = array2[j];
			}
			return array3;
		}
		}
	}

	private bool CompareSizeMore(ObjectMemoryInfo Item1, ObjectMemoryInfo Item2)
	{
		return Item1.MemoryUsed > Item2.MemoryUsed;
	}

	private bool CompareNameMore(ObjectMemoryInfo Item1, ObjectMemoryInfo Item2)
	{
		string text = Item1.Object.name;
		string text2 = Item2.Object.name;
		string empty = string.Empty;
		string empty2 = string.Empty;
		if (empty != string.Empty)
		{
			text = empty;
		}
		if (empty2 != string.Empty)
		{
			text2 = empty2;
		}
		text = text.ToLower();
		text2 = text2.ToLower();
		return text.CompareTo(text2) > 0;
	}

	private bool CompareTypeCount(UsedTypeOverView Item1, UsedTypeOverView Item2)
	{
		return Item1.Count > Item2.Count;
	}

	public static void BeginSample()
	{
		if (!(_Instance == null) && _Instance.PrintDetail)
		{
			MethodMonitor.Instance.BeginMonitor(string.Empty);
		}
	}

	public static void EndSample()
	{
		if (!(_Instance == null) && _Instance.PrintDetail)
		{
			MethodMonitor.Instance.EndMonitor();
		}
	}

	public static void BeginSample(string Param)
	{
		if (!(_Instance == null))
		{
			MethodMonitor.Instance.BeginMonitor(Param);
		}
	}
}
