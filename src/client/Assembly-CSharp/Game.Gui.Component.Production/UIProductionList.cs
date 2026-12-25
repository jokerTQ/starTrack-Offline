using System.Collections.Generic;
using Game.Design;
using Game.Gui.Component.Common;
using Game.Gui.Component.Production.Summery.Components;
using TitanUtil;
using UnityEngine;

namespace Game.Gui.Component.Production
{
	public class UIProductionList : UIProductionBase
	{
		[SerializeField]
		private UIPageSwitcher pageSwitcher;

		[SerializeField]
		private UIToggle[] typeToggles;

		[SerializeField]
		private UILabel[] typeLabels;

		[SerializeField]
		private ProductListPageContent pageContentHandler;

		private bool[] lastToggleValues;

		private List<int> recipeTypes = new List<int>();

		private List<R_DesignCabinRecipeRow> recipeList;

		private GameObject[] toggleObjs;

		protected override void Awake()
		{
			base.Awake();
			pageSwitcher.AddPageClickCallback(pageContentHandler.CbForwardPage, pageContentHandler.CbBackWardPage);
			toggleObjs = new GameObject[typeToggles.Length];
			lastToggleValues = new bool[typeToggles.Length];
			for (int i = 0; i < typeToggles.Length; i++)
			{
				typeToggles[i].startsActive = false;
				EventDelegate.Add(typeToggles[i].onChange, CbOnToggleValueChange);
				toggleObjs[i] = typeToggles[i].gameObject;
			}
		}

		public void SetContent(List<R_DesignCabinRecipeRow> recipeList)
		{
			if (recipeList.Count > 0)
			{
				recipeList.Sort(RecipeRowCompare);
			}
			for (int i = 0; i < lastToggleValues.Length; i++)
			{
				lastToggleValues[i] = false;
			}
			this.recipeList = recipeList;
			recipeTypes.Clear();
			for (int j = 0; j < recipeList.Count; j++)
			{
				if (!recipeTypes.Contains(recipeList[j].RecipeType))
				{
					recipeTypes.Add(recipeList[j].RecipeType);
				}
			}
			if (recipeTypes.Count > toggleObjs.Length)
			{
				Log.Warn("recipeTypes.Count > toggleObjs.Length");
			}
			if (recipeTypes.Count <= 1)
			{
				typeLabels[0].text = RTDesignUtil.TextForm.GetText(801050 + GetRecipeTypeInList(0));
				toggleObjs[1].SetGoActive(bActive: false);
				toggleObjs[2].SetGoActive(bActive: false);
			}
			else
			{
				typeLabels[0].text = RTDesignUtil.TextForm.GetText(800100);
				toggleObjs[1].SetGoActive(bActive: true);
				typeLabels[1].text = RTDesignUtil.TextForm.GetText(801050 + GetRecipeTypeInList(0));
				toggleObjs[2].SetGoActive(bActive: true);
				typeLabels[2].text = RTDesignUtil.TextForm.GetText(801050 + GetRecipeTypeInList(1));
			}
			typeToggles[0].startsActive = true;
			typeToggles[0].Set(state: true);
			CbOnToggleValueChange();
		}

		public override void Hide()
		{
			base.Hide();
			for (int i = 0; i < typeToggles.Length; i++)
			{
				typeToggles[i].Set(state: false);
			}
			for (int j = 0; j < lastToggleValues.Length; j++)
			{
				lastToggleValues[j] = false;
			}
		}

		public void AddOnClickRecipeItemCB(ProductListPageIem.OnClickRecipeItemCB callback)
		{
			pageContentHandler.AddOnClickRecipeItemCB(callback);
		}

		private static int RecipeRowCompare(R_DesignCabinRecipeRow recipeRowA, R_DesignCabinRecipeRow recipeRowB)
		{
			return recipeRowA.Id - recipeRowB.Id;
		}

		private void CbOnToggleValueChange()
		{
			if (typeToggles[0].value != lastToggleValues[0])
			{
				lastToggleValues[0] = typeToggles[0].value;
				if (lastToggleValues[0])
				{
					pageContentHandler.SetContent(recipeList);
					pageSwitcher.SetPageInfo(1, pageContentHandler.MaxPages);
				}
			}
			if (typeToggles[1].value != lastToggleValues[1])
			{
				lastToggleValues[1] = typeToggles[1].value;
				if (lastToggleValues[1])
				{
					List<R_DesignCabinRecipeRow> recipeByType = RTDesignUtil.CabinRecipeForm.GetRecipeByType(recipeList, GetRecipeTypeInList(0));
					pageContentHandler.SetContent(recipeByType);
					pageSwitcher.SetPageInfo(1, pageContentHandler.MaxPages);
				}
			}
			if (typeToggles[2].value != lastToggleValues[2])
			{
				lastToggleValues[2] = typeToggles[2].value;
				if (lastToggleValues[2])
				{
					List<R_DesignCabinRecipeRow> recipeByType2 = RTDesignUtil.CabinRecipeForm.GetRecipeByType(recipeList, GetRecipeTypeInList(1));
					pageContentHandler.SetContent(recipeByType2);
					pageSwitcher.SetPageInfo(1, pageContentHandler.MaxPages);
				}
			}
		}

		private int GetRecipeTypeInList(int index)
		{
			int result = 0;
			if (recipeTypes.Count >= index + 1)
			{
				result = recipeTypes[index];
			}
			else
			{
				Log.Warn("recipeTypes.Count > index + 1 = false. index " + index);
			}
			return result;
		}
	}
}
