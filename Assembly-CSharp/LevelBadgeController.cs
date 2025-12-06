using System;
using UnityEngine;

// Token: 0x02000AE8 RID: 2792
public class LevelBadgeController : MonoBehaviour
{
	// Token: 0x06005297 RID: 21143 RVA: 0x0017CEB0 File Offset: 0x0017B0B0
	private void Start()
	{
		if (this.LevelUpLabel != null)
		{
			this.LevelUpLabel.alpha = 0f;
		}
		if (this.partSystem != null)
		{
			this.partSystem.Stop();
		}
	}

	// Token: 0x06005298 RID: 21144 RVA: 0x0017CEF0 File Offset: 0x0017B0F0
	public void SetLevel(int idDragon)
	{
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(idDragon);
		if (dragonOwnedById == null)
		{
			dragonOwnedById = UserState.Instance.GetDragonOwnedById(0);
		}
		this._level = dragonOwnedById.Level;
		this.LevelNumber.SetText(this._level.ToString(), false);
	}

	// Token: 0x06005299 RID: 21145 RVA: 0x0017CF40 File Offset: 0x0017B140
	public void IncrementLevel()
	{
		this._level++;
		this.LevelNumber.SetText(this._level.ToString(), false);
	}

	// Token: 0x0600529A RID: 21146 RVA: 0x0017CF68 File Offset: 0x0017B168
	public void Bounce()
	{
		TweenScale component = base.gameObject.GetComponent<TweenScale>();
		component.ResetToBeginning();
		component.PlayForward();
		if (this.LevelUpLabel != null)
		{
			this.LevelUpLabel.SetKey("tid_endlevel_level_up", false);
			if (this.move)
			{
				TweenPosition tweenPosition = TweenPosition.Begin(this.LevelUpLabel.gameObject, 0.5f, this.LevelUpLabel.transform.localPosition + Vector3.up * 15f);
				tweenPosition.from = new Vector3(this.LevelUpLabel.transform.localPosition.x, 13f);
			}
			TweenAlpha tweenAlpha = TweenAlpha.Begin(this.LevelUpLabel.gameObject, 0.1f, 1f);
			tweenAlpha.from = 0f;
			if (this.partSystem != null)
			{
				this.partSystem.Play();
			}
		}
	}

	// Token: 0x04004332 RID: 17202
	public UILabel LevelNumber;

	// Token: 0x04004333 RID: 17203
	public UILabel LevelUpLabel;

	// Token: 0x04004334 RID: 17204
	public ParticleSystem partSystem;

	// Token: 0x04004335 RID: 17205
	private int _level;

	// Token: 0x04004336 RID: 17206
	public bool move;
}
