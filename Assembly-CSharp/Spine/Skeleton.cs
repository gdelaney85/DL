using System;

namespace Spine
{
	// Token: 0x02000400 RID: 1024
	public class Skeleton
	{
		// Token: 0x060021E1 RID: 8673 RVA: 0x0009D4F0 File Offset: 0x0009B6F0
		public Skeleton(SkeletonData data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data cannot be null.");
			}
			this.data = data;
			this.bones = new ExposedList<Bone>(data.bones.Count);
			foreach (BoneData boneData in data.bones)
			{
				Bone bone = (boneData.parent != null) ? this.bones.Items[data.bones.IndexOf(boneData.parent)] : null;
				Bone item = new Bone(boneData, this, bone);
				if (bone != null)
				{
					bone.children.Add(item);
				}
				this.bones.Add(item);
			}
			this.slots = new ExposedList<Slot>(data.slots.Count);
			this.drawOrder = new ExposedList<Slot>(data.slots.Count);
			foreach (SlotData slotData in data.slots)
			{
				Bone bone2 = this.bones.Items[data.bones.IndexOf(slotData.boneData)];
				Slot item2 = new Slot(slotData, bone2);
				this.slots.Add(item2);
				this.drawOrder.Add(item2);
			}
			this.ikConstraints = new ExposedList<IkConstraint>(data.ikConstraints.Count);
			foreach (IkConstraintData ikConstraintData in data.ikConstraints)
			{
				this.ikConstraints.Add(new IkConstraint(ikConstraintData, this));
			}
			this.UpdateCache();
			this.UpdateWorldTransform();
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x060021E2 RID: 8674 RVA: 0x0009D758 File Offset: 0x0009B958
		public SkeletonData Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060021E3 RID: 8675 RVA: 0x0009D760 File Offset: 0x0009B960
		public ExposedList<Bone> Bones
		{
			get
			{
				return this.bones;
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060021E4 RID: 8676 RVA: 0x0009D768 File Offset: 0x0009B968
		public ExposedList<Slot> Slots
		{
			get
			{
				return this.slots;
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x060021E5 RID: 8677 RVA: 0x0009D770 File Offset: 0x0009B970
		public ExposedList<Slot> DrawOrder
		{
			get
			{
				return this.drawOrder;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x060021E6 RID: 8678 RVA: 0x0009D778 File Offset: 0x0009B978
		// (set) Token: 0x060021E7 RID: 8679 RVA: 0x0009D780 File Offset: 0x0009B980
		public ExposedList<IkConstraint> IkConstraints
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

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x060021E8 RID: 8680 RVA: 0x0009D78C File Offset: 0x0009B98C
		// (set) Token: 0x060021E9 RID: 8681 RVA: 0x0009D794 File Offset: 0x0009B994
		public Skin Skin
		{
			get
			{
				return this.skin;
			}
			set
			{
				this.skin = value;
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x060021EA RID: 8682 RVA: 0x0009D7A0 File Offset: 0x0009B9A0
		// (set) Token: 0x060021EB RID: 8683 RVA: 0x0009D7A8 File Offset: 0x0009B9A8
		public float R
		{
			get
			{
				return this.r;
			}
			set
			{
				this.r = value;
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060021EC RID: 8684 RVA: 0x0009D7B4 File Offset: 0x0009B9B4
		// (set) Token: 0x060021ED RID: 8685 RVA: 0x0009D7BC File Offset: 0x0009B9BC
		public float G
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060021EE RID: 8686 RVA: 0x0009D7C8 File Offset: 0x0009B9C8
		// (set) Token: 0x060021EF RID: 8687 RVA: 0x0009D7D0 File Offset: 0x0009B9D0
		public float B
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060021F0 RID: 8688 RVA: 0x0009D7DC File Offset: 0x0009B9DC
		// (set) Token: 0x060021F1 RID: 8689 RVA: 0x0009D7E4 File Offset: 0x0009B9E4
		public float A
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x060021F2 RID: 8690 RVA: 0x0009D7F0 File Offset: 0x0009B9F0
		// (set) Token: 0x060021F3 RID: 8691 RVA: 0x0009D7F8 File Offset: 0x0009B9F8
		public float Time
		{
			get
			{
				return this.time;
			}
			set
			{
				this.time = value;
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060021F4 RID: 8692 RVA: 0x0009D804 File Offset: 0x0009BA04
		// (set) Token: 0x060021F5 RID: 8693 RVA: 0x0009D80C File Offset: 0x0009BA0C
		public float X
		{
			get
			{
				return this.x;
			}
			set
			{
				this.x = value;
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060021F6 RID: 8694 RVA: 0x0009D818 File Offset: 0x0009BA18
		// (set) Token: 0x060021F7 RID: 8695 RVA: 0x0009D820 File Offset: 0x0009BA20
		public float Y
		{
			get
			{
				return this.y;
			}
			set
			{
				this.y = value;
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060021F8 RID: 8696 RVA: 0x0009D82C File Offset: 0x0009BA2C
		// (set) Token: 0x060021F9 RID: 8697 RVA: 0x0009D834 File Offset: 0x0009BA34
		public bool FlipX
		{
			get
			{
				return this.flipX;
			}
			set
			{
				this.flipX = value;
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060021FA RID: 8698 RVA: 0x0009D840 File Offset: 0x0009BA40
		// (set) Token: 0x060021FB RID: 8699 RVA: 0x0009D848 File Offset: 0x0009BA48
		public bool FlipY
		{
			get
			{
				return this.flipY;
			}
			set
			{
				this.flipY = value;
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060021FC RID: 8700 RVA: 0x0009D854 File Offset: 0x0009BA54
		public Bone RootBone
		{
			get
			{
				return (this.bones.Count != 0) ? this.bones.Items[0] : null;
			}
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x0009D87C File Offset: 0x0009BA7C
		public void UpdateCache()
		{
			ExposedList<ExposedList<Bone>> exposedList = this.boneCache;
			ExposedList<IkConstraint> exposedList2 = this.ikConstraints;
			int count = exposedList2.Count;
			int num = count + 1;
			if (exposedList.Count > num)
			{
				exposedList.RemoveRange(num, exposedList.Count - num);
			}
			int i = 0;
			int count2 = exposedList.Count;
			while (i < count2)
			{
				exposedList.Items[i].Clear(true);
				i++;
			}
			while (exposedList.Count < num)
			{
				exposedList.Add(new ExposedList<Bone>());
			}
			ExposedList<Bone> exposedList3 = exposedList.Items[0];
			int j = 0;
			int count3 = this.bones.Count;
			while (j < count3)
			{
				Bone bone = this.bones.Items[j];
				Bone bone2 = bone;
				int k;
				for (;;)
				{
					k = 0;
					IL_143:
					while (k < count)
					{
						IkConstraint ikConstraint = exposedList2.Items[k];
						Bone bone3 = ikConstraint.bones.Items[0];
						Bone bone4 = ikConstraint.bones.Items[ikConstraint.bones.Count - 1];
						while (bone2 != bone4)
						{
							if (bone4 == bone3)
							{
								k++;
								goto IL_143;
							}
							bone4 = bone4.parent;
						}
						goto Block_4;
					}
					bone2 = bone2.parent;
					if (bone2 == null)
					{
						goto Block_7;
					}
				}
				IL_164:
				j++;
				continue;
				Block_4:
				exposedList.Items[k].Add(bone);
				exposedList.Items[k + 1].Add(bone);
				goto IL_164;
				Block_7:
				exposedList3.Add(bone);
				goto IL_164;
			}
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x0009D9FC File Offset: 0x0009BBFC
		public void UpdateWorldTransform()
		{
			ExposedList<Bone> exposedList = this.bones;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				Bone bone = exposedList.Items[i];
				bone.rotationIK = bone.rotation;
				i++;
			}
			ExposedList<ExposedList<Bone>> exposedList2 = this.boneCache;
			ExposedList<IkConstraint> exposedList3 = this.ikConstraints;
			int num = 0;
			int num2 = exposedList2.Count - 1;
			for (;;)
			{
				ExposedList<Bone> exposedList4 = exposedList2.Items[num];
				int j = 0;
				int count2 = exposedList4.Count;
				while (j < count2)
				{
					exposedList4.Items[j].UpdateWorldTransform();
					j++;
				}
				if (num == num2)
				{
					break;
				}
				exposedList3.Items[num].apply();
				num++;
			}
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x0009DAC0 File Offset: 0x0009BCC0
		public void SetToSetupPose()
		{
			this.SetBonesToSetupPose();
			this.SetSlotsToSetupPose();
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x0009DAD0 File Offset: 0x0009BCD0
		public void SetBonesToSetupPose()
		{
			ExposedList<Bone> exposedList = this.bones;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				exposedList.Items[i].SetToSetupPose();
				i++;
			}
			ExposedList<IkConstraint> exposedList2 = this.ikConstraints;
			int j = 0;
			int count2 = exposedList2.Count;
			while (j < count2)
			{
				IkConstraint ikConstraint = exposedList2.Items[j];
				ikConstraint.bendDirection = ikConstraint.data.bendDirection;
				ikConstraint.mix = ikConstraint.data.mix;
				j++;
			}
		}

		// Token: 0x06002201 RID: 8705 RVA: 0x0009DB64 File Offset: 0x0009BD64
		public void SetSlotsToSetupPose()
		{
			ExposedList<Slot> exposedList = this.slots;
			this.drawOrder.Clear(true);
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				this.drawOrder.Add(exposedList.Items[i]);
				i++;
			}
			int j = 0;
			int count2 = exposedList.Count;
			while (j < count2)
			{
				exposedList.Items[j].SetToSetupPose(j);
				j++;
			}
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x0009DBDC File Offset: 0x0009BDDC
		public Bone FindBone(string boneName)
		{
			if (boneName == null)
			{
				throw new ArgumentNullException("boneName cannot be null.");
			}
			ExposedList<Bone> exposedList = this.bones;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				Bone bone = exposedList.Items[i];
				if (bone.data.name == boneName)
				{
					return bone;
				}
				i++;
			}
			return null;
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x0009DC3C File Offset: 0x0009BE3C
		public int FindBoneIndex(string boneName)
		{
			if (boneName == null)
			{
				throw new ArgumentNullException("boneName cannot be null.");
			}
			ExposedList<Bone> exposedList = this.bones;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				if (exposedList.Items[i].data.name == boneName)
				{
					return i;
				}
				i++;
			}
			return -1;
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x0009DC9C File Offset: 0x0009BE9C
		public Slot FindSlot(string slotName)
		{
			if (slotName == null)
			{
				throw new ArgumentNullException("slotName cannot be null.");
			}
			ExposedList<Slot> exposedList = this.slots;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				Slot slot = exposedList.Items[i];
				if (slot.data.name == slotName)
				{
					return slot;
				}
				i++;
			}
			return null;
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x0009DCFC File Offset: 0x0009BEFC
		public int FindSlotIndex(string slotName)
		{
			if (slotName == null)
			{
				throw new ArgumentNullException("slotName cannot be null.");
			}
			ExposedList<Slot> exposedList = this.slots;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				if (exposedList.Items[i].data.name.Equals(slotName))
				{
					return i;
				}
				i++;
			}
			return -1;
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x0009DD5C File Offset: 0x0009BF5C
		public void SetSkin(string skinName)
		{
			Skin skin = this.data.FindSkin(skinName);
			if (skin == null)
			{
				throw new ArgumentException("Skin not found: " + skinName);
			}
			this.SetSkin(skin);
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x0009DD94 File Offset: 0x0009BF94
		public void SetSkin(Skin newSkin)
		{
			if (newSkin != null)
			{
				if (this.skin != null)
				{
					newSkin.AttachAll(this, this.skin);
				}
				else
				{
					ExposedList<Slot> exposedList = this.slots;
					int i = 0;
					int count = exposedList.Count;
					while (i < count)
					{
						Slot slot = exposedList.Items[i];
						string attachmentName = slot.data.attachmentName;
						if (attachmentName != null)
						{
							Attachment attachment = newSkin.GetAttachment(i, attachmentName);
							if (attachment != null)
							{
								slot.Attachment = attachment;
							}
						}
						i++;
					}
				}
			}
			this.skin = newSkin;
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x0009DE24 File Offset: 0x0009C024
		public Attachment GetAttachment(string slotName, string attachmentName)
		{
			return this.GetAttachment(this.data.FindSlotIndex(slotName), attachmentName);
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x0009DE3C File Offset: 0x0009C03C
		public Attachment GetAttachment(int slotIndex, string attachmentName)
		{
			if (attachmentName == null)
			{
				throw new ArgumentNullException("attachmentName cannot be null.");
			}
			if (this.skin != null)
			{
				Attachment attachment = this.skin.GetAttachment(slotIndex, attachmentName);
				if (attachment != null)
				{
					return attachment;
				}
			}
			if (this.data.defaultSkin != null)
			{
				return this.data.defaultSkin.GetAttachment(slotIndex, attachmentName);
			}
			return null;
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x0009DEA0 File Offset: 0x0009C0A0
		public void SetAttachment(string slotName, string attachmentName)
		{
			if (slotName == null)
			{
				throw new ArgumentNullException("slotName cannot be null.");
			}
			ExposedList<Slot> exposedList = this.slots;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				Slot slot = exposedList.Items[i];
				if (slot.data.name == slotName)
				{
					Attachment attachment = null;
					if (attachmentName != null)
					{
						attachment = this.GetAttachment(i, attachmentName);
						if (attachment == null)
						{
							throw new Exception("Attachment not found: " + attachmentName + ", for slot: " + slotName);
						}
					}
					slot.Attachment = attachment;
					return;
				}
				i++;
			}
			throw new Exception("Slot not found: " + slotName);
		}

		// Token: 0x0600220B RID: 8715 RVA: 0x0009DF48 File Offset: 0x0009C148
		public IkConstraint FindIkConstraint(string ikConstraintName)
		{
			if (ikConstraintName == null)
			{
				throw new ArgumentNullException("ikConstraintName cannot be null.");
			}
			ExposedList<IkConstraint> exposedList = this.ikConstraints;
			int i = 0;
			int count = exposedList.Count;
			while (i < count)
			{
				IkConstraint ikConstraint = exposedList.Items[i];
				if (ikConstraint.data.name == ikConstraintName)
				{
					return ikConstraint;
				}
				i++;
			}
			return null;
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x0009DFA8 File Offset: 0x0009C1A8
		public void Update(float delta)
		{
			this.time += delta;
		}

		// Token: 0x0400197C RID: 6524
		internal SkeletonData data;

		// Token: 0x0400197D RID: 6525
		internal ExposedList<Bone> bones;

		// Token: 0x0400197E RID: 6526
		internal ExposedList<Slot> slots;

		// Token: 0x0400197F RID: 6527
		internal ExposedList<Slot> drawOrder;

		// Token: 0x04001980 RID: 6528
		internal ExposedList<IkConstraint> ikConstraints;

		// Token: 0x04001981 RID: 6529
		private ExposedList<ExposedList<Bone>> boneCache = new ExposedList<ExposedList<Bone>>();

		// Token: 0x04001982 RID: 6530
		internal Skin skin;

		// Token: 0x04001983 RID: 6531
		internal float r = 1f;

		// Token: 0x04001984 RID: 6532
		internal float g = 1f;

		// Token: 0x04001985 RID: 6533
		internal float b = 1f;

		// Token: 0x04001986 RID: 6534
		internal float a = 1f;

		// Token: 0x04001987 RID: 6535
		internal float time;

		// Token: 0x04001988 RID: 6536
		internal bool flipX;

		// Token: 0x04001989 RID: 6537
		internal bool flipY;

		// Token: 0x0400198A RID: 6538
		internal float x;

		// Token: 0x0400198B RID: 6539
		internal float y;
	}
}
