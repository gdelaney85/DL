using System;
using UnityEngine;

// Token: 0x020009AC RID: 2476
public class ChangeDragonEffect : MonoBehaviour
{
	// Token: 0x06004884 RID: 18564 RVA: 0x0014014C File Offset: 0x0013E34C
	private void Start()
	{
		this._dCC = GameController.instance.PlayerControllerProxyRef.GetDragon();
		UIController.Instance.ShowTopBlockScreen();
		this.rotation = this._dCC.transform.rotation;
		this._dCC.DragonInputsController.IgnoreInputInAction = false;
		this.ChangeDragon();
	}

	// Token: 0x06004885 RID: 18565 RVA: 0x001401A8 File Offset: 0x0013E3A8
	private void ChangeDragon()
	{
		this._positionSpawn = this._dCC.transform.position;
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, this._positionSpawn, -1);
		GameController.instance.ChangeDragon(this.IdNewDragon, this._positionSpawn, this.rotation);
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x040038A6 RID: 14502
	[HideInInspector]
	public int IdNewDragon;

	// Token: 0x040038A7 RID: 14503
	private Vector3 _positionSpawn = Vector3.zero;

	// Token: 0x040038A8 RID: 14504
	private Quaternion rotation = Quaternion.identity;

	// Token: 0x040038A9 RID: 14505
	private DragonCharacterController _dCC;
}
