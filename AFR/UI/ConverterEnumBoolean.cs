using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Data;

namespace AFR.UI
{
	// Token: 0x020000C9 RID: 201
	[ComVisible(false)]
	public class ConverterEnumBoolean : IValueConverter
	{
		// Token: 0x06000D58 RID: 3416 RVA: 0x000DA4D0 File Offset: 0x000D86D0
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			string text;
			short num;
			for (;;)
			{
				text = (parameter as string);
				num = (short)1127481344;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num = (short)689438720;
						if (text == null)
						{
							num = (short)1874853891;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_3C;
					case 1:
						if (!Enum.IsDefined(value.GetType(), value))
						{
							num = (short)2017198082;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_BD;
					case 2:
						goto IL_D5;
					case 3:
					{
						num = (short)438036795;
						short num3 = num;
						num = (short)1201203515;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_3C;
						}
						goto Block_1;
					}
					}
					break;
					IL_3C:
					num = (short)6619137;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_1:
			goto IL_EC;
			IL_BD:
			return Enum.Parse(value.GetType(), text).Equals(value);
			IL_D5:
			num = (short)645464065;
			if (num == 0)
			{
			}
			return DependencyProperty.UnsetValue;
			IL_EC:
			num = (short)1304494080;
			if (num == 0)
			{
			}
			return DependencyProperty.UnsetValue;
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x000DA5E0 File Offset: 0x000D87E0
		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			short num = (short)1141769560;
			short num2 = num;
			num = (short)1525613912;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				num = (short)1098842112;
				if (num == 0)
				{
				}
				num = (short)968687617;
				if (num == 0)
				{
				}
				string text = parameter as string;
				if (text != null)
				{
					return Enum.Parse(targetType, text);
				}
				num = (short)1855258624;
				break;
			}
			}
			return DependencyProperty.UnsetValue;
		}
	}
}
