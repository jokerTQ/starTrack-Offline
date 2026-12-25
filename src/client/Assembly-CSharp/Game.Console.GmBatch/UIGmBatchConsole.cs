using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using TitanConsole;
using UnityEngine;

namespace Game.Console.GmBatch
{
	public class UIGmBatchConsole : MonoBehaviour
	{
		private const int FILE_NAME_NUMBER_PER_PAGE = 18;

		[SerializeField]
		private List<UIButton> _btnsImport;

		[SerializeField]
		private List<UIButton> _btnsExecute;

		[SerializeField]
		private GameObject _panelFile;

		[SerializeField]
		private List<UIButton> _btnFileNames;

		[SerializeField]
		private UIButton _btnPrevious;

		[SerializeField]
		private UIButton _btnNext;

		[SerializeField]
		private GameObject _closePanel;

		[SerializeField]
		private UITable _table;

		private List<GmData> _gmDatas;

		private int _pageIndex;

		private int _gmDataIndex;

		private FileInfo[] _fileInfo;

		private void Start()
		{
			string @string = PlayerPrefs.GetString("GmBatch");
			if (@string != string.Empty && @string != null)
			{
				_gmDatas = JsonConvert.DeserializeObject<List<GmData>>(@string);
			}
			else
			{
				_gmDatas = new List<GmData>(_btnsImport.Count);
			}
			for (int i = 0; i < _btnsImport.Count; i++)
			{
				EventDelegate eventDelegate = new EventDelegate(this, "Import");
				eventDelegate.parameters[0].value = i;
				EventDelegate.Add(_btnsImport[i].onClick, eventDelegate);
				if (i < _gmDatas.Count)
				{
					UILabel componentInChildren = _btnsImport[i].GetComponentInChildren<UILabel>();
					componentInChildren.text = _gmDatas[i].Name;
				}
			}
			for (int j = 0; j < _btnsExecute.Count; j++)
			{
				EventDelegate eventDelegate = new EventDelegate(this, "Execute");
				eventDelegate.parameters[0].value = j;
				EventDelegate.Add(_btnsExecute[j].onClick, eventDelegate);
			}
			EventDelegate.Add(_btnPrevious.onClick, Previous);
			EventDelegate.Add(_btnNext.onClick, Next);
			UIEventListener.Get(_closePanel).onClick = Close;
			_panelFile.gameObject.SetGoActive(bActive: false);
		}

		private void OnEnable()
		{
		}

		private void Refresh()
		{
			int num = _pageIndex * 18;
			for (int i = 0; i < 18 && (num + i < _fileInfo.Length || i < _btnFileNames.Count); i++)
			{
				if (num + i >= _fileInfo.Length && i < _btnFileNames.Count)
				{
					_btnFileNames[i].gameObject.SetGoActive(bActive: false);
					continue;
				}
				if (num + i < _fileInfo.Length && i >= _btnFileNames.Count)
				{
					GameObject gameObject = Object.Instantiate(_btnFileNames[0].gameObject) as GameObject;
					gameObject.transform.SetParent(_btnFileNames[0].transform.parent);
					gameObject.transform.localScale = _btnFileNames[0].transform.localScale;
					_btnFileNames.Add(gameObject.GetComponent<UIButton>());
				}
				_btnFileNames[i].gameObject.SetGoActive(bActive: true);
				UILabel componentInChildren = _btnFileNames[i].GetComponentInChildren<UILabel>();
				componentInChildren.text = _fileInfo[num + i].Name;
				EventDelegate eventDelegate = new EventDelegate(this, "SetBatch");
				eventDelegate.parameters[0].value = componentInChildren.text;
				EventDelegate.Set(_btnFileNames[i].onClick, eventDelegate);
			}
			_table.Reposition();
			if (_fileInfo.Length > (_pageIndex + 1) * 18)
			{
				_btnNext.gameObject.SetGoActive(bActive: true);
			}
			else
			{
				_btnNext.gameObject.SetGoActive(bActive: false);
			}
			if (_pageIndex > 0)
			{
				_btnPrevious.gameObject.SetGoActive(bActive: true);
			}
			else
			{
				_btnPrevious.gameObject.SetGoActive(bActive: false);
			}
		}

		private void Import(int index)
		{
			_pageIndex = 0;
			_gmDataIndex = index;
			DirectoryInfo directoryInfo = new DirectoryInfo(Application.persistentDataPath);
			_fileInfo = directoryInfo.GetFiles();
			_panelFile.SetGoActive(bActive: true);
			Refresh();
		}

		private void Previous()
		{
			_pageIndex--;
			Refresh();
		}

		private void Next()
		{
			_pageIndex++;
			Refresh();
		}

		private void Close(GameObject obj)
		{
			_panelFile.SetGoActive(bActive: false);
		}

		private void Execute(int index)
		{
			if (_gmDatas.Count <= index)
			{
				return;
			}
			for (int i = 0; i < _gmDatas[index].CmdCount; i++)
			{
				if (_gmDatas[index].Cmds[i].Active)
				{
					TitanConsole.Console.Eval(_gmDatas[index].Cmds[i].Cmd);
				}
			}
		}

		private void SetBatch(string fileName)
		{
			StreamReader streamReader = new StreamReader(Application.persistentDataPath + "/" + fileName);
			StringBuilder stringBuilder = new StringBuilder();
			string value;
			while ((value = streamReader.ReadLine()) != null)
			{
				stringBuilder.AppendLine(value);
			}
			streamReader.Close();
			value = stringBuilder.ToString();
			if (_gmDatas.Count <= _gmDataIndex)
			{
				_gmDatas.Add(null);
			}
			_gmDatas[_gmDataIndex] = JsonConvert.DeserializeObject<GmData>(value);
			UILabel componentInChildren = _btnsImport[_gmDataIndex].GetComponentInChildren<UILabel>();
			componentInChildren.text = _gmDatas[_gmDataIndex].Name;
			string value2 = JsonConvert.SerializeObject(_gmDatas);
			PlayerPrefs.SetString("GmBatch", value2);
			_panelFile.gameObject.SetGoActive(bActive: false);
		}
	}
}
