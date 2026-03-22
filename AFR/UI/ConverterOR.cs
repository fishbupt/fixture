using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Data;

namespace AFR.UI
{
	// Token: 0x020000D3 RID: 211
	[ComVisible(false)]
	public class ConverterOR : IMultiValueConverter
	{
		// Token: 0x06000DEE RID: 3566 RVA: 0x000E0650 File Offset: 0x000DE850
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			short num = (short)42532864;
			switch (num)
			{
			}
			bool flag;
			for (;;)
			{
				flag = false;
				int num2 = 0;
				num = (short)895779291;
				short num3 = num;
				num = (short)1650622939;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_96:
					num = (short)1041629185;
					if (num != 0)
					{
					}
					num = (short)1721696256;
					goto IL_82;
				case 1:
					goto IL_AF;
				default:
					goto IL_AF;
				}
				int num4;
				for (;;)
				{
					IL_69:
					switch (num4)
					{
					case 0:
						goto IL_10D;
					case 1:
						goto IL_82;
					case 2:
						goto IL_96;
					case 3:
					{
						if (num2 >= values.Length)
						{
							num = (short)1014431744;
							num4 = (int)((IntPtr)num);
							continue;
						}
						object obj = values[num2];
						flag |= (bool)obj;
						num2++;
						num = (short)1210646530;
						num4 = (int)((IntPtr)num);
						continue;
					}
					}
					break;
				}
				continue;
				IL_82:
				num = (short)797376515;
				num4 = (int)((IntPtr)num);
				goto IL_69;
				IL_AF:
				num = (short)1282998272;
				if (num == 0)
				{
				}
				num = (short)695992321;
				num4 = (int)((IntPtr)num);
				goto IL_69;
			}
			IL_10D:
			return flag;
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x000E0770 File Offset: 0x000DE970
		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			short num = (short)633733120;
			switch (num)
			{
			}
			object[] array;
			for (;;)
			{
				bool flag = (bool)value;
				int num2 = targetTypes.Length;
				array = new object[num2];
				int num3 = 0;
				num = (short)524665187;
				short num4 = num;
				num = (short)1827389795;
				switch ((num4 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_96:
					num = (short)1096679424;
					goto IL_82;
				case 1:
					goto IL_A1;
				default:
					goto IL_A1;
				}
				int num5;
				for (;;)
				{
					IL_69:
					switch (num5)
					{
					case 0:
						return array;
					case 1:
						goto IL_82;
					case 2:
						goto IL_96;
					case 3:
						num = (short)1892810753;
						if (num == 0)
						{
						}
						if (num3 >= num2)
						{
							num = (short)254214144;
							num5 = (int)((IntPtr)num);
							continue;
						}
						array[num3] = flag;
						num3++;
						num = (short)1716518914;
						num5 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				continue;
				IL_82:
				num = (short)968622083;
				num5 = (int)((IntPtr)num);
				goto IL_69;
				IL_A1:
				num = (short)1850343424;
				if (num == 0)
				{
				}
				num = (short)1357905921;
				num5 = (int)((IntPtr)num);
				goto IL_69;
			}
			return array;
		}
	}
}
