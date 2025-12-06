using System;
using Spine;
using UnityEngine;

// Token: 0x02000417 RID: 1047
[ExecuteInEditMode]
[AddComponentMenu("Spine/SkeletonAnimation")]
public class SkeletonAnimation : SkeletonRenderer, ISkeletonAnimation
{
	// Token: 0x1400000F RID: 15
	// (add) Token: 0x060022F6 RID: 8950 RVA: 0x000A5F20 File Offset: 0x000A4120
	// (remove) Token: 0x060022F7 RID: 8951 RVA: 0x000A5F3C File Offset: 0x000A413C
	public event UpdateBonesDelegate UpdateLocal
	{
		add
		{
			this._UpdateLocal = (UpdateBonesDelegate)Delegate.Combine(this._UpdateLocal, value);
		}
		remove
		{
			this._UpdateLocal = (UpdateBonesDelegate)Delegate.Remove(this._UpdateLocal, value);
		}
	}

	// Token: 0x14000010 RID: 16
	// (add) Token: 0x060022F8 RID: 8952 RVA: 0x000A5F58 File Offset: 0x000A4158
	// (remove) Token: 0x060022F9 RID: 8953 RVA: 0x000A5F74 File Offset: 0x000A4174
	public event UpdateBonesDelegate UpdateWorld
	{
		add
		{
			this._UpdateWorld = (UpdateBonesDelegate)Delegate.Combine(this._UpdateWorld, value);
		}
		remove
		{
			this._UpdateWorld = (UpdateBonesDelegate)Delegate.Remove(this._UpdateWorld, value);
		}
	}

	// Token: 0x14000011 RID: 17
	// (add) Token: 0x060022FA RID: 8954 RVA: 0x000A5F90 File Offset: 0x000A4190
	// (remove) Token: 0x060022FB RID: 8955 RVA: 0x000A5FAC File Offset: 0x000A41AC
	public event UpdateBonesDelegate UpdateComplete
	{
		add
		{
			this._UpdateComplete = (UpdateBonesDelegate)Delegate.Combine(this._UpdateComplete, value);
		}
		remove
		{
			this._UpdateComplete = (UpdateBonesDelegate)Delegate.Remove(this._UpdateComplete, value);
		}
	}

	// Token: 0x14000012 RID: 18
	// (add) Token: 0x060022FC RID: 8956 RVA: 0x000A5FC8 File Offset: 0x000A41C8
	// (remove) Token: 0x060022FD RID: 8957 RVA: 0x000A5FE4 File Offset: 0x000A41E4
	protected event UpdateBonesDelegate _UpdateLocal;

	// Token: 0x14000013 RID: 19
	// (add) Token: 0x060022FE RID: 8958 RVA: 0x000A6000 File Offset: 0x000A4200
	// (remove) Token: 0x060022FF RID: 8959 RVA: 0x000A601C File Offset: 0x000A421C
	protected event UpdateBonesDelegate _UpdateWorld;

	// Token: 0x14000014 RID: 20
	// (add) Token: 0x06002300 RID: 8960 RVA: 0x000A6038 File Offset: 0x000A4238
	// (remove) Token: 0x06002301 RID: 8961 RVA: 0x000A6054 File Offset: 0x000A4254
	protected event UpdateBonesDelegate _UpdateComplete;

	// Token: 0x17000586 RID: 1414
	// (get) Token: 0x06002302 RID: 8962 RVA: 0x000A6070 File Offset: 0x000A4270
	public Skeleton Skeleton
	{
		get
		{
			return this.skeleton;
		}
	}

	// Token: 0x17000587 RID: 1415
	// (get) Token: 0x06002303 RID: 8963 RVA: 0x000A6078 File Offset: 0x000A4278
	// (set) Token: 0x06002304 RID: 8964 RVA: 0x000A60C0 File Offset: 0x000A42C0
	public string AnimationName
	{
		get
		{
			if (!this.valid)
			{
				Debug.LogWarning("You tried access AnimationName but the SkeletonAnimation was not valid. Try checking your Skeleton Data for errors.");
				return null;
			}
			TrackEntry current = this.state.GetCurrent(0);
			return (current != null) ? current.Animation.Name : null;
		}
		set
		{
			if (this._animationName == value)
			{
				return;
			}
			this._animationName = value;
			if (!this.valid)
			{
				Debug.LogWarning("You tried to change AnimationName but the SkeletonAnimation was not valid. Try checking your Skeleton Data for errors.");
				return;
			}
			if (value == null || value.Length == 0)
			{
				this.state.ClearTrack(0);
			}
			else
			{
				this.state.SetAnimation(0, value, this.loop);
			}
		}
	}

	// Token: 0x06002305 RID: 8965 RVA: 0x000A6134 File Offset: 0x000A4334
	public static SkeletonAnimation AddToGameObject(GameObject gameObject, SkeletonDataAsset skeletonDataAsset)
	{
		return SkeletonRenderer.AddSpineComponent<SkeletonAnimation>(gameObject, skeletonDataAsset);
	}

	// Token: 0x06002306 RID: 8966 RVA: 0x000A6140 File Offset: 0x000A4340
	public static SkeletonAnimation NewSkeletonAnimationGameObject(SkeletonDataAsset skeletonDataAsset)
	{
		return SkeletonRenderer.NewSpineGameObject<SkeletonAnimation>(skeletonDataAsset);
	}

	// Token: 0x06002307 RID: 8967 RVA: 0x000A6148 File Offset: 0x000A4348
	public override void Reset()
	{
		base.Reset();
		if (!this.valid)
		{
			return;
		}
		this.state = new Spine.AnimationState(this.skeletonDataAsset.GetAnimationStateData());
		if (this._animationName != null && this._animationName.Length > 0)
		{
			this.state.SetAnimation(0, this._animationName, this.loop);
			this.Update(0f);
		}
	}

	// Token: 0x06002308 RID: 8968 RVA: 0x000A61C0 File Offset: 0x000A43C0
	public virtual void Update()
	{
		this.Update(Time.deltaTime);
	}

	// Token: 0x06002309 RID: 8969 RVA: 0x000A61D0 File Offset: 0x000A43D0
	public virtual void Update(float deltaTime)
	{
		if (!this.valid)
		{
			return;
		}
		deltaTime *= this.timeScale;
		this.skeleton.Update(deltaTime);
		this.state.Update(deltaTime);
		this.state.Apply(this.skeleton);
		if (this._UpdateLocal != null)
		{
			this._UpdateLocal(this);
		}
		this.skeleton.UpdateWorldTransform();
		if (this._UpdateWorld != null)
		{
			this._UpdateWorld(this);
			this.skeleton.UpdateWorldTransform();
		}
		if (this._UpdateComplete != null)
		{
			this._UpdateComplete(this);
		}
	}

	// Token: 0x04001A2F RID: 6703
	public Spine.AnimationState state;

	// Token: 0x04001A30 RID: 6704
	[SerializeField]
	private string _animationName;

	// Token: 0x04001A31 RID: 6705
	[Tooltip("Whether or not an animation should loop. This only applies to the initial animation specified in the inspector, or any subsequent Animations played through .AnimationName. Animations set through state.SetAnimation are unaffected.")]
	public bool loop;

	// Token: 0x04001A32 RID: 6706
	[Tooltip("The rate at which animations progress over time. 1 means 100%. 0.5 means 50%.")]
	public float timeScale = 1f;
}
