using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core.Common;
using Game.Core.Gui.Panel;
using Game.Design;
using Game.Gui.Component.BracerGuild.Transmute;
using Game.Gui.Panel;
using Game.Player.Guild;
using Game.Res.Atlas;
using UnityEngine;

namespace Game.Gui.Component.Guild
{
	public class UIGuildFactoryEquip : MonoBehaviour, GuildFactoryConsoleBase
	{
		[SerializeField]
		private UILabel m_TxtRatio;

		[SerializeField]
		private UILabel m_TxtName;

		[SerializeField]
		private GameObject m_BtnRefom;

		[SerializeField]
		private GameObject m_SpriteGrid;

		private UISprite[] _spriteIcons;

		public void Init()
		{
			base.gameObject.SetGoActive(bActive: true);
			Refresh();
		}

		public void Refresh()
		{
		}

		public void SettingInfo(int key, GuildBuild build, ref BuildInfo info)
		{
			Dictionary<int, R_DesignGuildBuildEquipRow> dictionary = RTDesignUtil.GuildBuildEquipForm.BuildEquipMap[key];
			R_DesignGuildBuildEquipRow r_DesignGuildBuildEquipRow = ((!dictionary.ContainsKey((int)build.level)) ? dictionary[1] : dictionary[(int)build.level]);
			info.nameID = r_DesignGuildBuildEquipRow.nameID;
			info.group = (uint)r_DesignGuildBuildEquipRow.group;
			info.lockLV = r_DesignGuildBuildEquipRow.lockLV;
			info.nowXP = (int)build.xp;
			info.needXP = r_DesignGuildBuildEquipRow.needXP;
			info.itemToXP = r_DesignGuildBuildEquipRow.ItemToXP;
			info.description = CommonUtil.GetText(r_DesignGuildBuildEquipRow.param);
			R_DesignItemForm itemForm = RTDesignUtil.ItemForm;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			int num = 0;
			using (Dictionary<int, int[]>.Enumerator enumerator = r_DesignGuildBuildEquipRow.ItemToXP.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					stringBuilder.Append(itemForm.GetRow(enumerator.Current.Key).ItemName).AppendLine();
					stringBuilder2.AppendFormat(CommonUtil.GetText(2001211), enumerator.Current.Value[1]).AppendLine();
					if (num < _spriteIcons.Length)
					{
						AtlasUtil.LoadAtlas(ItemIcon.GetIconID(enumerator.Current.Key), _spriteIcons[num]);
					}
				}
			}
			m_TxtRatio.text = stringBuilder2.ToString();
			m_TxtName.text = stringBuilder.ToString();
			for (int i = 0; i < _spriteIcons.Length; i++)
			{
				if (i < r_DesignGuildBuildEquipRow.ItemToXP.Count)
				{
					_spriteIcons[i].gameObject.SetGoActive(bActive: true);
				}
				else
				{
					_spriteIcons[i].gameObject.SetGoActive(bActive: false);
				}
			}
			if (SingletonBase<PlayerGuild>.Instance.MyGuild.Level >= r_DesignGuildBuildEquipRow.lockLV)
			{
				bool flag = build.active;
				m_BtnRefom.SetGoActive(!flag);
			}
			else
			{
				m_BtnRefom.SetGoActive(bActive: false);
			}
			UIEventListener.Get(m_BtnRefom).onClick = onClick_Reform;
		}

		public void SetDefaultValue()
		{
			m_TxtRatio.text = string.Empty;
			for (int i = 0; i < 7; i++)
			{
				m_TxtRatio.text += "0\n";
			}
			m_BtnRefom.SetGoActive(bActive: false);
		}

		private void onClick_Reform(GameObject go)
		{
			PanelUtil.LaunchPanel("panel_transmute", PanelAnchor.Center, CbEnterTransmute, PanelControlOption.ActivePanel, -1, PanelGroup.GameUI);
			BR.GCorePanelMgr.ClosePanel("panel_guild");
		}

		private void CbEnterTransmute(PanelRes resObj, ExceptionBase resException, params object[] args)
		{
			if (resException == null)
			{
				BR.GCorePanelMgr.GetPanel<PanelTransmute>().EnterEnchant(TransmuteType.Equipment);
			}
		}

		private void Awake()
		{
			if (m_SpriteGrid != null)
			{
				_spriteIcons = m_SpriteGrid.GetComponentsInChildren<UISprite>();
			}
		}
	}
}
