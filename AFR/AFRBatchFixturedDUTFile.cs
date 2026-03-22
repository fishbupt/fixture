using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;

namespace AFR
{
	// Token: 0x0200003C RID: 60
	public class AFRBatchFixturedDUTFile : INotifyPropertyChanged
	{
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00050EFC File Offset: 0x0004F0FC
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00050F6C File Offset: 0x0004F16C
		public int FileID
		{
			[CompilerGenerated]
			get
			{
				short num = (short)1269497856;
				num = (short)1403125761;
				if (num == 0)
				{
				}
				num = (short)247710157;
				short num2 = num;
				num = (short)76661197;
				switch (num2 == num)
				{
				default:
					num = (short)666435584;
					if (num == 0)
					{
					}
					return this.int_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)271974400;
				num = (short)133024357;
				short num2 = num;
				num = (short)170904165;
				switch (num2 == num)
				{
				default:
					num = (short)1802108929;
					if (num == 0)
					{
					}
					num = (short)1438580736;
					if (num == 0)
					{
					}
					this.int_0 = value;
					return;
				}
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00050FDC File Offset: 0x0004F1DC
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x0005104C File Offset: 0x0004F24C
		public string FilePath
		{
			[CompilerGenerated]
			get
			{
				short num = (short)946536448;
				num = (short)1551106049;
				if (num == 0)
				{
				}
				num = (short)1632316673;
				short num2 = num;
				num = (short)1747266817;
				switch (num2 == num)
				{
				default:
					num = (short)279969792;
					if (num == 0)
					{
					}
					return this.string_0;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)655556608;
				num = (short)1129024540;
				short num2 = num;
				num = (short)1676839964;
				switch (num2 == num)
				{
				default:
					num = (short)1372651521;
					if (num == 0)
					{
					}
					num = (short)527171584;
					if (num == 0)
					{
					}
					this.string_0 = value;
					return;
				}
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x000510BC File Offset: 0x0004F2BC
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x0005112C File Offset: 0x0004F32C
		public int AssociatedFileID
		{
			[CompilerGenerated]
			get
			{
				short num = (short)472383488;
				num = (short)1861424100;
				short num2 = num;
				num = (short)1799295972;
				switch (num2 == num)
				{
				default:
					num = (short)1239416833;
					if (num == 0)
					{
					}
					num = (short)550305792;
					if (num == 0)
					{
					}
					return this.int_1;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)1679491072;
				num = (short)2014616644;
				short num2 = num;
				num = (short)1542888516;
				switch (num2 == num)
				{
				default:
					num = (short)798621697;
					if (num == 0)
					{
					}
					num = (short)1828192256;
					if (num == 0)
					{
					}
					this.int_1 = value;
					return;
				}
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x0005119C File Offset: 0x0004F39C
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x0005120C File Offset: 0x0004F40C
		public bool IsApplied
		{
			get
			{
				short num = (short)961478656;
				num = (short)1524011292;
				short num2 = num;
				num = (short)487231772;
				switch (num2 == num)
				{
				default:
					num = (short)1050411008;
					if (num == 0)
					{
					}
					num = (short)1526923265;
					if (num == 0)
					{
					}
					return this.bool_0;
				}
			}
			set
			{
				for (;;)
				{
					IL_00:
					short num = (short)773980161;
					if (num == 0)
					{
					}
					num = (short)2126708737;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						num = (short)368050176;
						switch (num2)
						{
						case 0:
							return;
						case 1:
						{
							num = (short)1345386973;
							short num3 = num;
							num = (short)2088040925;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00;
							default:
								num = (short)1598947328;
								if (num == 0)
								{
								}
								break;
							}
							break;
						}
						case 2:
							this.bool_0 = value;
							this.method_0("IsApplied");
							num = (short)1345716224;
							num2 = (int)((IntPtr)num);
							continue;
						}
						if (this.bool_0 == value)
						{
							return;
						}
						num = (short)909115394;
						num2 = (int)((IntPtr)num);
					}
				}
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060004EA RID: 1258 RVA: 0x000512E0 File Offset: 0x0004F4E0
		// (remove) Token: 0x060004EB RID: 1259 RVA: 0x000513C8 File Offset: 0x0004F5C8
		public event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				short num = (short)1591476225;
				if (num != 0)
				{
				}
				for (;;)
				{
					PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					num = (short)957284353;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						num = (short)72089600;
						PropertyChangedEventHandler propertyChangedEventHandler2;
						switch (num2)
						{
						case 0:
						{
							num = (short)1176648795;
							short num3 = num;
							num = (short)1707621467;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							goto Block_3;
						}
						case 1:
							goto IL_30;
						case 2:
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num = (short)818937856;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_30;
						}
						break;
						IL_30:
						propertyChangedEventHandler2 = propertyChangedEventHandler;
						PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
						propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
						num = (short)1166278658;
						num2 = (int)((IntPtr)num);
					}
				}
				Block_3:
				num = (short)1420754944;
				if (num == 0)
				{
				}
			}
			[CompilerGenerated]
			remove
			{
				short num = (short)1624768513;
				if (num != 0)
				{
				}
				for (;;)
				{
					PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					num = (short)2074804225;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						num = (short)792985600;
						PropertyChangedEventHandler propertyChangedEventHandler2;
						switch (num2)
						{
						case 0:
						{
							num = (short)163980625;
							short num3 = num;
							num = (short)829695313;
							switch ((num3 == num) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							goto Block_3;
						}
						case 1:
							goto IL_30;
						case 2:
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num = (short)649920512;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_30;
						}
						break;
						IL_30:
						propertyChangedEventHandler2 = propertyChangedEventHandler;
						PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
						propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
						num = (short)1165819906;
						num2 = (int)((IntPtr)num);
					}
				}
				Block_3:
				num = (short)690683904;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x000514B0 File Offset: 0x0004F6B0
		private void method_0(string string_1)
		{
			for (;;)
			{
				IL_00:
				short num = (short)1056833537;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
					{
						num = (short)1535099993;
						short num3 = num;
						num = (short)1180157017;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00;
						default:
							num = (short)1231159296;
							if (num == 0)
							{
							}
							break;
						}
						break;
					}
					case 2:
						this.propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(string_1));
						num = (short)1741422592;
						num2 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1400373248;
					num = (short)641400833;
					if (num == 0)
					{
					}
					if (this.propertyChangedEventHandler_0 == null)
					{
						return;
					}
					num = (short)1840578562;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x04000182 RID: 386
		[CompilerGenerated]
		private int int_0;

		// Token: 0x04000183 RID: 387
		[CompilerGenerated]
		private string string_0;

		// Token: 0x04000184 RID: 388
		[CompilerGenerated]
		private int int_1;

		// Token: 0x04000185 RID: 389
		private bool bool_0;

		// Token: 0x04000186 RID: 390
		[CompilerGenerated]
		private PropertyChangedEventHandler propertyChangedEventHandler_0;
	}
}
