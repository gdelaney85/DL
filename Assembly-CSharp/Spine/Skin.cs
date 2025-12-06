using System;
using System.Collections.Generic;

namespace Spine
{
	// Token: 0x02000406 RID: 1030
	public class Skin
	{
		// Token: 0x0600226D RID: 8813 RVA: 0x000A24F0 File Offset: 0x000A06F0
		public Skin(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name cannot be null.");
			}
			this.name = name;
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x0600226E RID: 8814 RVA: 0x000A252C File Offset: 0x000A072C
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x0600226F RID: 8815 RVA: 0x000A2534 File Offset: 0x000A0734
		public void AddAttachment(int slotIndex, string name, Attachment attachment)
		{
			if (attachment == null)
			{
				throw new ArgumentNullException("attachment cannot be null.");
			}
			this.attachments[new Skin.AttachmentKeyTuple(slotIndex, name)] = attachment;
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x000A2568 File Offset: 0x000A0768
		public Attachment GetAttachment(int slotIndex, string name)
		{
			Attachment result;
			this.attachments.TryGetValue(new Skin.AttachmentKeyTuple(slotIndex, name), out result);
			return result;
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x000A258C File Offset: 0x000A078C
		public void FindNamesForSlot(int slotIndex, List<string> names)
		{
			if (names == null)
			{
				throw new ArgumentNullException("names cannot be null.");
			}
			foreach (Skin.AttachmentKeyTuple attachmentKeyTuple in this.attachments.Keys)
			{
				if (attachmentKeyTuple.SlotIndex == slotIndex)
				{
					names.Add(attachmentKeyTuple.Name);
				}
			}
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x000A261C File Offset: 0x000A081C
		public void FindAttachmentsForSlot(int slotIndex, List<Attachment> attachments)
		{
			if (attachments == null)
			{
				throw new ArgumentNullException("attachments cannot be null.");
			}
			foreach (KeyValuePair<Skin.AttachmentKeyTuple, Attachment> keyValuePair in this.attachments)
			{
				if (keyValuePair.Key.SlotIndex == slotIndex)
				{
					attachments.Add(keyValuePair.Value);
				}
			}
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x000A26AC File Offset: 0x000A08AC
		public override string ToString()
		{
			return this.name;
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x000A26B4 File Offset: 0x000A08B4
		internal void AttachAll(Skeleton skeleton, Skin oldSkin)
		{
			foreach (KeyValuePair<Skin.AttachmentKeyTuple, Attachment> keyValuePair in oldSkin.attachments)
			{
				int slotIndex = keyValuePair.Key.SlotIndex;
				Slot slot = skeleton.slots.Items[slotIndex];
				if (slot.attachment == keyValuePair.Value)
				{
					Attachment attachment = this.GetAttachment(slotIndex, keyValuePair.Key.Name);
					if (attachment != null)
					{
						slot.Attachment = attachment;
					}
				}
			}
		}

		// Token: 0x040019B2 RID: 6578
		internal string name;

		// Token: 0x040019B3 RID: 6579
		private Dictionary<Skin.AttachmentKeyTuple, Attachment> attachments = new Dictionary<Skin.AttachmentKeyTuple, Attachment>(Skin.AttachmentKeyTupleComparer.Instance);

		// Token: 0x02000407 RID: 1031
		private class AttachmentKeyTupleComparer : IEqualityComparer<Skin.AttachmentKeyTuple>
		{
			// Token: 0x06002277 RID: 8823 RVA: 0x000A2778 File Offset: 0x000A0978
			bool IEqualityComparer<Skin.AttachmentKeyTuple>.Equals(Skin.AttachmentKeyTuple o1, Skin.AttachmentKeyTuple o2)
			{
				return o1.SlotIndex == o2.SlotIndex && o1.NameHashCode == o2.NameHashCode && o1.Name == o2.Name;
			}

			// Token: 0x06002278 RID: 8824 RVA: 0x000A27BC File Offset: 0x000A09BC
			int IEqualityComparer<Skin.AttachmentKeyTuple>.GetHashCode(Skin.AttachmentKeyTuple o)
			{
				return o.SlotIndex;
			}

			// Token: 0x040019B4 RID: 6580
			internal static readonly Skin.AttachmentKeyTupleComparer Instance = new Skin.AttachmentKeyTupleComparer();
		}

		// Token: 0x02000408 RID: 1032
		private class AttachmentKeyTuple
		{
			// Token: 0x06002279 RID: 8825 RVA: 0x000A27C4 File Offset: 0x000A09C4
			public AttachmentKeyTuple(int slotIndex, string name)
			{
				this.SlotIndex = slotIndex;
				this.Name = name;
				this.NameHashCode = this.Name.GetHashCode();
			}

			// Token: 0x040019B5 RID: 6581
			public readonly int SlotIndex;

			// Token: 0x040019B6 RID: 6582
			public readonly string Name;

			// Token: 0x040019B7 RID: 6583
			public readonly int NameHashCode;
		}
	}
}
