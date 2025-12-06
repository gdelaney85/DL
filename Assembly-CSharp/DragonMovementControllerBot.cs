using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009BF RID: 2495
public class DragonMovementControllerBot : DragonMovementController
{
	// Token: 0x060049CA RID: 18890 RVA: 0x00147378 File Offset: 0x00145578
	public override void Start()
	{
		base.Start();
		this.StartBotPath();
	}

	// Token: 0x060049CB RID: 18891 RVA: 0x00147388 File Offset: 0x00145588
	public override void Update()
	{
		if (!this._dcc.DragonInputsController.IgnoreInput)
		{
			this.ApplyDragonAIActions();
		}
		base.Update();
	}

	// Token: 0x060049CC RID: 18892 RVA: 0x001473AC File Offset: 0x001455AC
	public void StartBotPath()
	{
		if (!this._pathPrepared)
		{
			this.PrepareBotPath();
			this._dcc.DragonInputsController.SetStartPath(this._pathToFollow[this._pathCounter]);
			if (this.ResumePathFromPos)
			{
				this.ResetPathInPosition();
			}
		}
	}

	// Token: 0x060049CD RID: 18893 RVA: 0x001473FC File Offset: 0x001455FC
	protected override void ApplyExternalForces()
	{
	}

	// Token: 0x060049CE RID: 18894 RVA: 0x00147400 File Offset: 0x00145600
	private void PrepareBotPath()
	{
		this._pathToFollow = new List<BotPathPoint>();
		BotPathPoint[] array = null;
		if (MultiplayerGameController.instance != null)
		{
			if (NetworkPaths.Instance != null)
			{
				BothPath botPath = NetworkPaths.Instance.GetBotPath(this._dcc.playerID, this._dcc.BotData.GetRandomPath());
				array = botPath.GetComponentsInChildren<BotPathPoint>();
			}
		}
		else
		{
			array = UnityEngine.Object.FindObjectsOfType<BotPathPoint>();
		}
		BotPathPoint botPathPoint = null;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].TheFirst)
			{
				botPathPoint = array[i];
				break;
			}
		}
		if (botPathPoint != null)
		{
			this._pathToFollow.Add(botPathPoint);
			while (botPathPoint.NextPoint != null)
			{
				if (botPathPoint == botPathPoint.NextPoint)
				{
					Debug.LogError("The Path Point: " + botPathPoint.name + " next is pointing to himself");
					break;
				}
				this._pathToFollow.Add(botPathPoint.NextPoint);
				botPathPoint = botPathPoint.NextPoint;
			}
		}
		else
		{
			Debug.LogError("Couldn't Retrieve the Path for the Bot, check First Path Point is Checked");
		}
		this._pathPrepared = true;
	}

	// Token: 0x060049CF RID: 18895 RVA: 0x0014752C File Offset: 0x0014572C
	public void ResetPathInPosition()
	{
		float num = float.MaxValue;
		int pathCounter = -1;
		for (int i = 0; i < this._pathToFollow.Count; i++)
		{
			float num2 = Vector3.SqrMagnitude(base.transform.position - this._pathToFollow[i].transform.position);
			if (num2 < num)
			{
				pathCounter = i;
				num = num2;
			}
		}
		this._pathCounter = pathCounter;
		base.GetComponent<DragonInputsController>().SetNextDestination(this._pathToFollow[this._pathCounter]);
	}

	// Token: 0x060049D0 RID: 18896 RVA: 0x001475B8 File Offset: 0x001457B8
	public BotPathPoint GetNextPointBot()
	{
		this._pathCounter++;
		if (this._pathToFollow.Count > this._pathCounter)
		{
			this._dcc.CanThrowCoin = this._pathToFollow[this._pathCounter].CanThowCoins;
			return this._pathToFollow[this._pathCounter];
		}
		return null;
	}

	// Token: 0x060049D1 RID: 18897 RVA: 0x00147620 File Offset: 0x00145820
	private void ApplyDragonAIActions()
	{
		BotPathPoint nextClickDestination = this._dcc.DragonInputsController.GetNextClickDestination();
		if (nextClickDestination)
		{
			if (nextClickDestination && (nextClickDestination.name == "EnemyMark" || nextClickDestination.name == "EggMark"))
			{
				if (this._jumpCount == 0 && Vector3.Distance(base.transform.position, nextClickDestination.transform.position) < 6f)
				{
					if ((this._jumpCount == 0 && this._dcc.IsGrounded) || base.GetYSpeed() < 0f)
					{
						this.JumpInstant(this.kJumpSpeedInstant);
					}
				}
				else if (this._onAir && this._dcc.DragonComboController.HaveACombo && Vector3.Distance(base.transform.position, nextClickDestination.transform.position) < 10f && ((this._jumpCount == 0 && this._dcc.IsGrounded) || base.GetYSpeed() < 0f))
				{
					this.JumpInstant(this.kJumpSpeedInstant);
				}
			}
			else if (PhysicsHelper.IsAnyCollisionForward(base.transform))
			{
				if ((this._jumpCount == 0 && this._dcc.IsGrounded) || base.GetYSpeed() < 0f)
				{
					this.JumpInstant(this.kJumpSpeedInstant);
				}
			}
			else if (this._movementVector.y <= 0f && !this._dcc.IsGrounded && ((this._jumpCount == 0 && nextClickDestination.transform.position.y >= base.transform.position.y - 0.3f) || (this._jumpCount > 0 && nextClickDestination.transform.position.y >= base.transform.position.y + 0.3f)))
			{
				this.JumpInstant(this.kJumpSpeedInstant);
			}
			if (this._doubleJumpScheduled && !this._dcc.IsGrounded && base.GetYSpeed() < 0f)
			{
				this.JumpInstant(this.kJumpSpeedInstant);
				this._doubleJumpScheduled = false;
			}
		}
	}

	// Token: 0x060049D2 RID: 18898 RVA: 0x001478A0 File Offset: 0x00145AA0
	public void PerformPathPointAction(BotPathPoint pathPoint)
	{
		switch (pathPoint.PathBotAction)
		{
		case BotPathPoint.BotAction.JUMP:
			this.JumpInstant(this.kJumpSpeedMax);
			break;
		case BotPathPoint.BotAction.DOUBLE_JUMP:
			this.JumpInstant(this.kJumpSpeedMax);
			this.ScheduleDoubleJump();
			break;
		case BotPathPoint.BotAction.GLIDE:
			this.ScheduleGlide();
			break;
		case BotPathPoint.BotAction.JUMP_GLIDE:
			this.JumpInstant(this.kJumpSpeedMax);
			this.ScheduleGlide();
			break;
		case BotPathPoint.BotAction.DOUBLE_JUMP_GLIDE:
			this.JumpInstant(this.kJumpSpeedMax);
			this.ScheduleDoubleJump();
			this.ScheduleGlide();
			break;
		}
	}

	// Token: 0x060049D3 RID: 18899 RVA: 0x00147944 File Offset: 0x00145B44
	public void ScheduleDoubleJump()
	{
		this._doubleJumpScheduled = true;
	}

	// Token: 0x060049D4 RID: 18900 RVA: 0x00147950 File Offset: 0x00145B50
	public void ScheduleGlide()
	{
		this._flyingScheduled = true;
	}

	// Token: 0x040039AC RID: 14764
	private List<BotPathPoint> _pathToFollow;

	// Token: 0x040039AD RID: 14765
	private int _pathCounter;

	// Token: 0x040039AE RID: 14766
	private bool _pathPrepared;

	// Token: 0x040039AF RID: 14767
	public bool ResumePathFromPos;
}
