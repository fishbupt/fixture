using System;
using System.Numerics;

// Token: 0x02000036 RID: 54
public class a0
{
	// Token: 0x06000415 RID: 1045 RVA: 0x0007ACCC File Offset: 0x000738CC
	public unsafe void b(Complex[][] complex_0, int int_0)
	{
		int num = complex_0.Length;
		Complex[] array = complex_0[0];
		int num2 = array.Length;
		ulong num3 = (ulong)((long)(int_0 * int_0));
		a4* ptr = <Module>.b((num3 > 1152921504606846975UL) ? ulong.MaxValue : (num3 * 16UL));
		ulong num4 = (ulong)((long)int_0);
		a4* ptr2 = <Module>.b((num4 > 1152921504606846975UL) ? ulong.MaxValue : (num4 * 16UL));
		ulong num5 = (ulong)((long)(int_0 * int_0));
		a4* ptr3 = <Module>.b((num5 > 1152921504606846975UL) ? ulong.MaxValue : (num5 * 16UL));
		ulong num6 = (ulong)((long)(int_0 * int_0));
		a4* ptr4 = <Module>.b((num6 > 1152921504606846975UL) ? ulong.MaxValue : (num6 * 16UL));
		int num7 = 0;
		double num8 = 0.0;
		ulong num9 = (ulong)((long)num2);
		double* ptr5 = <Module>.b((num9 > 2305843009213693951UL) ? ulong.MaxValue : (num9 * 8UL));
		ulong num10 = (ulong)((long)num2);
		double* ptr6 = <Module>.b((num10 > 2305843009213693951UL) ? ulong.MaxValue : (num10 * 8UL));
		ulong num11 = (ulong)((long)num2);
		double* ptr7 = <Module>.b((num11 > 2305843009213693951UL) ? ulong.MaxValue : (num11 * 8UL));
		ulong num12 = (ulong)((long)num2);
		double* ptr8 = <Module>.b((num12 > 2305843009213693951UL) ? ulong.MaxValue : (num12 * 8UL));
		ulong num13 = (ulong)((long)num2);
		double* ptr9 = <Module>.b((num13 > 2305843009213693951UL) ? ulong.MaxValue : (num13 * 8UL));
		ulong num14 = (ulong)((long)(num2 * 2));
		double* ptr10 = <Module>.b((num14 > 2305843009213693951UL) ? ulong.MaxValue : (num14 * 8UL));
		ulong num15 = (ulong)((long)num2);
		double* ptr11 = <Module>.b((num15 > 2305843009213693951UL) ? ulong.MaxValue : (num15 * 8UL));
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < int_0; j++)
			{
				for (int k = 0; k < int_0; k++)
				{
					*(double*)(ptr + (long)(j * int_0 + k) * 16L / (long)sizeof(a4)) = complex_0[j * int_0 + k][i].Real;
					*(double*)(ptr + (long)(j * int_0 + k) * 16L / (long)sizeof(a4) + 8L / (long)sizeof(a4)) = complex_0[j * int_0 + k][i].Imaginary;
				}
			}
			<Module>.a(int_0, (a3*)ptr, (a3*)ptr2, (a3*)ptr3, (a3*)ptr4, &num7);
			double num16 = <Module>.a(ptr2, int_0);
			if (num16 > 1.0)
			{
				ptr11[(long)i * 8L / 8L] = 1.0 / num16;
			}
			else
			{
				ptr11[(long)i * 8L / 8L] = 1.0;
			}
			if (num16 > num8)
			{
				num8 = num16;
			}
		}
		if (num8 < 1.00000001)
		{
			<Module>.b((void*)ptr10);
			<Module>.b((void*)ptr9);
			<Module>.b((void*)ptr3);
			<Module>.b((void*)ptr4);
			<Module>.b((void*)ptr2);
			<Module>.b((void*)ptr);
			<Module>.b((void*)ptr8);
			<Module>.b((void*)ptr7);
			<Module>.b((void*)ptr6);
			<Module>.b((void*)ptr5);
			<Module>.b((void*)ptr11);
		}
		else
		{
			for (int l = 0; l < num2; l++)
			{
				ptr6[(long)l * 8L / 8L] = <Module>.c(ptr11[(long)l * 8L / 8L]);
			}
			<Module>.a(ptr6, ptr5, ptr10, (num2 - 1) * 2);
			for (int m = 0; m < num2; m++)
			{
				ptr7[(long)m * 8L / 8L] = ptr11[(long)m * 8L / 8L] * <Module>.d(ptr5[(long)m * 8L / 8L]);
				ptr8[(long)m * 8L / 8L] = ptr11[(long)m * 8L / 8L] * <Module>.e(ptr5[(long)m * 8L / 8L]);
			}
			<Module>.a(ptr7, ptr9, ptr10, (num2 - 1) * 2);
			double num17 = 0.0;
			for (int n = 0; n < num2; n++)
			{
				if (num17 < <Module>.a(ptr8[(long)n * 8L / 8L] - ptr9[(long)n * 8L / 8L]))
				{
					num17 = <Module>.a(ptr8[(long)n * 8L / 8L] - ptr9[(long)n * 8L / 8L]);
				}
			}
			if (num17 > 0.005)
			{
				for (int num18 = 0; num18 < num2; num18++)
				{
					ptr7[(long)num18 * 8L / 8L] = 1.0 / num8;
					ptr8[(long)num18 * 8L / 8L] = 0.0;
				}
			}
			for (int num19 = 0; num19 < num; num19++)
			{
				Complex[] array2 = complex_0[num19];
				for (int num20 = 0; num20 < num2; num20++)
				{
					double real = array2[num20].Real;
					double imaginary = array2[num20].Imaginary;
					double real2 = real * ptr7[(long)num20 * 8L / 8L] - imaginary * ptr8[(long)num20 * 8L / 8L];
					double imaginary2 = real * ptr8[(long)num20 * 8L / 8L] + imaginary * ptr7[(long)num20 * 8L / 8L];
					Complex complex = new Complex(real2, imaginary2);
					array2[num20] = complex;
				}
			}
			<Module>.b((void*)ptr10);
			<Module>.b((void*)ptr9);
			<Module>.b((void*)ptr3);
			<Module>.b((void*)ptr4);
			<Module>.b((void*)ptr2);
			<Module>.b((void*)ptr);
			<Module>.b((void*)ptr8);
			<Module>.b((void*)ptr7);
			<Module>.b((void*)ptr6);
			<Module>.b((void*)ptr5);
			<Module>.b((void*)ptr11);
		}
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x00001C24 File Offset: 0x00001024
	public void a(Complex[][] complex_0, int int_0)
	{
		int num = 0;
		double double_ = 0.01;
		for (int i = 0; i < int_0; i++)
		{
			for (int j = i + 1; j < int_0; j++)
			{
				int num2 = i * int_0 + j;
				int num3 = j * int_0 + i;
				Complex[] array = complex_0[num2];
				Complex[] array2 = complex_0[num3];
				if (<Module>.a(double_, array, array2, ref num) == 0)
				{
					Array.Copy(array, array2, array.Length);
				}
			}
		}
	}
}
