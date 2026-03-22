using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace AFR.UI
{
	// Token: 0x020000F1 RID: 241
	[ComVisible(false)]
	public class DeembedChannel : INotifyPropertyChanged
	{
		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06001072 RID: 4210 RVA: 0x001163A0 File Offset: 0x001145A0
		// (remove) Token: 0x06001073 RID: 4211 RVA: 0x0011647C File Offset: 0x0011467C
		public event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				short num = (short)2112684033;
				if (num == 0)
				{
				}
				num = (short)1399688855;
				short num2 = num;
				num = (short)2063175319;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)659750912;
					if (num != 0)
					{
					}
					for (;;)
					{
						PropertyChangedEventHandler propertyChangedEventHandler = this.PropertyChanged;
						num = (short)1824391168;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							switch (num3)
							{
							case 0:
								goto IL_75;
							case 1:
								return;
							case 2:
								if (propertyChangedEventHandler == propertyChangedEventHandler2)
								{
									num = (short)369164288;
									num = (short)1919352833;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_75;
							}
							break;
							IL_75:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, value2, propertyChangedEventHandler2);
							num = (short)1131151362;
							num3 = (int)((IntPtr)num);
						}
					}
					break;
				}
			}
			[CompilerGenerated]
			remove
			{
				short num = (short)1314503194;
				short num2 = num;
				num = (short)475052570;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					num = (short)2105344000;
					if (num != 0)
					{
					}
					for (;;)
					{
						PropertyChangedEventHandler propertyChangedEventHandler = this.PropertyChanged;
						num = (short)1665859585;
						if (num != 0)
						{
						}
						num = (short)781254656;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							switch (num3)
							{
							case 0:
								goto IL_77;
							case 1:
								return;
							case 2:
								if (propertyChangedEventHandler == propertyChangedEventHandler2)
								{
									num = (short)401932288;
									num = (short)1622540289;
									num3 = (int)((IntPtr)num);
									continue;
								}
								goto IL_77;
							}
							break;
							IL_77:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, value2, propertyChangedEventHandler2);
							num = (short)1832910850;
							num3 = (int)((IntPtr)num);
						}
					}
					break;
				}
			}
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x00116560 File Offset: 0x00114760
		protected void NotifyPropertyChanged(string info)
		{
			short num = (short)2130132762;
			short num2 = num;
			num = (short)518864666;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			case 1:
				break;
			default:
				num = (short)1480065024;
				break;
			}
			num = (short)248905729;
			if (num == 0)
			{
			}
			num = (short)261816320;
			if (num == 0)
			{
			}
			num = (short)1416888320;
			int num3 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num3)
				{
				case 1:
					return;
				case 2:
					this.PropertyChanged(this, new PropertyChangedEventArgs(info));
					num = (short)907542529;
					num3 = (int)((IntPtr)num);
					continue;
				}
				if (this.PropertyChanged == null)
				{
					break;
				}
				num = (short)1399521282;
				num3 = (int)((IntPtr)num);
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x00116630 File Offset: 0x00114830
		// (set) Token: 0x06001076 RID: 4214 RVA: 0x001166A0 File Offset: 0x001148A0
		public bool Selected
		{
			get
			{
				short num = (short)383898092;
				short num2 = num;
				num = (short)835178988;
				switch (num2 == num)
				{
				default:
					num = (short)312344577;
					if (num == 0)
					{
					}
					num = (short)1811349504;
					num = (short)593756160;
					if (num == 0)
					{
					}
					return this._selected;
				}
			}
			set
			{
				short num = (short)370277575;
				short num2 = num;
				num = (short)1178270919;
				switch (num2 == num)
				{
				default:
					num = (short)2068905985;
					if (num == 0)
					{
					}
					num = (short)582221824;
					num = (short)458424320;
					if (num == 0)
					{
					}
					this._selected = value;
					this.NotifyPropertyChanged("Selected");
					return;
				}
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x0011671C File Offset: 0x0011491C
		// (set) Token: 0x06001078 RID: 4216 RVA: 0x0011678C File Offset: 0x0011498C
		public int ChanNum
		{
			get
			{
				short num = (short)1723668392;
				short num2 = num;
				num = (short)598939560;
				switch (num2 == num)
				{
				default:
					num = (short)427687936;
					if (num == 0)
					{
					}
					num = (short)346357760;
					num = (short)1552547841;
					if (num == 0)
					{
					}
					return this._chanNum;
				}
			}
			set
			{
				short num = (short)175644249;
				short num2 = num;
				num = (short)2048466521;
				switch (num2 == num)
				{
				default:
					num = (short)457965568;
					if (num == 0)
					{
					}
					num = (short)1916534784;
					num = (short)330170369;
					if (num == 0)
					{
					}
					this._chanNum = value;
					this.NotifyPropertyChanged("ChanNum");
					return;
				}
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001079 RID: 4217 RVA: 0x00116808 File Offset: 0x00114A08
		// (set) Token: 0x0600107A RID: 4218 RVA: 0x00116878 File Offset: 0x00114A78
		public string MeasurementClass
		{
			get
			{
				short num = (short)406650881;
				if (num == 0)
				{
				}
				num = (short)819746566;
				short num2 = num;
				num = (short)1027036934;
				switch (num2 == num)
				{
				default:
					num = (short)1657864192;
					num = (short)346685440;
					if (num == 0)
					{
					}
					return this._measurementClass;
				}
			}
			set
			{
				short num = (short)852795750;
				short num2 = num;
				num = (short)1782358374;
				switch (num2 == num)
				{
				default:
					num = (short)78446592;
					if (num == 0)
					{
					}
					num = (short)1220935680;
					num = (short)1669005313;
					if (num == 0)
					{
					}
					this._measurementClass = value;
					this.NotifyPropertyChanged("MeasurementClass");
					return;
				}
			}
		}

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x001168F4 File Offset: 0x00114AF4
		// (set) Token: 0x0600107C RID: 4220 RVA: 0x00116964 File Offset: 0x00114B64
		public bool IsFixturingOnWhenStarts
		{
			[CompilerGenerated]
			get
			{
				short num = (short)671755776;
				short num2 = num;
				num = (short)946810368;
				switch (num2 == num)
				{
				default:
					num = (short)660144128;
					if (num == 0)
					{
					}
					num = (short)935198720;
					num = (short)887029761;
					if (num == 0)
					{
					}
					return this.<IsFixturingOnWhenStarts>k__BackingField;
				}
			}
			[CompilerGenerated]
			set
			{
				short num = (short)179251325;
				short num2 = num;
				num = (short)1987848317;
				switch (num2 == num)
				{
				default:
					num = (short)355729408;
					if (num == 0)
					{
					}
					num = (short)1804206080;
					num = (short)1467351041;
					if (num == 0)
					{
					}
					this.<IsFixturingOnWhenStarts>k__BackingField = value;
					return;
				}
			}
		}

		// Token: 0x040007D2 RID: 2002
		private bool _selected;

		// Token: 0x040007D3 RID: 2003
		private int _chanNum;

		// Token: 0x040007D4 RID: 2004
		private string _measurementClass = string.Empty;
	}
}
