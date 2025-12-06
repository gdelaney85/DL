using System;

namespace Spine
{
	// Token: 0x02000404 RID: 1028
	public class SkeletonData
	{
		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x0600223F RID: 8767 RVA: 0x0009FE8C File Offset: 0x0009E08C
		// (set) Token: 0x06002240 RID: 8768 RVA: 0x0009FE94 File Offset: 0x0009E094
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06002241 RID: 8769 RVA: 0x0009FEA0 File Offset: 0x0009E0A0
		public ExposedList<BoneData> Bones
		{
			get
			{
				return this.bones;
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06002242 RID: 8770 RVA: 0x0009FEA8 File Offset: 0x0009E0A8
		public ExposedList<SlotData> Slots
		{
			get
			{
				return this.slots;
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06002243 RID: 8771 RVA: 0x0009FEB0 File Offset: 0x0009E0B0
		// (set) Token: 0x06002244 RID: 8772 RVA: 0x0009FEB8 File Offset: 0x0009E0B8
		public ExposedList<Skin> Skins
		{
			get
			{
				return this.skins;
			}
			set
			{
				this.skins = value;
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06002245 RID: 8773 RVA: 0x0009FEC4 File Offset: 0x0009E0C4
		// (set) Token: 0x06002246 RID: 8774 RVA: 0x0009FECC File Offset: 0x0009E0CC
		public Skin DefaultSkin
		{
			get
			{
				return this.defaultSkin;
			}
			set
			{
				this.defaultSkin = value;
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06002247 RID: 8775 RVA: 0x0009FED8 File Offset: 0x0009E0D8
		// (set) Token: 0x06002248 RID: 8776 RVA: 0x0009FEE0 File Offset: 0x0009E0E0
		public ExposedList<EventData> Events
		{
			get
			{
				return this.events;
			}
			set
			{
				this.events = value;
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06002249 RID: 8777 RVA: 0x0009FEEC File Offset: 0x0009E0EC
		// (set) Token: 0x0600224A RID: 8778 RVA: 0x0009FEF4 File Offset: 0x0009E0F4
		public ExposedList<Animation> Animations
		{
			get
			{
				return this.animations;
			}
			set
			{
				this.animations = value;
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x0600224B RID: 8779 RVA: 0x0009FF00 File Offset: 0x0009E100
		// (set) Token: 0x0600224C RID: 8780 RVA: 0x0009FF08 File Offset: 0x0009E108
		public ExposedList<IkConstraintData> IkConstraints
		{
			get
			{
				return this.ikConstraints;
			}
			set
			{
				this.ikConstraints = value;
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x0600224D RID: 8781 RVA: 0x0009FF14 File Offset: 0x0009E114
		// (set) Token: 0x0600224E RID: 8782 RVA: 0x0009FF1C File Offset: 0x0009E11C
		public float Width
		{
			get
			{
				return this.width;
			}
			set
			{
				this.width = value;
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x0600224F RID: 8783 RVA: 0x0009FF28 File Offset: 0x0009E128
		// (set) Token: 0x06002250 RID: 8784 RVA: 0x0009FF30 File Offset: 0x0009E130
		public float Height
		{
			get
			{
				return this.height;
			}
			set
			{
				this.height = value;
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06002251 RID: 8785 RVA: 0x0009FF3C File Offset: 0x0009E13C
		// (set) Token: 0x06002252 RID: 8786 RVA: 0x0009FF44 File Offset: 0x0009E144
		public string Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06002253 RID: 8787 RVA: 0x0009FF50 File Offset: 0x0009E150
		// (set) Token: 0x06002254 RID: 8788 RVA: 0x0009FF58 File Offset: 0x0009E158
		public string Hash
		{
			get
			{
				return this.hash;
			}
			set
			{
				this.hash = value;
			}
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x0009FF64 File Offset: 0x0009E164
		public BoneData FindBone(string boneName)
		{
			if (boneName == null)
			{
				throw new ArgumentNullException("boneName cannot be null.");
			}
			ExposedList<BoneData> exposedList = this.bones;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				BoneData boneData = exposedList.Items[i];
				if (boneData.name == boneName)
				{
					return boneData;
				}
				i++;
			}
			return null;
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x0009FFC0 File Offset: 0x0009E1C0
		public int FindBoneIndex(string boneName)
		{
			if (boneName == null)
			{
				throw new ArgumentNullException("boneName cannot be null.");
			}
			ExposedList<BoneData> exposedList = this.bones;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				if (exposedList.Items[i].name == boneName)
				{
					return i;
				}
				i++;
			}
			return -1;
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x000A001C File Offset: 0x0009E21C
		public SlotData FindSlot(string slotName)
		{
			if (slotName == null)
			{
				throw new ArgumentNullException("slotName cannot be null.");
			}
			ExposedList<SlotData> exposedList = this.slots;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				SlotData slotData = exposedList.Items[i];
				if (slotData.name == slotName)
				{
					return slotData;
				}
				i++;
			}
			return null;
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x000A0078 File Offset: 0x0009E278
		public int FindSlotIndex(string slotName)
		{
			if (slotName == null)
			{
				throw new ArgumentNullException("slotName cannot be null.");
			}
			ExposedList<SlotData> exposedList = this.slots;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				if (exposedList.Items[i].name == slotName)
				{
					return i;
				}
				i++;
			}
			return -1;
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x000A00D4 File Offset: 0x0009E2D4
		public Skin FindSkin(string skinName)
		{
			if (skinName == null)
			{
				throw new ArgumentNullException("skinName cannot be null.");
			}
			foreach (Skin skin in this.skins)
			{
				if (skin.name == skinName)
				{
					return skin;
				}
			}
			return null;
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x000A0160 File Offset: 0x0009E360
		public EventData FindEvent(string eventDataName)
		{
			if (eventDataName == null)
			{
				throw new ArgumentNullException("eventDataName cannot be null.");
			}
			foreach (EventData eventData in this.events)
			{
				if (eventData.name == eventDataName)
				{
					return eventData;
				}
			}
			return null;
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x000A01EC File Offset: 0x0009E3EC
		public Animation FindAnimation(string animationName)
		{
			if (animationName == null)
			{
				throw new ArgumentNullException("animationName cannot be null.");
			}
			ExposedList<Animation> exposedList = this.animations;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				Animation animation = exposedList.Items[i];
				if (animation.name == animationName)
				{
					return animation;
				}
				i++;
			}
			return null;
		}

		// Token: 0x0600225C RID: 8796 RVA: 0x000A0248 File Offset: 0x0009E448
		public IkConstraintData FindIkConstraint(string ikConstraintName)
		{
			if (ikConstraintName == null)
			{
				throw new ArgumentNullException("ikConstraintName cannot be null.");
			}
			ExposedList<IkConstraintData> exposedList = this.ikConstraints;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				IkConstraintData ikConstraintData = exposedList.Items[i];
				if (ikConstraintData.name == ikConstraintName)
				{
					return ikConstraintData;
				}
				i++;
			}
			return null;
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x000A02A4 File Offset: 0x0009E4A4
		public override string ToString()
		{
			return this.name ?? base.ToString();
		}

		// Token: 0x040019A3 RID: 6563
		internal string name;

		// Token: 0x040019A4 RID: 6564
		internal ExposedList<BoneData> bones = new ExposedList<BoneData>();

		// Token: 0x040019A5 RID: 6565
		internal ExposedList<SlotData> slots = new ExposedList<SlotData>();

		// Token: 0x040019A6 RID: 6566
		internal ExposedList<Skin> skins = new ExposedList<Skin>();

		// Token: 0x040019A7 RID: 6567
		internal Skin defaultSkin;

		// Token: 0x040019A8 RID: 6568
		internal ExposedList<EventData> events = new ExposedList<EventData>();

		// Token: 0x040019A9 RID: 6569
		internal ExposedList<Animation> animations = new ExposedList<Animation>();

		// Token: 0x040019AA RID: 6570
		internal ExposedList<IkConstraintData> ikConstraints = new ExposedList<IkConstraintData>();

		// Token: 0x040019AB RID: 6571
		internal float width;

		// Token: 0x040019AC RID: 6572
		internal float height;

		// Token: 0x040019AD RID: 6573
		internal string version;

		// Token: 0x040019AE RID: 6574
		internal string hash;

		// Token: 0x040019AF RID: 6575
		internal string imagesPath;
	}
}
