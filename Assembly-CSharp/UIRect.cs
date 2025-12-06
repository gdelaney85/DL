using System;
using UnityEngine;

// Token: 0x02000307 RID: 775
public abstract class UIRect : MonoBehaviour
{
	// Token: 0x17000309 RID: 777
	// (get) Token: 0x06001906 RID: 6406 RVA: 0x0006D774 File Offset: 0x0006B974
	public GameObject cachedGameObject
	{
		get
		{
			if (this.mGo == null)
			{
				this.mGo = base.gameObject;
			}
			return this.mGo;
		}
	}

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x06001907 RID: 6407 RVA: 0x0006D79C File Offset: 0x0006B99C
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x1700030B RID: 779
	// (get) Token: 0x06001908 RID: 6408 RVA: 0x0006D7C4 File Offset: 0x0006B9C4
	public Camera anchorCamera
	{
		get
		{
			if (!this.mAnchorsCached)
			{
				this.ResetAnchors();
			}
			return this.mCam;
		}
	}

	// Token: 0x1700030C RID: 780
	// (get) Token: 0x06001909 RID: 6409 RVA: 0x0006D7E0 File Offset: 0x0006B9E0
	public bool isFullyAnchored
	{
		get
		{
			return this.leftAnchor.target && this.rightAnchor.target && this.topAnchor.target && this.bottomAnchor.target;
		}
	}

	// Token: 0x1700030D RID: 781
	// (get) Token: 0x0600190A RID: 6410 RVA: 0x0006D840 File Offset: 0x0006BA40
	public virtual bool isAnchoredHorizontally
	{
		get
		{
			return this.leftAnchor.target || this.rightAnchor.target;
		}
	}

	// Token: 0x1700030E RID: 782
	// (get) Token: 0x0600190B RID: 6411 RVA: 0x0006D878 File Offset: 0x0006BA78
	public virtual bool isAnchoredVertically
	{
		get
		{
			return this.bottomAnchor.target || this.topAnchor.target;
		}
	}

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x0600190C RID: 6412 RVA: 0x0006D8B0 File Offset: 0x0006BAB0
	public virtual bool canBeAnchored
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000310 RID: 784
	// (get) Token: 0x0600190D RID: 6413 RVA: 0x0006D8B4 File Offset: 0x0006BAB4
	public UIRect parent
	{
		get
		{
			if (!this.mParentFound)
			{
				this.mParentFound = true;
				this.mParent = NGUITools.FindInParents<UIRect>(this.cachedTransform.parent);
			}
			return this.mParent;
		}
	}

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x0600190E RID: 6414 RVA: 0x0006D8F0 File Offset: 0x0006BAF0
	public UIRoot root
	{
		get
		{
			if (this.parent != null)
			{
				return this.mParent.root;
			}
			if (!this.mRootSet)
			{
				this.mRootSet = true;
				this.mRoot = NGUITools.FindInParents<UIRoot>(this.cachedTransform);
			}
			return this.mRoot;
		}
	}

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x0600190F RID: 6415 RVA: 0x0006D944 File Offset: 0x0006BB44
	public bool isAnchored
	{
		get
		{
			return (this.leftAnchor.target || this.rightAnchor.target || this.topAnchor.target || this.bottomAnchor.target) && this.canBeAnchored;
		}
	}

	// Token: 0x17000313 RID: 787
	// (get) Token: 0x06001910 RID: 6416
	// (set) Token: 0x06001911 RID: 6417
	public abstract float alpha { get; set; }

	// Token: 0x06001912 RID: 6418
	public abstract float CalculateFinalAlpha(int frameID);

	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06001913 RID: 6419
	public abstract Vector3[] localCorners { get; }

	// Token: 0x17000315 RID: 789
	// (get) Token: 0x06001914 RID: 6420
	public abstract Vector3[] worldCorners { get; }

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x06001915 RID: 6421 RVA: 0x0006D9B0 File Offset: 0x0006BBB0
	protected float cameraRayDistance
	{
		get
		{
			if (this.anchorCamera == null)
			{
				return 0f;
			}
			if (!this.mCam.orthographic)
			{
				Transform cachedTransform = this.cachedTransform;
				Transform transform = this.mCam.transform;
				Plane plane = new Plane(cachedTransform.rotation * Vector3.back, cachedTransform.position);
				Ray ray = new Ray(transform.position, transform.rotation * Vector3.forward);
				float result;
				if (plane.Raycast(ray, out result))
				{
					return result;
				}
			}
			return Mathf.Lerp(this.mCam.nearClipPlane, this.mCam.farClipPlane, 0.5f);
		}
	}

