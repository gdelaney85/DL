using System;

// Token: 0x02000B68 RID: 2920
public class TutorialConfigData
{
	// Token: 0x06005851 RID: 22609 RVA: 0x001919D0 File Offset: 0x0018FBD0
	public TutorialConfigData(int idConfig, int idRoot, string typeTutorial)
	{
		this._idConfigTutorial = idConfig;
		this._idRootTutorial = idRoot;
		try
		{
			object obj = Enum.Parse(typeof(TutorialManager.Tutorials), typeTutorial.ToUpper());
			if (obj != null)
			{
				this._typeTutorial = (TutorialManager.Tutorials)((int)obj);
			}
			else
			{
				this._typeTutorial = TutorialManager.Tutorials.DRAGON_UPGRADE;
			}
		}
		catch
		{
		}
	}

	// Token: 0x17000ACD RID: 2765
	// (get) Token: 0x06005852 RID: 22610 RVA: 0x00191A64 File Offset: 0x0018FC64
	public int IdConfigTutorial
	{
		get
		{
			return this._idConfigTutorial;
		}
	}

	// Token: 0x17000ACE RID: 2766
	// (get) Token: 0x06005853 RID: 22611 RVA: 0x00191A6C File Offset: 0x0018FC6C
	public int IdRootTutorial
	{
		get
		{
			return this._idRootTutorial;
		}
	}

	// Token: 0x17000ACF RID: 2767
	// (get) Token: 0x06005854 RID: 22612 RVA: 0x00191A74 File Offset: 0x0018FC74
	public TutorialManager.Tutorials TypeTutorial
	{
		get
		{
			return this._typeTutorial;
		}
	}

	// Token: 0x040049A8 RID: 18856
	private int _idConfigTutorial = -1;

	// Token: 0x040049A9 RID: 18857
	private int _idRootTutorial = -1;

	// Token: 0x040049AA RID: 18858
	private TutorialManager.Tutorials _typeTutorial = TutorialManager.Tutorials.NO_TUTORIAL;
}
