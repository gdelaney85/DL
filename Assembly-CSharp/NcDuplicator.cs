using System;
using UnityEngine;

// Token: 0x0200003C RID: 60
public class NcDuplicator : NcEffectBehaviour
{
	// Token: 0x06000318 RID: 792 RVA: 0x00012494 File Offset: 0x00010694
	public override int GetAnimationState()
	{
		if (base.enabled && NcEffectBehaviour.IsActive(base.gameObject) && (this.m_nDuplicateCount == 0 || (this.m_nDuplicateCount != 0 && this.m_nCreateCount < this.m_nDuplicateCount)))
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x06000319 RID: 793 RVA: 0x000124E8 File Offset: 0x000106E8
	public GameObject GetCloneObject()
	{
		return this.m_ClonObject;
	}

	// Token: 0x0600031A RID: 794 RVA: 0x000124F0 File Offset: 0x000106F0
	private void Awake()
	{
		this.m_nCreateCount = 0;
		this.m_fStartTime = -this.m_fDuplicateTime;
		this.m_ClonObject = null;
		this.m_bInvoke = false;
		if (!base.enabled)
		{
			return;
		}
		if (base.transform.parent != null && base.enabled && NcEffectBehaviour.IsActive(base.gameObject) && base.GetComponent<NcDontActive>() == null)
		{
			this.InitCloneObject();
		}
	}

	// Token: 0x0600031B RID: 795 RVA: 0x00012574 File Offset: 0x00010774
	protected override void OnDestroy()
	{
		if (this.m_ClonObject != null)
		{
			UnityEngine.Object.Destroy(this.m_ClonObject);
		}
		base.OnDestroy();
	}

	// Token: 0x0600031C RID: 796 RVA: 0x000125A4 File Offset: 0x000107A4
	private void Start()
	{
		if (this.m_bInvoke)
		{
			this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
			this.CreateCloneObject();
			base.InvokeRepeating("CreateCloneObject", this.m_fDuplicateTime, this.m_fDuplicateTime);
		}
	}

	// Token: 0x0600031D RID: 797 RVA: 0x000125DC File Offset: 0x000107DC
	private void Update()
	{
		if (this.m_bInvoke)
		{
			return;
		}
		if ((this.m_nDuplicateCount == 0 || this.m_nCreateCount < this.m_nDuplicateCount) && this.m_fStartTime + this.m_fDuplicateTime <= NcEffectBehaviour.GetEngineTime())
		{
			this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
			this.CreateCloneObject();
		}
	}

	// Token: 0x0600031E RID: 798 RVA: 0x0001263C File Offset: 0x0001083C
	private void InitCloneObject()
	{
		if (this.m_ClonObject == null)
		{
			this.m_ClonObject = base.CreateGameObject(base.gameObject);
			NcEffectBehaviour.HideNcDelayActive(this.m_ClonObject);
			NcDuplicator component = this.m_ClonObject.GetComponent<NcDuplicator>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
			NcDelayActive component2 = this.m_ClonObject.GetComponent<NcDelayActive>();
			if (component2 != null)
			{
				UnityEngine.Object.Destroy(component2);
			}
			Component[] components = base.transform.GetComponents<Component>();
			for (int i = 0; i < components.Length; i++)
			{
				if (!(components[i] is Transform) && !(components[i] is NcDuplicator))
				{
					UnityEngine.Object.Destroy(components[i]);
				}
			}
			NcEffectBehaviour.RemoveAllChildObject(base.gameObject, false);
			return;
		}
	}

	// Token: 0x0600031F RID: 799 RVA: 0x00012708 File Offset: 0x00010908
	private void CreateCloneObject()
	{
		if (this.m_ClonObject == null)
		{
			return;
		}
		GameObject gameObject;
		if (base.transform.parent == null)
		{
			gameObject = base.CreateGameObject(base.gameObject);
		}
		else
		{
			gameObject = base.CreateGameObject(base.transform.parent.gameObject, this.m_ClonObject);
		}
		if (0f < this.m_fDuplicateLifeTime)
		{
			NcAutoDestruct ncAutoDestruct = gameObject.GetComponent<NcAutoDestruct>();
			if (ncAutoDestruct == null)
			{
				ncAutoDestruct = gameObject.AddComponent<NcAutoDestruct>();
			}
			ncAutoDestruct.m_fLifeTime = this.m_fDuplicateLifeTime;
		}
		Vector3 position = gameObject.transform.position;
		gameObject.transform.position = new Vector3(UnityEngine.Random.Range(-this.m_RandomRange.x, this.m_RandomRange.x) + position.x, UnityEngine.Random.Range(-this.m_RandomRange.y, this.m_RandomRange.y) + position.y, UnityEngine.Random.Range(-this.m_RandomRange.z, this.m_RandomRange.z) + position.z);
		gameObject.transform.position += this.m_AddStartPos;
		gameObject.transform.localRotation *= Quaternion.Euler(this.m_AccumStartRot.x * (float)this.m_nCreateCount, this.m_AccumStartRot.y * (float)this.m_nCreateCount, this.m_AccumStartRot.z * (float)this.m_nCreateCount);
		GameObject gameObject2 = gameObject;
		gameObject2.name = gameObject2.name + " " + this.m_nCreateCount;
		this.m_nCreateCount++;
		if (this.m_bInvoke && this.m_nDuplicateCount <= this.m_nCreateCount)
		{
			base.CancelInvoke("CreateCloneObject");
		}
	}

	// Token: 0x06000320 RID: 800 RVA: 0x000128F0 File Offset: 0x00010AF0
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		this.m_fDuplicateTime /= fSpeedRate;
		this.m_fDuplicateLifeTime /= fSpeedRate;
		if (bRuntime && this.m_ClonObject != null)
		{
			NsEffectManager.AdjustSpeedRuntime(this.m_ClonObject, fSpeedRate);
		}
	}

	// Token: 0x040003F3 RID: 1011
	public float m_fDuplicateTime = 0.1f;

	// Token: 0x040003F4 RID: 1012
	public int m_nDuplicateCount = 3;

	// Token: 0x040003F5 RID: 1013
	public float m_fDuplicateLifeTime;

	// Token: 0x040003F6 RID: 1014
	public Vector3 m_AddStartPos = Vector3.zero;

	// Token: 0x040003F7 RID: 1015
	public Vector3 m_AccumStartRot = Vector3.zero;

	// Token: 0x040003F8 RID: 1016
	public Vector3 m_RandomRange = Vector3.zero;

	// Token: 0x040003F9 RID: 1017
	protected int m_nCreateCount;

	// Token: 0x040003FA RID: 1018
	protected float m_fStartTime;

	// Token: 0x040003FB RID: 1019
	protected GameObject m_ClonObject;

	// Token: 0x040003FC RID: 1020
	protected bool m_bInvoke;
}
