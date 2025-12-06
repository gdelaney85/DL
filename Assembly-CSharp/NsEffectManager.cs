using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000058 RID: 88
public class NsEffectManager : MonoBehaviour
{
	// Token: 0x0600041C RID: 1052 RVA: 0x00019230 File Offset: 0x00017430
	public static Texture[] PreloadResource(GameObject tarObj)
	{
		if (tarObj == null)
		{
			return new Texture[0];
		}
		return NsEffectManager.PreloadResource(tarObj, new List<GameObject>
		{
			tarObj
		});
	}

	// Token: 0x0600041D RID: 1053 RVA: 0x00019264 File Offset: 0x00017464
	public static Component GetComponentInChildren(GameObject tarObj, Type findType)
	{
		if (tarObj == null)
		{
			return null;
		}
		return NsEffectManager.GetComponentInChildren(tarObj, findType, new List<GameObject>
		{
			tarObj
		});
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x00019294 File Offset: 0x00017494
	public static GameObject CreateReplayEffect(GameObject tarPrefab)
	{
		if (tarPrefab == null)
		{
			return null;
		}
		if (!NcEffectBehaviour.IsSafe())
		{
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(tarPrefab);
		NsEffectManager.SetReplayEffect(gameObject);
		return gameObject;
	}

	// Token: 0x0600041F RID: 1055 RVA: 0x000192CC File Offset: 0x000174CC
	public static void SetReplayEffect(GameObject instanceObj)
	{
		NsEffectManager.PreloadResource(instanceObj);
		NsEffectManager.SetActiveRecursively(instanceObj, false);
		NcEffectBehaviour[] componentsInChildren = instanceObj.GetComponentsInChildren<NcEffectBehaviour>(true);
		foreach (NcEffectBehaviour ncEffectBehaviour in componentsInChildren)
		{
			ncEffectBehaviour.OnSetReplayState();
		}
	}

	// Token: 0x06000420 RID: 1056 RVA: 0x00019310 File Offset: 0x00017510
	public static void RunReplayEffect(GameObject instanceObj, bool bClearOldParticle)
	{
		NsEffectManager.SetActiveRecursively(instanceObj, true);
		NcEffectBehaviour[] componentsInChildren = instanceObj.GetComponentsInChildren<NcEffectBehaviour>(true);
		foreach (NcEffectBehaviour ncEffectBehaviour in componentsInChildren)
		{
			ncEffectBehaviour.OnResetReplayStage(bClearOldParticle);
		}
	}

	// Token: 0x06000421 RID: 1057 RVA: 0x00019350 File Offset: 0x00017550
	public static void AdjustSpeedRuntime(GameObject target, float fSpeedRate)
	{
		NcEffectBehaviour[] componentsInChildren = target.GetComponentsInChildren<NcEffectBehaviour>(true);
		foreach (NcEffectBehaviour ncEffectBehaviour in componentsInChildren)
		{
			ncEffectBehaviour.OnUpdateEffectSpeed(fSpeedRate, true);
		}
	}

	// Token: 0x06000422 RID: 1058 RVA: 0x00019388 File Offset: 0x00017588
	public static void SetActiveRecursively(GameObject target, bool bActive)
	{
		int num = target.transform.childCount - 1;
		while (0 <= num)
		{
			if (num < target.transform.childCount)
			{
				NsEffectManager.SetActiveRecursively(target.transform.GetChild(num).gameObject, bActive);
			}
			num--;
		}
		target.SetActive(bActive);
	}

	// Token: 0x06000423 RID: 1059 RVA: 0x000193E4 File Offset: 0x000175E4
	public static bool IsActive(GameObject target)
	{
		return target.activeInHierarchy && target.activeSelf;
	}

	// Token: 0x06000424 RID: 1060 RVA: 0x000193FC File Offset: 0x000175FC
	protected static void SetActiveRecursivelyEffect(GameObject target, bool bActive)
	{
		NcEffectBehaviour[] componentsInChildren = target.GetComponentsInChildren<NcEffectBehaviour>(true);
		foreach (NcEffectBehaviour ncEffectBehaviour in componentsInChildren)
		{
			ncEffectBehaviour.OnSetActiveRecursively(bActive);
		}
	}

	// Token: 0x06000425 RID: 1061 RVA: 0x00019434 File Offset: 0x00017634
	protected static Texture[] PreloadResource(GameObject tarObj, List<GameObject> parentPrefabList)
	{
		if (!NcEffectBehaviour.IsSafe())
		{
			return null;
		}
		Renderer[] componentsInChildren = tarObj.GetComponentsInChildren<Renderer>(true);
		List<Texture> list = new List<Texture>();
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.sharedMaterials != null && renderer.sharedMaterials.Length > 0)
			{
				foreach (Material material in renderer.sharedMaterials)
				{
					if (material != null && material.mainTexture != null)
					{
						list.Add(material.mainTexture);
					}
				}
			}
		}
		NcAttachPrefab[] componentsInChildren2 = tarObj.GetComponentsInChildren<NcAttachPrefab>(true);
		foreach (NcAttachPrefab ncAttachPrefab in componentsInChildren2)
		{
			if (ncAttachPrefab.m_AttachPrefab != null)
			{
				Texture[] array3 = NsEffectManager.PreloadPrefab(ncAttachPrefab.m_AttachPrefab, parentPrefabList, true);
				if (array3 == null)
				{
					ncAttachPrefab.m_AttachPrefab = null;
				}
				else
				{
					list.AddRange(array3);
				}
			}
		}
		NcParticleSystem[] componentsInChildren3 = tarObj.GetComponentsInChildren<NcParticleSystem>(true);
		foreach (NcParticleSystem ncParticleSystem in componentsInChildren3)
		{
			if (ncParticleSystem.m_AttachPrefab != null)
			{
				Texture[] array5 = NsEffectManager.PreloadPrefab(ncParticleSystem.m_AttachPrefab, parentPrefabList, true);
				if (array5 == null)
				{
					ncParticleSystem.m_AttachPrefab = null;
				}
				else
				{
					list.AddRange(array5);
				}
			}
		}
		NcSpriteTexture[] componentsInChildren4 = tarObj.GetComponentsInChildren<NcSpriteTexture>(true);
		foreach (NcSpriteTexture ncSpriteTexture in componentsInChildren4)
		{
			if (ncSpriteTexture.m_NcSpriteFactoryPrefab != null)
			{
				Texture[] array7 = NsEffectManager.PreloadPrefab(ncSpriteTexture.m_NcSpriteFactoryPrefab, parentPrefabList, false);
				if (array7 != null)
				{
					list.AddRange(array7);
				}
			}
		}
		NcParticleSpiral[] componentsInChildren5 = tarObj.GetComponentsInChildren<NcParticleSpiral>(true);
		foreach (NcParticleSpiral ncParticleSpiral in componentsInChildren5)
		{
			if (ncParticleSpiral.m_ParticlePrefab != null)
			{
				Texture[] array9 = NsEffectManager.PreloadPrefab(ncParticleSpiral.m_ParticlePrefab, parentPrefabList, false);
				if (array9 != null)
				{
					list.AddRange(array9);
				}
			}
		}
		NcParticleEmit[] componentsInChildren6 = tarObj.GetComponentsInChildren<NcParticleEmit>(true);
		foreach (NcParticleEmit ncParticleEmit in componentsInChildren6)
		{
			if (ncParticleEmit.m_ParticlePrefab != null)
			{
				Texture[] array11 = NsEffectManager.PreloadPrefab(ncParticleEmit.m_ParticlePrefab, parentPrefabList, false);
				if (array11 != null)
				{
					list.AddRange(array11);
				}
			}
		}
		NcAttachSound[] componentsInChildren7 = tarObj.GetComponentsInChildren<NcAttachSound>(true);
		foreach (NcAttachSound ncAttachSound in componentsInChildren7)
		{
			if (ncAttachSound.m_AudioClip != null)
			{
			}
		}
		NcSpriteFactory[] componentsInChildren8 = tarObj.GetComponentsInChildren<NcSpriteFactory>(true);
		foreach (NcSpriteFactory ncSpriteFactory in componentsInChildren8)
		{
			if (ncSpriteFactory.m_SpriteList != null)
			{
				for (int num4 = 0; num4 < ncSpriteFactory.m_SpriteList.Count; num4++)
				{
					if (ncSpriteFactory.m_SpriteList[num4].m_EffectPrefab != null)
					{
						Texture[] array14 = NsEffectManager.PreloadPrefab(ncSpriteFactory.m_SpriteList[num4].m_EffectPrefab, parentPrefabList, true);
						if (array14 == null)
						{
							ncSpriteFactory.m_SpriteList[num4].m_EffectPrefab = null;
						}
						else
						{
							list.AddRange(array14);
						}
						if (ncSpriteFactory.m_SpriteList[num4].m_AudioClip != null)
						{
						}
					}
				}
			}
		}
		return list.ToArray();
	}

