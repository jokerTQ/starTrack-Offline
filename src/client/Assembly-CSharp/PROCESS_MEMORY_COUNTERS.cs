using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, Size = 40)]
internal struct PROCESS_MEMORY_COUNTERS
{
	public uint cb;

	public uint PageFaultCount;

	public uint PeakWorkingSetSize;

	public uint WorkingSetSize;

	public uint QuotaPeakPagedPoolUsage;

	public uint QuotaPagedPoolUsage;

	public uint QuotaPeakNonPagedPoolUsage;

	public uint QuotaNonPagedPoolUsage;

	public uint PagefileUsage;

	public uint PeakPagefileUsage;
}
