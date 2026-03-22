using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x020000FB RID: 251
	[ComVisible(false)]
	public partial class WndConnectPNA : Window, INotifyPropertyChanged
	{
		// Token: 0x060010FC RID: 4348 RVA: 0x00002998 File Offset: 0x00000B98
		public WndConnectPNA()
		{
			base.DataContext = this;
			this.InitializeComponent();
		}

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x060010FD RID: 4349 RVA: 0x00120E8C File Offset: 0x0011F08C
		// (remove) Token: 0x060010FE RID: 4350 RVA: 0x00120F70 File Offset: 0x0011F170
		public event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				for (;;)
				{
					PropertyChangedEventHandler propertyChangedEventHandler = this.PropertyChanged;
					short num = (short)1585905666;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						PropertyChangedEventHandler propertyChangedEventHandler2;
						switch (num2)
						{
						case 0:
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num = (short)106954753;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_06;
						case 1:
							return;
						case 2:
							goto IL_06;
						}
						break;
						IL_06:
						propertyChangedEventHandler2 = propertyChangedEventHandler;
						PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
						propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, value2, propertyChangedEventHandler2);
						num = (short)1302021500;
						short num3 = num;
						num = (short)1880311164;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							num = (short)1346109440;
							num = (short)857014273;
							if (num == 0)
							{
							}
							num = (short)1612185600;
							if (num == 0)
							{
							}
							num = (short)419561472;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				for (;;)
				{
					PropertyChangedEventHandler propertyChangedEventHandler = this.PropertyChanged;
					short num = (short)1988755458;
					int num2 = (int)((IntPtr)num);
					for (;;)
					{
						PropertyChangedEventHandler propertyChangedEventHandler2;
						switch (num2)
						{
						case 0:
							num = (short)1593311233;
							if (num == 0)
							{
							}
							if (propertyChangedEventHandler == propertyChangedEventHandler2)
							{
								num = (short)981467137;
								num2 = (int)((IntPtr)num);
								continue;
							}
							goto IL_06;
						case 1:
							return;
						case 2:
							goto IL_06;
						}
						break;
						IL_06:
						propertyChangedEventHandler2 = propertyChangedEventHandler;
						PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
						propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, value2, propertyChangedEventHandler2);
						num = (short)717595390;
						short num3 = num;
						num = (short)1931977470;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							num = (short)2068774912;
							num = (short)606928896;
							if (num == 0)
							{
							}
							num = (short)636485632;
							num2 = (int)((IntPtr)num);
							break;
						}
					}
				}
			}
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x00121054 File Offset: 0x0011F254
		protected void NotifyPropertyChanged(string info)
		{
			short num = (short)2025062402;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)1998876576;
					short num3 = num;
					num = (short)1654484896;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						num = (short)1785004033;
						if (num == 0)
						{
						}
						num = (short)1455751168;
						num = (short)1532559360;
						if (num == 0)
						{
						}
						this.PropertyChanged(this, new PropertyChangedEventArgs(info));
						num = (short)888537089;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				case 1:
					return;
				}
				if (this.PropertyChanged == null)
				{
					break;
				}
				num = (short)903348224;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x0012112C File Offset: 0x0011F32C
		// (set) Token: 0x06001101 RID: 4353 RVA: 0x001211A4 File Offset: 0x0011F3A4
		public string HostName
		{
			get
			{
				short num = (short)1249087673;
				short num2 = num;
				num = (short)1520537785;
				switch (num2 == num)
				{
				default:
					num = (short)1354235904;
					num = (short)1541144577;
					if (num == 0)
					{
					}
					num = (short)1601110016;
					if (num == 0)
					{
					}
					return UserSettings.Instance.Misc.PnaHostName;
				}
			}
			set
			{
				short num = (short)1430507751;
				short num2 = num;
				num = (short)1179111655;
				switch (num2 == num)
				{
				default:
				{
					num = (short)699727872;
					num = (short)1668284417;
					if (num == 0)
					{
					}
					num = (short)1827340288;
					if (num == 0)
					{
					}
					UserSettings instance = UserSettings.Instance;
					instance.Misc.PnaHostName = value;
					instance.Flush();
					this.NotifyPropertyChanged("HostName");
					return;
				}
				}
			}
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x00121230 File Offset: 0x0011F430
		private void Button_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)875922509;
			short num2 = num;
			num = (short)2010285133;
			switch (num2 == num)
			{
			default:
				num = (short)45023232;
				num = (short)1806041089;
				if (num == 0)
				{
				}
				num = (short)865599488;
				if (num == 0)
				{
				}
				base.DialogResult = new bool?(true);
				base.Close();
				return;
			}
		}
	}
}
