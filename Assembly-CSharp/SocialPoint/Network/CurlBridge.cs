using System;
using System.Runtime.InteropServices;

namespace SocialPoint.Network
{
	// Token: 0x02000524 RID: 1316
	public class CurlBridge
	{
		// Token: 0x06002CAC RID: 11436
		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlGetError(int id, byte[] data);

		// Token: 0x06002CAD RID: 11437
		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlGetBody(int id, byte[] data);

		// Token: 0x06002CAE RID: 11438
		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlGetHeaders(int id, byte[] data);

		// Token: 0x06002CAF RID: 11439
		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetResponseCode(int id);

		// Token: 0x06002CB0 RID: 11440
		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetErrorCode(int id);

		// Token: 0x06002CB1 RID: 11441
		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetErrorLength(int id);

		// Token: 0x06002CB2 RID: 11442
		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetBodyLength(int id);

		// Token: 0x06002CB3 RID: 11443
		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetHeadersLength(int id);

		// Token: 0x06002CB4 RID: 11444
		[DllImport("sp_unity_curl")]
		public static extern double SPUnityCurlGetConnectTime(int id);

		// Token: 0x06002CB5 RID: 11445
		[DllImport("sp_unity_curl")]
		public static extern double SPUnityCurlGetTotalTime(int id);

		// Token: 0x06002CB6 RID: 11446
		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetDownloadSize(int id);

		// Token: 0x06002CB7 RID: 11447
		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetDownloadSpeed(int id);

		// Token: 0x06002CB8 RID: 11448
		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlInit();

		// Token: 0x06002CB9 RID: 11449
		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlDestroy();

		// Token: 0x06002CBA RID: 11450
		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlCreateConn();

		// Token: 0x06002CBB RID: 11451
		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlDestroyConn(int id);

		// Token: 0x06002CBC RID: 11452
		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlSend(CurlBridge.RequestStruct data);

		// Token: 0x06002CBD RID: 11453
		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlUpdate(int id);

		// Token: 0x06002CBE RID: 11454
		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlOnApplicationPause(bool pause);

		// Token: 0x06002CBF RID: 11455
		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlSetConfig(string name);

		// Token: 0x04001FA7 RID: 8103
		private const string PluginModuleName = "sp_unity_curl";

		// Token: 0x02000525 RID: 1317
		public struct RequestStruct
		{
			// Token: 0x04001FA8 RID: 8104
			public int Id;

			// Token: 0x04001FA9 RID: 8105
			[MarshalAs(UnmanagedType.LPStr)]
			public string Url;

			// Token: 0x04001FAA RID: 8106
			[MarshalAs(UnmanagedType.LPStr)]
			public string Query;

			// Token: 0x04001FAB RID: 8107
			[MarshalAs(UnmanagedType.LPStr)]
			public string Method;

			// Token: 0x04001FAC RID: 8108
			public int Timeout;

			// Token: 0x04001FAD RID: 8109
			public int ActivityTimeout;

			// Token: 0x04001FAE RID: 8110
			[MarshalAs(UnmanagedType.LPStr)]
			public string Proxy;

			// Token: 0x04001FAF RID: 8111
			[MarshalAs(UnmanagedType.LPStr)]
			public string Headers;

			// Token: 0x04001FB0 RID: 8112
			[MarshalAs(UnmanagedType.LPArray)]
			public byte[] Body;

			// Token: 0x04001FB1 RID: 8113
			public int BodyLength;
		}
	}
}
