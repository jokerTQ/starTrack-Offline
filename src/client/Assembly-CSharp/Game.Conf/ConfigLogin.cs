using System.Collections.Generic;
using System.IO;
using Game.Common;
using Game.Core.Common;
using Game.Core.Conf;
using UnityEngine;

namespace Game.Conf
{
	public sealed class ConfigLogin : ScriptableObject
	{
		[SerializeField]
		private string _editorLoginUsername;

		[SerializeField]
		private string _editorLoginPassword;

		[SerializeField]
		private string _gameServerDefault;

		[SerializeField]
		private GameServer[] _gameServers = new GameServer[0];

		private Dictionary<string, GameServer> _serverLookup;

		private GameServer _chooseGameServer;

		private GameServer[] _allGameServers;

		private bool _versionCheck;

		private string _serverVersion;

		private string _compatibility;

		private string _androidGoogleAdsId;

		private string _iosGoogleAdsId;

		private string _iosSandBoxKey;

		private string _strMaxIdSerName;

		public string EditorLoginUsername
		{
			get
			{
				return _editorLoginUsername;
			}
			set
			{
				_editorLoginUsername = value;
			}
		}

		public string EditorLoginPassword
		{
			get
			{
				return _editorLoginPassword;
			}
			set
			{
				_editorLoginPassword = value;
			}
		}

		public string GameServerDefault
		{
			get
			{
				return _gameServerDefault;
			}
			set
			{
				_gameServerDefault = value;
			}
		}

		public GameServer[] GameServers
		{
			get
			{
				return _gameServers;
			}
			set
			{
				_gameServers = value;
			}
		}

		public GameServer ChooseGameServer
		{
			get
			{
				return _chooseGameServer;
			}
			set
			{
				_chooseGameServer = value;
			}
		}

		public GameServer[] AllGameServers
		{
			get
			{
				return _allGameServers;
			}
			set
			{
				_allGameServers = value;
				OnSetAllGameSers();
			}
		}

		public bool VersionCheck
		{
			get
			{
				return _versionCheck;
			}
			set
			{
				_versionCheck = value;
			}
		}

		public string ServerVersion
		{
			get
			{
				return _serverVersion;
			}
			set
			{
				_serverVersion = value;
			}
		}

		public string Compatibility
		{
			get
			{
				return _compatibility;
			}
			set
			{
				_compatibility = value;
			}
		}

		public string AndroidGoogleAdsId => _androidGoogleAdsId;

		public string IosGoogleAdsId => _iosGoogleAdsId;

		public string IosSandBoxKey
		{
			get
			{
				return _iosSandBoxKey;
			}
			set
			{
				_iosSandBoxKey = value;
			}
		}

		public GameServer MaxIdGameServer
		{
			get
			{
				if (string.IsNullOrEmpty(_strMaxIdSerName))
				{
					return null;
				}
				GameServer value = null;
				ServerLookup.TryGetValue(_strMaxIdSerName, out value);
				return value;
			}
		}

		public static ConfigLogin Instance => SingletonBase<ConfigManager>.Instance.GetConfig<ConfigLogin>();

		private Dictionary<string, GameServer> ServerLookup
		{
			get
			{
				if (_serverLookup == null)
				{
					_serverLookup = new Dictionary<string, GameServer>();
					if (_allGameServers != null)
					{
						for (int i = 0; i < _allGameServers.Length; i++)
						{
							GameServer gameServer = _allGameServers[i];
							_serverLookup.Add(gameServer.Name, gameServer);
						}
					}
				}
				return _serverLookup;
			}
		}

		public void ClearRuntimeData()
		{
			_serverLookup = null;
			_chooseGameServer = null;
			_allGameServers = null;
		}

		private void OnSetAllGameSers()
		{
			int num = -1;
			for (int i = 0; i < _allGameServers.Length; i++)
			{
				if (_allGameServers[i] == null)
				{
					return;
				}
				if (_allGameServers[i].Id > num)
				{
					num = _allGameServers[i].Id;
					_strMaxIdSerName = _allGameServers[i].Name;
				}
			}
			_serverLookup = new Dictionary<string, GameServer>(_allGameServers.Length);
			if (_allGameServers != null)
			{
				for (int j = 0; j < _allGameServers.Length; j++)
				{
					GameServer gameServer = _allGameServers[j];
					_serverLookup.Add(gameServer.Name, gameServer);
				}
			}
		}

		public void WriteAllServers()
		{
			string path = $"servers/all.txt";
			if (!Directory.Exists(Path.GetDirectoryName(path)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(path));
			}
			if (!File.Exists(path))
			{
				File.Create(path).Dispose();
			}
			StreamWriter streamWriter = new StreamWriter(path);
			foreach (KeyValuePair<string, GameServer> item in ServerLookup)
			{
				streamWriter.WriteLine($"\"{item.Value.Name}\" => array(");
				streamWriter.WriteLine($"\t\"id\" \t\t=> {item.Value.Id},");
				streamWriter.WriteLine(string.Format("\t\"gates\" \t=> array(", item.Value.Name));
				for (int i = 0; i < item.Value.Addresses.Length; i++)
				{
					streamWriter.WriteLine($"\t\tarray(\"{item.Value.Addresses[i].Host}\", {item.Value.Addresses[i].Port}),");
				}
				streamWriter.WriteLine($"\t),");
				streamWriter.WriteLine($"),");
			}
			streamWriter.Close();
		}

		public bool HasGameServer(string serverName)
		{
			return ServerLookup.ContainsKey(serverName);
		}

		public GameServer GetGameServer(string serverName)
		{
			return ServerLookup[serverName];
		}

		public GameServer IdGetGameSer(int iSerID)
		{
			if (iSerID == -1)
			{
				return null;
			}
			for (int i = 0; i < _allGameServers.Length; i++)
			{
				if (_allGameServers[i].Id == iSerID)
				{
					return _allGameServers[i];
				}
			}
			return null;
		}

		public GameServer GetPrefsLastSelectedServer()
		{
			return IdGetGameSer(ClientPrefs.SERVER_SETTING.LastServerID);
		}
	}
}
