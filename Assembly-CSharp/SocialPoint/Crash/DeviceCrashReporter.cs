using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using SocialPoint.Hardware;
using SocialPoint.IO;
using SocialPoint.Network;
using UnityEngine;

namespace SocialPoint.Crash
{
	// Token: 0x020004CF RID: 1231
	public class DeviceCrashReporter : BaseCrashReporter
	{
		// Token: 0x06002873 RID: 10355 RVA: 0x000BF04C File Offset: 0x000BD24C
		public DeviceCrashReporter(MonoBehaviour behaviour, IHttpClient client, IDeviceInfo deviceInfo, BreadcrumbManager breadcrumbManager = null) : base(behaviour, client, deviceInfo, breadcrumbManager)
		{
			this._crashesBasePath = PathsManager.PersistentDataPath + "/crashes/";
			if (!Directory.Exists(this._crashesBasePath))
			{
				Directory.CreateDirectory(this._crashesBasePath);
			}
			GameObject gameObject = new GameObject("SocialPoint.DeviceCrashReporterListener");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			this._listener = gameObject.AddComponent<DeviceCrashReporterListener>();
			this._nativeObject = DeviceCrashReporter.SPUnityCrashReporterCreate(this._crashesBasePath, deviceInfo.AppInfo.Version, "-", ".crash", ".logcat", this._listener.gameObject.name);
		}

		// Token: 0x06002874 RID: 10356
		[DllImport("sp_unity_crash_reporter")]
		private static extern void SPUnityCrashReporterEnable(UIntPtr ctx);

		// Token: 0x06002875 RID: 10357
		[DllImport("sp_unity_crash_reporter")]
		private static extern void SPUnityCrashReporterDisable(UIntPtr ctx);

		// Token: 0x06002876 RID: 10358
		[DllImport("sp_unity_crash_reporter")]
		private static extern void SPUnityCrashReporterForceCrash();

		// Token: 0x06002877 RID: 10359
		[DllImport("sp_unity_crash_reporter")]
		private static extern UIntPtr SPUnityCrashReporterCreate(string path, string version, string separator, string crashExtension, string logExtension, string gameObject);

		// Token: 0x06002878 RID: 10360
		[DllImport("sp_unity_crash_reporter")]
		private static extern void SPUnityCrashReporterDestroy(UIntPtr ctx);

		// Token: 0x06002879 RID: 10361 RVA: 0x000BF0F0 File Offset: 0x000BD2F0
		~DeviceCrashReporter()
		{
			DeviceCrashReporter.SPUnityCrashReporterDestroy(this._nativeObject);
		}

		// Token: 0x0600287A RID: 10362 RVA: 0x000BF130 File Offset: 0x000BD330
		protected override void OnEnable()
		{
			DeviceCrashReporter.SPUnityCrashReporterEnable(this._nativeObject);
		}

		// Token: 0x0600287B RID: 10363 RVA: 0x000BF140 File Offset: 0x000BD340
		protected override void OnDisable()
		{
			DeviceCrashReporter.SPUnityCrashReporterDisable(this._nativeObject);
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x000BF150 File Offset: 0x000BD350
		protected override void OnDestroy()
		{
			DeviceCrashReporter.SPUnityCrashReporterDisable(this._nativeObject);
		}

		// Token: 0x0600287D RID: 10365 RVA: 0x000BF160 File Offset: 0x000BD360
		public override void ForceCrash()
		{
			DeviceCrashReporter.SPUnityCrashReporterForceCrash();
		}

		// Token: 0x0600287E RID: 10366 RVA: 0x000BF168 File Offset: 0x000BD368
		protected override List<BaseCrashReporter.Report> GetPendingCrashes()
		{
			List<BaseCrashReporter.Report> list = new List<BaseCrashReporter.Report>();
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(this._crashesBasePath);
				FileInfo[] files = directoryInfo.GetFiles();
				foreach (FileInfo fileInfo in files)
				{
					if (fileInfo.Extension == ".crash")
					{
						list.Add(new DeviceCrashReporter.DeviceReport(fileInfo.FullName)
						{
							Uuid = fileInfo.Name
						});
					}
				}
			}
			catch (DirectoryNotFoundException)
			{
				Debug.LogError(string.Format("Crash folder '{0}' not found.", this._crashesBasePath));
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("Exception getting pending crashes: {0}", arg));
			}
			return list;
		}

		// Token: 0x04001D18 RID: 7448
		private const string PluginModuleName = "sp_unity_crash_reporter";

		// Token: 0x04001D19 RID: 7449
		public const string CrashesFolder = "/crashes/";

		// Token: 0x04001D1A RID: 7450
		public const string CrashExtension = ".crash";

		// Token: 0x04001D1B RID: 7451
		public const string LogExtension = ".logcat";

		// Token: 0x04001D1C RID: 7452
		public const string FileSeparator = "-";

		// Token: 0x04001D1D RID: 7453
		private string _crashesBasePath;