	// Token: 0x06001916 RID: 6422 RVA: 0x0006DA64 File Offset: 0x0006BC64
	public virtual void Invalidate(bool includeChildren)
	{
		this.mChanged = true;
		if (includeChildren)
		{
			for (int i = 0; i < this.mChildren.size; i++)
			{
				this.mChildren.buffer[i].Invalidate(true);
			}
		}
	}

	// Token: 0x06001917 RID: 6423 RVA: 0x0006DAB0 File Offset: 0x0006BCB0
	public virtual Vector3[] GetSides(Transform relativeTo)
	{
		if (this.anchorCamera != null)
		{
			return this.mCam.GetSides(this.cameraRayDistance, relativeTo);
		}
		Vector3 position = this.cachedTransform.position;
		for (int i = 0; i < 4; i++)
		{
			UIRect.mSides[i] = position;
		}
		if (relativeTo != null)
		{
			for (int j = 0; j < 4; j++)
			{
				UIRect.mSides[j] = relativeTo.InverseTransformPoint(UIRect.mSides[j]);
			}
		}
		return UIRect.mSides;
	}

	// Token: 0x06001918 RID: 6424 RVA: 0x0006DB5C File Offset: 0x0006BD5C
	protected Vector3 GetLocalPos(UIRect.AnchorPoint ac, Transform trans)
	{
		if (this.anchorCamera == null || ac.targetCam == null)
		{
			return this.cachedTransform.localPosition;
		}
		Rect rect = ac.targetCam.rect;
		Vector3 vector = ac.targetCam.WorldToViewportPoint(ac.target.position);
		Vector3 vector2 = new Vector3(vector.x * rect.width + rect.x, vector.y * rect.height + rect.y, vector.z);
		vector2 = this.mCam.ViewportToWorldPoint(vector2);
		if (trans != null)
		{
			vector2 = trans.InverseTransformPoint(vector2);
		}
		vector2.x = Mathf.Floor(vector2.x + 0.5f);
		vector2.y = Mathf.Floor(vector2.y + 0.5f);
		return vector2;
	}

	// Token: 0x06001919 RID: 6425 RVA: 0x0006DC4C File Offset: 0x0006BE4C
	protected virtual void OnEnable()
	{
		this.mUpdateFrame = -1;
		if (this.updateAnchors == UIRect.AnchorUpdate.OnEnable)
		{
			this.mAnchorsCached = false;
			this.mUpdateAnchors = true;
		}
		if (this.mStarted)
		{
			this.OnInit();
		}
		this.mUpdateFrame = -1;
	}

	// Token: 0x0600191A RID: 6426 RVA: 0x0006DC94 File Offset: 0x0006BE94
	protected virtual void OnInit()
	{
		this.mChanged = true;
		this.mRootSet = false;
		this.mParentFound = false;
		if (this.parent != null)
		{
			this.mParent.mChildren.Add(this);
		}
	}

	// Token: 0x0600191B RID: 6427 RVA: 0x0006DCD0 File Offset: 0x0006BED0
	protected virtual void OnDisable()
	{
		if (this.mParent)
		{
			this.mParent.mChildren.Remove(this);
		}
		this.mParent = null;
		this.mRoot = null;
		this.mRootSet = false;
		this.mParentFound = false;
	}

	// Token: 0x0600191C RID: 6428 RVA: 0x0006DD1C File Offset: 0x0006BF1C
	protected virtual void Awake()
	{
		this.mStarted = false;
		this.mGo = base.gameObject;
		this.mTrans = base.transform;
	}

	// Token: 0x0600191D RID: 6429 RVA: 0x0006DD40 File Offset: 0x0006BF40
	protected void Start()
	{
		this.mStarted = true;
		this.OnInit();
		this.OnStart();
	}

