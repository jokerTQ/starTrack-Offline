namespace Game.Common
{
	public interface IProgresser
	{
		float ForceProgress { get; set; }

		void Update();
	}
}
