using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Controls;

namespace AFR.UI
{
	// Token: 0x020000E8 RID: 232
	[ComVisible(false)]
	internal class ValidateNonNegativeReal : ValidationRule
	{
		// Token: 0x06000F51 RID: 3921 RVA: 0x000F4FA4 File Offset: 0x000F31A4
		public override ValidationResult Validate(object value, CultureInfo cultureInfo)
		{
			short num = (short)1512691606;
			short num2 = num;
			num = (short)1946933142;
			string text;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_B0:
				if (string.IsNullOrWhiteSpace(text))
				{
					num = (short)171573248;
					num = (short)1853489152;
					num3 = (int)((IntPtr)num);
					goto IL_80;
				}
				num = (short)253952001;
				if (num == 0)
				{
				}
				num = (short)1294794754;
				num3 = (int)((IntPtr)num);
				goto IL_80;
			default:
				num = (short)1026031616;
				if (num != 0)
				{
				}
				break;
			}
			IL_68:
			text = (value as string);
			num = (short)398393345;
			num3 = (int)((IntPtr)num);
			IL_80:
			switch (num3)
			{
			case 0:
				return new ValidationResult(false, "Please input zero or a positive real.");
			case 1:
				goto IL_B0;
			case 2:
				try
				{
					num = (short)867434498;
					num3 = (int)((IntPtr)num);
					ValidationResult result;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_146;
						case 1:
							result = new ValidationResult(false, "Input can NOT be negative.");
							num = (short)1684340736;
							num3 = (int)((IntPtr)num);
							continue;
						case 3:
							goto IL_148;
						}
						if (double.Parse(text) < 0.0)
						{
							num = (short)395771905;
							num3 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)889520131;
							num3 = (int)((IntPtr)num);
						}
					}
					IL_146:
					return result;
					IL_148:;
				}
				catch (Exception ex)
				{
					return new ValidationResult(false, ex.Message);
				}
				return new ValidationResult(true, null);
			default:
				goto IL_68;
			}
		}
	}
}
