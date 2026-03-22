using System;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x020000AB RID: 171
	[ComVisible(false)]
	public class ComplexDataArray
	{
		// Token: 0x06000BF5 RID: 3061 RVA: 0x000C1C8C File Offset: 0x000BFE8C
		public ComplexDataArray(int size)
		{
			this.size = size;
			this.complexData_0 = new ComplexData[this.size];
			for (int i = 0; i < this.size; i++)
			{
				this.complexData_0[i] = new ComplexData();
			}
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x000C1CD8 File Offset: 0x000BFED8
		protected override void Finalize()
		{
			short num;
			try
			{
				num = (short)1522406101;
				short num2 = num;
				num = (short)1305809621;
				switch (num2 == num)
				{
				default:
					num = (short)771883008;
					if (num == 0)
					{
					}
					num = (short)194707457;
					if (num == 0)
					{
					}
					this.size = 0;
					this.complexData_0 = null;
					break;
				}
			}
			finally
			{
				base.Finalize();
			}
			num = (short)821821440;
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x000C1D68 File Offset: 0x000BFF68
		public static ComplexDataArray operator +(ComplexDataArray myData1, ComplexDataArray myData2)
		{
			short num = (short)570818561;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)644349952;
				switch (num2)
				{
				case 0:
					goto IL_138;
				case 1:
					goto IL_7F;
				case 2:
					break;
				case 3:
				{
					ComplexDataArray complexDataArray;
					return complexDataArray;
				}
				case 4:
				{
					ComplexDataArray complexDataArray;
					int num3;
					if (num3 >= complexDataArray.Length)
					{
						num = (short)643170307;
						num2 = (int)((IntPtr)num);
						continue;
					}
					complexDataArray[num3] = myData1[num3] + myData2[num3];
					num3++;
					num = (short)751173637;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 5:
				{
					num = (short)1591448673;
					short num4 = num;
					num = (short)1238733921;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_7F;
					default:
						num = (short)577044480;
						if (num == 0)
						{
						}
						num = (short)1747648513;
						if (num == 0)
						{
						}
						break;
					}
					break;
				}
				default:
					goto IL_7F;
				}
				num = (short)1220214788;
				num2 = (int)((IntPtr)num);
				continue;
				IL_7F:
				if (myData1.Length != myData2.Length)
				{
					num = (short)38207488;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					ComplexDataArray complexDataArray = new ComplexDataArray(myData1.Length);
					int num3 = 0;
					num = (short)644546562;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_138:
			return null;
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x000C1EB0 File Offset: 0x000C00B0
		public static ComplexDataArray operator -(ComplexDataArray myData1, ComplexDataArray myData2)
		{
			short num = (short)550830081;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				ComplexDataArray complexDataArray;
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_138;
				case 1:
					goto IL_6E;
				case 2:
					break;
				case 3:
					return complexDataArray;
				case 4:
					if (num3 >= complexDataArray.Length)
					{
						num = (short)175702019;
						num2 = (int)((IntPtr)num);
						continue;
					}
					complexDataArray[num3] = myData1[num3] - myData2[num3];
					num3++;
					num = (short)1325465605;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
				{
					num = (short)1621507483;
					short num4 = num;
					num = (short)506871195;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_6E;
					default:
						num = (short)982384640;
						if (num == 0)
						{
						}
						break;
					}
					break;
				}
				default:
					goto IL_88;
				}
				num = (short)1404108804;
				num2 = (int)((IntPtr)num);
				continue;
				IL_88:
				if (myData1.Length != myData2.Length)
				{
					num = (short)743309312;
					num2 = (int)((IntPtr)num);
					continue;
				}
				complexDataArray = new ComplexDataArray(myData1.Length);
				num3 = 0;
				num = (short)654573570;
				num2 = (int)((IntPtr)num);
				continue;
				IL_6E:
				num = (short)1742733313;
				if (num == 0)
				{
				}
				num = (short)543162368;
				goto IL_88;
			}
			IL_138:
			return null;
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x000C1FF8 File Offset: 0x000C01F8
		public static ComplexDataArray operator *(ComplexDataArray myData1, ComplexDataArray myData2)
		{
			short num = (short)390594561;
			if (num == 0)
			{
			}
			num = (short)622329857;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				ComplexDataArray complexDataArray;
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_138;
				case 1:
					goto IL_7F;
				case 2:
					break;
				case 3:
					return complexDataArray;
				case 4:
					if (num3 >= complexDataArray.Length)
					{
						num = (short)867106819;
						num2 = (int)((IntPtr)num);
						continue;
					}
					complexDataArray[num3] = myData1[num3] * myData2[num3];
					num3++;
					num = (short)1531052037;
					num2 = (int)((IntPtr)num);
					continue;
				case 5:
				{
					num = (short)1282318099;
					short num4 = num;
					num = (short)1328193299;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_7F;
					default:
						num = (short)731316224;
						if (num == 0)
						{
						}
						break;
					}
					break;
				}
				default:
					goto IL_88;
				}
				num = (short)1414594564;
				num2 = (int)((IntPtr)num);
				continue;
				IL_88:
				if (myData1.Length != myData2.Length)
				{
					num = (short)2013986816;
					num2 = (int)((IntPtr)num);
					continue;
				}
				complexDataArray = new ComplexDataArray(myData1.Length);
				num3 = 0;
				num = (short)1423179778;
				num2 = (int)((IntPtr)num);
				continue;
				IL_7F:
				num = (short)1119158272;
				goto IL_88;
			}
			IL_138:
			return null;
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x000C2140 File Offset: 0x000C0340
		public static ComplexDataArray operator /(ComplexDataArray myData1, ComplexDataArray myData2)
		{
			short num = (short)793444353;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)1484652544;
				switch (num2)
				{
				case 0:
					goto IL_138;
				case 1:
					goto IL_7F;
				case 2:
					break;
				case 3:
				{
					ComplexDataArray complexDataArray;
					return complexDataArray;
				}
				case 4:
				{
					ComplexDataArray complexDataArray;
					int num3;
					if (num3 >= complexDataArray.Length)
					{
						num = (short)66781187;
						num2 = (int)((IntPtr)num);
						continue;
					}
					complexDataArray[num3] = myData1[num3] / myData2[num3];
					num3++;
					num = (short)2115108869;
					num2 = (int)((IntPtr)num);
					continue;
				}
				case 5:
				{
					num = (short)529793025;
					if (num == 0)
					{
					}
					num = (short)464981052;
					short num4 = num;
					num = (short)1849035836;
					switch ((num4 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_7F;
					default:
						num = (short)1366949888;
						if (num == 0)
						{
						}
						break;
					}
					break;
				}
				default:
					goto IL_7F;
				}
				num = (short)1127677956;
				num2 = (int)((IntPtr)num);
				continue;
				IL_7F:
				if (myData1.Length != myData2.Length)
				{
					num = (short)2012282880;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					ComplexDataArray complexDataArray = new ComplexDataArray(myData1.Length);
					int num3 = 0;
					num = (short)827588610;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_138:
			return null;
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x000C2288 File Offset: 0x000C0488
		public static ComplexDataArray operator -(int myData1, ComplexDataArray myData2)
		{
			short num = (short)1630797824;
			num = (short)355662214;
			short num2 = num;
			num = (short)1428027782;
			switch (num2 == num)
			{
			default:
				num = (short)2016935936;
				if (num == 0)
				{
				}
				num = (short)1310720001;
				if (num == 0)
				{
				}
				return (double)myData1 - myData2;
			}
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x000C22FC File Offset: 0x000C04FC
		public static ComplexDataArray operator -(double myData1, ComplexDataArray myData2)
		{
			short num;
			ComplexDataArray complexDataArray;
			for (;;)
			{
				num = (short)11468800;
				complexDataArray = new ComplexDataArray(myData2.Length);
				int num2 = 0;
				num = (short)1613496320;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 1:
						num = (short)1992622083;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)1298028994;
						short num4 = num;
						num = (short)80042434;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0F;
						}
						goto Block_1;
					}
					case 3:
						if (num2 >= complexDataArray.Length)
						{
							goto IL_0F;
						}
						complexDataArray[num2] = myData1 - myData2[num2];
						num2++;
						num = (short)457900033;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_0F:
					num = (short)693633026;
					num3 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)1033371649;
			if (num == 0)
			{
			}
			num = (short)1901527040;
			if (num == 0)
			{
			}
			return complexDataArray;
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x000C2400 File Offset: 0x000C0600
		public static ComplexDataArray operator /(int myData1, ComplexDataArray myData2)
		{
			short num;
			ComplexDataArray complexDataArray;
			for (;;)
			{
				num = (short)1762525184;
				complexDataArray = new ComplexDataArray(myData2.Length);
				int num2 = 0;
				num = (short)881197056;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 1:
						num = (short)121700355;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)1657470977;
						if (num == 0)
						{
						}
						num = (short)1872137159;
						short num4 = num;
						num = (short)747932615;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0F;
						}
						goto Block_1;
					}
					case 3:
						if (num2 >= complexDataArray.Length)
						{
							goto IL_0F;
						}
						complexDataArray[num2] = myData1 / myData2[num2];
						num2++;
						num = (short)570032129;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_0F:
					num = (short)1833828354;
					num3 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)1529085952;
			if (num == 0)
			{
			}
			return complexDataArray;
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x000C2504 File Offset: 0x000C0704
		public static ComplexDataArray operator *(ComplexDataArray myData1, int myData2)
		{
			short num;
			ComplexDataArray complexDataArray;
			for (;;)
			{
				num = (short)1935802368;
				num = (short)308019201;
				if (num != 0)
				{
				}
				complexDataArray = new ComplexDataArray(myData1.Length);
				int num2 = 0;
				num = (short)1888813056;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 1:
						num = (short)1002569731;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)951298507;
						short num4 = num;
						num = (short)441035211;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_33;
						}
						goto Block_1;
					}
					case 3:
						if (num2 >= complexDataArray.Length)
						{
							goto IL_33;
						}
						complexDataArray[num2] = myData1[num2] * (double)myData2;
						num2++;
						num = (short)1196818433;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_33:
					num = (short)1804468226;
					num3 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)155910144;
			if (num == 0)
			{
			}
			return complexDataArray;
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x000C2614 File Offset: 0x000C0814
		public static ComplexDataArray operator *(ComplexDataArray myData1, double myData2)
		{
			short num = (short)267321345;
			if (num != 0)
			{
			}
			ComplexDataArray complexDataArray;
			for (;;)
			{
				complexDataArray = new ComplexDataArray(myData1.Length);
				int num2 = 0;
				num = (short)1483997184;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					num = (short)1781465088;
					switch (num3)
					{
					case 0:
					case 1:
						num = (short)1427046403;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)718541945;
						short num4 = num;
						num = (short)367531129;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_22;
						}
						goto Block_2;
					}
					case 3:
						if (num2 >= complexDataArray.Length)
						{
							goto IL_22;
						}
						complexDataArray[num2] = myData1[num2] * myData2;
						num2++;
						num = (short)868679681;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_22:
					num = (short)57933826;
					num3 = (int)((IntPtr)num);
				}
			}
			Block_2:
			num = (short)971374592;
			if (num == 0)
			{
			}
			return complexDataArray;
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x000C2718 File Offset: 0x000C0918
		public static ComplexDataArray operator /(ComplexDataArray myData1, double myData2)
		{
			short num;
			ComplexDataArray complexDataArray;
			for (;;)
			{
				num = (short)1065222144;
				complexDataArray = new ComplexDataArray(myData1.Length);
				int num2 = 0;
				num = (short)539230208;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 1:
						num = (short)888668163;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)606666753;
						if (num == 0)
						{
						}
						num = (short)351703104;
						short num4 = num;
						num = (short)243634240;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0F;
						}
						goto Block_1;
					}
					case 3:
						if (num2 >= complexDataArray.Length)
						{
							goto IL_0F;
						}
						complexDataArray[num2] = myData1[num2] * (1.0 / myData2);
						num2++;
						num = (short)643497985;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_0F:
					num = (short)631504898;
					num3 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)6422528;
			if (num == 0)
			{
			}
			return complexDataArray;
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x000C2828 File Offset: 0x000C0A28
		public static ComplexDataArray operator /(double myData1, ComplexDataArray myData2)
		{
			short num;
			ComplexDataArray complexDataArray;
			for (;;)
			{
				num = (short)293273600;
				complexDataArray = new ComplexDataArray(myData2.Length);
				int num2 = 0;
				num = (short)1085800448;
				int num3 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 1:
						num = (short)51249155;
						num3 = (int)((IntPtr)num);
						continue;
					case 2:
					{
						num = (short)895737702;
						short num4 = num;
						num = (short)1886445414;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0F;
						}
						goto Block_1;
					}
					case 3:
						if (num2 >= complexDataArray.Length)
						{
							goto IL_0F;
						}
						complexDataArray[num2] = myData1 / myData2[num2];
						num2++;
						num = (short)152502273;
						num3 = (int)((IntPtr)num);
						continue;
					}
					break;
					IL_0F:
					num = (short)427294722;
					num3 = (int)((IntPtr)num);
				}
			}
			Block_1:
			num = (short)1459159040;
			if (num == 0)
			{
			}
			num = (short)1432289281;
			if (num == 0)
			{
			}
			return complexDataArray;
		}

		// Token: 0x170003B6 RID: 950
		public ComplexData this[int index]
		{
			get
			{
				short num = (short)195297280;
				num = (short)1582499304;
				short num2 = num;
				num = (short)236520936;
				switch (num2 == num)
				{
				default:
					num = (short)332660736;
					if (num == 0)
					{
					}
					num = (short)1439367169;
					if (num == 0)
					{
					}
					return this.complexData_0[index];
				}
			}
			set
			{
				short num = (short)916520960;
				num = (short)624088866;
				short num2 = num;
				num = (short)213178146;
				switch (num2 == num)
				{
				default:
					num = (short)1636171777;
					if (num == 0)
					{
					}
					num = (short)755826688;
					if (num == 0)
					{
					}
					this.complexData_0[index] = value;
					return;
				}
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x000C2A14 File Offset: 0x000C0C14
		public int Length
		{
			get
			{
				short num = (short)186056704;
				num = (short)1820489442;
				short num2 = num;
				num = (short)1158117090;
				switch (num2 == num)
				{
				default:
					num = (short)1981546497;
					if (num == 0)
					{
					}
					num = (short)164495360;
					if (num == 0)
					{
					}
					return this.size;
				}
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000C05 RID: 3077 RVA: 0x000C2A84 File Offset: 0x000C0C84
		public double[] Real
		{
			get
			{
				short num;
				double[] array;
				for (;;)
				{
					num = (short)1105264640;
					array = new double[this.size];
					int num2 = 0;
					num = (short)1820196864;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
						case 1:
							num = (short)975896579;
							num3 = (int)((IntPtr)num);
							continue;
						case 2:
						{
							num = (short)1657450256;
							short num4 = num;
							num = (short)551661328;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0F;
							}
							goto Block_1;
						}
						case 3:
							if (num2 >= this.size)
							{
								goto IL_0F;
							}
							num = (short)50921473;
							if (num == 0)
							{
							}
							array[num2] = this.complexData_0[num2].Re;
							num2++;
							num = (short)490733569;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_0F:
						num = (short)904462338;
						num3 = (int)((IntPtr)num);
					}
				}
				Block_1:
				num = (short)28901376;
				if (num == 0)
				{
				}
				return array;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x000C2B84 File Offset: 0x000C0D84
		public double[] Imag
		{
			get
			{
				short num;
				double[] array;
				for (;;)
				{
					num = (short)770113536;
					array = new double[this.size];
					int num2 = 0;
					num = (short)2086404096;
					int num3 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num3)
						{
						case 0:
						case 1:
							num = (short)795607043;
							num3 = (int)((IntPtr)num);
							continue;
						case 2:
						{
							num = (short)394117601;
							short num4 = num;
							num = (short)1332527585;
							switch ((num4 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0F;
							}
							goto Block_1;
						}
						case 3:
							if (num2 >= this.size)
							{
								goto IL_0F;
							}
							array[num2] = this.complexData_0[num2].Im;
							num2++;
							num = (short)2005860353;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
						IL_0F:
						num = (short)403243010;
						num3 = (int)((IntPtr)num);
					}
				}
				Block_1:
				num = (short)613482497;
				if (num == 0)
				{
				}
				num = (short)898629632;
				if (num == 0)
				{
				}
				return array;
			}
		}

		// Token: 0x0400047F RID: 1151
		private int size;

		// Token: 0x04000480 RID: 1152
		private ComplexData[] complexData_0;
	}
}
