using System;
using UnityEngine;

namespace ProGrids
{
	// Token: 0x020003CA RID: 970
	public static class pg_Enum
	{
		// Token: 0x06001F8F RID: 8079 RVA: 0x00096658 File Offset: 0x00094858
		public static Vector3 InverseAxisMask(Vector3 v, Axis axis)
		{
			switch (axis)
			{
			case Axis.X:
			case Axis.NegX:
				return Vector3.Scale(v, new Vector3(0f, 1f, 1f));
			case Axis.Y:
				break;
			default:
				if (axis != Axis.NegY)
				{
					if (axis != Axis.NegZ)
					{
						return v;
					}
					goto IL_75;
				}
				break;
			case Axis.Z:
				goto IL_75;
			}
			return Vector3.Scale(v, new Vector3(1f, 0f, 1f));
			IL_75:
			return Vector3.Scale(v, new Vector3(1f, 1f, 0f));
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x000966F8 File Offset: 0x000948F8
		public static Vector3 AxisMask(Vector3 v, Axis axis)
		{
			switch (axis)
			{
			case Axis.X:
			case Axis.NegX:
				return Vector3.Scale(v, new Vector3(1f, 0f, 0f));
			case Axis.Y:
				break;
			default:
				if (axis != Axis.NegY)
				{
					if (axis != Axis.NegZ)
					{
						return v;
					}
					goto IL_75;
				}
				break;
			case Axis.Z:
				goto IL_75;
			}
			return Vector3.Scale(v, new Vector3(0f, 1f, 0f));
			IL_75:
			return Vector3.Scale(v, new Vector3(0f, 0f, 1f));
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x00096798 File Offset: 0x00094998
		public static float SnapUnitValue(SnapUnit su)
		{
			switch (su)
			{
			case SnapUnit.Meter:
				return 1f;
			case SnapUnit.Centimeter:
				return 0.01f;
			case SnapUnit.Millimeter:
				return 0.001f;
			case SnapUnit.Inch:
				return 0.025399987f;
			case SnapUnit.Foot:
				return 0.3048f;
			case SnapUnit.Yard:
				return 1.09361f;
			case SnapUnit.Parsec:
				return 5f;
			default:
				return 1f;
			}
		}
	}
}
