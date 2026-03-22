using System;
using System.Numerics;
using AFR;
using BebopMKL;
using std;

// Token: 0x02000099 RID: 153
public class bt
{
	// Token: 0x06000425 RID: 1061 RVA: 0x00017070 File Offset: 0x00016470
	public bt()
	{
		this._Deleted = -1f;
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x06000426 RID: 1062 RVA: 0x00016D38 File Offset: 0x00016138
	// (set) Token: 0x06000427 RID: 1063 RVA: 0x00016D50 File Offset: 0x00016150
	public GateTransformModeOption _Deleted
	{
		get
		{
			return this.a;
		}
		set
		{
			this.a = value;
		}
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x06000428 RID: 1064 RVA: 0x00016D68 File Offset: 0x00016168
	// (set) Token: 0x06000429 RID: 1065 RVA: 0x00016D80 File Offset: 0x00016180
	public GateTypeOption _Deleted
	{
		get
		{
			return this.b;
		}
		set
		{
			this.b = value;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x0600042A RID: 1066 RVA: 0x00016D98 File Offset: 0x00016198
	// (set) Token: 0x0600042B RID: 1067 RVA: 0x00016DB0 File Offset: 0x000161B0
	public GateShapeOption _Deleted
	{
		get
		{
			return this.c;
		}
		set
		{
			this.c = value;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x0600042C RID: 1068 RVA: 0x00016DC8 File Offset: 0x000161C8
	// (set) Token: 0x0600042D RID: 1069 RVA: 0x00016DE0 File Offset: 0x000161E0
	public float _Deleted
	{
		get
		{
			return this.d;
		}
		set
		{
			this.d = value;
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x0600042E RID: 1070 RVA: 0x00016DF4 File Offset: 0x000161F4
	// (set) Token: 0x0600042F RID: 1071 RVA: 0x00016E0C File Offset: 0x0001620C
	public double _Deleted
	{
		get
		{
			return this.e;
		}
		set
		{
			this.e = value;
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x06000430 RID: 1072 RVA: 0x00016E20 File Offset: 0x00016220
	// (set) Token: 0x06000431 RID: 1073 RVA: 0x00016E38 File Offset: 0x00016238
	public double _Deleted
	{
		get
		{
			return this.f;
		}
		set
		{
			this.f = value;
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x06000432 RID: 1074 RVA: 0x00016E4C File Offset: 0x0001624C
	// (set) Token: 0x06000433 RID: 1075 RVA: 0x00016E64 File Offset: 0x00016264
	public double _Deleted
	{
		get
		{
			return this.g;
		}
		set
		{
			this.g = value;
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000434 RID: 1076 RVA: 0x00016E78 File Offset: 0x00016278
	// (set) Token: 0x06000435 RID: 1077 RVA: 0x00016E90 File Offset: 0x00016290
	public double _Deleted
	{
		get
		{
			return this.h;
		}
		set
		{
			this.h = value;
		}
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000436 RID: 1078 RVA: 0x00016EA4 File Offset: 0x000162A4
	// (set) Token: 0x06000437 RID: 1079 RVA: 0x00016EBC File Offset: 0x000162BC
	public int _Deleted
	{
		get
		{
			return this.i;
		}
		set
		{
			this.i = value;
		}
	}

	// Token: 0x06000438 RID: 1080 RVA: 0x0001954C File Offset: 0x0001894C
	public Complex[] l(Complex[] complex_0)
	{
		Complex[] result;
		if (this._Deleted == GateTransformModeOption.Lowpass)
		{
			result = this.k(complex_0);
		}
		else
		{
			result = this.j(complex_0);
		}
		return result;
	}

	// Token: 0x06000439 RID: 1081 RVA: 0x0007B410 File Offset: 0x00074010
	private unsafe Complex[] k(Complex[] complex_0)
	{
		int deleted = this._Deleted;
		double num = (this._Deleted - this._Deleted) / (double)(deleted - 1);
		int num2 = deleted * 2 + 1;
		int num3 = (int)((double)((float)deleted) / (double)(*(ref <Module>.ht + (long)this._Deleted * 4L)));
		if (num3 < 1)
		{
			num3 = 1;
		}
		int num4 = num3 * 2 + 1;
		if (num == 0.0)
		{
			num = 1.0;
		}
		int num5 = 1;
		int i = 2;
		while (i < num2 + num4 - 1)
		{
			i *= 2;
			num5++;
		}
		Struct44 @struct;
		<Module>.c(ref @struct);
		Complex[] result;
		try
		{
			Struct43 struct2;
			<Module>.c(ref struct2);
			try
			{
				Struct43 struct3;
				<Module>.c(ref struct3);
				try
				{
					double num6;
					double num7;
					if (this._Deleted == GateTypeOption.Bandpass)
					{
						num6 = (this._Deleted + this._Deleted) / 2.0;
						num7 = this._Deleted - this._Deleted;
					}
					else
					{
						num6 = (this._Deleted + this._Deleted + 1.0 / num) / 2.0;
						num7 = this._Deleted - this._Deleted + 1.0 / num;
					}
					double num8 = 6.283185307179586 * num * num6;
					<Module>.a(ref <Module>.hu, i);
					<Module>.a(ref @struct, (long)i);
					<Module>.a(ref struct2, (long)num2);
					<Module>.a(ref struct3, (long)num2);
					bu* ptr = <Module>.b(ref @struct, 0L);
					bu bu;
					<Module>.a(<Module>.a(ref bu, 0.0), ptr, i);
					if (this._Deleted != this._Deleted)
					{
						ulong num9 = (ulong)((long)num4);
						float* ptr2 = <Module>.b((num9 > 4611686018427387903UL) ? ulong.MaxValue : (num9 * 4UL));
						float num10 = 1f;
						<Module>.a(ref num10, ptr2, num4);
						float num11 = *(ref <Module>.hs + (long)this._Deleted * 4L);
						if ((double)this._Deleted >= 0.0)
						{
							num11 = this._Deleted;
						}
						<Module>.a(ptr2, num4, (float)((double)num11 / (double)((float)((num4 - 1) / 2))));
						bu bu2;
						cpblk(ptr + 0L / (long)sizeof(bu), <Module>.a(ref bu2, 1.0, 0.0), 8);
						double num12 = 3.141592653589793 * num7 * num;
						for (int j = 1; j <= num3; j++)
						{
							float num13 = <Module>.e((double)j * num12) / ((double)j * num12) * (double)ptr2[(long)(j + num3) * 4L / 4L];
							float num14 = <Module>.d((double)(-(double)j) * num8) * (double)num13;
							float num15 = <Module>.e((double)(-(double)j) * num8) * (double)num13;
							bu bu3;
							cpblk(ptr + (long)j * 8L / (long)sizeof(bu), <Module>.a(ref bu3, (double)num14, (double)num15), 8);
							bu bu4;
							cpblk(ptr + (long)(i - j) * 8L / (long)sizeof(bu), <Module>.a(ref bu4, (double)num14, (double)(-(double)num15)), 8);
						}
						<Module>.a((void*)ptr2, 4UL);
					}
					<Module>.b(<Module>.a(ref <Module>.hu), (float*)ptr, (VecType)0, null);
					float num16 = 1f;
					<Module>.a(ref num16, <Module>.b(ref struct2, 0L), num2);
					<Module>.a(<Module>.b(ref struct2, 0L), num2, (float)(4.0 / (double)((float)((num2 - 1) / 2))));
					b0 b;
					<Module>.b(ref b, (uint)i);
					try
					{
						bu bu5;
						<Module>.a(<Module>.a(ref bu5, 0.0), <Module>.c(ref b, 0U), i);
						for (int k = 0; k < num2; k++)
						{
							bu bu6;
							cpblk(<Module>.c(ref b, (uint)k), <Module>.a(ref bu6, (double)<Module>.d((double)(-(double)(k - deleted)) * num8) * (double)(*<Module>.b(ref struct2, (long)k)), (double)<Module>.e((double)(-(double)(k - deleted)) * num8) * (double)(*<Module>.b(ref struct2, (long)k))), 8);
						}
						<Module>.b(<Module>.a(ref <Module>.hu), <Module>.c(ref b, 0U), (VecType)0, null);
						<Module>.a((bu*)ptr, <Module>.c(ref b, 0U), i);
						<Module>.a(<Module>.a(ref <Module>.hu), <Module>.c(ref b, 0U), (VecType)0, null);
						<Module>.a(<Module>.c(ref b, 0U), <Module>.b(ref struct3, 0L), num2);
					}
					catch
					{
						<Module>.a(ldftn(a), (void*)(&b));
						throw;
					}
					<Module>.a(ref b);
					bu* pBu_ = <Module>.b(ref @struct, 0L);
					b0 b2;
					<Module>.b(ref b2, (uint)i);
					try
					{
						bu bu7;
						<Module>.a(<Module>.a(ref bu7, 0.0), <Module>.c(ref b2, 0U), i);
						Struct44 struct4;
						<Module>.c(ref struct4);
						try
						{
							<Module>.a(ref struct4, (long)complex_0.Length);
							for (int l = 0; l < complex_0.Length; l++)
							{
								*<Module>.b(ref struct4, (long)l) = (float)complex_0[l].Real;
								*(<Module>.b(ref struct4, (long)l) + 4L) = (float)complex_0[l].Imaginary;
							}
							double num17 = <Module>.a(<Module>.b(ref struct4, 0L), <Module>.b(ref struct4, 1L), <Module>.b(ref struct4, 2L));
							bu bu8;
							cpblk(<Module>.c(ref b2, (uint)deleted), <Module>.a(ref bu8, num17 * (double)(*<Module>.b(ref struct2, (long)deleted)), 0.0), 8);
							for (int m = 1; m <= deleted; m++)
							{
								float num18 = (float)((double)(*<Module>.b(ref struct2, (long)(m + deleted))) * (double)(*<Module>.b(ref struct4, (long)(m - 1))));
								float num19 = (float)((double)(*<Module>.b(ref struct2, (long)(m + deleted))) * (double)(*(<Module>.b(ref struct4, (long)(m - 1)) + 4L)));
								bu bu9;
								cpblk(<Module>.c(ref b2, (uint)(deleted + m)), <Module>.a(ref bu9, (double)num18, (double)num19), 8);
								bu bu10;
								cpblk(<Module>.c(ref b2, (uint)(deleted - m)), <Module>.a(ref bu10, (double)num18, (double)(-(double)num19)), 8);
							}
							<Module>.b(<Module>.a(ref <Module>.hu), <Module>.c(ref b2, 0U), (VecType)0, null);
							<Module>.a((bu*)pBu_, <Module>.c(ref b2, 0U), i);
							<Module>.a(<Module>.a(ref <Module>.hu), <Module>.c(ref b2, 0U), (VecType)0, null);
							Complex[] array = new Complex[deleted];
							for (int n = 0; n < deleted; n++)
							{
								double real = (double)(*<Module>.c(ref b2, (uint)(deleted + 1 + n))) / (double)(*<Module>.b(ref struct3, (long)(deleted + 1 + n)));
								double imaginary = (double)(*(<Module>.c(ref b2, (uint)(deleted + 1 + n)) + 4L)) / (double)(*<Module>.b(ref struct3, (long)(deleted + 1 + n)));
								Complex complex = new Complex(real, imaginary);
								array[n] = complex;
							}
							result = array;
						}
						catch
						{
							<Module>.a(ldftn(d), (void*)(&struct4));
							throw;
						}
						<Module>.d(ref struct4);
					}
					catch
					{
						<Module>.a(ldftn(a), (void*)(&b2));
						throw;
					}
					<Module>.a(ref b2);
				}
				catch
				{
					<Module>.a(ldftn(d), (void*)(&struct3));
					throw;
				}
				<Module>.d(ref struct3);
			}
			catch
			{
				<Module>.a(ldftn(d), (void*)(&struct2));
				throw;
			}
			<Module>.d(ref struct2);
		}
		catch
		{
			<Module>.a(ldftn(d), (void*)(&@struct));
			throw;
		}
		<Module>.d(ref @struct);
		return result;
	}

	// Token: 0x0600043A RID: 1082 RVA: 0x0007BC24 File Offset: 0x00074824
	private unsafe Complex[] j(Complex[] complex_0)
	{
		int deleted = this._Deleted;
		double num = (this._Deleted - this._Deleted) / (double)(deleted - 1);
		int num2 = (int)((double)((float)deleted) / (double)(*(ref <Module>.ht + (long)this._Deleted * 4L)));
		if (num2 < 1)
		{
			num2 = 1;
		}
		int num3 = num2 * 2 + 1;
		if (num == 0.0)
		{
			num = 1.0;
		}
		int num4 = 1;
		int i = 2;
		while (i < deleted + num3 - 1)
		{
			i *= 2;
			num4++;
		}
		Struct44 @struct;
		<Module>.c(ref @struct);
		Complex[] result;
		try
		{
			Struct43 struct2;
			<Module>.c(ref struct2);
			try
			{
				Struct43 struct3;
				<Module>.c(ref struct3);
				try
				{
					double num5;
					double num6;
					if (this._Deleted == GateTypeOption.Bandpass)
					{
						num5 = (this._Deleted + this._Deleted) / 2.0;
						num6 = this._Deleted - this._Deleted;
					}
					else
					{
						num5 = (this._Deleted + this._Deleted + 1.0 / num) / 2.0;
						num6 = this._Deleted - this._Deleted + 1.0 / num;
					}
					double num7 = 6.283185307179586 * num * num5;
					<Module>.a(ref <Module>.hu, i);
					<Module>.a(ref @struct, (long)i);
					<Module>.a(ref struct2, (long)deleted);
					<Module>.a(ref struct3, (long)deleted);
					bu* ptr = <Module>.b(ref @struct, 0L);
					bu bu;
					<Module>.a(<Module>.a(ref bu, 0.0), ptr, i);
					if (this._Deleted != this._Deleted)
					{
						ulong num8 = (ulong)((long)num3);
						float* ptr2 = <Module>.b((num8 > 4611686018427387903UL) ? ulong.MaxValue : (num8 * 4UL));
						float num9 = 1f;
						<Module>.a(ref num9, ptr2, num3);
						<Module>.a(ptr2, num3, (float)((double)(*(ref <Module>.hs + (long)this._Deleted * 4L)) / (double)((float)((num3 - 1) / 2))));
						bu bu2;
						cpblk(ptr + 0L / (long)sizeof(bu), <Module>.a(ref bu2, 1.0, 0.0), 8);
						double num10 = 3.141592653589793 * num6 * num;
						for (int j = 1; j <= num2; j++)
						{
							double num11 = <Module>.e((double)j * num10) / ((double)j * num10) * (double)ptr2[(long)(j + num2) * 4L / 4L];
							float num12 = <Module>.d((double)(-(double)j) * num7) * num11;
							float num13 = <Module>.e((double)(-(double)j) * num7) * num11;
							bu bu3;
							cpblk(ptr + (long)j * 8L / (long)sizeof(bu), <Module>.a(ref bu3, (double)num12, (double)num13), 8);
							bu bu4;
							cpblk(ptr + (long)(i - j) * 8L / (long)sizeof(bu), <Module>.a(ref bu4, (double)num12, (double)(-(double)num13)), 8);
						}
						<Module>.a((void*)ptr2, 4UL);
					}
					<Module>.b(<Module>.a(ref <Module>.hu), (float*)ptr, (VecType)0, null);
					float num14 = 1f;
					<Module>.a(ref num14, <Module>.b(ref struct2, 0L), deleted);
					<Module>.a(<Module>.b(ref struct2, 0L), deleted, (float)(4.0 / (double)((float)((deleted - 1) / 2))));
					b0 b;
					<Module>.b(ref b, (uint)i);
					try
					{
						bu bu5;
						<Module>.a(<Module>.a(ref bu5, 0.0), <Module>.c(ref b, 0U), i);
						for (int k = 0; k < deleted; k++)
						{
							bu bu6;
							cpblk(<Module>.c(ref b, (uint)k), <Module>.a(ref bu6, (double)<Module>.d((double)(-(double)k) * num7) * (double)(*<Module>.b(ref struct2, (long)k)), (double)<Module>.e((double)(-(double)k) * num7) * (double)(*<Module>.b(ref struct2, (long)k))), 8);
						}
						<Module>.b(<Module>.a(ref <Module>.hu), <Module>.c(ref b, 0U), (VecType)0, null);
						<Module>.a((bu*)ptr, <Module>.c(ref b, 0U), i);
						<Module>.a(<Module>.a(ref <Module>.hu), <Module>.c(ref b, 0U), (VecType)0, null);
						<Module>.a(<Module>.c(ref b, 0U), <Module>.b(ref struct3, 0L), deleted);
					}
					catch
					{
						<Module>.a(ldftn(a), (void*)(&b));
						throw;
					}
					<Module>.a(ref b);
					bu* pBu_ = <Module>.b(ref @struct, 0L);
					Struct44 struct4;
					<Module>.c(ref struct4);
					try
					{
						<Module>.a(ref struct4, (long)complex_0.Length);
						for (int l = 0; l < complex_0.Length; l++)
						{
							*<Module>.b(ref struct4, (long)l) = (float)complex_0[l].Real;
							*(<Module>.b(ref struct4, (long)l) + 4L) = (float)complex_0[l].Imaginary;
						}
						b0 b2;
						<Module>.b(ref b2, (uint)i);
						try
						{
							bu bu7;
							<Module>.a(<Module>.a(ref bu7, 0.0), <Module>.c(ref b2, 0U), i);
							for (int m = 0; m < deleted; m++)
							{
								bu bu8;
								cpblk(<Module>.c(ref b2, (uint)m), <Module>.a(ref bu8, (double)(*<Module>.b(ref struct2, (long)m)) * (double)(*<Module>.b(ref struct4, (long)m)), (double)(*<Module>.b(ref struct2, (long)m)) * (double)(*(<Module>.b(ref struct4, (long)m) + 4L))), 8);
							}
							<Module>.b(<Module>.a(ref <Module>.hu), <Module>.c(ref b2, 0U), (VecType)0, null);
							<Module>.a((bu*)pBu_, <Module>.c(ref b2, 0U), i);
							<Module>.a(<Module>.a(ref <Module>.hu), <Module>.c(ref b2, 0U), (VecType)0, null);
							Complex[] array = new Complex[deleted];
							for (int n = 0; n < deleted; n++)
							{
								double real = (double)(*<Module>.c(ref b2, (uint)n)) / (double)(*<Module>.b(ref struct3, (long)n));
								double imaginary = (double)(*(<Module>.c(ref b2, (uint)n) + 4L)) / (double)(*<Module>.b(ref struct3, (long)n));
								Complex complex = new Complex(real, imaginary);
								array[n] = complex;
							}
							result = array;
						}
						catch
						{
							<Module>.a(ldftn(a), (void*)(&b2));
							throw;
						}
						<Module>.a(ref b2);
					}
					catch
					{
						<Module>.a(ldftn(d), (void*)(&struct4));
						throw;
					}
					<Module>.d(ref struct4);
				}
				catch
				{
					<Module>.a(ldftn(d), (void*)(&struct3));
					throw;
				}
				<Module>.d(ref struct3);
			}
			catch
			{
				<Module>.a(ldftn(d), (void*)(&struct2));
				throw;
			}
			<Module>.d(ref struct2);
		}
		catch
		{
			<Module>.a(ldftn(d), (void*)(&@struct));
			throw;
		}
		<Module>.d(ref @struct);
		return result;
	}

	// Token: 0x0400021A RID: 538
	private GateTransformModeOption a;

	// Token: 0x0400021B RID: 539
	private GateTypeOption b;

	// Token: 0x0400021C RID: 540
	private GateShapeOption c;

	// Token: 0x0400021D RID: 541
	private float d;

	// Token: 0x0400021E RID: 542
	private double e;

	// Token: 0x0400021F RID: 543
	private double f;

	// Token: 0x04000220 RID: 544
	private double g;

	// Token: 0x04000221 RID: 545
	private double h;

	// Token: 0x04000222 RID: 546
	private int i;
}
