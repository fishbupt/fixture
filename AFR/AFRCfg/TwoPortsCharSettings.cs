using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading;
using AFR;

namespace AFRCfg
{
	// Token: 0x0200001D RID: 29
	public class TwoPortsCharSettings : INotifyPropertyChanged
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060001A3 RID: 419 RVA: 0x0002C84C File Offset: 0x0002AA4C
		// (remove) Token: 0x060001A4 RID: 420 RVA: 0x0002C930 File Offset: 0x0002AB30
		public event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				for (;;)
				{
					PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					short num = (short)794755072;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_20;
						case 1:
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num = (short)662700034;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_20;
						}
						case 2:
							return;
						}
						break;
						IL_20:
						num = (short)992142114;
						short num3 = num;
						num = (short)1022944034;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)217841664;
							if (num == 0)
							{
							}
							num = (short)2014380032;
							PropertyChangedEventHandler propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
							break;
						}
						}
						num = (short)721944577;
						if (num == 0)
						{
						}
						num = (short)1380319233;
						num2 = (int)((IntPtr)num);
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				for (;;)
				{
					PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					short num = (short)406192128;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_20;
						case 1:
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num = (short)1845493762;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_20;
						}
						case 2:
							return;
						}
						break;
						IL_20:
						num = (short)315686913;
						if (num == 0)
						{
						}
						num = (short)355807899;
						short num3 = num;
						num = (short)204616347;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							num = (short)1499594752;
							num = (short)1945436160;
							if (num == 0)
							{
							}
							PropertyChangedEventHandler propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
							break;
						}
						}
						num = (short)888733697;
						num2 = (int)((IntPtr)num);
					}
				}
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0002CA14 File Offset: 0x0002AC14
		protected void NotifyPropertyChanged(string info)
		{
			short num = (short)181403648;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num = (short)483459073;
					if (num == 0)
					{
					}
					break;
				case 1:
					IL_16:
					this.propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(info));
					num = (short)1653014530;
					num2 = (int)((IntPtr)num);
					continue;
				case 2:
					return;
				}
				if (this.propertyChangedEventHandler_0 == null)
				{
					break;
				}
				num = (short)859369662;
				short num3 = num;
				num = (short)129036478;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_16;
				default:
					num = (short)413597696;
					num = (short)436338688;
					if (num == 0)
					{
					}
					num = (short)1470234625;
					num2 = (int)((IntPtr)num);
					break;
				}
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0002CAE8 File Offset: 0x0002ACE8
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x0002CB58 File Offset: 0x0002AD58
		public GatingAlgorithm GateAlgorithm
		{
			get
			{
				short num = (short)1793936369;
				short num2 = num;
				num = (short)924732401;
				switch (num2 == num)
				{
				default:
					num = (short)1950613504;
					break;
				case true:
					break;
				}
				num = (short)119078913;
				if (num == 0)
				{
				}
				num = (short)1472200704;
				if (num == 0)
				{
				}
				return this.gatingAlgorithm_0;
			}
			set
			{
				short num = (short)812414921;
				short num2 = num;
				num = (short)367687625;
				switch (num2 == num)
				{
				default:
					num = (short)256311296;
					break;
				case true:
					break;
				}
				num = (short)1341456385;
				if (num == 0)
				{
				}
				num = (short)973209600;
				if (num == 0)
				{
				}
				this.gatingAlgorithm_0 = value;
				this.NotifyPropertyChanged("GateAlgorithm");
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x0002CBD4 File Offset: 0x0002ADD4
		public string Validate()
		{
			short num = (short)1598539728;
			short num2 = num;
			num = (short)987940816;
			switch (num2 == num)
			{
			default:
				num = (short)55836672;
				break;
			case true:
				break;
			}
			num = (short)1959657473;
			if (num == 0)
			{
			}
			num = (short)1774714880;
			if (num == 0)
			{
			}
			return string.Empty;
		}

		// Token: 0x04000081 RID: 129
		[CompilerGenerated]
		private PropertyChangedEventHandler propertyChangedEventHandler_0;

		// Token: 0x04000082 RID: 130
		private GatingAlgorithm gatingAlgorithm_0 = GatingAlgorithm.const_1;
	}
}
