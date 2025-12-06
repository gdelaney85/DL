using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003E RID: 62
public class NcEffectBehaviour : MonoBehaviour
{
	// Token: 0x0600032C RID: 812 RVA: 0x00012A74 File Offset: 0x00010C74
	public NcEffectBehaviour()
	{
		this.m_MeshFilter = null;
	}

	// Token: 0x0600032E RID: 814 RVA: 0x00012A88 File Offset: 0x00010C88
	public static float GetEngineTime()
	{
		if (Time.time == 0f)
		{
			return 1E-06f;
		}
		return Time.time;
	}

	// Token: 0x0600032F RID: 815 RVA: 0x00012AA4 File Offset: 0x00010CA4
	public static float GetEngineDeltaTime()
	{
		return Time.deltaTime;
	}

	// Token: 0x06000330 RID: 816 RVA: 0x00012AAC File Offset: 0x00010CAC
	public virtual int GetAnimationState()
	{
		return -1;
	}

	// Token: 0x06000331 RID: 817 RVA: 0x00012AB0 File Offset: 0x00010CB0
	public static GameObject GetRootInstanceEffect()
	{
		if (!NcEffectBehaviour.IsSafe())
		{
			return null;
		}
		if (NcEffectBehaviour.m_RootInstance == null)
		{
			NcEffectBehaviour.m_RootInstance = GameObject.Find("_InstanceObject");
			if (NcEffectBehaviour.m_RootInstance == null)
			{
				NcEffectBehaviour.m_RootInstance = new GameObject("_InstanceObject");
			}
		}
		return NcEffectBehaviour.m_RootInstance;
	}

	// Token: 0x06000332 RID: 818 RVA: 0x00012B0C File Offset: 0x00010D0C
	public static Texture[] PreloadTexture(GameObject tarObj)
	{
		return NsEffectManager.PreloadResource(tarObj);
	}

	// Token: 0x06000333 RID: 819 RVA: 0x00012B14 File Offset: 0x00010D14
	protected static void SetActive(GameObject target, bool bActive)
	{
		target.SetActive(bActive);
	}

	// Token: 0x06000334 RID: 820 RVA: 0x00012B20 File Offset: 0x00010D20
	protected static void SetActiveRecursively(GameObject target, bool bActive)
	{
		int num = target.transform.childCount - 1;
		while (0 <= num)
		{
			if (num < target.transform.childCount)
			{
				NcEffectBehaviour.SetActiveRecursively(target.transform.GetChild(num).gameObject, bActive);
			}
			num--;
		}
		target.SetActive(bActive);
	}

	// Token: 0x06000335 RID: 821 RVA: 0x00012B7C File Offset: 0x00010D7C
	protected static bool IsActive(GameObject target)
	{
		return target.activeInHierarchy && target.activeSelf;
	}

	// Token: 0x06000336 RID: 822 RVA: 0x00012B94 File Offset: 0x00010D94
	protected static void RemoveAllChildObject(GameObject parent, bool bImmediate)
	{
		int num = parent.transform.childCount - 1;
		while (0 <= num)
		{
			if (num < parent.transform.childCount)
			{
				Transform child = parent.transform.GetChild(num);
				if (bImmediate)
				{
					UnityEngine.Object.DestroyImmediate(child.gameObject);
				}
				else
				{
					UnityEngine.Object.Destroy(child.gameObject);
				}
			}
			num--;
		}
	}

	// Token: 0x06000337 RID: 823 RVA: 0x00012C00 File Offset: 0x00010E00
	public static void HideNcDelayActive(GameObject tarObj)
	{
		NcEffectBehaviour.SetActiveRecursively(tarObj, false);
	}

	// Token: 0x06000338 RID: 824 RVA: 0x00012C0C File Offset: 0x00010E0C
	protected void AddRuntimeMaterial(Material addMaterial)
	{
		if (this.m_RuntimeMaterials == null)
		{
			this.m_RuntimeMaterials = new List<Material>();
		}
		if (!this.m_RuntimeMaterials.Contains(addMaterial))
		{
			this.m_RuntimeMaterials.Add(addMaterial);
		}
	}

	// Token: 0x06000339 RID: 825 RVA: 0x00012C44 File Offset: 0x00010E44
	public static string GetMaterialColorName(Material mat)
	{
		string[] array = new string[]
		{
			"_Color",
			"_TintColor",
			"_EmisColor"
		};
		if (mat != null)
		{
			foreach (string text in array)
			{
				if (mat.HasProperty(text))
				{
					return text;
				}
			}
		}
		return null;
	}

