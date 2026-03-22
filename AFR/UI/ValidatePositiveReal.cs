using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Controls;

namespace AFR.UI
{
	// Token: 0x020000E9 RID: 233
	[ComVisible(false)]
	internal class ValidatePositiveReal : ValidationRule
	{
		// Token: 0x06000F53 RID: 3923 RVA: 0x000F5124 File Offset: 0x000F3324
		public override ValidationResult Validate(object value, CultureInfo cultureInfo)
		{
			short num = (short)212376077;
			short num2 = num;
			num = (short)1088068109;
			string text;
			int num3;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_96:
				num = (short)364576768;
				if (string.IsNullOrWhiteSpace(text))
				{
					num = (short)596246528;
					num3 = (int)((IntPtr)num);
					goto IL_6F;
				}
				num = (short)635502594;
				num3 = (int)((IntPtr)num);
				goto IL_6F;
			default:
				num = (short)593952768;
				if (num != 0)
				{
				}
				break;
			}
			IL_57:
			text = (value as string);
			num = (short)1988820993;
			num3 = (int)((IntPtr)num);
			IL_6F:
			switch (num3)
			{
			case 0:
				return new ValidationResult(false, "Please input a positive real.");
			case 1:
				goto IL_96;
			case 2:
				try
				{
					num = (short)1715404802;
					num3 = (int)((IntPtr)num);
					ValidationResult result;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_146;
						case 1:
							result = new ValidationResult(false, "Input can NOT be negative or zero.");
							num = (short)335740928;
							num3 = (int)((IntPtr)num);
							continue;
						case 2:
							num = (short)1200488449;
							if (num == 0)
							{
							}
							break;
						case 3:
							goto IL_148;
						}
						if (double.Parse(text) <= 0.0)
						{
							num = (short)2139226113;
							num3 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)1291452419;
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
				goto IL_57;
			}
		}
	}
}
