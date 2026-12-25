using Game.Common;
using Game.Core.Common;
using Game.Item;
using Game.Player.Common;
using UnityEngine;

namespace Game.Gui.Component.BracerGuild.Transmute
{
	public class UITransmuteEnchantItem : MonoBehaviour
	{
		[SerializeField]
		private UILabel _enabledText;

		[SerializeField]
		private UILabel _lock;

		[SerializeField]
		private UILabel _attrText;

		[SerializeField]
		private EnchantPart _enchantPart;

		private bool _enabled;

		public EnchantPart EnchantPart => _enchantPart;

		public void Reset()
		{
			_enabledText.gameObject.SetGoActive(bActive: false);
			_attrText.gameObject.SetGoActive(bActive: false);
			_lock.gameObject.SetGoActive(bActive: false);
		}

		public bool SetData(ItemStruct item, int part, int costId, int buildLv, int needBuildLv)
		{
			SetAttrDesc(item, part);
			return CheckEnabled(item, part, costId, buildLv, needBuildLv);
		}

		private void CheckLockText()
		{
			if (_attrText.text.Length > 0)
			{
				_lock.text = string.Empty;
			}
		}

		private bool CheckEnabled(ItemStruct item, int part, int costId, int buildLv, int needBuildLv)
		{
			_lock.gameObject.SetGoActive(bActive: true);
			_enabledText.gameObject.SetGoActive(bActive: true);
			int enchantLv = item.GetEnchantLv();
			if (part >= 2 && part - 2 > enchantLv)
			{
				string text = CommonUtil.GetText(2001648);
				_lock.text = string.Format(text, item.GetEnchantPartText(part));
				CheckLockText();
				_enabledText.text = CommonUtil.GetText(2001646);
				return false;
			}
			if (!SingletonBase<CostHandler>.Instance.IsResourceEnough(costId))
			{
				string text = CommonUtil.GetText(2001647);
				_lock.text = text;
				CheckLockText();
				_enabledText.text = CommonUtil.GetText(2001646);
				return false;
			}
			if (buildLv < needBuildLv)
			{
				string text = CommonUtil.GetText(2001649);
				_lock.text = string.Format(text, needBuildLv);
				CheckLockText();
				_enabledText.text = CommonUtil.GetText(2001646);
				return false;
			}
			_lock.text = string.Empty;
			if (part - 1 > enchantLv)
			{
				_enabledText.text = CommonUtil.GetText(2001644);
			}
			else
			{
				_enabledText.text = CommonUtil.GetText(2001645);
			}
			return true;
		}

		private void SetAttrDesc(ItemStruct item, int part)
		{
			_attrText.text = item.GetEnchantDescription(part);
			_attrText.gameObject.SetGoActive(bActive: true);
		}
	}
}
