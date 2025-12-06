using System;
using System.Diagnostics;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Attributes
{
	// Token: 0x02000472 RID: 1138
	public class PersistentAttrStorage : IAttrStorage
	{
		// Token: 0x06002517 RID: 9495 RVA: 0x000B1240 File Offset: 0x000AF440
		public PersistentAttrStorage(string deviceUid, string prefix = "") : this(new JsonAttrParser(), new JsonAttrSerializer(), deviceUid, prefix)
		{
		}

		// Token: 0x06002518 RID: 9496 RVA: 0x000B1254 File Offset: 0x000AF454
		public PersistentAttrStorage(IAttrParser parser, IAttrSerializer serializer, string deviceUid, string prefix = "")
		{
			this._parser = parser;
			this._serializer = serializer;
			this._prefix = prefix;
			this.persistentAttrStorage = new AndroidJavaObject("es.socialpoint.unity.base.PersistentAttrStorage", new object[]
			{
				AndroidContext.CurrentActivity,
				deviceUid
			});
		}

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06002519 RID: 9497 RVA: 0x000B12A0 File Offset: 0x000AF4A0
		// (remove) Token: 0x0600251A RID: 9498 RVA: 0x000B12BC File Offset: 0x000AF4BC
		public event Action<Exception> ExceptionThrown;

		// Token: 0x0600251B RID: 9499 RVA: 0x000B12D8 File Offset: 0x000AF4D8
		[Conditional("DEBUG_SPPERSISTENT")]
		private void DebugLog(string msg)
		{
		}

		// Token: 0x0600251C RID: 9500 RVA: 0x000B12DC File Offset: 0x000AF4DC
		public Attr Load(string key)
		{
			string data = this.persistentAttrStorage.Call<string>("getAttrForKey", new object[]
			{
				this._prefix,
				key,
				string.Empty
			});
			return this._parser.ParseString(data);
		}

		// Token: 0x0600251D RID: 9501 RVA: 0x000B1324 File Offset: 0x000AF524
		public void Save(string key, Attr attr)
		{
			this.persistentAttrStorage.Call<bool>("setAttrForKey", new object[]
			{
				this._prefix,
				key,
				this._serializer.SerializeString(attr)
			});
		}

		// Token: 0x0600251E RID: 9502 RVA: 0x000B135C File Offset: 0x000AF55C
		public void Remove(string key)
		{
			this.persistentAttrStorage.Call<bool>("removeAttrForKey", new object[]
			{
				this._prefix,
				key
			});
		}

		// Token: 0x0600251F RID: 9503 RVA: 0x000B1390 File Offset: 0x000AF590
		public bool Has(string key)
		{
			return this.persistentAttrStorage.Call<bool>("contains", new object[]
			{
				this._prefix,
				key
			});
		}

		// Token: 0x04001B6A RID: 7018
		private readonly string _prefix;

		// Token: 0x04001B6B RID: 7019
		private IAttrSerializer _serializer;

		// Token: 0x04001B6C RID: 7020
		private IAttrParser _parser;

		// Token: 0x04001B6D RID: 7021
		private AndroidJavaObject persistentAttrStorage;
	}
}
