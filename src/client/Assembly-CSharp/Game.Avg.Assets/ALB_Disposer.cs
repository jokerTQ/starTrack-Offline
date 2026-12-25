namespace Game.Avg.Assets
{
	internal static class ALB_Disposer
	{
		internal static void DoDispose(this AssetsLoadBase cbase)
		{
			cbase?.Dispose();
		}
	}
}
