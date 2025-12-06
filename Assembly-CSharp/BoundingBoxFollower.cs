using System;
using System.Collections.Generic;
using Spine;
using UnityEngine;

// Token: 0x02000410 RID: 1040
[ExecuteInEditMode]
public class BoundingBoxFollower : MonoBehaviour
{
	// Token: 0x1700057A RID: 1402
	// (get) Token: 0x060022B7 RID: 8887 RVA: 0x000A3504 File Offset: 0x000A1704
	public string CurrentAttachmentName
	{
		get
		{
			return this.currentAttachmentName;
		}
	}

	// Token: 0x1700057B RID: 1403
	// (get) Token: 0x060022B8 RID: 8888 RVA: 0x000A350C File Offset: 0x000A170C
	public BoundingBoxAttachment CurrentAttachment
	{
		get
		{
			return this.currentAttachment;
		}
	}

	// Token: 0x1700057C RID: 1404
	// (get) Token: 0x060022B9 RID: 8889 RVA: 0x000A3514 File Offset: 0x000A1714
	public PolygonCollider2D CurrentCollider
	{
		get
		{
			return this.currentCollider;
		}
	}

	// Token: 0x1700057D RID: 1405
	// (get) Token: 0x060022BA RID: 8890 RVA: 0x000A351C File Offset: 0x000A171C
	public Slot Slot
	{
		get
		{
			return this.slot;
		}
	}

	// Token: 0x060022BB RID: 8891 RVA: 0x000A3524 File Offset: 0x000A1724
	private void OnEnable()
	{
		this.ClearColliders();
		if (this.skeletonRenderer == null)
		{
			this.skeletonRenderer = base.GetComponentInParent<SkeletonRenderer>();
		}
		if (this.skeletonRenderer != null)
		{
			SkeletonRenderer skeletonRenderer = this.skeletonRenderer;
			skeletonRenderer.OnReset = (SkeletonRenderer.SkeletonRendererDelegate)Delegate.Remove(skeletonRenderer.OnReset, new SkeletonRenderer.SkeletonRendererDelegate(this.HandleReset));
			SkeletonRenderer skeletonRenderer2 = this.skeletonRenderer;
			skeletonRenderer2.OnReset = (SkeletonRenderer.SkeletonRendererDelegate)Delegate.Combine(skeletonRenderer2.OnReset, new SkeletonRenderer.SkeletonRendererDelegate(this.HandleReset));
			if (this.hasReset)
			{
				this.HandleReset(this.skeletonRenderer);
			}
		}
	}

	// Token: 0x060022BC RID: 8892 RVA: 0x000A35CC File Offset: 0x000A17CC
	private void OnDisable()
	{
		SkeletonRenderer skeletonRenderer = this.skeletonRenderer;
		skeletonRenderer.OnReset = (SkeletonRenderer.SkeletonRendererDelegate)Delegate.Remove(skeletonRenderer.OnReset, new SkeletonRenderer.SkeletonRendererDelegate(this.HandleReset));
	}

	// Token: 0x060022BD RID: 8893 RVA: 0x000A35F8 File Offset: 0x000A17F8
	private void Start()
	{
		if (!this.hasReset && this.skeletonRenderer != null)
		{
			this.HandleReset(this.skeletonRenderer);
		}
	}

