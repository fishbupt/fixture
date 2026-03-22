using System;
using System.Globalization;
using System.Windows.Controls;

namespace AFRCfg
{
	// Token: 0x02000018 RID: 24
	internal class ValidationRealBetweenZeroOne : ValidationRule
	{
		// Token: 0x06000152 RID: 338 RVA: 0x00027EB4 File Offset: 0x000260B4
		public override ValidationResult Validate(object value, CultureInfo cultureInfo)
		{
			short num;
			string text;
			for (;;)
			{
				num = (short)1062076417;
				if (num != 0)
				{
				}
				text = (value as string);
				num = (short)1093926913;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_6E;
					case 1:
						if (string.IsNullOrWhiteSpace(text))
						{
							num = (short)701562882;
							num2 = (int)((IntPtr)num);
							continue;
						}
						num = (short)119078912;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_193;
					}
					break;
				}
			}
			IL_6E:
			try
			{
				ValidationResult result;
				for (;;)
				{
					double num3 = double.Parse(text);
					num = (short)1678311426;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_176;
						case 1:
							goto IL_121;
						case 2:
						{
							if (num3 < 0.0)
							{
								goto IL_121;
							}
							num = (short)967231202;
							short num4 = num;
							num = (short)960349922;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								num = (short)1340145664;
								if (num == 0)
								{
								}
								num = (short)171245572;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						case 3:
							if (num3 > 1.0)
							{
								num = (short)1411252225;
								num2 = (int)((IntPtr)num);
								continue;
							}
							num = (short)2065956864;
							num2 = (int)((IntPtr)num);
							continue;
						case 4:
							num = (short)661323779;
							num2 = (int)((IntPtr)num);
							continue;
						case 5:
							goto IL_178;
						}
						break;
						IL_121:
						result = new ValidationResult(false, "Please input a number between 0 and 1.");
						num = (short)1139605509;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_176:
				goto IL_189;
				IL_178:
				return result;
			}
			catch
			{
				return new ValidationResult(false, "Please input a number between 0 and 1.");
			}
			IL_189:
			return new ValidationResult(true, null);
			IL_193:
			num = (short)1437794304;
			return new ValidationResult(false, "Please input a number between 0 and 1.");
		}
	}
}
