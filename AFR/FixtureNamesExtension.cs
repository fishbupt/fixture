using System;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace AFR
{
	// Token: 0x02000072 RID: 114
	[ComVisible(false)]
	public static class FixtureNamesExtension
	{
		// Token: 0x0600091A RID: 2330 RVA: 0x0009105C File Offset: 0x0008F25C
		public static bool IsOnLeftSide(this FixtureNames fixName)
		{
			short num = (short)1024418226;
			short num2 = num;
			num = (short)1483825586;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)560857088;
				num = (short)700579840;
				if (num == 0)
				{
				}
				if (!fixName.ToString().Contains("A"))
				{
					return false;
				}
				break;
			}
			num = (short)25690113;
			if (num == 0)
			{
			}
			return true;
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x000910E4 File Offset: 0x0008F2E4
		public static bool IsOnRightSide(this FixtureNames fixName)
		{
			short num = (short)762538607;
			short num2 = num;
			num = (short)1265461871;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)366084096;
				num = (short)1982922753;
				if (num == 0)
				{
				}
				num = (short)968556544;
				if (num == 0)
				{
				}
				if (!fixName.ToString().Contains("B"))
				{
					return false;
				}
				break;
			}
			return true;
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x0009116C File Offset: 0x0008F36C
		public static string ToDisplayName(this FixtureNames fixName)
		{
			short num = (short)1223903845;
			short num2 = num;
			num = (short)467356261;
			switch (num2 == num)
			{
			default:
				num = (short)549191680;
				if (num == 0)
				{
				}
				num = (short)322568192;
				num = (short)1597767681;
				if (num == 0)
				{
				}
				return "Fixture " + fixName.GetFixtureNumberString();
			}
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x000911E8 File Offset: 0x0008F3E8
		public static string GetFixtureNumberString(this FixtureNames fixName)
		{
			short num = (short)1001081889;
			short num2 = num;
			num = (short)928074785;
			switch (num2 == num)
			{
			default:
				num = (short)358285313;
				if (num == 0)
				{
				}
				num = (short)2098593792;
				num = (short)557383680;
				if (num == 0)
				{
				}
				return fixName.ToString().Replace("Fixture", "");
			}
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00091270 File Offset: 0x0008F470
		public static int GetFixtureNumber(this FixtureNames fixName)
		{
			short num = (short)83558401;
			if (num == 0)
			{
			}
			num = (short)338170541;
			short num2 = num;
			num = (short)166204077;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_85;
			case 1:
				break;
			default:
				num = (short)652804096;
				break;
			}
			num = (short)1606287360;
			if (num == 0)
			{
			}
			string input = fixName.ToString();
			Match match = new Regex("\\d+").Match(input);
			if (!match.Success)
			{
				return -1;
			}
			IL_85:
			return int.Parse(match.Value);
		}
	}
}