		// Token: 0x04001D1E RID: 7454
		private UIntPtr _nativeObject;

		// Token: 0x04001D1F RID: 7455
		private DeviceCrashReporterListener _listener;

		// Token: 0x020004D0 RID: 1232
		private class DeviceReport : BaseCrashReporter.Report
		{
			// Token: 0x0600287F RID: 10367 RVA: 0x000BF254 File Offset: 0x000BD454
			public DeviceReport(string fullCrashPath)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fullCrashPath);
				string logPath = string.Concat(new object[]
				{
					Path.GetDirectoryName(fullCrashPath),
					Path.DirectorySeparatorChar,
					fileNameWithoutExtension,
					".logcat"
				});
				string[] separator = new string[]
				{
					"-"
				};
				string[] array = fileNameWithoutExtension.Split(separator, StringSplitOptions.None);
				this._timestamp = long.Parse(array[0]);
				this._crashVersion = ((array.Length <= 1) ? string.Empty : array[1]);
				this.CrashPath = fullCrashPath;
				this.LogPath = logPath;
			}

			// Token: 0x170005F9 RID: 1529
			// (get) Token: 0x06002880 RID: 10368 RVA: 0x000BF2EC File Offset: 0x000BD4EC
			// (set) Token: 0x06002881 RID: 10369 RVA: 0x000BF2F4 File Offset: 0x000BD4F4
			private string CrashPath { get; set; }

			// Token: 0x170005FA RID: 1530
			// (get) Token: 0x06002882 RID: 10370 RVA: 0x000BF300 File Offset: 0x000BD500
			// (set) Token: 0x06002883 RID: 10371 RVA: 0x000BF308 File Offset: 0x000BD508
			private string LogPath { get; set; }

			// Token: 0x06002884 RID: 10372 RVA: 0x000BF314 File Offset: 0x000BD514
			private static bool TryReadFile(string filePath, out byte[] content)
			{
				bool result = false;
				content = null;
				if (FileUtils.ExistsFile(filePath))
				{
					try
					{
						content = FileUtils.ReadAllBytes(filePath);
						result = true;
					}
					catch (Exception ex)
					{
						content = Encoding.UTF8.GetBytes(string.Format("Error reading crash file {0} : {1}", filePath, ex.Message));
					}
				}
				return result;
			}

			// Token: 0x06002885 RID: 10373 RVA: 0x000BF380 File Offset: 0x000BD580
			public override void Remove()
			{
				if (FileUtils.ExistsFile(this.CrashPath))
				{
					FileUtils.DeleteFile(this.CrashPath);
				}
				if (FileUtils.ExistsFile(this.LogPath))
				{
					FileUtils.DeleteFile(this.LogPath);
				}
			}

			// Token: 0x170005FB RID: 1531
			// (get) Token: 0x06002886 RID: 10374 RVA: 0x000BF3C8 File Offset: 0x000BD5C8
			public override string StackTrace
			{
				get
				{
					string result = null;
					byte[] bytes;
					if (DeviceCrashReporter.DeviceReport.TryReadFile(this.CrashPath, out bytes))
					{
						int num = 4 * (int)Math.Ceiling((double)bytes.Length / 3.0);
						char[] array = new char[num];
						int count = Convert.ToBase64CharArray(bytes, 0, bytes.Length, array, 0);
						bytes = Encoding.UTF8.GetBytes(array, 0, count);
						result = Encoding.UTF8.GetString(bytes);
					}
					return result;
				}
			}

			// Token: 0x170005FC RID: 1532
			// (get) Token: 0x06002887 RID: 10375 RVA: 0x000BF434 File Offset: 0x000BD634
			public override long Timestamp
			{
				get
				{
					return this._timestamp;
				}
			}

			// Token: 0x170005FD RID: 1533
			// (get) Token: 0x06002888 RID: 10376 RVA: 0x000BF43C File Offset: 0x000BD63C
			public override string CrashVersion
			{
				get
				{
					return this._crashVersion;
				}
			}

			// Token: 0x170005FE RID: 1534
			// (get) Token: 0x06002889 RID: 10377 RVA: 0x000BF444 File Offset: 0x000BD644
			public override string Log
			{
				get
				{
					string result = string.Empty;
					byte[] bytes;
					if (DeviceCrashReporter.DeviceReport.TryReadFile(this.LogPath, out bytes))
					{
						result = Encoding.UTF8.GetString(bytes);
					}
					return result;
				}
			}

			// Token: 0x0600288A RID: 10378 RVA: 0x000BF478 File Offset: 0x000BD678
			public override string ToString()
			{
				return string.Concat(new object[]
				{
					"[Crash ",
					base.Uuid,
					" : ",
					this.Timestamp,
					" Paths [ ",
					this.CrashPath,
					" ",
					this.LogPath,
					" ]]"
				});
			}

			// Token: 0x04001D20 RID: 7456
			private long _timestamp;

			// Token: 0x04001D21 RID: 7457
			private string _crashVersion;
		}
	}
}
