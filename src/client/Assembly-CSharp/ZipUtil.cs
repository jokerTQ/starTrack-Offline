using System;
using System.IO;
using Ionic.Zip;
using UnityEngine;

public class ZipUtil
{
	public static float progress;

	public static void ExtractFile(string zipToUnpack, string unpackDirectory)
	{
	}

	public static void Unzip(string zipFilePath, string location)
	{
		Directory.CreateDirectory(location);
		using (ZipFile zipFile = ZipFile.Read(zipFilePath))
		{
			zipFile.ExtractAll(location, ExtractExistingFileAction.OverwriteSilently);
		}
	}

	public static void Zip(string zipFileName, params string[] files)
	{
		string directoryName = Path.GetDirectoryName(zipFileName);
		Directory.CreateDirectory(directoryName);
		using (ZipFile zipFile = new ZipFile())
		{
			foreach (string fileName in files)
			{
				zipFile.AddFile(fileName, string.Empty);
			}
			zipFile.Save(zipFileName);
		}
	}

	public static ZipInfo ZipWithDictionary(string zipFileName, string ignore_folder_path, int maxSegmentSize, EventHandler<SaveProgressEventArgs> SaveProgress, params string[] files)
	{
		string directoryName = Path.GetDirectoryName(zipFileName);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		else
		{
			string[] files2 = Directory.GetFiles(directoryName, "*.*", SearchOption.AllDirectories);
			for (int i = 0; i < files2.Length; i++)
			{
				File.Delete(files2[i]);
				Debug.Log("delete file:" + files2[i]);
			}
		}
		string directoryPathInArchive = string.Empty;
		ZipInfo zipInfo = new ZipInfo();
		using (ZipFile zipFile = new ZipFile())
		{
			foreach (string text in files)
			{
				if (ignore_folder_path != null)
				{
					directoryPathInArchive = Path.GetDirectoryName(text).Replace(ignore_folder_path, string.Empty);
				}
				FileInfo fileInfo = new FileInfo(text);
				zipInfo.Size += (ulong)fileInfo.Length;
				zipFile.AddFile(text, directoryPathInArchive);
			}
			zipFile.SaveProgress += SaveProgress;
			zipFile.MaxOutputSegmentSize = maxSegmentSize;
			zipFile.Save(zipFileName);
			zipInfo.NumberOfSegmentsForMostRecentSave = zipFile.NumberOfSegmentsForMostRecentSave;
			return zipInfo;
		}
	}
}
