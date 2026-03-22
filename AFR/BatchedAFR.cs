using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Xml.Linq;

namespace AFR
{
	// Token: 0x0200006B RID: 107
	[ComVisible(false)]
	public class BatchedAFR : INotifyPropertyChanged
	{
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060008DC RID: 2268 RVA: 0x0008D66C File Offset: 0x0008B86C
		// (remove) Token: 0x060008DD RID: 2269 RVA: 0x0008D750 File Offset: 0x0008B950
		public event PropertyChangedEventHandler PropertyChanged
		{
			[CompilerGenerated]
			add
			{
				for (;;)
				{
					short num = (short)1754136576;
					PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					for (;;)
					{
						IL_B2:
						num = (short)1324351488;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							switch (num2)
							{
							case 0:
								goto IL_70;
							case 1:
								return;
							case 2:
							{
								num = (short)980287489;
								if (num == 0)
								{
								}
								if (propertyChangedEventHandler != propertyChangedEventHandler2)
								{
									goto IL_70;
								}
								num = (short)1528924222;
								short num3 = num;
								num = (short)952141886;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_B2;
								default:
									num = (short)396034048;
									if (num == 0)
									{
									}
									num = (short)1477312513;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							}
							goto Block_2;
							IL_70:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Combine(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
							num = (short)483131394;
							num2 = (int)((IntPtr)num);
						}
					}
					Block_2:;
				}
			}
			[CompilerGenerated]
			remove
			{
				short num;
				for (;;)
				{
					num = (short)1839267840;
					PropertyChangedEventHandler propertyChangedEventHandler = this.propertyChangedEventHandler_0;
					for (;;)
					{
						IL_A1:
						num = (short)1628438528;
						int num2 = (int)((IntPtr)num);
						for (;;)
						{
							PropertyChangedEventHandler propertyChangedEventHandler2;
							switch (num2)
							{
							case 0:
								goto IL_5F;
							case 1:
								goto IL_C6;
							case 2:
							{
								if (propertyChangedEventHandler != propertyChangedEventHandler2)
								{
									goto IL_5F;
								}
								num = (short)1287457438;
								short num3 = num;
								num = (short)1041173150;
								switch ((num3 == num) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_A1;
								default:
									num = (short)1678704640;
									if (num == 0)
									{
									}
									num = (short)2063466497;
									num2 = (int)((IntPtr)num);
									continue;
								}
								break;
							}
							}
							goto Block_2;
							IL_5F:
							propertyChangedEventHandler2 = propertyChangedEventHandler;
							PropertyChangedEventHandler value2 = (PropertyChangedEventHandler)Delegate.Remove(propertyChangedEventHandler2, value);
							propertyChangedEventHandler = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.propertyChangedEventHandler_0, value2, propertyChangedEventHandler2);
							num = (short)1551958018;
							num2 = (int)((IntPtr)num);
						}
					}
					Block_2:;
				}
				IL_C6:
				num = (short)1123024897;
				if (num == 0)
				{
				}
			}
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0008D834 File Offset: 0x0008BA34
		protected void NotifyPropertyChanged(string info)
		{
			short num = (short)704577536;
			int num2 = (int)((IntPtr)num);
			for (;;)
			{
				switch (num2)
				{
				case 1:
					return;
				case 2:
				{
					num = (short)1697972224;
					this.propertyChangedEventHandler_0(this, new PropertyChangedEventArgs(info));
					num = (short)1931063565;
					short num3 = num;
					num = (short)1919987981;
					switch ((num3 == num) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						num = (short)10354688;
						if (num == 0)
						{
						}
						num = (short)590413825;
						num2 = (int)((IntPtr)num);
						continue;
					}
					break;
				}
				}
				num = (short)1602879489;
				if (num == 0)
				{
				}
				if (this.propertyChangedEventHandler_0 == null)
				{
					break;
				}
				num = (short)2121859074;
				num2 = (int)((IntPtr)num);
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x0008D908 File Offset: 0x0008BB08
		public ObservableCollection<BatchedAFRCfg> BatchedCfgs
		{
			get
			{
				short num = (short)343867392;
				num = (short)188893442;
				short num2 = num;
				num = (short)1770277122;
				switch (num2 == num)
				{
				default:
					num = (short)246611969;
					if (num == 0)
					{
					}
					num = (short)996605952;
					if (num == 0)
					{
					}
					return this.observableCollection_0;
				}
			}
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0008D978 File Offset: 0x0008BB78
		public void Add_BatchedFiles(BatchedAFRCfg files)
		{
			for (;;)
			{
				bool flag = false;
				IEnumerator<BatchedAFRCfg> enumerator = this.BatchedCfgs.GetEnumerator();
				short num = (short)1491795969;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_1C6;
					case 1:
					{
						num = (short)96303544;
						short num3 = num;
						num = (short)10123704;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_44;
						default:
							num = (short)1737949185;
							if (num == 0)
							{
							}
							num = (short)1823277056;
							if (num == 0)
							{
							}
							try
							{
								num = (short)585236481;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (enumerator.Current.SameFilepaths(files))
										{
											num = (short)1695416324;
											num2 = (int)((IntPtr)num);
											continue;
										}
										break;
									case 2:
										num = (short)684982275;
										num2 = (int)((IntPtr)num);
										continue;
									case 3:
										goto IL_16D;
									case 4:
										flag = true;
										num = (short)418643973;
										num2 = (int)((IntPtr)num);
										continue;
									case 5:
										goto IL_16F;
									case 6:
										if (!enumerator.MoveNext())
										{
											num = (short)342491138;
											num2 = (int)((IntPtr)num);
											continue;
										}
										num = (short)1612513280;
										num2 = (int)((IntPtr)num);
										continue;
									}
									num = (short)1522597894;
									num2 = (int)((IntPtr)num);
								}
								IL_16D:
								IL_16F:
								goto IL_1DF;
							}
							finally
							{
								num = (short)1235353600;
								num2 = (int)((IntPtr)num);
								for (;;)
								{
									switch (num2)
									{
									case 1:
										goto IL_1C5;
									case 2:
										enumerator.Dispose();
										num = (short)569180161;
										num2 = (int)((IntPtr)num);
										continue;
									}
									if (enumerator == null)
									{
										break;
									}
									num = (short)1387069442;
									num2 = (int)((IntPtr)num);
								}
								IL_1C5:;
							}
							goto IL_1C6;
							IL_1DF:
							num = (short)155516928;
							num = (short)987693056;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 2:
						goto IL_1FE;
					case 3:
						this.BatchedCfgs.Add(files);
						goto IL_44;
					}
					break;
					IL_44:
					num = (short)911671298;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1C6:
					if (flag)
					{
						goto IL_1FE;
					}
					num = (short)2072051715;
					num2 = (int)((IntPtr)num);
				}
			}
			IL_1FE:
			this.Save_BatchedFiles();
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x0008DB9C File Offset: 0x0008BD9C
		public void Remove_BatchedFiles(BatchedAFRCfg files)
		{
			for (;;)
			{
				int num = this.BatchedCfgs.Count - 1;
				short num2 = (short)893321217;
				int num3 = (int)((IntPtr)num2);
				for (;;)
				{
					switch (num3)
					{
					case 0:
					case 1:
						goto IL_81;
					case 2:
					{
						num2 = (short)1287716864;
						BatchedAFRCfg batchedAFRCfg;
						this.BatchedCfgs.Remove(batchedAFRCfg);
						num2 = (short)568524804;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					case 3:
						goto IL_146;
					case 4:
						goto IL_67;
					case 5:
					{
						if (num < 0)
						{
							num2 = (short)1534001155;
							num3 = (int)((IntPtr)num2);
							continue;
						}
						BatchedAFRCfg batchedAFRCfg = this.BatchedCfgs[num];
						num2 = (short)993198086;
						num3 = (int)((IntPtr)num2);
						continue;
					}
					case 6:
					{
						num2 = (short)742532641;
						short num4 = num2;
						num2 = (short)1677272609;
						switch ((num4 == num2) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_81;
						default:
						{
							num2 = (short)1805320192;
							if (num2 == 0)
							{
							}
							BatchedAFRCfg batchedAFRCfg;
							if (batchedAFRCfg.SameFilepaths(files))
							{
								num2 = (short)1725628418;
								num3 = (int)((IntPtr)num2);
								continue;
							}
							goto IL_67;
						}
						}
						break;
					}
					}
					break;
					IL_67:
					num--;
					num2 = (short)1225261056;
					num3 = (int)((IntPtr)num2);
					continue;
					IL_81:
					num2 = (short)849215489;
					if (num2 == 0)
					{
					}
					num2 = (short)1585381381;
					num3 = (int)((IntPtr)num2);
				}
			}
			IL_146:
			this.Save_BatchedFiles();
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x0008DCF8 File Offset: 0x0008BEF8
		public void Clear_BatchedFiles()
		{
			short num = (short)209977344;
			num = (short)291395786;
			short num2 = num;
			num = (short)1353210058;
			switch (num2 == num)
			{
			default:
				num = (short)21889024;
				if (num == 0)
				{
				}
				num = (short)311623681;
				if (num == 0)
				{
				}
				this.BatchedCfgs.Clear();
				this.Save_BatchedFiles();
				return;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x0008DD74 File Offset: 0x0008BF74
		private string CfgFilepath
		{
			get
			{
				short num = (short)1419051008;
				num = (short)194042787;
				short num2 = num;
				num = (short)334879651;
				switch (num2 == num)
				{
				default:
					num = (short)915013633;
					if (num == 0)
					{
					}
					num = (short)1835532288;
					if (num == 0)
					{
					}
					return AutoFixtureRemoval.LocalAppDataFolder + "\\batched_afr.xml";
				}
			}
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x0008DDEC File Offset: 0x0008BFEC
		public void Save_BatchedFiles()
		{
			short num;
			try
			{
				num = (short)1646221050;
				short num2 = num;
				num = (short)775706362;
				XElement xelement;
				switch ((num2 == num) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					num = (short)1148846080;
					if (num == 0)
					{
					}
					xelement = new XElement("BatchedAFR");
					IEnumerator<BatchedAFRCfg> enumerator = this.BatchedCfgs.GetEnumerator();
					try
					{
						num = (short)1810890752;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num3)
							{
							case 1:
								goto IL_F2;
							case 3:
								num = (short)1470038017;
								num3 = (int)((IntPtr)num);
								continue;
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num = (short)1865154563;
									num3 = (int)((IntPtr)num);
									continue;
								}
								XElement content = enumerator.Current.ToXElement();
								xelement.Add(content);
								num = (short)1338900482;
								num3 = (int)((IntPtr)num);
								continue;
							}
							}
							num = (short)1160314884;
							num3 = (int)((IntPtr)num);
						}
						IL_F2:;
					}
					finally
					{
						num = (short)888995840;
						int num3 = (int)((IntPtr)num);
						for (;;)
						{
							switch (num3)
							{
							case 1:
								goto IL_148;
							case 2:
								enumerator.Dispose();
								num = (short)1304166401;
								num3 = (int)((IntPtr)num);
								continue;
							}
							if (enumerator == null)
							{
								break;
							}
							num = (short)1555955714;
							num3 = (int)((IntPtr)num);
						}
						IL_148:;
					}
					break;
				}
				}
				new XDocument(new object[]
				{
					xelement
				}).Save(this.CfgFilepath);
			}
			catch
			{
			}
			num = (short)1916796928;
			num = (short)1317076993;
			if (num == 0)
			{
			}
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x0008DFB0 File Offset: 0x0008C1B0
		public void Load_BatchedFiles()
		{
			short num;
			try
			{
				num = (short)966000643;
				int num2 = (int)((IntPtr)num);
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						IEnumerable<XElement> enumerable;
						if (enumerable.Count<XElement>() > 0)
						{
							num = (short)1917386758;
							num2 = (int)((IntPtr)num);
							continue;
						}
						break;
					}
					case 1:
						num = (short)1136066560;
						num2 = (int)((IntPtr)num);
						continue;
					case 2:
						goto IL_1A3;
					case 3:
						goto IL_1B9;
					case 4:
					{
						num = (short)671413379;
						short num3 = num;
						num = (short)423687299;
						switch ((num3 == num) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_1A3;
						default:
						{
							num = (short)521601024;
							if (num == 0)
							{
							}
							IEnumerable<XElement> enumerable;
							if (enumerable != null)
							{
								num = (short)744947713;
								num2 = (int)((IntPtr)num);
								continue;
							}
							break;
						}
						}
						break;
					}
					case 5:
						goto IL_26B;
					case 6:
					{
						this.BatchedCfgs.Clear();
						IEnumerable<XElement> enumerable;
						IEnumerator<XElement> enumerator = enumerable.GetEnumerator();
						num = (short)2119696391;
						num2 = (int)((IntPtr)num);
						continue;
					}
					case 7:
						try
						{
							num = (short)1291321344;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_B0;
								case 2:
								{
									IEnumerator<XElement> enumerator;
									if (!enumerator.MoveNext())
									{
										num = (short)404094980;
										num2 = (int)((IntPtr)num);
										continue;
									}
									BatchedAFRCfg item = BatchedAFRCfg.CreateFrom(enumerator.Current);
									this.BatchedCfgs.Add(item);
									num = (short)2075197443;
									num2 = (int)((IntPtr)num);
									continue;
								}
								case 4:
									num = (short)1414135809;
									num2 = (int)((IntPtr)num);
									continue;
								}
								num = (short)636813314;
								num2 = (int)((IntPtr)num);
							}
							IL_B0:;
						}
						finally
						{
							num = (short)788856832;
							num2 = (int)((IntPtr)num);
							for (;;)
							{
								IEnumerator<XElement> enumerator;
								switch (num2)
								{
								case 1:
									goto IL_106;
								case 2:
									enumerator.Dispose();
									num = (short)2140536833;
									num2 = (int)((IntPtr)num);
									continue;
								}
								if (enumerator == null)
								{
									break;
								}
								num = (short)1396310018;
								num2 = (int)((IntPtr)num);
							}
							IL_106:;
						}
						break;
					case 8:
						goto IL_26D;
					default:
						goto IL_1B9;
					}
					num = (short)1712652293;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1A3:
					num = (short)1012465672;
					num2 = (int)((IntPtr)num);
					continue;
					IL_1B9:
					if (!File.Exists(this.CfgFilepath))
					{
						num = (short)1907163138;
						num2 = (int)((IntPtr)num);
					}
					else
					{
						IEnumerable<XElement> enumerable = XDocument.Load(this.CfgFilepath).Root.Elements(BatchedAFRCfg.NameOfXElement);
						num = (short)1290731524;
						num2 = (int)((IntPtr)num);
					}
				}
				IL_26B:
				IL_26D:;
			}
			catch
			{
			}
			num = (short)1456668672;
			num = (short)177668097;
			if (num == 0)
			{
			}
		}

		// Token: 0x040002BC RID: 700
		[CompilerGenerated]
		private PropertyChangedEventHandler propertyChangedEventHandler_0;

		// Token: 0x040002BD RID: 701
		private readonly ObservableCollection<BatchedAFRCfg> observableCollection_0 = new ObservableCollection<BatchedAFRCfg>();
	}
}
