using System;
using UnityEngine;

// Token: 0x0200002A RID: 42
public class NcAttachPrefab : NcEffectBehaviour
{
	// Token: 0x060002AB RID: 683 RVA: 0x0000F3DC File Offset: 0x0000D5DC
	public override int GetAnimationState()
	{
		if (this.m_bEnabled && base.enabled && NcEffectBehaviour.IsActive(base.gameObject) && this.m_AttachPrefab != null)
		{
			if (this.m_AttachType == NcAttachPrefab.AttachType.Active && ((this.m_nRepeatCount == 0 && this.m_nCreateCount < 1) || (0f < this.m_fRepeatTime && this.m_nRepeatCount == 0) || (0 < this.m_nRepeatCount && this.m_nCreateCount < this.m_nRepeatCount)))
			{
				return 1;
			}
			if (this.m_AttachType == NcAttachPrefab.AttachType.Destroy)
			{
				return 1;
			}
		}
		return 0;
	}

	// Token: 0x060002AC RID: 684 RVA: 0x0000F48C File Offset: 0x0000D68C
	public void UpdateImmediately()
	{
		this.Update();
	}

	// Token: 0x060002AD RID: 685 RVA: 0x0000F494 File Offset: 0x0000D694
	public void CreateAttachInstance()
	{
		this.CreateAttachGameObject();
	}

	// Token: 0x060002AE RID: 686 RVA: 0x0000F49C File Offset: 0x0000D69C
	public GameObject GetInstanceObject()
	{
		if (this.m_CreateGameObjects == null)
		{
			this.UpdateImmediately();
		}
		return (this.m_CreateGameObjects != null && this.m_CreateGameObjects.Length >= 1) ? this.m_CreateGameObjects[0] : null;
	}

