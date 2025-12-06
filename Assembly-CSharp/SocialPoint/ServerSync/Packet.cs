using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Utils;

namespace SocialPoint.ServerSync
{
	// Token: 0x02000567 RID: 1383
	public class Packet : IEnumerable, IEnumerable<PackedCommand>
	{
		// Token: 0x06002F59 RID: 12121 RVA: 0x000D364C File Offset: 0x000D184C
		public Packet()
		{
			this.Timestamp = TimeUtils.Timestamp;
		}

		// Token: 0x06002F5A RID: 12122 RVA: 0x000D3674 File Offset: 0x000D1874
		public Packet(Attr data)
		{
			this.FromAttr(data);
		}

		// Token: 0x06002F5C RID: 12124 RVA: 0x000D36B8 File Offset: 0x000D18B8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06002F5D RID: 12125 RVA: 0x000D36C0 File Offset: 0x000D18C0
		public int Count
		{
			get
			{
				return this._commands.Count;
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06002F5E RID: 12126 RVA: 0x000D36D0 File Offset: 0x000D18D0
		public bool HasId
		{
			get
			{
				return this.Id != -1;
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06002F5F RID: 12127 RVA: 0x000D36E0 File Offset: 0x000D18E0
		public bool Atomic
		{
			get
			{
				foreach (PackedCommand packedCommand in this._commands)
				{
					if (!packedCommand.Command.Atomic)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x06002F60 RID: 12128 RVA: 0x000D3758 File Offset: 0x000D1958
		public IEnumerator<PackedCommand> GetEnumerator()
		{
			return this._commands.GetEnumerator();
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x000D3768 File Offset: 0x000D1968
		public bool Remove(PackedCommand pcmd)
		{
			return this._commands.Remove(pcmd);
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x000D3778 File Offset: 0x000D1978
		public int Remove(Packet.FilterDelegate dlg)
		{
			int num = 0;
			if (dlg != null)
			{
				for (int i = this._commands.Count - 1; i >= 0; i--)
				{
					PackedCommand item = this._commands[i];
					if (dlg(item))
					{
						num++;
						this._commands.RemoveAt(i);
					}
				}
			}
			return num;
		}

		// Token: 0x06002F63 RID: 12131 RVA: 0x000D37D8 File Offset: 0x000D19D8
		public void FromAttr(Attr data)
		{
			AttrDic asDic = data.AsDic;
			this.Id = asDic.GetValue(Packet.IdKey).ToInt();
			this.Timestamp = asDic.GetValue(Packet.TimestampKey).ToLong();
			if (asDic.ContainsKey(Packet.CommandsKey))
			{
				AttrList asList = asDic.Get(Packet.CommandsKey).AsList;
				foreach (Attr data2 in asList)
				{
					this.Add(new Command(data2), null);
				}
			}
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x000D3894 File Offset: 0x000D1A94
		public Attr ToAttr()
		{
			AttrDic attrDic = new AttrDic(null);
			AttrList attrList = new AttrList(null);
			foreach (PackedCommand packedCommand in this._commands)
			{
				Command command = packedCommand.Command;
				if (command != null)
				{
					attrList.Add(command.ToAttr());
				}
			}
			attrDic.Set(Packet.CommandsKey, attrList);
			attrDic.SetValue(Packet.IdKey, this.Id);
			attrDic.SetValue(Packet.TimestampKey, this.Timestamp);
			return attrDic;
		}

		// Token: 0x06002F65 RID: 12133 RVA: 0x000D3950 File Offset: 0x000D1B50
		public Attr ToRequestAttr()
		{
			AttrDic attrDic = new AttrDic(null);
			if (this._commands.Count > 0)
			{
				AttrList attrList = new AttrList(null);
				foreach (PackedCommand packedCommand in this._commands)
				{
					Command command = packedCommand.Command;
					if (command != null)
					{
						attrList.Add(command.ToRequestAttr());
					}
				}
				attrDic.Set(Packet.CommandsKey, attrList);
			}
			attrDic.SetValue(Packet.IdKey, this.Id);
			attrDic.SetValue(Packet.TimestampKey, this.Timestamp);
			return attrDic;
		}

		// Token: 0x06002F66 RID: 12134 RVA: 0x000D3A1C File Offset: 0x000D1C1C
		public bool Add(Command cmd, CommandErrorDelegate callback = null)
		{
			if (cmd.Unique)
			{
				for (int i = this._commands.Count - 1; i >= 0; i--)
				{
					PackedCommand packedCommand = this._commands[i];
					if (packedCommand.Command.Name == cmd.Name)
					{
						if (packedCommand.Command.Timestamp > cmd.Timestamp)
						{
							return false;
						}
						if (packedCommand.Finished != null)
						{
							callback = (CommandErrorDelegate)Delegate.Combine(callback, packedCommand.Finished);
						}
						this._commands.RemoveAt(i);
					}
				}
			}
			PackedCommand item = new PackedCommand(cmd, callback);
			this._commands.Add(item);
			return true;
		}

		// Token: 0x06002F67 RID: 12135 RVA: 0x000D3AD4 File Offset: 0x000D1CD4
		public PackedCommand GetCommand(string id)
		{
			foreach (PackedCommand packedCommand in this._commands)
			{
				if (packedCommand.Command.Id == id)
				{
					return packedCommand;
				}
			}
			return null;
		}

		// Token: 0x04002198 RID: 8600
		public const int NoId = -1;

		// Token: 0x04002199 RID: 8601
		private static readonly string CommandsKey = "commands";

		// Token: 0x0400219A RID: 8602
		private static readonly string IdKey = "pid";

		// Token: 0x0400219B RID: 8603
		private static readonly string TimestampKey = "ts";

		// Token: 0x0400219C RID: 8604
		private readonly IList<PackedCommand> _commands = new List<PackedCommand>();

		// Token: 0x0400219D RID: 8605
		public int Id = -1;

		// Token: 0x0400219E RID: 8606
		public long Timestamp;

		// Token: 0x0400219F RID: 8607
		public Packet.FinishDelegate Finished;

		// Token: 0x02000E6E RID: 3694
		// (Invoke) Token: 0x06006F76 RID: 28534
		public delegate bool FilterDelegate(PackedCommand item);

		// Token: 0x02000E6F RID: 3695
		// (Invoke) Token: 0x06006F7A RID: 28538
		public delegate void FinishDelegate(Error err);
	}
}
