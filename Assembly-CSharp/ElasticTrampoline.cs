using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C67 RID: 3175
public class ElasticTrampoline : MonoBehaviour
{
	// Token: 0x06005EEF RID: 24303 RVA: 0x001B5660 File Offset: 0x001B3860
	private void Awake()
	{
		this._elasticFlags = new Dictionary<ProxyPlayer, ElasticTrampoline.ElasticJumpDragonFlags>();
	}

	// Token: 0x06005EF0 RID: 24304 RVA: 0x001B5670 File Offset: 0x001B3870
	private void Update()
	{
		List<ProxyPlayer> list = new List<ProxyPlayer>(this._elasticFlags.Keys);
		foreach (ProxyPlayer proxyPlayer in list)
		{
			if (this._elasticFlags.ContainsKey(proxyPlayer) && !this._elasticFlags[proxyPlayer].Inside && proxyPlayer.GetDragon().IsGrounded)
			{
				this._elasticFlags.Remove(proxyPlayer);
			}
		}
	}

	// Token: 0x06005EF1 RID: 24305 RVA: 0x001B5720 File Offset: 0x001B3920
	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			if (component.DragonMovementController.GetYSpeed() < 0f && proxyPlayer == IGameController.IGCInstance.PlayerControllerProxyRef)
			{
				this._elasticFlags[proxyPlayer].ApplyFactorJump = (this._elasticFlags[proxyPlayer].ApplyFactorJump || IGameController.IGCInstance.JoystickControllerRef.JumpButton.isPressed());
			}
			if (component.IsGrounded && !component.GetGamePlayController().IgnoreJumpUntilFallingDownFlag)
			{
				if (!this._elasticFlags[proxyPlayer].ReadyToJump)
				{
					this._elasticFlags[proxyPlayer].ReadyToJump = true;
					this._elasticFlags[proxyPlayer].ReadyToJumpTime = Time.time;
					base.GetComponent<Animator>().SetTrigger("downTrampoline");
				}
				else if (this._elasticFlags[proxyPlayer].ReadyToJump && Time.time - this._elasticFlags[proxyPlayer].ReadyToJumpTime > 0.11f)
				{
					if (this._elasticFlags[proxyPlayer].ApplyFactorJump)
					{
						this._elasticFlags[proxyPlayer].JumpFactorCount++;
						this._elasticFlags[proxyPlayer].JumpFactorCount = Mathf.Min(this._elasticFlags[proxyPlayer].JumpFactorCount, this.JumpHeights.Count - 1);
						component.GetGamePlayController().ElasticJump(this.JumpHeights[this._elasticFlags[proxyPlayer].JumpFactorCount]);
					}
					else
					{
						this._elasticFlags[proxyPlayer].JumpFactorCount = 0;
						component.GetGamePlayController().ElasticJump(this.JumpHeights[this._elasticFlags[proxyPlayer].JumpFactorCount]);
					}
					this._elasticFlags[proxyPlayer].ReadyToJump = false;
				}
			}
		}
	}

	// Token: 0x06005EF2 RID: 24306 RVA: 0x001B5934 File Offset: 0x001B3B34
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			if (!this._elasticFlags.ContainsKey(proxyPlayer))
			{
				this._elasticFlags[proxyPlayer] = new ElasticTrampoline.ElasticJumpDragonFlags();
			}
			this._elasticFlags[proxyPlayer].Inside = true;
			component.GetInputController().IgnoreJump = true;
		}
	}

	// Token: 0x06005EF3 RID: 24307 RVA: 0x001B59A4 File Offset: 0x001B3BA4
	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			this._elasticFlags[proxyPlayer].Inside = false;
			this._elasticFlags[proxyPlayer].ApplyFactorJump = false;
			component.GetInputController().IgnoreJump = component.GetGamePlayController().IgnoreJumpUntilFallingDownFlag;
		}
	}

	// Token: 0x04004FA0 RID: 20384
	public List<float> JumpHeights;

	// Token: 0x04004FA1 RID: 20385
	private List<ProxyPlayer> _dragonsInside;

	// Token: 0x04004FA2 RID: 20386
	private Dictionary<ProxyPlayer, ElasticTrampoline.ElasticJumpDragonFlags> _elasticFlags;

	// Token: 0x02000C68 RID: 3176
	private class ElasticJumpDragonFlags
	{
		// Token: 0x06005EF4 RID: 24308 RVA: 0x001B5A10 File Offset: 0x001B3C10
		public ElasticJumpDragonFlags()
		{
			this.Inside = false;
			this.ApplyFactorJump = false;
			this.JumpFactorCount = 0;
			this.ReadyToJump = false;
		}

		// Token: 0x04004FA3 RID: 20387
		public bool Inside;

		// Token: 0x04004FA4 RID: 20388
		public bool ApplyFactorJump;

		// Token: 0x04004FA5 RID: 20389
		public int JumpFactorCount;

		// Token: 0x04004FA6 RID: 20390
		public bool ReadyToJump;

		// Token: 0x04004FA7 RID: 20391
		public float ReadyToJumpTime;
	}
}
