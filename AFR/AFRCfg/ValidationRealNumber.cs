using System;
using System.Globalization;
using System.Windows.Controls;

namespace AFRCfg
{
	// Token: 0x02000017 RID: 23
	internal class ValidationRealNumber : ValidationRule
	{
		// Token: 0x06000150 RID: 336 RVA: 0x00027D38 File Offset: 0x00025F38
		public override ValidationResult Validate(object value, CultureInfo cultureInfo)
		{
			string text;
			short num;
			for (;;)
			{
				text = (value as string);
				num = (short)1344995328;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (string.IsNullOrWhiteSpace(text))
						{
							num = (short)699465730;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1412366336;
						num = (short)1477443585;
						num2 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_64;
					case 2:
						goto IL_143;
					}
					break;
				}
			}
			IL_64:
			num = (short)280314315;
			short num3 = num;
			num = (short)1585856971;
			switch ((num3 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_143:
				num = (short)510656513;
				if (num == 0)
				{
				}
				return new ValidationResult(false, "Please input a real number.");
			default:
				num = (short)253362176;
				if (num == 0)
				{
				}
				try
				{
					num = (short)339607553;
					int num2 = (int)((IntPtr)num);
					ValidationResult result;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							result = new ValidationResult(false, "It should be greater than 0.");
							num = (short)18546691;
							num2 = (int)((IntPtr)num);
							continue;
						case 2:
							goto IL_126;
						case 3:
							goto IL_128;
						}
						if (double.Parse(text) < 0.0)
						{
							num = (short)763691008;
							num2 = (int)((IntPtr)num);
						}
						else
						{
							num = (short)1369309186;
							num2 = (int)((IntPtr)num);
						}
					}
					IL_126:
					goto IL_139;
					IL_128:
					return result;
				}
				catch
				{
					return new ValidationResult(false, "Please input a real number.");
				}
				IL_139:
				return new ValidationResult(true, null);
			}
		}
	}
}
