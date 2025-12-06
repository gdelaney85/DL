using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000CCC RID: 3276
public class SpawnPlatform : ActivationItem
{
	// Token: 0x060060D2 RID: 24786 RVA: 0x001C2038 File Offset: 0x001C0238
	private void Start()
	{
		if (!this.HaveTriggerAsigned)
		{
			base.StartCoroutine(this.OnSpawnPlatform());
		}
	}

	// Token: 0x060060D3 RID: 24787 RVA: 0x001C2054 File Offset: 0x001C0254
	private IEnumerator OnSpawnPlatform()
	{
		yield return new WaitForSeconds(this.timeSpawn);
		GameObject instanciatePlatform = UnityEngine.Object.Instantiate(this.platformSpawn, base.transform.position, base.transform.rotation) as GameObject;
		PlatformDynamic platform = instanciatePlatform.GetComponentInChildren<PlatformDynamic>();
		platform.parentPath = base.transform;
		platform.DestroyPlatform = true;
		platform.time = this.timeMovement;
		base.StartCoroutine(this.OnSpawnPlatform());
		yield break;
	}

	// Token: 0x060060D4 RID: 24788 RVA: 0x001C2070 File Offset: 0x001C0270
	protected override void OnStartAfterActivation()
	{
		base.StartCoroutine(this.OnSpawnPlatform());
	}

	// Token: 0x04005272 RID: 21106
	public float timeSpawn = 2f;

	// Token: 0x04005273 RID: 21107
	public float timeMovement = 2f;

	// Token: 0x04005274 RID: 21108
	public GameObject platformSpawn;
}
