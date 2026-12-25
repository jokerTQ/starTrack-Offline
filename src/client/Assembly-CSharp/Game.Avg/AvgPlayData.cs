using System.Collections.Generic;
using UnityEngine;

namespace Game.Avg
{
	public class AvgPlayData : ScriptableObject
	{
		public List<DialogueFrame> dialogueFrames = new List<DialogueFrame>();

		public List<ExternalData> backgrounds = new List<ExternalData>();

		public List<ExternalData> bgm = new List<ExternalData>();

		public List<ExternalData> memory = new List<ExternalData>();

		public Ending ending = new Ending();

		public BgmStatus bgmStatus = new BgmStatus();

		public List<CharAniCtrller> charAniCtrller = new List<CharAniCtrller>();

		public Template avgTemplate = new Template();

		public int triggerID;

		public int FrameCount => dialogueFrames.Count;

		public int BgCount => backgrounds.Count;

		public int Bgm => bgm.Count;

		public int MemoryCount => memory.Count;

		public List<Option> EndingOptions
		{
			get
			{
				if (ending.type == EndingType.Options)
				{
					return ending.options;
				}
				return new List<Option>();
			}
		}

		public int EndingEventTrigger
		{
			get
			{
				if (ending.type == EndingType.TriggerEvent && ending.options.Count > 0)
				{
					return ending.options[0].eventID;
				}
				return 0;
			}
		}

		public AvgTemplate Template
		{
			get
			{
				return avgTemplate.template;
			}
			set
			{
				avgTemplate.template = value;
			}
		}

		public int TriggerID
		{
			get
			{
				return triggerID;
			}
			set
			{
				triggerID = value;
			}
		}

		public PreloadData GetPreloadData()
		{
			PreloadData preloadData = new PreloadData();
			preloadData.backgrounds = new int[backgrounds.Count];
			for (int i = 0; i < backgrounds.Count; i++)
			{
				preloadData.backgrounds[i] = backgrounds[i].id;
			}
			preloadData.bgm = new int[bgm.Count];
			for (int j = 0; j < bgm.Count; j++)
			{
				preloadData.bgm[j] = bgm[j].id;
			}
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			List<int> list4 = new List<int>();
			List<int> list5 = new List<int>();
			List<int> list6 = new List<int>();
			List<int> list7 = new List<int>();
			for (int k = 0; k < dialogueFrames.Count; k++)
			{
				if (dialogueFrames[k].charPos != 0 && dialogueFrames[k].character.charID != 0)
				{
					list.Add(dialogueFrames[k].character.charID);
				}
				if (dialogueFrames[k].voice.id != 0)
				{
					list2.Add(dialogueFrames[k].voice.id);
				}
				if (dialogueFrames[k].sfx.id != 0)
				{
					list3.Add(dialogueFrames[k].sfx.id);
				}
				if (dialogueFrames[k].itemID > 0)
				{
					list4.Add(dialogueFrames[k].itemID);
				}
				if (dialogueFrames[k].expression != 0 && dialogueFrames[k].character.charID != 0)
				{
					list6.Add(dialogueFrames[k].expression);
				}
				if (dialogueFrames[k].itemIconID != 0)
				{
					list5.Add(dialogueFrames[k].itemIconID);
				}
				if (dialogueFrames[k].avgImageID != 0)
				{
					list7.Add(dialogueFrames[k].avgImageID);
				}
			}
			preloadData.chars = list.ToArray();
			preloadData.voices = list2.ToArray();
			preloadData.sfx = list3.ToArray();
			preloadData.items = list4.ToArray();
			preloadData.expression = list6.ToArray();
			preloadData.itemIcon = list5.ToArray();
			preloadData.image = list7.ToArray();
			return preloadData;
		}

		public int GetBackground(int frameIdx)
		{
			int num = frameIdx + 1;
			for (int i = 0; i < backgrounds.Count; i++)
			{
				if (backgrounds[i].start <= num && num <= backgrounds[i].end)
				{
					return backgrounds[i].id;
				}
			}
			return 0;
		}

		public int GetBgm(int frameIdx)
		{
			int num = frameIdx + 1;
			for (int i = 0; i < bgm.Count; i++)
			{
				if (bgm[i].start <= num && num <= bgm[i].end)
				{
					return bgm[i].id;
				}
			}
			return 0;
		}

		public bool GetMemory(int frameIdx)
		{
			int num = frameIdx + 1;
			for (int i = 0; i < memory.Count; i++)
			{
				if (memory[i].start <= num && num <= memory[i].end)
				{
					return true;
				}
			}
			return false;
		}

		public DialogueFrame GetDialogueFrame(int frameIdx)
		{
			if (dialogueFrames.Count > frameIdx)
			{
				return dialogueFrames[frameIdx];
			}
			return null;
		}
	}
}
