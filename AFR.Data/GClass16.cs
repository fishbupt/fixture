using System;
using System.IO;
using System.Numerics;
using System.Runtime.InteropServices;

// Token: 0x02000013 RID: 19
[ComVisible(false)]
public class GClass16
{
	// Token: 0x060000C8 RID: 200 RVA: 0x0000217A File Offset: 0x0000037A
	public GClass16(int int_1, double double_0) : this(int_1, new Complex(double_0, 0.0))
	{
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00002192 File Offset: 0x00000392
	public GClass16(int int_1, Complex complex_1)
	{
		this.Int32_0 = int_1;
		this.Complex_0 = complex_1;
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00012B44 File Offset: 0x00010D44
	public GClass16 method_0()
	{
		short num = (short)234558429;
		short num2 = num;
		num = (short)549983197;
		switch (num2 == num)
		{
		default:
			num = (short)369754113;
			if (num == 0)
			{
			}
			num = (short)1454112768;
			if (num == 0)
			{
			}
			num = (short)46792704;
			return new GClass16(this.int_0, this.complex_0);
		}
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x060000CB RID: 203 RVA: 0x00012BC0 File Offset: 0x00010DC0
	// (set) Token: 0x060000CC RID: 204 RVA: 0x00012C30 File Offset: 0x00010E30
	public int Int32_0
	{
		get
		{
			short num = (short)364894246;
			short num2 = num;
			num = (short)1540937766;
			switch (num2 == num)
			{
			default:
				num = (short)663617537;
				if (num == 0)
				{
				}
				num = (short)2044788736;
				if (num == 0)
				{
				}
				num = (short)1748303872;
				return this.int_0;
			}
		}
		set
		{
			short num = (short)688174695;
			short num2 = num;
			num = (short)21804647;
			switch (num2 == num)
			{
			default:
				num = (short)668860416;
				if (num == 0)
				{
				}
				num = (short)2055536641;
				if (num == 0)
				{
				}
				num = (short)139591680;
				this.int_0 = value;
				return;
			}
		}
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x060000CD RID: 205 RVA: 0x00012CA0 File Offset: 0x00010EA0
	// (set) Token: 0x060000CE RID: 206 RVA: 0x00012D10 File Offset: 0x00010F10
	public Complex Complex_0
	{
		get
		{
			short num = (short)1632189944;
			short num2 = num;
			num = (short)1610104312;
			switch (num2 == num)
			{
			default:
				num = (short)588578816;
				if (num == 0)
				{
				}
				num = (short)1488912385;
				if (num == 0)
				{
				}
				num = (short)1228537856;
				return this.complex_0;
			}
		}
		set
		{
			short num = (short)2128317563;
			short num2 = num;
			num = (short)836603003;
			switch (num2 == num)
			{
			default:
				num = (short)1693122561;
				if (num == 0)
				{
				}
				num = (short)1961361408;
				if (num == 0)
				{
				}
				num = (short)1001390080;
				this.complex_0 = value;
				return;
			}
		}
	}

	// Token: 0x060000CF RID: 207 RVA: 0x000021C5 File Offset: 0x000003C5
	public void method_1(BinaryWriter binaryWriter_0)
	{
		binaryWriter_0.Write(1);
		binaryWriter_0.Write(this.int_0);
		binaryWriter_0.Write(this.complex_0.Real);
		binaryWriter_0.Write(this.complex_0.Imaginary);
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00012D80 File Offset: 0x00010F80
	public static GClass16 smethod_0(BinaryReader binaryReader_0)
	{
		short num = (short)1308950528;
		if (binaryReader_0.ReadInt32() != 1)
		{
			num = (short)1443021947;
			short num2 = num;
			num = (short)485213307;
			switch ((num2 == num) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				num = (short)1289748481;
				if (num == 0)
				{
				}
				num = (short)882507776;
				if (num == 0)
				{
				}
				return null;
			}
		}
		int int_ = binaryReader_0.ReadInt32();
		double real = binaryReader_0.ReadDouble();
		double imaginary = binaryReader_0.ReadDouble();
		return new GClass16(int_, new Complex(real, imaginary));
	}

	// Token: 0x0400003B RID: 59
	private int int_0;

	// Token: 0x0400003C RID: 60
	private Complex complex_0 = new Complex(50.0, 0.0);

	// Token: 0x0400003D RID: 61
	[NonSerialized]
	string string_0 = 32;
}
