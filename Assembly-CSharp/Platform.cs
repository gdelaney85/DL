using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000CC2 RID: 3266
public class Platform : ActivationItem
{
	// Token: 0x06006087 RID: 24711 RVA: 0x001C07C4 File Offset: 0x001BE9C4
	protected override void OnStartAfterActivation()
	{
		this._canMove = true;
	}

	// Token: 0x06006088 RID: 24712 RVA: 0x001C07D0 File Offset: 0x001BE9D0
	protected virtual bool OnFinishActionLoop()
	{
		return false;
	}

	// Token: 0x06006089 RID: 24713 RVA: 0x001C07D4 File Offset: 0x001BE9D4
	protected virtual void OnEndPoint()
	{
	}

	// Token: 0x0600608A RID: 24714 RVA: 0x001C07D8 File Offset: 0x001BE9D8
	protected virtual bool CanApplyDifferentStartTime()
	{
		return false;
	}

	// Token: 0x0600608B RID: 24715 RVA: 0x001C07DC File Offset: 0x001BE9DC
	protected virtual void ResetDifferentStartTime()
	{
	}

	// Token: 0x0600608C RID: 24716 RVA: 0x001C07E0 File Offset: 0x001BE9E0
	protected virtual void OnEnablePlatform()
	{
		this._startPosition = base.transform.parent.position;
		this._lastPosition = this._startPosition;
		if (this.HaveTriggerAsigned && !base.Activation)
		{
			this._canMove = false;
		}
		else
		{
			this._canMove = true;
		}
	}

	// Token: 0x0600608D RID: 24717 RVA: 0x001C0838 File Offset: 0x001BEA38
	protected void UpdateTime()
	{
		if (this._canMove && this.parentPath != null)
		{
			float num = this.time;
			if (this.CanApplyDifferentStartTime())
			{
				num /= 2f;
			}
			if (this._fixedDeltaTime >= num + 0.1f)
			{
				if (this.CanApplyDifferentStartTime())
				{
					this.ResetDifferentStartTime();
				}
				if (this._indexCurrentPath % this.parentPath.childCount == this.parentPath.childCount - 1)
				{
					this.OnFinishActionLoop();
				}
				this.OnEndPoint();
			}
		}
	}

	// Token: 0x0600608E RID: 24718 RVA: 0x001C08D0 File Offset: 0x001BEAD0
	protected void OnMovementPlatform()
	{
		if (this._canMove)
		{
			for (int i = 0; i < this._player.Count; i++)
			{
				if (this._player == null || this._player[i].GetDragon() == null)
				{
					this._player.RemoveAt(i);
					i--;
				}
			}
			this._fixedDeltaTime += Time.deltaTime;
			if (this.Delay > this._fixedDeltaTime)
			{
				return;
			}
			if (this.Delay != 0f && this._fixedDeltaTime > this.Delay)
			{
				this._fixedDeltaTime -= this.Delay;
				this.Delay = 0f;
			}
			int pathIndex = 0;
			if (this.parentPath != null)
			{
				pathIndex = this._indexCurrentPath % this.parentPath.childCount;
			}
			float num = this.time;
			if (this.CanApplyDifferentStartTime())
			{
				num /= 2f;
			}
			this._endPosition = this.GetMoveNewPosition(pathIndex, num);
			base.transform.parent.GetComponent<Rigidbody>().MovePosition(this._endPosition);
			float offsetRay = 0.7f;
			Vector3 motion = this._endPosition - this._lastPosition;
			for (int j = 0; j < this._player.Count; j++)
			{
				CharacterController component = this._player[j].GetDragon().GetComponent<CharacterController>();
				DragonCharacterController dragon = this._player[j].GetDragon();
				component.Move(motion);
				Vector3 zero = Vector3.zero;
				this._IsOnPlatform = (this._player[j] != null && PhysicsHelper.IsCollisionInPlatform(this._player[j].GetDragon().transform, offsetRay, ref zero));
				if (this._IsOnPlatform && dragon.DragonMovementController.GetYSpeed() <= 0f)
				{
					Vector3 motion2 = Vector3.up * (zero.y - this._player[j].GetDragon().transform.position.y) + Vector3.up * 0.025f;
					component.Move(motion2);
				}
			}
			for (int k = 0; k < this._enemies.Count; k++)
			{
				if (this._enemies[k] != null)
				{
					Vector3 vector = new Vector3(motion.x, motion.y, motion.z);
					Vector3 zero2 = Vector3.zero;
					bool flag = PhysicsHelper.IsCollisionInPlatform(this._enemies[k].transform, offsetRay, ref zero2);
					if (flag)
					{
						vector += Vector3.up * (zero2.y - this._enemies[k].transform.position.y) + Vector3.up * 0.025f;
					}
					if (!this._enemies[k].IsDead())
					{
						this._enemies[k].AddExternalMovement(vector);
					}
					else
					{
						this._enemies[k].GetComponent<Rigidbody>().MovePosition(this._enemies[k].transform.position + vector);
					}
				}
				else
				{
					this._enemies.RemoveAt(k);
					k--;
				}
			}
			this._lastPosition = this._endPosition;
		}
	}

