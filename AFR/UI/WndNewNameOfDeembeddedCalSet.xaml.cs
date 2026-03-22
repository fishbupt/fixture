using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace AFR.UI
{
	// Token: 0x02000104 RID: 260
	[ComVisible(false)]
	public partial class WndNewNameOfDeembeddedCalSet : Window, IStyleConnector
	{
		// Token: 0x06001183 RID: 4483 RVA: 0x0012FF78 File Offset: 0x0012E178
		public WndNewNameOfDeembeddedCalSet(DeembedCalSetItem[] deembedCsets, PnaCalSet[] existingCsets)
		{
			this.InitializeComponent();
			this.OutputError(string.Empty);
			this.DeembedCalSets = deembedCsets;
			this.ExistingCalSets = existingCsets;
			for (int i = 0; i < deembedCsets.Length; i++)
			{
				DeembedCalSetItem deembedCalSetItem = deembedCsets[i].DeepClone();
				if (string.IsNullOrWhiteSpace(deembedCalSetItem.NewName))
				{
					deembedCalSetItem.NewName = deembedCalSetItem.Name + "_deembedded";
				}
				this.copyOfDeembedCalsets.Add(deembedCalSetItem);
			}
			this.datagridCalSets.ItemsSource = this.copyOfDeembedCalsets;
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x00130010 File Offset: 0x0012E210
		private void OutputError(string info)
		{
			short num = (short)110493697;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					num = (short)2023292929;
					if (num == 0)
					{
					}
					num = (short)1633416832;
					short num3 = num;
					num = (short)1216018048;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					goto Block_3;
				}
				case 2:
					goto IL_DC;
				case 3:
					if (string.IsNullOrWhiteSpace(info))
					{
						num = (short)1358168066;
						num2 = (int)((IntPtr)num);
						continue;
					}
					goto IL_E9;
				}
				if (!base.IsInitialized)
				{
					num = (short)455737344;
					num2 = (int)((IntPtr)num);
				}
				else
				{
					num = (short)286720003;
					num2 = (int)((IntPtr)num);
				}
			}
			Block_3:
			num = (short)552337408;
			num = (short)4325376;
			if (num == 0)
			{
			}
			return;
			IL_DC:
			this.textblockError.Visibility = Visibility.Collapsed;
			return;
			IL_E9:
			this.textblockError.Visibility = base.Visibility;
			this.textblockError.Text = info;
		}

		// Token: 0x06001185 RID: 4485 RVA: 0x00130124 File Offset: 0x0012E324
		private bool CheckNaming()
		{
			short num;
			for (;;)
			{
				num = (short)95420416;
				switch (num)
				{
				default:
				{
					num = (short)382307540;
					short num2 = num;
					num = (short)120163540;
					switch ((num2 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					case 1:
						goto IL_56;
					}
					goto Block_0;
				}
				}
			}
			Block_0:
			num = (short)1427505152;
			IL_56:
			num = (short)1635057665;
			if (num == 0)
			{
			}
			num = (short)1152778240;
			if (num == 0)
			{
			}
			using (List<DeembedCalSetItem>.Enumerator enumerator = this.copyOfDeembedCalsets.GetEnumerator())
			{
				num = (short)933167124;
				int num3 = (int)((IntPtr)num);
				bool result;
				for (;;)
				{
					DeembedCalSetItem deembedCalSetItem;
					switch (num3)
					{
					case 0:
						num = (short)1189675021;
						num3 = (int)((IntPtr)num);
						continue;
					case 1:
						goto IL_553;
					case 2:
					{
						int num4;
						PnaCalSet[] existingCalSets;
						if (num4 >= existingCalSets.Length)
						{
							num = (short)254345227;
							num3 = (int)((IntPtr)num);
							continue;
						}
						PnaCalSet pnaCalSet = existingCalSets[num4];
						num = (short)1391263763;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						num = (short)2078474255;
						num3 = (int)((IntPtr)num);
						continue;
					case 4:
						goto IL_555;
					case 5:
						goto IL_557;
					case 6:
						this.OutputError(string.Format("\"{0}\" already exist, please input another name for de-embedding Cal Set \"{1}\"", deembedCalSetItem.NewName, deembedCalSetItem.Name));
						result = false;
						num = (short)618987525;
						num3 = (int)((IntPtr)num);
						continue;
					case 7:
					case 10:
						num = (short)1965752322;
						num3 = (int)((IntPtr)num);
						continue;
					case 8:
						goto IL_559;
					case 9:
						this.OutputError(string.Format("Please input a new name for de-embedding Cal Set \"{0}\"", deembedCalSetItem.Name));
						result = false;
						num = (short)214630401;
						num3 = (int)((IntPtr)num);
						continue;
					case 11:
						num = (short)1020133394;
						num3 = (int)((IntPtr)num);
						continue;
					case 12:
						this.OutputError(string.Format("The new name for de-embedding Cal Set \"{0}\" is duplicated with itself.", deembedCalSetItem.Name));
						result = false;
						num = (short)449445892;
						num3 = (int)((IntPtr)num);
						continue;
					case 13:
						goto IL_55B;
					case 14:
						goto IL_2E3;
					case 15:
						if (PnaCom.IsGlobalDeltaMatchCalSet(deembedCalSetItem.NewName))
						{
							num = (short)1894055950;
							num3 = (int)((IntPtr)num);
							continue;
						}
						break;
					case 16:
						if (!enumerator.MoveNext())
						{
							num = (short)680919040;
							num3 = (int)((IntPtr)num);
							continue;
						}
						deembedCalSetItem = enumerator.Current;
						num = (short)514588694;
						num3 = (int)((IntPtr)num);
						continue;
					case 17:
					{
						if (string.Compare(deembedCalSetItem.Name, deembedCalSetItem.NewName, true) == 0)
						{
							num = (short)379912204;
							num3 = (int)((IntPtr)num);
							continue;
						}
						List<DeembedCalSetItem>.Enumerator enumerator2 = this.copyOfDeembedCalsets.GetEnumerator();
						num = (short)1626406933;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 18:
						if (!PnaCom.IsChannelCalRegiter(deembedCalSetItem.NewName))
						{
							num = (short)885850115;
							num3 = (int)((IntPtr)num);
							continue;
						}
						goto IL_2E3;
					case 19:
					{
						PnaCalSet pnaCalSet;
						if (string.Compare(deembedCalSetItem.NewName, pnaCalSet.Name, true) == 0)
						{
							num = (short)558432262;
							num3 = (int)((IntPtr)num);
							continue;
						}
						int num4;
						num4++;
						num = (short)231407626;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 21:
					{
						try
						{
							num = (short)1442709510;
							num3 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num3)
								{
								case 0:
									goto IL_228;
								case 1:
								{
									DeembedCalSetItem deembedCalSetItem2;
									if (string.Compare(deembedCalSetItem.NewName, deembedCalSetItem2.NewName, true) == 0)
									{
										num = (short)752156677;
										num3 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 2:
									num = (short)313065479;
									num3 = (int)((IntPtr)num);
									continue;
								case 3:
								{
									DeembedCalSetItem deembedCalSetItem2;
									if (!(deembedCalSetItem.Name == deembedCalSetItem2.Name))
									{
										num = (short)2124742664;
										num3 = (int)((IntPtr)num);
										continue;
									}
									break;
								}
								case 4:
								{
									List<DeembedCalSetItem>.Enumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = (short)896532482;
										num3 = (int)((IntPtr)num);
										continue;
									}
									DeembedCalSetItem deembedCalSetItem2 = enumerator2.Current;
									num = (short)1981284355;
									num3 = (int)((IntPtr)num);
									continue;
								}
								case 5:
								{
									DeembedCalSetItem deembedCalSetItem2;
									this.OutputError(string.Format("The new names for de-embedding Cal Set \"{0}\" and \"{1}\" are duplicated.", deembedCalSetItem.Name, deembedCalSetItem2.NewName));
									result = false;
									num = (short)1428553728;
									num3 = (int)((IntPtr)num);
									continue;
								}
								case 7:
									goto IL_22D;
								case 8:
									num = (short)597164033;
									num3 = (int)((IntPtr)num);
									continue;
								}
								num = (short)1046151172;
								num3 = (int)((IntPtr)num);
							}
							IL_228:
							return result;
							IL_22D:;
						}
						finally
						{
							List<DeembedCalSetItem>.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						PnaCalSet[] existingCalSets = this.ExistingCalSets;
						int num4 = 0;
						num = (short)1946681351;
						num3 = (int)((IntPtr)num);
						continue;
					}
					case 22:
						if (string.IsNullOrWhiteSpace(deembedCalSetItem.NewName))
						{
							num = (short)1813905417;
							num3 = (int)((IntPtr)num);
							continue;
						}
						num = (short)1765474321;
						num3 = (int)((IntPtr)num);
						continue;
					}
					num = (short)1110835216;
					num3 = (int)((IntPtr)num);
					continue;
					IL_2E3:
					this.OutputError(string.Format("\"{0}\" is a reserved name, please input another name for de-embedding Cal Set \"{1}\"", deembedCalSetItem.NewName, deembedCalSetItem.Name));
					result = false;
					num = (short)1715273736;
					num3 = (int)((IntPtr)num);
				}
				IL_553:
				IL_555:
				IL_557:
				IL_559:
				return result;
				IL_55B:;
			}
			return true;
		}

		// Token: 0x06001186 RID: 4486 RVA: 0x001306D4 File Offset: 0x0012E8D4
		private void Button_KeyPad_Click(object sender, RoutedEventArgs e)
		{
			for (;;)
			{
				DeembedCalSetItem deembedCalSetItem = this.datagridCalSets.SelectedItem as DeembedCalSetItem;
				short num = (short)1627455490;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					bool? flag;
					switch (num2)
					{
					case 0:
						return;
					case 1:
					{
						num = (short)2146304000;
						num = (short)511453521;
						short num3 = num;
						num = (short)623913297;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_06;
						default:
						{
							num = (short)1773338624;
							if (num == 0)
							{
							}
							WndKeyPad wndKeyPad;
							deembedCalSetItem.NewName = wndKeyPad.theText;
							num = (short)1374289923;
							num2 = (int)((IntPtr)num);
							continue;
						}
						}
						break;
					}
					case 2:
					{
						if (deembedCalSetItem == null)
						{
							num = (short)1144651776;
							num2 = (int)((IntPtr)num);
							continue;
						}
						WndKeyPad wndKeyPad = new WndKeyPad(deembedCalSetItem.NewName);
						wndKeyPad.Owner = this;
						wndKeyPad.WindowStartupLocation = WindowStartupLocation.CenterOwner;
						flag = wndKeyPad.ShowDialog();
						num = (short)1918238724;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 3:
						return;
					case 4:
						goto IL_06;
					}
					break;
					IL_06:
					num = (short)1337131009;
					if (num == 0)
					{
					}
					if (!flag.GetValueOrDefault())
					{
						return;
					}
					num = (short)1985478657;
					num2 = (int)((IntPtr)num);
				}
			}
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x00130810 File Offset: 0x0012EA10
		private void Button_OK_Click(object sender, RoutedEventArgs e)
		{
			short num = (short)2091843584;
			switch (num)
			{
			default:
			{
				num = (short)1163788294;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
					{
						DeembedCalSetItem deembedCalSetItem;
						if (deembedCalSetItem != null)
						{
							num = (short)1819344899;
							num2 = (int)((IntPtr)num);
							continue;
						}
						goto IL_F8;
					}
					case 1:
						goto IL_1B3;
					case 2:
						goto IL_D0;
					case 3:
					{
						DeembedCalSetItem deembedCalSetItem;
						CS$<>8__locals1.deembedCalSetItem_0.NewName = deembedCalSetItem.NewName;
						num = (short)1097400327;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 4:
						goto IL_1BD;
					case 5:
						break;
					case 6:
						goto IL_110;
					case 7:
						goto IL_F8;
					case 8:
					{
						DeembedCalSetItem[] deembedCalSets;
						if (num3 >= deembedCalSets.Length)
						{
							num = (short)1909981188;
							num2 = (int)((IntPtr)num);
							continue;
						}
						DeembedCalSetItem deembedCalSetItem_0 = deembedCalSets[num3];
						DeembedCalSetItem deembedCalSetItem = this.copyOfDeembedCalsets.Find(delegate(DeembedCalSetItem deembedCalSetItem_1)
						{
							short num5 = (short)809788443;
							short num6 = num5;
							num5 = (short)1998611483;
							switch (num6 == num5)
							{
							default:
								num5 = (short)45875201;
								if (num5 == 0)
								{
								}
								num5 = (short)819593216;
								num5 = (short)71958528;
								if (num5 == 0)
								{
								}
								return deembedCalSetItem_1.Name == deembedCalSetItem_0.Name;
							}
						});
						num = (short)1574512503;
						short num4 = num;
						num = (short)282142583;
						switch ((num4 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_D0;
						default:
							num = (short)1852047360;
							if (num == 0)
							{
							}
							num = (short)1246625792;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					default:
						goto IL_110;
					}
					IL_E1:
					num = (short)1838153736;
					num2 = (int)((IntPtr)num);
					continue;
					IL_D0:
					num = (short)1156972545;
					if (num == 0)
					{
						goto IL_E1;
					}
					goto IL_E1;
					IL_F8:
					num3++;
					num = (short)1836449797;
					num2 = (int)((IntPtr)num);
					continue;
					IL_110:
					if (!this.CheckNaming())
					{
						num = (short)1490157569;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						DeembedCalSetItem[] deembedCalSets = this.DeembedCalSets;
						num3 = 0;
						num = (short)1561198594;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_1B3:
				num = (short)870580224;
				return;
				IL_1BD:
				base.DialogResult = new bool?(true);
				base.Close();
				return;
			}
			}
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x00130B80 File Offset: 0x0012ED80
		[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
		[DebuggerNonUserCode]
		[EditorBrowsable(EditorBrowsableState.Never)]
		void IStyleConnector.Connect(int connectionId, object target)
		{
			short num = (short)151977984;
			num = (short)1062076417;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				num = (short)1426959642;
				short num3 = num;
				num = (short)368946458;
				switch ((num3 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_46;
				default:
					goto IL_46;
				}
				IL_1C:
				((Button)target).Click += this.Button_KeyPad_Click;
				num = (short)299696128;
				num2 = (int)((IntPtr)num);
				continue;
				IL_46:
				num = (short)285409280;
				if (num == 0)
				{
				}
				switch (num2)
				{
				case 0:
					return;
				default:
					if (connectionId != 2)
					{
						return;
					}
					num = (short)1700134914;
					num2 = (int)((IntPtr)num);
					break;
				case 2:
					num = (short)2053373953;
					if (num != 0)
					{
						goto IL_1C;
					}
					goto IL_1C;
				}
			}
		}

		// Token: 0x04000886 RID: 2182
		private List<DeembedCalSetItem> copyOfDeembedCalsets = new List<DeembedCalSetItem>();

		// Token: 0x04000887 RID: 2183
		private readonly DeembedCalSetItem[] DeembedCalSets;

		// Token: 0x04000888 RID: 2184
		private readonly PnaCalSet[] ExistingCalSets;
	}
}