	// Token: 0x0600191E RID: 6430 RVA: 0x0006DD58 File Offset: 0x0006BF58
	public void Update()
	{
		if (!this.mAnchorsCached)
		{
			this.ResetAnchors();
		}
		int frameCount = Time.frameCount;
		if (this.mUpdateFrame != frameCount)
		{
			if (this.updateAnchors == UIRect.AnchorUpdate.OnUpdate || this.mUpdateAnchors)
			{
				this.UpdateAnchorsInternal(frameCount);
			}
			this.OnUpdate();
		}
	}

	// Token: 0x0600191F RID: 6431 RVA: 0x0006DDAC File Offset: 0x0006BFAC
	protected void UpdateAnchorsInternal(int frame)
	{
		this.mUpdateFrame = frame;
		this.mUpdateAnchors = false;
		bool flag = false;
		if (this.leftAnchor.target)
		{
			flag = true;
			if (this.leftAnchor.rect != null && this.leftAnchor.rect.mUpdateFrame != frame)
			{
				this.leftAnchor.rect.Update();
			}
		}
		if (this.bottomAnchor.target)
		{
			flag = true;
			if (this.bottomAnchor.rect != null && this.bottomAnchor.rect.mUpdateFrame != frame)
			{
				this.bottomAnchor.rect.Update();
			}
		}
		if (this.rightAnchor.target)
		{
			flag = true;
			if (this.rightAnchor.rect != null && this.rightAnchor.rect.mUpdateFrame != frame)
			{
				this.rightAnchor.rect.Update();
			}
		}
		if (this.topAnchor.target)
		{
			flag = true;
			if (this.topAnchor.rect != null && this.topAnchor.rect.mUpdateFrame != frame)
			{
				this.topAnchor.rect.Update();
			}
		}
		if (flag)
		{
			this.OnAnchor();
		}
	}

	// Token: 0x06001920 RID: 6432 RVA: 0x0006DF24 File Offset: 0x0006C124
	public void UpdateAnchors()
	{
		if (this.isAnchored)
		{
			this.mUpdateFrame = -1;
			this.mUpdateAnchors = true;
			this.UpdateAnchorsInternal(Time.frameCount);
		}
	}

	// Token: 0x06001921 RID: 6433
	protected abstract void OnAnchor();