	// Token: 0x06000426 RID: 1062 RVA: 0x00019808 File Offset: 0x00017A08
	protected static Texture[] PreloadPrefab(GameObject tarObj, List<GameObject> parentPrefabList, bool bCheckDup)
	{
		if (!parentPrefabList.Contains(tarObj))
		{
			parentPrefabList.Add(tarObj);
			Texture[] result = NsEffectManager.PreloadResource(tarObj, parentPrefabList);
			parentPrefabList.Remove(tarObj);
			return result;
		}
		if (bCheckDup)
		{
			string text = string.Empty;
			for (int i = 0; i < parentPrefabList.Count; i++)
			{
				text = text + parentPrefabList[i].name + "/";
			}
			Debug.LogWarning("LoadError : Recursive Prefab - " + text + tarObj.name);
			return null;
		}
		return null;
	}

	// Token: 0x06000427 RID: 1063 RVA: 0x00019890 File Offset: 0x00017A90
	protected static Component GetComponentInChildren(GameObject tarObj, Type findType, List<GameObject> parentPrefabList)
	{
		Component[] componentsInChildren = tarObj.GetComponentsInChildren(findType, true);
		foreach (Component component in componentsInChildren)
		{
			if (component.GetComponent<NcDontActive>() == null)
			{
				return component;
			}
		}
		NcAttachPrefab[] componentsInChildren2 = tarObj.GetComponentsInChildren<NcAttachPrefab>(true);
		foreach (NcAttachPrefab ncAttachPrefab in componentsInChildren2)
		{
			if (ncAttachPrefab.m_AttachPrefab != null)
			{
				Component validComponentInChildren = NsEffectManager.GetValidComponentInChildren(ncAttachPrefab.m_AttachPrefab, findType, parentPrefabList, true);
				if (validComponentInChildren != null)
				{
					return validComponentInChildren;
				}
			}
		}
		NcParticleSystem[] componentsInChildren3 = tarObj.GetComponentsInChildren<NcParticleSystem>(true);
		foreach (NcParticleSystem ncParticleSystem in componentsInChildren3)
		{
			if (ncParticleSystem.m_AttachPrefab != null)
			{
				Component validComponentInChildren = NsEffectManager.GetValidComponentInChildren(ncParticleSystem.m_AttachPrefab, findType, parentPrefabList, true);
				if (validComponentInChildren != null)
				{
					return validComponentInChildren;
				}
			}
		}
		NcSpriteTexture[] componentsInChildren4 = tarObj.GetComponentsInChildren<NcSpriteTexture>(true);
		foreach (NcSpriteTexture ncSpriteTexture in componentsInChildren4)
		{
			if (ncSpriteTexture.m_NcSpriteFactoryPrefab != null)
			{
				Component validComponentInChildren = NsEffectManager.GetValidComponentInChildren(ncSpriteTexture.m_NcSpriteFactoryPrefab, findType, parentPrefabList, false);
				if (validComponentInChildren != null)
				{
					return validComponentInChildren;
				}
			}
		}
		NcParticleSpiral[] componentsInChildren5 = tarObj.GetComponentsInChildren<NcParticleSpiral>(true);
		foreach (NcParticleSpiral ncParticleSpiral in componentsInChildren5)
		{
			if (ncParticleSpiral.m_ParticlePrefab != null)
			{
				Component validComponentInChildren = NsEffectManager.GetValidComponentInChildren(ncParticleSpiral.m_ParticlePrefab, findType, parentPrefabList, false);
				if (validComponentInChildren != null)
				{
					return validComponentInChildren;
				}
			}
		}
		NcParticleEmit[] componentsInChildren6 = tarObj.GetComponentsInChildren<NcParticleEmit>(true);
		foreach (NcParticleEmit ncParticleEmit in componentsInChildren6)
		{
			if (ncParticleEmit.m_ParticlePrefab != null)
			{
				Component validComponentInChildren = NsEffectManager.GetValidComponentInChildren(ncParticleEmit.m_ParticlePrefab, findType, parentPrefabList, false);
				if (validComponentInChildren != null)
				{
					return validComponentInChildren;
				}
			}
		}
		NcSpriteFactory[] componentsInChildren7 = tarObj.GetComponentsInChildren<NcSpriteFactory>(true);
		foreach (NcSpriteFactory ncSpriteFactory in componentsInChildren7)
		{
			if (ncSpriteFactory.m_SpriteList != null)
			{
				for (int num2 = 0; num2 < ncSpriteFactory.m_SpriteList.Count; num2++)
				{
					if (ncSpriteFactory.m_SpriteList[num2].m_EffectPrefab != null)
					{
						Component validComponentInChildren = NsEffectManager.GetValidComponentInChildren(ncSpriteFactory.m_SpriteList[num2].m_EffectPrefab, findType, parentPrefabList, true);
						if (validComponentInChildren != null)
						{
							return validComponentInChildren;
						}
					}
				}
			}
		}
		return null;
	}

	// Token: 0x06000428 RID: 1064 RVA: 0x00019B5C File Offset: 0x00017D5C
	protected static Component GetValidComponentInChildren(GameObject tarObj, Type findType, List<GameObject> parentPrefabList, bool bCheckDup)
	{
		if (!parentPrefabList.Contains(tarObj))
		{
			parentPrefabList.Add(tarObj);
			Component componentInChildren = NsEffectManager.GetComponentInChildren(tarObj, findType, parentPrefabList);
			parentPrefabList.Remove(tarObj);
			return componentInChildren;
		}
		if (bCheckDup)
		{
			string text = string.Empty;
			for (int i = 0; i < parentPrefabList.Count; i++)
			{
				text = text + parentPrefabList[i].name + "/";
			}
			Debug.LogWarning("LoadError : Recursive Prefab - " + text + tarObj.name);
			return null;
		}
		return null;
	}
}