	// Token: 0x0600608F RID: 24719 RVA: 0x001C0C88 File Offset: 0x001BEE88
	protected virtual Vector3 GetMoveNewPosition(int pathIndex, float DeltaStartTime)
	{
		if (this.parentPath != null)
		{
			return Vector3.Lerp(this._startPosition, this.parentPath.GetChild(pathIndex).position, this._fixedDeltaTime / DeltaStartTime);
		}
		return base.transform.position;
	}

	// Token: 0x06006090 RID: 24720 RVA: 0x001C0CD8 File Offset: 0x001BEED8
	protected void OnDrawGizmosPlatform()
	{
		if (this.parentPath && this.parentPath.childCount > 1)
		{
			bool flag = true;
			Transform transform = null;
			foreach (object obj in this.parentPath)
			{
				Transform transform2 = (Transform)obj;
				if (flag)
				{
					transform = transform2;
					flag = false;
				}
				else
				{
					Gizmos.color = Color.blue;
					if (transform != null && transform2 != null)
					{
						Gizmos.color = Color.blue;
						Gizmos.DrawLine(transform.transform.position, transform2.position);
						transform = transform2;
					}
				}
			}
		}
		if (this.parentPath != null && this.parentPath.childCount >= 3)
		{
			Gizmos.color = Color.red;
			Transform child = this.parentPath.GetChild(this.parentPath.childCount - 1);
			Gizmos.DrawLine(child.position, this.parentPath.GetChild(0).position);
		}
	}

	// Token: 0x06006091 RID: 24721 RVA: 0x001C0E20 File Offset: 0x001BF020
	protected void OnTriggerEnterPlatform(bool isEnter, Collider other)
	{
		if (other.GetComponent<DragonCharacterController>() && IGameController.IGCInstance)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(other.GetComponent<DragonCharacterController>());
			if (isEnter)
			{
				if (proxyPlayer != null && !this._player.Contains(proxyPlayer))
				{
					this._player.Add(proxyPlayer);
				}
			}
			else if (proxyPlayer != null && this._player.Contains(proxyPlayer))
			{
				this._player.Remove(proxyPlayer);
			}
		}
	}

	// Token: 0x06006092 RID: 24722 RVA: 0x001C0EB0 File Offset: 0x001BF0B0
	protected void OnEnemyTriggerPlatform(bool enter, IEnemy ie)
	{
		if (enter)
		{
			if (!this._enemies.Contains(ie))
			{
				this._enemies.Add(ie);
			}
		}
		else if (this._enemies.Contains(ie))
		{
			this._enemies.Remove(ie);
		}
	}

	// Token: 0x06006093 RID: 24723 RVA: 0x001C0F04 File Offset: 0x001BF104
	public int GetCurrentIndexPath()
	{
		return this._indexCurrentPath;
	}

	// Token: 0x06006094 RID: 24724 RVA: 0x001C0F0C File Offset: 0x001BF10C
	public bool CanMove()
	{
		return this._canMove;
	}

	// Token: 0x04005215 RID: 21013
	public float time = 2f;

	// Token: 0x04005216 RID: 21014
	public float Delay;

	// Token: 0x04005217 RID: 21015
	public Transform parentPath;

	// Token: 0x04005218 RID: 21016
	public bool PlayerCanPositioned = true;

	// Token: 0x04005219 RID: 21017
	protected bool _canMove;

	// Token: 0x0400521A RID: 21018
	protected Vector3 _startPosition;

	// Token: 0x0400521B RID: 21019
	protected Vector3 _lastPosition;

	// Token: 0x0400521C RID: 21020
	protected List<ProxyPlayer> _player = new List<ProxyPlayer>();

	// Token: 0x0400521D RID: 21021
	protected List<IEnemy> _enemies = new List<IEnemy>();

	// Token: 0x0400521E RID: 21022
	protected float _fixedDeltaTime;

	// Token: 0x0400521F RID: 21023
	protected int _indexCurrentPath;

	// Token: 0x04005220 RID: 21024
	private Vector3 _endPosition;

	// Token: 0x04005221 RID: 21025
	private bool _IsOnPlatform;
}
