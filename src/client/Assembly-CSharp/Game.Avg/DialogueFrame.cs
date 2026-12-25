using System;

namespace Game.Avg
{
	[Serializable]
	public class DialogueFrame
	{
		[Serializable]
		public class Char
		{
			public int charID;

			public int speaker;

			public bool displayName = true;

			public bool mirror;
		}

		[Serializable]
		public class Audio
		{
			public int id;

			public bool first;
		}

		public AvgTemplate template;

		public Char character = new Char();

		public int expression;

		public AvgCharPos charPos;

		public int strID;

		public bool isApha;

		public int nameSize = 50;

		public int contentSize = 40;

		public bool isClearModle;

		public bool CharFadeIn;

		public bool CharFadeOut;

		public Audio voice = new Audio();

		public Audio sfx = new Audio();

		public FxType effect;

		public int itemID;

		public int itemIconID;

		public int avgImageID;
	}
}
