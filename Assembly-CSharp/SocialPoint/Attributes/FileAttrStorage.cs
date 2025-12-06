using System;
using System.Collections.Generic;
using System.IO;
using SocialPoint.IO;

namespace SocialPoint.Attributes
{
	// Token: 0x02000483 RID: 1155
	public class FileAttrStorage : IAttrStorage
	{
		// Token: 0x0600260F RID: 9743 RVA: 0x000B3148 File Offset: 0x000B1348
		public FileAttrStorage() : this(new JsonAttrParser(), new JsonAttrSerializer(), PathsManager.PersistentDataPath)
		{
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x000B3160 File Offset: 0x000B1360
		public FileAttrStorage(string root) : this(new JsonAttrParser(), new JsonAttrSerializer(), root)
		{
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x000B3174 File Offset: 0x000B1374
		public FileAttrStorage(IAttrParser parser, IAttrSerializer serializer, string root)
		{
			this._parser = parser;
			this._serializer = serializer;
			this._root = root;
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x000B31B4 File Offset: 0x000B13B4
		private string GetPath(string key)
		{
			return string.Format("{0}/{1}", this._root, key);
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x000B31C8 File Offset: 0x000B13C8
		private bool IsSynced()
		{
			uint num;
			FileAttrStorage.SyncStatus.TryGetValue(this._root, out num);
			return this._syncId == num && this._storedKeys != null;
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x000B3204 File Offset: 0x000B1404
		private void Invalidate()
		{
			uint num;
			FileAttrStorage.SyncStatus.TryGetValue(this._root, out num);
			FileAttrStorage.SyncStatus[this._root] = num + 1U;
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x000B3238 File Offset: 0x000B1438
		private void Sync()
		{
			FileAttrStorage.SyncStatus.TryGetValue(this._root, out this._syncId);
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x000B3254 File Offset: 0x000B1454
		public Attr Load(string key)
		{
			string path = this.GetPath(key);
			if (!FileUtils.Exists(path))
			{
				return null;
			}
			byte[] data = FileUtils.ReadAllBytes(path);
			return this._parser.Parse(data);
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x000B328C File Offset: 0x000B148C
		public void Save(string key, Attr attr)
		{
			byte[] bytes = this._serializer.Serialize(attr);
			string path = this.GetPath(key);
			string directoryName = Path.GetDirectoryName(path);
			FileUtils.CreateDirectory(directoryName);
			FileUtils.WriteAllBytes(path, bytes);
			this.Invalidate();
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x000B32C8 File Offset: 0x000B14C8
		public bool Has(string key)
		{
			return FileUtils.Exists(this.GetPath(key));
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x000B32D8 File Offset: 0x000B14D8
		public void Remove(string key)
		{
			FileUtils.Delete(this.GetPath(key));
			this.Invalidate();
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x0600261B RID: 9755 RVA: 0x000B32F0 File Offset: 0x000B14F0
		public string[] StoredKeys
		{
			get
			{
				if (!Directory.Exists(this._root))
				{
					this._storedKeys = new string[0];
					return this._storedKeys;
				}
				if (this.IsSynced())
				{
					return this._storedKeys;
				}
				this.Sync();
				DirectoryInfo directoryInfo = new DirectoryInfo(this._root);
				FileInfo[] files = directoryInfo.GetFiles();
				if (this._storedKeys == null || this._storedKeys.Length != files.Length)
				{
					this._storedKeys = new string[files.Length];
				}
				for (int i = 0; i < files.Length; i++)
				{
					this._storedKeys[i] = files[i].Name;
				}
				return this._storedKeys;
			}
		}

		// Token: 0x04001B94 RID: 7060
		private static Dictionary<string, uint> SyncStatus = new Dictionary<string, uint>();

		// Token: 0x04001B95 RID: 7061
		private IAttrSerializer _serializer;

		// Token: 0x04001B96 RID: 7062
		private IAttrParser _parser;

		// Token: 0x04001B97 RID: 7063
		private string _root = string.Empty;

		// Token: 0x04001B98 RID: 7064
		private string[] _storedKeys;

		// Token: 0x04001B99 RID: 7065
		private uint _syncId;
	}
}
