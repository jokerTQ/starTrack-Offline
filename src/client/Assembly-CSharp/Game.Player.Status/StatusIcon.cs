using System;
using Game.Design;

namespace Game.Player.Status
{
	public sealed class StatusIcon : IDisposable
	{
		public int Id { get; private set; }

		public string Atlas { get; private set; }

		public string Sprite { get; private set; }

		public StatusIcon(int id)
		{
			R_DesignSpriteRow row = RTDesignUtil.SpriteForm.GetRow(id);
			Id = id;
			Atlas = ((!row.IsAvailable()) ? string.Empty : row.Atlas);
			Sprite = ((!row.IsAvailable()) ? string.Empty : row.Sprite);
		}

		~StatusIcon()
		{
			Dispose();
		}

		public void Dispose()
		{
			Atlas = null;
			Sprite = null;
		}
	}
}
