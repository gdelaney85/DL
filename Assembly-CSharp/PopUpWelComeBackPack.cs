using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D23 RID: 3363
public class PopUpWelComeBackPack : ViewController
{
	// Token: 0x060063D4 RID: 25556 RVA: 0x001D46DC File Offset: 0x001D28DC
	public static PopUpWelComeBackPack Create()
	{
		GameObject original = Resources.Load("Popups/PopUpWelComeBackPack") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(original);
		PopUpWelComeBackPack component = gameObject.GetComponent<PopUpWelComeBackPack>();
		component.Init();
		return component;
	}

	// Token: 0x060063D5 RID: 25557 RVA: 0x001D4710 File Offset: 0x001D2910
	public override void Init()
	{
		base.Init();
		this.ShowRewards();
	}

	// Token: 0x060063D6 RID: 25558 RVA: 0x001D4720 File Offset: 0x001D2920
	private void ShowRewards()
	{
		this._rewards = ServiceLocator.Instance.HttpManager.SPLogin.GenericData.WelcomeBackRewards;
		for (int i = 0; i < this._rewards.Count; i++)
		{
			if (this._rewards[i] != null)
			{
				GameObject gameObject = NGUITools.AddChild(this.grid.gameObject, Resources.Load("RewardCellContainer") as GameObject);
				if (gameObject != null)
				{
					gameObject.transform.ChangeLayerAndChildrens(this.grid.gameObject.layer);
					RewardCellContainer component = gameObject.GetComponent<RewardCellContainer>();
					if (component != null)
					{
						component.Init(this._rewards[i], 0f, Color.black, new Vector3(225f, 225f, 225f), string.Empty, true, null);
					}
					this._rewardsGO.Add(gameObject);
				}
			}
		}
		this.grid.Reposition();
	}

	// Token: 0x060063D7 RID: 25559 RVA: 0x001D4828 File Offset: 0x001D2A28
	private void CollectRewards()
	{
		for (int i = 0; i < this._rewards.Count; i++)
		{
			if (this._rewards[i] != null)
			{
				UserState.Instance.AddResource(this._rewards[i], "Welcome_back", string.Empty, false, false);
			}
		}
		EventTrackerHelper.WelcomeBack(this._rewards, ServiceLocator.Instance.HttpManager.SPLogin.GenericData.LastConnection);
		UserState.Instance.SaveState(true);
	}

	// Token: 0x060063D8 RID: 25560 RVA: 0x001D48B4 File Offset: 0x001D2AB4
	public override void OnClose()
	{
		this.CollectRewards();
		ServiceLocator.Instance.HttpManager.WelcomeBackPackNeeded = false;
		base.OnClose();
	}

	// Token: 0x060063D9 RID: 25561 RVA: 0x001D48E0 File Offset: 0x001D2AE0
	private void OnDestroy()
	{
		for (int i = 0; i < this._rewardsGO.Count; i++)
		{
			if (this._rewardsGO[i] != null)
			{
				UnityEngine.Object.Destroy(this._rewardsGO[i]);
			}
		}
		this._rewardsGO.Clear();
	}

	// Token: 0x0400557E RID: 21886
	public UIGrid grid;

	// Token: 0x0400557F RID: 21887
	private List<ResourceData> _rewards;

	// Token: 0x04005580 RID: 21888
	private List<GameObject> _rewardsGO = new List<GameObject>();
}
