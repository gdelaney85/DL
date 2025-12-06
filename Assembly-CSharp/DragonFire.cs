using System;
using UnityEngine;

// Token: 0x020009CD RID: 2509
public class DragonFire : MonoBehaviour
{
	// Token: 0x06004A4A RID: 19018 RVA: 0x0014A998 File Offset: 0x00148B98
	private void OnEnable()
	{
		this._particleSystems = base.gameObject.GetComponentsInChildren<ParticleSystem>();
		this._containerTriggers = base.transform.FindChild("ContainerTriggers");
		if (this._containerTriggers != null)
		{
			this._containerTriggers.gameObject.SetActive(true);
		}
		this._isEnd = false;
		this._timeCounter = 0f;
	}

	// Token: 0x06004A4B RID: 19019 RVA: 0x0014AA00 File Offset: 0x00148C00
	private void Update()
	{
		if (this._isEnd)
		{
			return;
		}
		this._timeCounter += Time.deltaTime;
		if (this._timeCounter > 2.35f && !this._isEnd)
		{
			if (this._containerTriggers != null)
			{
				this._containerTriggers.gameObject.SetActive(false);
			}
			DragonCharacterController dragonCharacterController = null;
			if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null)
			{
				dragonCharacterController = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(ResourcesEx.Load("smoke_fire")) as GameObject;
			if (dragonCharacterController != null)
			{
				gameObject.transform.parent = dragonCharacterController.transform.GetChildRecursive("Fire", false);
			}
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			UnityEngine.Object.Destroy(gameObject, 2f);
			if (this._particleSystems.Length > 0)
			{
				ParticleManager.Instance.StopParticles(this._particleSystems, true);
			}
			this._isEnd = true;
		}
	}

	// Token: 0x040039F3 RID: 14835
	private const float kFireCollisions = 2.35f;

	// Token: 0x040039F4 RID: 14836
	private ParticleSystem[] _particleSystems;

	// Token: 0x040039F5 RID: 14837
	private float _timeCounter;

	// Token: 0x040039F6 RID: 14838
	private bool _isEnd;

	// Token: 0x040039F7 RID: 14839
	private Transform _containerTriggers;
}