	// Token: 0x060022BE RID: 8894 RVA: 0x000A3630 File Offset: 0x000A1830
	public void HandleReset(SkeletonRenderer renderer)
	{
		if (this.slotName == null || this.slotName == string.Empty)
		{
			return;
		}
		this.hasReset = true;
		this.ClearColliders();
		this.colliderTable.Clear();
		if (this.skeletonRenderer.skeleton == null)
		{
			SkeletonRenderer skeletonRenderer = this.skeletonRenderer;
			skeletonRenderer.OnReset = (SkeletonRenderer.SkeletonRendererDelegate)Delegate.Remove(skeletonRenderer.OnReset, new SkeletonRenderer.SkeletonRendererDelegate(this.HandleReset));
			this.skeletonRenderer.Reset();
			SkeletonRenderer skeletonRenderer2 = this.skeletonRenderer;
			skeletonRenderer2.OnReset = (SkeletonRenderer.SkeletonRendererDelegate)Delegate.Combine(skeletonRenderer2.OnReset, new SkeletonRenderer.SkeletonRendererDelegate(this.HandleReset));
		}
		Skeleton skeleton = this.skeletonRenderer.skeleton;
		this.slot = skeleton.FindSlot(this.slotName);
		int slotIndex = skeleton.FindSlotIndex(this.slotName);
		foreach (Skin skin in skeleton.Data.Skins)
		{
			List<string> list = new List<string>();
			skin.FindNamesForSlot(slotIndex, list);
			foreach (string text in list)
			{
				Attachment attachment = skin.GetAttachment(slotIndex, text);
				if (attachment is BoundingBoxAttachment)
				{
					PolygonCollider2D polygonCollider2D = SkeletonUtility.AddBoundingBoxAsComponent((BoundingBoxAttachment)attachment, base.gameObject, true);
					polygonCollider2D.enabled = false;
					polygonCollider2D.hideFlags = HideFlags.HideInInspector;
					this.colliderTable.Add((BoundingBoxAttachment)attachment, polygonCollider2D);
					this.attachmentNameTable.Add((BoundingBoxAttachment)attachment, text);
				}
			}
		}
		if (this.colliderTable.Count == 0)
		{
			this.valid = false;
		}
		else
		{
			this.valid = true;
		}
		if (!this.valid)
		{
			Debug.LogWarning("Bounding Box Follower not valid! Slot [" + this.slotName + "] does not contain any Bounding Box Attachments!");
		}
	}

	// Token: 0x060022BF RID: 8895 RVA: 0x000A386C File Offset: 0x000A1A6C
	private void ClearColliders()
	{
		PolygonCollider2D[] components = base.GetComponents<PolygonCollider2D>();
		if (Application.isPlaying)
		{
			foreach (PolygonCollider2D obj in components)
			{
				UnityEngine.Object.Destroy(obj);
			}
		}
		else
		{
			foreach (PolygonCollider2D obj2 in components)
			{
				UnityEngine.Object.DestroyImmediate(obj2);
			}
		}
		this.colliderTable.Clear();
		this.attachmentNameTable.Clear();
	}

	// Token: 0x060022C0 RID: 8896 RVA: 0x000A38F0 File Offset: 0x000A1AF0
	private void LateUpdate()
	{
		if (!this.skeletonRenderer.valid)
		{
			return;
		}
		if (this.slot != null && this.slot.Attachment != this.currentAttachment)
		{
			this.SetCurrent((BoundingBoxAttachment)this.slot.Attachment);
		}
	}

	// Token: 0x060022C1 RID: 8897 RVA: 0x000A3948 File Offset: 0x000A1B48
	private void SetCurrent(BoundingBoxAttachment attachment)
	{
		if (this.currentCollider)
		{
			this.currentCollider.enabled = false;
		}
		if (attachment != null)
		{
			this.currentCollider = this.colliderTable[attachment];
			this.currentCollider.enabled = true;
		}
		else
		{
			this.currentCollider = null;
		}
		this.currentAttachment = attachment;
		this.currentAttachmentName = ((this.currentAttachment != null) ? this.attachmentNameTable[attachment] : null);
	}

	// Token: 0x040019DC RID: 6620
	public SkeletonRenderer skeletonRenderer;

	// Token: 0x040019DD RID: 6621
	[SpineSlot("", "skeletonRenderer", true)]
	public string slotName;

	// Token: 0x040019DE RID: 6622
	[Tooltip("LOL JK, Someone else do it!")]
	public bool use3DMeshCollider;

	// Token: 0x040019DF RID: 6623
	private Slot slot;

	// Token: 0x040019E0 RID: 6624
	private BoundingBoxAttachment currentAttachment;

	// Token: 0x040019E1 RID: 6625
	private PolygonCollider2D currentCollider;

	// Token: 0x040019E2 RID: 6626
	private string currentAttachmentName;

	// Token: 0x040019E3 RID: 6627
	private bool valid;

	// Token: 0x040019E4 RID: 6628
	private bool hasReset;

	// Token: 0x040019E5 RID: 6629
	public Dictionary<BoundingBoxAttachment, PolygonCollider2D> colliderTable = new Dictionary<BoundingBoxAttachment, PolygonCollider2D>();

	// Token: 0x040019E6 RID: 6630
	public Dictionary<BoundingBoxAttachment, string> attachmentNameTable = new Dictionary<BoundingBoxAttachment, string>();
}
