using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	// Token: 0x020005AA RID: 1450
	public static class RandomUtils
	{
		// Token: 0x060031BF RID: 12735 RVA: 0x000D87F0 File Offset: 0x000D69F0
		public static void Init(string deviceUID)
		{
			int hashCode = deviceUID.GetHashCode();
			int hashCode2 = Guid.NewGuid().GetHashCode();
			UnityEngine.Random.seed ^= hashCode;
			UnityEngine.Random.seed ^= hashCode2;
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x000D882C File Offset: 0x000D6A2C
		public static string GetUuid(string format = null)
		{
			return Guid.NewGuid().ToString(format);
		}

		// Token: 0x060031C1 RID: 12737 RVA: 0x000D8848 File Offset: 0x000D6A48
		public static ulong GenerateUserId()
		{
			ulong num = (ulong)TimeUtils.Timestamp;
			ulong num2 = (ulong)RandomUtils.GenerateRandom32();
			num <<= 31;
			num2 &= 2147483647UL;
			return num + num2;
		}

		// Token: 0x060031C2 RID: 12738 RVA: 0x000D8874 File Offset: 0x000D6A74
		private static uint GenerateRandom32()
		{
			return (uint)UnityEngine.Random.Range(-2147483647, int.MaxValue);
		}

		// Token: 0x060031C3 RID: 12739 RVA: 0x000D8888 File Offset: 0x000D6A88
		[Obsolete("Use GenerateSecurityToken instead", true)]
		public static string GenerateClientToken()
		{
			return RandomUtils.GenerateSecurityToken();
		}

		// Token: 0x060031C4 RID: 12740 RVA: 0x000D8890 File Offset: 0x000D6A90
		public static string GenerateSecurityToken()
		{
			uint num = RandomUtils.GenerateRandom32();
			uint num2 = RandomUtils.GenerateRandom32();
			ulong num3 = (ulong)(num | num2);
			uint num4 = RandomUtils.GenerateRandom32();
			uint num5 = RandomUtils.GenerateRandom32();
			ulong num6 = (ulong)(num4 | num5);
			num3 = ((num3 & 18446744073709490175UL) | 16384UL);
			num6 = ((num6 & 4611686018427387903UL) | 9223372036854775808UL);
			ulong num7 = num3 & (ulong)-1;
			ulong num8 = num6 >> 32;
			ulong num9 = num6 & (ulong)-1;
			string text = string.Empty;
			text = text + num.ToString("X").PadLeft(8, '0') + "-";
			text = text + (num7 >> 16).ToString("X").PadLeft(4, '0') + "-";
			text = text + (num7 & 65535UL).ToString("X").PadLeft(4, '0') + "-";
			text = text + (num8 >> 16).ToString("X").PadLeft(4, '0') + "-";
			text += (num8 & 65535UL).ToString("X").PadLeft(4, '0');
			text += num9.ToString("X").PadLeft(8, '0');
			return text.ToLower();
		}

		// Token: 0x060031C5 RID: 12741 RVA: 0x000D89F4 File Offset: 0x000D6BF4
		public static int Range(int minInclusive, int maxExclusive)
		{
			return UnityEngine.Random.Range(minInclusive, maxExclusive);
		}

		// Token: 0x060031C6 RID: 12742 RVA: 0x000D8A00 File Offset: 0x000D6C00
		public static float Range(float minInclusive, float maxInclusive)
		{
			return UnityEngine.Random.Range(minInclusive, maxInclusive);
		}
	}
}