	// Token: 0x0600033A RID: 826 RVA: 0x00012CA8 File Offset: 0x00010EA8
	protected void DisableEmit()
	{
		NcParticleSystem[] componentsInChildren = base.gameObject.GetComponentsInChildren<NcParticleSystem>(true);
		foreach (NcParticleSystem ncParticleSystem in componentsInChildren)
		{
			if (ncParticleSystem != null)
			{
				ncParticleSystem.SetDisableEmit();
			}
		}
		NcAttachPrefab[] componentsInChildren2 = base.gameObject.GetComponentsInChildren<NcAttachPrefab>(true);
		foreach (NcAttachPrefab ncAttachPrefab in componentsInChildren2)
		{
			if (ncAttachPrefab != null)
			{
				ncAttachPrefab.enabled = false;
			}
		}
		ParticleSystem[] componentsInChildren3 = base.gameObject.GetComponentsInChildren<ParticleSystem>(true);
		foreach (ParticleSystem particleSystem in componentsInChildren3)
		{
			if (particleSystem != null)
			{
				particleSystem.enableEmission = false;
			}
		}
		ParticleEmitter[] componentsInChildren4 = base.gameObject.GetComponentsInChildren<ParticleEmitter>(true);
		foreach (ParticleEmitter particleEmitter in componentsInChildren4)
		{
			if (particleEmitter != null)
			{
				particleEmitter.emit = false;
			}
		}
	}

	// Token: 0x0600033B RID: 827 RVA: 0x00012DC4 File Offset: 0x00010FC4
	public static bool IsSafe()
	{
		return !NcEffectBehaviour.m_bShuttingDown;
	}

	// Token: 0x0600033C RID: 828 RVA: 0x00012DD0 File Offset: 0x00010FD0
	protected GameObject CreateEditorGameObject(GameObject srcGameObj)
	{
		if (srcGameObj.name.Contains("flare 24"))
		{
			return srcGameObj;
		}
		return srcGameObj;
	}

	// Token: 0x0600033D RID: 829 RVA: 0x00012DEC File Offset: 0x00010FEC
	public GameObject CreateGameObject(string name)
	{
		if (!NcEffectBehaviour.IsSafe())
		{
			return null;
		}
		return this.CreateEditorGameObject(new GameObject(name));
	}

	// Token: 0x0600033E RID: 830 RVA: 0x00012E08 File Offset: 0x00011008
	public GameObject CreateGameObject(GameObject original)
	{
		if (!NcEffectBehaviour.IsSafe())
		{
			return null;
		}
		return this.CreateEditorGameObject(UnityEngine.Object.Instantiate<GameObject>(original));
	}

	// Token: 0x0600033F RID: 831 RVA: 0x00012E24 File Offset: 0x00011024
	public GameObject CreateGameObject(GameObject prefabObj, Vector3 position, Quaternion rotation)
	{
		if (!NcEffectBehaviour.IsSafe())
		{
			return null;
		}
		return this.CreateEditorGameObject((GameObject)UnityEngine.Object.Instantiate(prefabObj, position, rotation));
	}

	// Token: 0x06000340 RID: 832 RVA: 0x00012E48 File Offset: 0x00011048
	public GameObject CreateGameObject(GameObject parentObj, GameObject prefabObj)
	{
		if (!NcEffectBehaviour.IsSafe())
		{
			return null;
		}
		GameObject gameObject = this.CreateGameObject(prefabObj);
		if (parentObj != null)
		{
			this.ChangeParent(parentObj.transform, gameObject.transform, true, null);
		}
		return gameObject;
	}

	// Token: 0x06000341 RID: 833 RVA: 0x00012E8C File Offset: 0x0001108C
	public GameObject CreateGameObject(GameObject parentObj, Transform parentTrans, GameObject prefabObj)
	{
		if (!NcEffectBehaviour.IsSafe())
		{
			return null;
		}
		GameObject gameObject = this.CreateGameObject(prefabObj);
		if (parentObj != null)
		{
			this.ChangeParent(parentObj.transform, gameObject.transform, true, parentTrans);
		}
		return gameObject;
	}

	// Token: 0x06000342 RID: 834 RVA: 0x00012ED0 File Offset: 0x000110D0
	protected TT AddNcComponentToObject<TT>(GameObject toObj) where TT : NcEffectBehaviour
	{
		NcEffectBehaviour ncEffectBehaviour = toObj.AddComponent<TT>();
		if (this.m_bReplayState)
		{
			ncEffectBehaviour.OnSetReplayState();
		}
		return (TT)((object)ncEffectBehaviour);
	}

