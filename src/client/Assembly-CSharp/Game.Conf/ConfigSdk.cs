using Defines;
using UnityEngine;

namespace Game.Conf
{
	public sealed class ConfigSdk : ScriptableObject
	{
		[SerializeField]
		private GameSdkType _gameSdkType = GameSdkType.Bili;

		public GameSdkType GameSdkType
		{
			get
			{
				return _gameSdkType;
			}
			set
			{
				_gameSdkType = value;
			}
		}
	}
}
