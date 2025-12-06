using System;
using UnityEngine;

// Token: 0x02000DAA RID: 3498
public static class TimeEx
{
	// Token: 0x06006909 RID: 26889 RVA: 0x001EBF60 File Offset: 0x001EA160
	public static int GetTimeStamp()
	{
		return (int)DateTime.UtcNow.Subtract(TimeEx.dt2).TotalSeconds;
	}

	// Token: 0x0600690A RID: 26890 RVA: 0x001EBF88 File Offset: 0x001EA188
	public static int GetTimeStampLocal()
	{
		return (int)DateTime.Now.Subtract(TimeEx.dt2).TotalSeconds;
	}

	// Token: 0x0600690B RID: 26891 RVA: 0x001EBFB0 File Offset: 0x001EA1B0
	public static int GetTimeStampMidNight()
	{
		DateTime dateTime = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc);
		return (int)dateTime.Subtract(TimeEx.dt2).TotalSeconds;
	}

	// Token: 0x0600690C RID: 26892 RVA: 0x001EC008 File Offset: 0x001EA208
	public static double GetTimeStampMidNightD()
	{
		DateTime dateTime = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc);
		return dateTime.Subtract(TimeEx.dt2).TotalSeconds;
	}

	// Token: 0x0600690D RID: 26893 RVA: 0x001EC05C File Offset: 0x001EA25C
	public static double GetTimeStampD()
	{
		return DateTime.UtcNow.Subtract(TimeEx.dt2).TotalSeconds;
	}

	// Token: 0x0600690E RID: 26894 RVA: 0x001EC084 File Offset: 0x001EA284
	public static int GetTimeNextDay()
	{
		DateTime dateTime = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc);
		dateTime = dateTime.AddDays(1.0);
		int num = (int)dateTime.Subtract(TimeEx.dt2).TotalSeconds;
		return Mathf.Max(num - TimeEx.GetTimeStampLocal(), 0);
	}

	// Token: 0x0600690F RID: 26895 RVA: 0x001EC0FC File Offset: 0x001EA2FC
	public static double GetTimeStampM()
	{
		return DateTime.UtcNow.Subtract(TimeEx.dt2).TotalMilliseconds;
	}

	// Token: 0x06006910 RID: 26896 RVA: 0x001EC124 File Offset: 0x001EA324
	public static string GetDate()
	{
		return string.Concat(new string[]
		{
			DateTime.Now.Year.ToString(),
			"/",
			DateTime.Now.Month.ToString(),
			"/",
			DateTime.Now.Day.ToString()
		});
	}

	// Token: 0x06006911 RID: 26897 RVA: 0x001EC198 File Offset: 0x001EA398
	public static string GetHourMinute()
	{
		string text = string.Empty;
		if (DateTime.Now.Hour < 10)
		{
			text = "0";
		}
		text += DateTime.Now.Hour;
		if (DateTime.Now.Minute < 10)
		{
			text += "0";
		}
		return text + DateTime.Now.Minute;
	}

	// Token: 0x06006912 RID: 26898 RVA: 0x001EC21C File Offset: 0x001EA41C
	public static string GetDayPrevious()
	{
		DateTime dateTime = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc);
		dateTime = dateTime.AddDays(-1.0);
		return string.Concat(new string[]
		{
			dateTime.Year.ToString(),
			"/",
			dateTime.Month.ToString(),
			"/",
			dateTime.Day.ToString()
		});
	}

	// Token: 0x06006913 RID: 26899 RVA: 0x001EC2C0 File Offset: 0x001EA4C0
	public static string GetDayPreviousForce(string date)
	{
		string[] array = date.Split(new char[]
		{
			'/'
		});
		DateTime dateTime = new DateTime(array[0].ToInt(0), array[1].ToInt(0), array[2].ToInt(0), 0, 0, 0, DateTimeKind.Utc);
		dateTime = dateTime.AddDays(-1.0);
		return string.Concat(new string[]
		{
			dateTime.Year.ToString(),
			"/",
			dateTime.Month.ToString(),
			"/",
			dateTime.Day.ToString()
		});
	}

	// Token: 0x06006914 RID: 26900 RVA: 0x001EC368 File Offset: 0x001EA568
	public static int GetTimeStampByDate(string date)
	{
		string[] array = date.Split(new char[]
		{
			'/'
		});
		int result = 0;
		if (array.Length > 1)
		{
			DateTime dateTime = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, DateTime.UtcNow.Day, 0, 0, 0, DateTimeKind.Utc);
			DateTime dateTime2 = new DateTime(array[0].ToInt(0), array[1].ToInt(0), array[2].ToInt(0), 0, 0, 0, DateTimeKind.Utc);
			result = (int)dateTime.Subtract(TimeEx.dt2).TotalSeconds - (int)dateTime2.Subtract(TimeEx.dt2).TotalSeconds;
		}
		return result;
	}

	// Token: 0x06006915 RID: 26901 RVA: 0x001EC41C File Offset: 0x001EA61C
	public static double GetFakeTimeStamp()
	{
		return 999999999999.0;
	}

	// Token: 0x040059AF RID: 22959
	private static DateTime dt2 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	// Token: 0x040059B0 RID: 22960
	public static readonly int kDayInSeconds = 86400;
}