	// Token: 0x060002AF RID: 687 RVA: 0x0000F4E4 File Offset: 0x0000D6E4
	public virtual GameObject[] GetInstanceObjects()
	{
		if (this.m_CreateGameObjects == null)
		{
			this.UpdateImmediately();
		}
		return this.m_CreateGameObjects;
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x0000F500 File Offset: 0x0000D700
	public void SetEnable(bool bEnable)
	{
		this.m_bEnabled = bEnable;
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x0000F50C File Offset: 0x0000D70C
	private void Awake()
	{
		this.m_bEnabled = (base.enabled && NcEffectBehaviour.IsActive(base.gameObject) && base.GetComponent<NcDontActive>() == null);
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x0000F54C File Offset: 0x0000D74C
	private void Start()
	{
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x0000F550 File Offset: 0x0000D750
	private void Update()
	{
		if (this.m_AttachPrefab == null)
		{
			return;
		}
		if (this.m_AttachType == NcAttachPrefab.AttachType.Active)
		{
			if (!this.m_bStartAttach)
			{
				this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
				this.m_bStartAttach = true;
			}
			if (this.m_fStartTime + this.m_fDelayTime <= NcEffectBehaviour.GetEngineTime())
			{
				this.CreateAttachPrefab();
				if ((0f < this.m_fRepeatTime && this.m_nRepeatCount == 0) || this.m_nCreateCount < this.m_nRepeatCount)
				{
					this.m_fStartTime = NcEffectBehaviour.GetEngineTime();
					this.m_fDelayTime = this.m_fRepeatTime;
				}
				else
				{
					base.enabled = false;
				}
			}
		}
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x0000F604 File Offset: 0x0000D804
	protected override void OnDestroy()
	{
		if (this.m_bEnabled && NcEffectBehaviour.IsSafe() && this.m_AttachType == NcAttachPrefab.AttachType.Destroy && this.m_AttachPrefab != null)
		{
			this.CreateAttachPrefab();
		}
		base.OnDestroy();
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x0000F650 File Offset: 0x0000D850
	private void CreateAttachPrefab()
	{
		this.CreateAttachGameObject();
		if ((this.m_fRepeatTime == 0f || this.m_AttachType == NcAttachPrefab.AttachType.Destroy) && 0 < this.m_nRepeatCount && this.m_nCreateCount < this.m_nRepeatCount)
		{
			this.CreateAttachPrefab();
		}
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x0000F6A4 File Offset: 0x0000D8A4
	private void CreateAttachGameObject()
	{
		GameObject gameObject = base.CreateGameObject(this.GetTargetGameObject(), (!(this.GetTargetGameObject() == base.gameObject)) ? base.transform : null, this.m_AttachPrefab);
		if (this.m_bReplayState)
		{
			NsEffectManager.SetReplayEffect(gameObject);
		}
		if (gameObject == null)
		{
			return;
		}
		if (this.m_AttachType == NcAttachPrefab.AttachType.Active)
		{
			if (this.m_CreateGameObjects == null)
			{
				this.m_CreateGameObjects = new GameObject[Mathf.Max(1, this.m_nRepeatCount)];
			}
			for (int i = 0; i < this.m_CreateGameObjects.Length; i++)
			{
				if (this.m_CreateGameObjects[i] == null)
				{
					this.m_CreateGameObjects[i] = gameObject;
					break;
				}
			}
		}
		this.m_nCreateCount++;
		Vector3 position = gameObject.transform.position;
		gameObject.transform.position = this.m_AddStartPos + new Vector3(UnityEngine.Random.Range(-this.m_RandomRange.x, this.m_RandomRange.x) + position.x, UnityEngine.Random.Range(-this.m_RandomRange.y, this.m_RandomRange.y) + position.y, UnityEngine.Random.Range(-this.m_RandomRange.z, this.m_RandomRange.z) + position.z);
		gameObject.transform.localRotation *= Quaternion.Euler(this.m_AccumStartRot.x * (float)this.m_nCreateCount, this.m_AccumStartRot.y * (float)this.m_nCreateCount, this.m_AccumStartRot.z * (float)this.m_nCreateCount);
		GameObject gameObject2 = gameObject;
		gameObject2.name = gameObject2.name + " " + this.m_nCreateCount;
		NcEffectBehaviour.SetActiveRecursively(gameObject, true);
		NsEffectManager.AdjustSpeedRuntime(gameObject, this.m_fPrefabSpeed);
		if (0f < this.m_fPrefabLifeTime)
		{
			NcAutoDestruct ncAutoDestruct = gameObject.GetComponent<NcAutoDestruct>();
			if (ncAutoDestruct == null)
			{
				ncAutoDestruct = base.AddNcComponentToObject<NcAutoDestruct>(gameObject);
			}
			ncAutoDestruct.m_fLifeTime = this.m_fPrefabLifeTime;
		}
		if (this.m_bDetachParent)
		{
			NcDetachParent x = gameObject.GetComponent<NcDetachParent>();
			if (x == null)
			{
				x = base.AddNcComponentToObject<NcDetachParent>(gameObject);
			}
		}
		if (0 <= this.m_nSpriteFactoryIndex)
		{
			NcSpriteFactory component = gameObject.GetComponent<NcSpriteFactory>();
			if (component)
			{
				component.SetSprite(this.m_nSpriteFactoryIndex, false);
			}
		}
		this.OnCreateAttachGameObject();
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x0000F92C File Offset: 0x0000DB2C
	protected virtual void OnCreateAttachGameObject()
	{
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x0000F930 File Offset: 0x0000DB30
	private GameObject GetTargetGameObject()
	{
		if (this.m_bWorldSpace || this.m_AttachType == NcAttachPrefab.AttachType.Destroy)
		{
			return NcEffectBehaviour.GetRootInstanceEffect();
		}
		return base.gameObject;
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x0000F958 File Offset: 0x0000DB58
	public override void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
		this.m_fDelayTime /= fSpeedRate;
		this.m_fRepeatTime /= fSpeedRate;
		this.m_fPrefabLifeTime /= fSpeedRate;
		this.m_fPrefabSpeed *= fSpeedRate;
	}

	// Token: 0x060002BA RID: 698 RVA: 0x0000F9A0 File Offset: 0x0000DBA0
	public override void OnSetActiveRecursively(bool bActive)
	{
		if (this.m_CreateGameObjects == null)
		{
			return;
		}
		for (int i = 0; i < this.m_CreateGameObjects.Length; i++)
		{
			if (this.m_CreateGameObjects[i] != null)
			{
				NsEffectManager.SetActiveRecursively(this.m_CreateGameObjects[i], bActive);
			}
		}
	}

	// Token: 0x060002BB RID: 699 RVA: 0x0000F9F4 File Offset: 0x0000DBF4
	public static void Ng_ChangeLayerWithChild(GameObject rootObj, int nLayer)
	{
		if (rootObj == null)
		{
			return;
		}
		rootObj.layer = nLayer;
		for (int i = 0; i < rootObj.transform.childCount; i++)
		{
			NcAttachPrefab.Ng_ChangeLayerWithChild(rootObj.transform.GetChild(i).gameObject, nLayer);
		}
	}

	// Token: 0x04000363 RID: 867
	public NcAttachPrefab.AttachType m_AttachType;

	// Token: 0x04000364 RID: 868
	public float m_fDelayTime;

	// Token: 0x04000365 RID: 869
	public float m_fRepeatTime;

	// Token: 0x04000366 RID: 870
	public int m_nRepeatCount;

	// Token: 0x04000367 RID: 871
	public GameObject m_AttachPrefab;

	// Token: 0x04000368 RID: 872
	public float m_fPrefabSpeed = 1f;

	// Token: 0x04000369 RID: 873
	public float m_fPrefabLifeTime;

	// Token: 0x0400036A RID: 874
	public bool m_bWorldSpace;

	// Token: 0x0400036B RID: 875
	public Vector3 m_AddStartPos = Vector3.zero;

	// Token: 0x0400036C RID: 876
	public Vector3 m_AccumStartRot = Vector3.zero;

	// Token: 0x0400036D RID: 877
	public Vector3 m_RandomRange = Vector3.zero;

	// Token: 0x0400036E RID: 878
	public int m_nSpriteFactoryIndex = -1;

	// Token: 0x0400036F RID: 879
	[HideInInspector]
	public bool m_bDetachParent;

	// Token: 0x04000370 RID: 880
	protected float m_fStartTime;

	// Token: 0x04000371 RID: 881
	protected int m_nCreateCount;

	// Token: 0x04000372 RID: 882
	protected bool m_bStartAttach;

	// Token: 0x04000373 RID: 883
	protected GameObject[] m_CreateGameObjects;

	// Token: 0x04000374 RID: 884
	protected bool m_bEnabled;

	// Token: 0x0200002B RID: 43
	public enum AttachType
	{
		// Token: 0x04000376 RID: 886
		Active,
		// Token: 0x04000377 RID: 887
		Destroy
	}
}
