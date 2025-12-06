using System;
using System.Text;

// Token: 0x02000BB6 RID: 2998
public static class ResourcesFolderPathHelper
{
	// Token: 0x06005A37 RID: 23095 RVA: 0x0019ADA8 File Offset: 0x00198FA8
	public static string GetFullPath(string namePrefab, string path)
	{
		return ResourcesFolderPathHelper.CompoundString(path, namePrefab);
	}

	// Token: 0x06005A38 RID: 23096 RVA: 0x0019ADB4 File Offset: 0x00198FB4
	private static string CompoundString(string path, string namePrefab)
	{
		ResourcesFolderPathHelper._stringBuilder.Length = 0;
		ResourcesFolderPathHelper._stringBuilder.Append(path);
		ResourcesFolderPathHelper._stringBuilder.Append(namePrefab);
		return ResourcesFolderPathHelper._stringBuilder.ToString();
	}

	// Token: 0x04004B17 RID: 19223
	public static readonly string ENEMY = "Enemies/";

	// Token: 0x04004B18 RID: 19224
	public static readonly string ENEMY_ICONS_BOSSES = "Enemies/Icons_Bosses/";

	// Token: 0x04004B19 RID: 19225
	public static readonly string ENEMY_PARTICLES = "Enemies/Particles/";

	// Token: 0x04004B1A RID: 19226
	public static readonly string DRAGONS = "Dragons/";

	// Token: 0x04004B1B RID: 19227
	public static readonly string BOXES = "Gameplay/Boxes/";

	// Token: 0x04004B1C RID: 19228
	public static readonly string BOOSTERS = "Gameplay/Boosters/";

	// Token: 0x04004B1D RID: 19229
	public static readonly string GAME_MODES = "Gameplay/GameModes/";

	// Token: 0x04004B1E RID: 19230
	public static readonly string CAMERAS = "Gameplay/Cameras/";

	// Token: 0x04004B1F RID: 19231
	public static readonly string SPAWNERS = "Gameplay/Spawners/";

	// Token: 0x04004B20 RID: 19232
	public static readonly string COINS = "Gameplay/Coins/";

	// Token: 0x04004B21 RID: 19233
	public static readonly string COLLECTABLES = "Gameplay/Spawners/Collectables/";

	// Token: 0x04004B22 RID: 19234
	public static readonly string TRAPS = "Traps/";

	// Token: 0x04004B23 RID: 19235
	public static readonly string PROJECTILES = "Projectiles/";

	// Token: 0x04004B24 RID: 19236
	public static readonly string UI = "Interface/UI/";

	// Token: 0x04004B25 RID: 19237
	public static readonly string GamePlayCards = "GamePlayCards/";

	// Token: 0x04004B26 RID: 19238
	private static StringBuilder _stringBuilder = new StringBuilder();
}