	// Token: 0x06000343 RID: 835 RVA: 0x00012F00 File Offset: 0x00011100
	protected void ChangeParent(Transform newParent, Transform child, bool bKeepingLocalTransform, Transform addTransform)
	{
		NcTransformTool ncTransformTool = null;
		if (bKeepingLocalTransform)
		{
			ncTransformTool = new NcTransformTool(child.transform);
			if (addTransform != null)
			{
				ncTransformTool.AddTransform(addTransform);
			}
		}
		child.parent = newParent;
		if (bKeepingLocalTransform)
		{
			ncTransformTool.CopyToLocalTransform(child.transform);
		}
		if (bKeepingLocalTransform)
		{
			NcBillboard[] componentsInChildren = child.GetComponentsInChildren<NcBillboard>();
			foreach (NcBillboard ncBillboard in componentsInChildren)
			{
				ncBillboard.UpdateBillboard();
			}
		}
	}

	// Token: 0x06000344 RID: 836 RVA: 0x00012F84 File Offset: 0x00011184
	protected void UpdateMeshColors(Color color)
	{
		if (this.m_MeshFilter == null)
		{
			this.m_MeshFilter = (MeshFilter)base.gameObject.GetComponent(typeof(MeshFilter));
		}
		if (this.m_MeshFilter == null || this.m_MeshFilter.sharedMesh == null || this.m_MeshFilter.mesh == null)
		{
			return;
		}
		Color[] array = new Color[this.m_MeshFilter.mesh.vertexCount];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = color;
		}
		this.m_MeshFilter.mesh.colors = array;
	}

	// Token: 0x06000345 RID: 837 RVA: 0x00013048 File Offset: 0x00011248
	protected virtual void OnDestroy()
	{
		if (this.m_RuntimeMaterials != null)
		{
			foreach (Material obj in this.m_RuntimeMaterials)
			{
				UnityEngine.Object.Destroy(obj);
			}
			this.m_RuntimeMaterials = null;
		}
	}

	// Token: 0x06000346 RID: 838 RVA: 0x000130C0 File Offset: 0x000112C0
	public void OnApplicationQuit()
	{
		NcEffectBehaviour.m_bShuttingDown = true;
	}

	// Token: 0x06000347 RID: 839 RVA: 0x000130C8 File Offset: 0x000112C8
	public virtual void OnUpdateEffectSpeed(float fSpeedRate, bool bRuntime)
	{
	}

	// Token: 0x06000348 RID: 840 RVA: 0x000130CC File Offset: 0x000112CC
	public virtual void OnSetActiveRecursively(bool bActive)
	{
	}

	// Token: 0x06000349 RID: 841 RVA: 0x000130D0 File Offset: 0x000112D0
	public virtual void OnUpdateToolData()
	{
	}

	// Token: 0x0600034A RID: 842 RVA: 0x000130D4 File Offset: 0x000112D4
	public virtual void OnSetReplayState()
	{
		this.m_bReplayState = true;
	}

	// Token: 0x0600034B RID: 843 RVA: 0x000130E0 File Offset: 0x000112E0
	public virtual void OnResetReplayStage(bool bClearOldParticle)
	{
	}

	// Token: 0x04000401 RID: 1025
	private static bool m_bShuttingDown;

	// Token: 0x04000402 RID: 1026
	private static GameObject m_RootInstance;

	// Token: 0x04000403 RID: 1027
	public float m_fUserTag;

	// Token: 0x04000404 RID: 1028
	protected MeshFilter m_MeshFilter;

	// Token: 0x04000405 RID: 1029
	protected List<Material> m_RuntimeMaterials;

	// Token: 0x04000406 RID: 1030
	protected bool m_bReplayState;

	// Token: 0x04000407 RID: 1031
	protected NcEffectInitBackup m_NcEffectInitBackup;

	// Token: 0x0200003F RID: 63
	public class _RuntimeIntance
	{
		// Token: 0x0600034C RID: 844 RVA: 0x000130E4 File Offset: 0x000112E4
		public _RuntimeIntance(GameObject parentGameObject, GameObject childGameObject)
		{
			this.m_ParentGameObject = parentGameObject;
			this.m_ChildGameObject = childGameObject;
		}

		// Token: 0x04000408 RID: 1032
		public GameObject m_ParentGameObject;

		// Token: 0x04000409 RID: 1033
		public GameObject m_ChildGameObject;
	}
}
