using System;
using System.Collections.Generic;

namespace Spine
{
	// Token: 0x020003FB RID: 1019
	public class IkConstraintData
	{
		// Token: 0x060021C0 RID: 8640 RVA: 0x0009C9A0 File Offset: 0x0009ABA0
		public IkConstraintData(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name cannot be null.");
			}
			this.name = name;
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x060021C1 RID: 8641 RVA: 0x0009C9E0 File Offset: 0x0009ABE0
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x060021C2 RID: 8642 RVA: 0x0009C9E8 File Offset: 0x0009ABE8
		public List<BoneData> Bones
		{
			get
			{
				return this.bones;
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x060021C3 RID: 8643 RVA: 0x0009C9F0 File Offset: 0x0009ABF0
		// (set) Token: 0x060021C4 RID: 8644 RVA: 0x0009C9F8 File Offset: 0x0009ABF8
		public BoneData Target
		{
			get
			{
				return this.target;
			}
			set
			{
				this.target = value;
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x060021C5 RID: 8645 RVA: 0x0009CA04 File Offset: 0x0009AC04
		// (set) Token: 0x060021C6 RID: 8646 RVA: 0x0009CA0C File Offset: 0x0009AC0C
		public int BendDirection
		{
			get
			{
				return this.bendDirection;
			}
			set
			{
				this.bendDirection = value;
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060021C7 RID: 8647 RVA: 0x0009CA18 File Offset: 0x0009AC18
		// (set) Token: 0x060021C8 RID: 8648 RVA: 0x0009CA20 File Offset: 0x0009AC20
		public float Mix
		{
			get
			{
				return this.mix;
			}
			set
			{
				this.mix = value;
			}
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x0009CA2C File Offset: 0x0009AC2C
		public override string ToString()
		{
			return this.name;
		}

		// Token: 0x04001965 RID: 6501
		internal string name;

		// Token: 0x04001966 RID: 6502
		internal List<BoneData> bones = new List<BoneData>();

		// Token: 0x04001967 RID: 6503
		internal BoneData target;

		// Token: 0x04001968 RID: 6504
		internal int bendDirection = 1;

		// Token: 0x04001969 RID: 6505
		internal float mix = 1f;
	}
}