	// Token: 0x06001922 RID: 6434 RVA: 0x0006DF58 File Offset: 0x0006C158
	public void SetAnchor(Transform t)
	{
		this.leftAnchor.target = t;
		this.rightAnchor.target = t;
		this.topAnchor.target = t;
		this.bottomAnchor.target = t;
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06001923 RID: 6435 RVA: 0x0006DFA4 File Offset: 0x0006C1A4
	public void SetAnchor(GameObject go)
	{
		Transform target = (!(go != null)) ? null : go.transform;
		this.leftAnchor.target = target;
		this.rightAnchor.target = target;
		this.topAnchor.target = target;
		this.bottomAnchor.target = target;
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06001924 RID: 6436 RVA: 0x0006E008 File Offset: 0x0006C208
	public void SetAnchor(GameObject go, int left, int bottom, int right, int top)
	{
		Transform target = (!(go != null)) ? null : go.transform;
		this.leftAnchor.target = target;
		this.rightAnchor.target = target;
		this.topAnchor.target = target;
		this.bottomAnchor.target = target;
		this.leftAnchor.relative = 0f;
		this.rightAnchor.relative = 1f;
		this.bottomAnchor.relative = 0f;
		this.topAnchor.relative = 1f;
		this.leftAnchor.absolute = left;
		this.rightAnchor.absolute = right;
		this.bottomAnchor.absolute = bottom;
		this.topAnchor.absolute = top;
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06001925 RID: 6437 RVA: 0x0006E0DC File Offset: 0x0006C2DC
	public void ResetAnchors()
	{
		this.mAnchorsCached = true;
		this.leftAnchor.rect = ((!this.leftAnchor.target) ? null : this.leftAnchor.target.GetComponent<UIRect>());
		this.bottomAnchor.rect = ((!this.bottomAnchor.target) ? null : this.bottomAnchor.target.GetComponent<UIRect>());
		this.rightAnchor.rect = ((!this.rightAnchor.target) ? null : this.rightAnchor.target.GetComponent<UIRect>());
		this.topAnchor.rect = ((!this.topAnchor.target) ? null : this.topAnchor.target.GetComponent<UIRect>());
		this.mCam = NGUITools.FindCameraForLayer(this.cachedGameObject.layer);
		this.FindCameraFor(this.leftAnchor);
		this.FindCameraFor(this.bottomAnchor);
		this.FindCameraFor(this.rightAnchor);
		this.FindCameraFor(this.topAnchor);
		this.mUpdateAnchors = true;
	}

	// Token: 0x06001926 RID: 6438 RVA: 0x0006E218 File Offset: 0x0006C418
	public void ResetAndUpdateAnchors()
	{
		this.ResetAnchors();
		this.UpdateAnchors();
	}

	// Token: 0x06001927 RID: 6439
	public abstract void SetRect(float x, float y, float width, float height);

	// Token: 0x06001928 RID: 6440 RVA: 0x0006E228 File Offset: 0x0006C428
	private void FindCameraFor(UIRect.AnchorPoint ap)
	{
		if (ap.target == null || ap.rect != null)
		{
			ap.targetCam = null;
		}
		else
		{
			ap.targetCam = NGUITools.FindCameraForLayer(ap.target.gameObject.layer);
		}
	}

	// Token: 0x06001929 RID: 6441 RVA: 0x0006E280 File Offset: 0x0006C480
	public virtual void ParentHasChanged()
	{
		this.mParentFound = false;
		UIRect y = NGUITools.FindInParents<UIRect>(this.cachedTransform.parent);
		if (this.mParent != y)
		{
			if (this.mParent)
			{
				this.mParent.mChildren.Remove(this);
			}
			this.mParent = y;
			if (this.mParent)
			{
				this.mParent.mChildren.Add(this);
			}
			this.mRootSet = false;
		}
	}

	// Token: 0x0600192A RID: 6442
	protected abstract void OnStart();

	// Token: 0x0600192B RID: 6443 RVA: 0x0006E308 File Offset: 0x0006C508
	protected virtual void OnUpdate()
	{
	}

	// Token: 0x0400125A RID: 4698
	public UIRect.AnchorPoint leftAnchor = new UIRect.AnchorPoint();

	// Token: 0x0400125B RID: 4699
	public UIRect.AnchorPoint rightAnchor = new UIRect.AnchorPoint(1f);

	// Token: 0x0400125C RID: 4700
	public UIRect.AnchorPoint bottomAnchor = new UIRect.AnchorPoint();

	// Token: 0x0400125D RID: 4701
	public UIRect.AnchorPoint topAnchor = new UIRect.AnchorPoint(1f);

	// Token: 0x0400125E RID: 4702
	public UIRect.AnchorUpdate updateAnchors = UIRect.AnchorUpdate.OnUpdate;

	// Token: 0x0400125F RID: 4703
	[NonSerialized]
	protected GameObject mGo;

	// Token: 0x04001260 RID: 4704
	[NonSerialized]
	protected Transform mTrans;

	// Token: 0x04001261 RID: 4705
	[NonSerialized]
	protected BetterList<UIRect> mChildren = new BetterList<UIRect>();

	// Token: 0x04001262 RID: 4706
	[NonSerialized]
	protected bool mChanged = true;

	// Token: 0x04001263 RID: 4707
	[NonSerialized]
	protected bool mParentFound;

	// Token: 0x04001264 RID: 4708
	[NonSerialized]
	private bool mUpdateAnchors = true;

	// Token: 0x04001265 RID: 4709
	[NonSerialized]
	private int mUpdateFrame = -1;

	// Token: 0x04001266 RID: 4710
	[NonSerialized]
	private bool mAnchorsCached;

	// Token: 0x04001267 RID: 4711
	[NonSerialized]
	private UIRoot mRoot;

	// Token: 0x04001268 RID: 4712
	[NonSerialized]
	private UIRect mParent;

	// Token: 0x04001269 RID: 4713
	[NonSerialized]
	private bool mRootSet;

	// Token: 0x0400126A RID: 4714
	[NonSerialized]
	protected Camera mCam;

	// Token: 0x0400126B RID: 4715
	protected bool mStarted;

	// Token: 0x0400126C RID: 4716
	[NonSerialized]
	public float finalAlpha = 1f;

	// Token: 0x0400126D RID: 4717
	protected static Vector3[] mSides = new Vector3[4];

	// Token: 0x02000308 RID: 776
	[Serializable]
	public class AnchorPoint
	{
		// Token: 0x0600192C RID: 6444 RVA: 0x0006E30C File Offset: 0x0006C50C
		public AnchorPoint()
		{
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x0006E314 File Offset: 0x0006C514
		public AnchorPoint(float relative)
		{
			this.relative = relative;
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x0006E324 File Offset: 0x0006C524
		public void Set(float relative, float absolute)
		{
			this.relative = relative;
			this.absolute = Mathf.FloorToInt(absolute + 0.5f);
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x0006E340 File Offset: 0x0006C540
		public void Set(Transform target, float relative, float absolute)
		{
			this.target = target;
			this.relative = relative;
			this.absolute = Mathf.FloorToInt(absolute + 0.5f);
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x0006E370 File Offset: 0x0006C570
		public void SetToNearest(float abs0, float abs1, float abs2)
		{
			this.SetToNearest(0f, 0.5f, 1f, abs0, abs1, abs2);
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x0006E38C File Offset: 0x0006C58C
		public void SetToNearest(float rel0, float rel1, float rel2, float abs0, float abs1, float abs2)
		{
			float num = Mathf.Abs(abs0);
			float num2 = Mathf.Abs(abs1);
			float num3 = Mathf.Abs(abs2);
			if (num < num2 && num < num3)
			{
				this.Set(rel0, abs0);
			}
			else if (num2 < num && num2 < num3)
			{
				this.Set(rel1, abs1);
			}
			else
			{
				this.Set(rel2, abs2);
			}
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x0006E3F4 File Offset: 0x0006C5F4
		public void SetHorizontal(Transform parent, float localPos)
		{
			if (this.rect)
			{
				Vector3[] sides = this.rect.GetSides(parent);
				float num = Mathf.Lerp(sides[0].x, sides[2].x, this.relative);
				this.absolute = Mathf.FloorToInt(localPos - num + 0.5f);
			}
			else
			{
				Vector3 position = this.target.position;
				if (parent != null)
				{
					position = parent.InverseTransformPoint(position);
				}
				this.absolute = Mathf.FloorToInt(localPos - position.x + 0.5f);
			}
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x0006E498 File Offset: 0x0006C698
		public void SetVertical(Transform parent, float localPos)
		{
			if (this.rect)
			{
				Vector3[] sides = this.rect.GetSides(parent);
				float num = Mathf.Lerp(sides[3].y, sides[1].y, this.relative);
				this.absolute = Mathf.FloorToInt(localPos - num + 0.5f);
			}
			else
			{
				Vector3 position = this.target.position;
				if (parent != null)
				{
					position = parent.InverseTransformPoint(position);
				}
				this.absolute = Mathf.FloorToInt(localPos - position.y + 0.5f);
			}
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x0006E53C File Offset: 0x0006C73C
		public Vector3[] GetSides(Transform relativeTo)
		{
			if (this.target != null)
			{
				if (this.rect != null)
				{
					return this.rect.GetSides(relativeTo);
				}
				if (this.target.GetComponent<Camera>() != null)
				{
					return this.target.GetComponent<Camera>().GetSides(relativeTo);
				}
			}
			return null;
		}

		// Token: 0x0400126E RID: 4718
		public Transform target;

		// Token: 0x0400126F RID: 4719
		public float relative;

		// Token: 0x04001270 RID: 4720
		public int absolute;

		// Token: 0x04001271 RID: 4721
		[NonSerialized]
		public UIRect rect;

		// Token: 0x04001272 RID: 4722
		[NonSerialized]
		public Camera targetCam;
	}

	// Token: 0x02000309 RID: 777
	public enum AnchorUpdate
	{
		// Token: 0x04001274 RID: 4724
		OnEnable,
		// Token: 0x04001275 RID: 4725
		OnUpdate,
		// Token: 0x04001276 RID: 4726
		OnStart
	}
}
