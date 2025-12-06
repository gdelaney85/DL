using System;

namespace SocialPoint.Base
{
	// Token: 0x020004A8 RID: 1192
	public class Error
	{
		// Token: 0x060026F0 RID: 9968 RVA: 0x000B91E4 File Offset: 0x000B73E4
		public Error()
		{
			this.Code = 0;
			this.Msg = string.Empty;
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x000B9200 File Offset: 0x000B7400
		public Error(int code) : this()
		{
			this.Code = code;
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x000B9210 File Offset: 0x000B7410
		public Error(string msg) : this()
		{
			this.Msg = msg;
		}

		// Token: 0x060026F3 RID: 9971 RVA: 0x000B9220 File Offset: 0x000B7420
		public Error(int code, string msg) : this(code)
		{
			this.Msg = msg;
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x060026F4 RID: 9972 RVA: 0x000B9230 File Offset: 0x000B7430
		// (set) Token: 0x060026F5 RID: 9973 RVA: 0x000B9238 File Offset: 0x000B7438
		public string Msg { get; set; }

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x060026F6 RID: 9974 RVA: 0x000B9244 File Offset: 0x000B7444
		// (set) Token: 0x060026F7 RID: 9975 RVA: 0x000B924C File Offset: 0x000B744C
		public string ClientMsg { get; set; }

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x060026F8 RID: 9976 RVA: 0x000B9258 File Offset: 0x000B7458
		// (set) Token: 0x060026F9 RID: 9977 RVA: 0x000B9260 File Offset: 0x000B7460
		public string ClientLocalize { get; set; }

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x060026FA RID: 9978 RVA: 0x000B926C File Offset: 0x000B746C
		// (set) Token: 0x060026FB RID: 9979 RVA: 0x000B9274 File Offset: 0x000B7474
		public int Code { get; set; }

		// Token: 0x060026FC RID: 9980 RVA: 0x000B9280 File Offset: 0x000B7480
		public override string ToString()
		{
			return string.Format("{0}: {1}", this.Code, this.Msg);
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x000B92A0 File Offset: 0x000B74A0
		public void SetData(int code = 0, string msg = null)
		{
			this.Code = code;
			this.Msg = msg;
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x000B92B0 File Offset: 0x000B74B0
		public void Clear()
		{
			this.SetData(0, null);
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x060026FF RID: 9983 RVA: 0x000B92BC File Offset: 0x000B74BC
		public bool HasError
		{
			get
			{
				return this.Code != 0 || !string.IsNullOrEmpty(this.Msg);
			}
		}

		// Token: 0x06002700 RID: 9984 RVA: 0x000B92DC File Offset: 0x000B74DC
		public static bool IsNullOrEmpty(Error err)
		{
			return err == null || !err.HasError;
		}
	}
}
