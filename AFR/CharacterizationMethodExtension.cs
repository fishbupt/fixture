using System;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x0200007F RID: 127
	[ComVisible(false)]
	public static class CharacterizationMethodExtension
	{
		// Token: 0x06000922 RID: 2338 RVA: 0x000915D0 File Offset: 0x0008F7D0
		public static bool IsEqualElectricalLength(this CharacterizationMethod characterizationMethod_0)
		{
			short num;
			if (characterizationMethod_0 == CharacterizationMethod.FixAB_OneThruEquIL)
			{
				num = (short)1161625600;
				num = (short)416039430;
				short num2 = num;
				num = (short)249709062;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)168165376;
					if (num == 0)
					{
					}
					return true;
				}
			}
			num = (short)1327759361;
			if (num == 0)
			{
			}
			return false;
		}
	}
}
