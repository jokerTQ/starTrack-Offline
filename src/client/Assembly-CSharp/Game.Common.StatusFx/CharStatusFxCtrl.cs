using UnityEngine;

namespace Game.Common.StatusFx
{
	public class CharStatusFxCtrl : StatusFxCtrl
	{
		public const string DefaultHpName = "Bip001";

		private CharStatusFxConf _statusConf;

		protected override Transform DefaultHP
		{
			get
			{
				if ((bool)_hpConf)
				{
					return _hpConf.GetHp("Bip001").Hp;
				}
				return base.DefaultHP;
			}
		}

		public override BodyType BodyType
		{
			get
			{
				if ((bool)_statusConf)
				{
					return _statusConf.BodyType;
				}
				return base.BodyType;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			_statusConf = GetComponent<CharStatusFxConf>();
		}
	}
}
