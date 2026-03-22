using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using <CrtImplementationDetails>;
using BebopMKL;
using std;

// Token: 0x02000001 RID: 1
internal class <Module>
{
	// Token: 0x06000001 RID: 1 RVA: 0x00062040 File Offset: 0x0005AC40
	internal unsafe static void b(p* pP_0, int int_0)
	{
		*(long*)(pP_0 + 8L / (long)sizeof(p)) = <Module>.c((ulong)((long)int_0 * 4L));
		*(int*)pP_0 = int_0;
		*(int*)(pP_0 + 4L / (long)sizeof(p)) = 0;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x00062420 File Offset: 0x0005B020
	internal unsafe static void a(p* pP_0)
	{
		*(int*)pP_0 = 0;
		*(int*)(pP_0 + 4L / (long)sizeof(p)) = 0;
		if (*(long*)(pP_0 + 8L / (long)sizeof(p)) != 0L)
		{
			<Module>.d(*(long*)(pP_0 + 8L / (long)sizeof(p)));
		}
		*(long*)(pP_0 + 8L / (long)sizeof(p)) = 0L;
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00062474 File Offset: 0x0005B074
	internal unsafe static void a(p* pP_0, int int_0)
	{
		if (*(int*)pP_0 < int_0)
		{
			void* pVoid_ = *(long*)(pP_0 + 8L / (long)sizeof(p));
			<Module>.b(pP_0, int_0);
			<Module>.d(pVoid_);
		}
		*(int*)(pP_0 + 4L / (long)sizeof(p)) = int_0;
	}

	// Token: 0x06000004 RID: 4 RVA: 0x000624B0 File Offset: 0x0005B0B0
	internal unsafe static void a(p* pP_0, int int_0, float float_0)
	{
		<Module>.a(pP_0, int_0);
		float* ptr = *(long*)(pP_0 + 8L / (long)sizeof(p));
		for (int i = 0; i < int_0; i++)
		{
			*ptr = float_0;
			ptr += 4L / 4L;
		}
	}

	// Token: 0x06000005 RID: 5 RVA: 0x000624EC File Offset: 0x0005B0EC
	internal unsafe static aa* b(aa* pAa_0)
	{
		*pAa_0 = 1;
		*(pAa_0 + 1L) = 0;
		*(pAa_0 + 32L) = -1;
		*(pAa_0 + 36L) = 1;
		*(pAa_0 + 37L) = 0;
		*(pAa_0 + 40L) = 1;
		<Module>.b(pAa_0 + 16L, 1);
		return pAa_0;
	}

	// Token: 0x06000006 RID: 6 RVA: 0x0006206F File Offset: 0x0005AC6F
	internal unsafe static void a(aa* pAa_0)
	{
		if (*(pAa_0 + 1L) != 0)
		{
			<Module>.a(pAa_0 + 8L);
			*(pAa_0 + 1L) = 0;
		}
		<Module>.a(pAa_0 + 16L);
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00001424 File Offset: 0x00000824
	internal unsafe static int a(aa* pAa_0, int int_0, [MarshalAs(UnmanagedType.U1)] bool bool_0, [MarshalAs(UnmanagedType.U1)] bool bool_1, int int_1, float float_0, float float_1)
	{
		if (int_0 != *(pAa_0 + 32L) || (bool_0 ? 1 : 0) != *(pAa_0 + 36L) || (bool_1 ? 1 : 0) != *(pAa_0 + 37L) || int_1 != *(pAa_0 + 40L))
		{
			*pAa_0 = 1;
			if (*(pAa_0 + 1L) != 0)
			{
				<Module>.a(pAa_0 + 8L);
				*(pAa_0 + 1L) = 0;
			}
			*(pAa_0 + 32L) = int_0;
			*(pAa_0 + 36L) = (bool_0 ? 1 : 0);
			*(pAa_0 + 37L) = (bool_1 ? 1 : 0);
			*(pAa_0 + 40L) = int_1;
		}
		int result;
		if (*pAa_0 != 0)
		{
			*pAa_0 = 0;
			*(pAa_0 + 1L) = 1;
			DFTI_CONFIG_VALUE dfti_CONFIG_VALUE_;
			if (*(pAa_0 + 36L) != 0)
			{
				dfti_CONFIG_VALUE_ = (DFTI_CONFIG_VALUE)32;
			}
			else
			{
				dfti_CONFIG_VALUE_ = (DFTI_CONFIG_VALUE)33;
			}
			<Module>.a(pAa_0 + 8L, dfti_CONFIG_VALUE_, *(pAa_0 + 32L));
			DFTI_CONFIG_VALUE dfti_CONFIG_VALUE;
			if (*(pAa_0 + 37L) != 0)
			{
				dfti_CONFIG_VALUE = (DFTI_CONFIG_VALUE)43;
			}
			else
			{
				dfti_CONFIG_VALUE = (DFTI_CONFIG_VALUE)44;
			}
			<Module>.a(*(pAa_0 + 8L), (DFTI_CONFIG_PARAM)11, dfti_CONFIG_VALUE);
			int num;
			if (*(pAa_0 + 40L) < 0)
			{
				num = 0;
			}
			else
			{
				num = *(pAa_0 + 40L);
			}
			<Module>.a(*(pAa_0 + 8L), (DFTI_CONFIG_PARAM)27, num);
			float num2;
			if ((double)float_1 == 0.0)
			{
				num2 = (float)(1.0 / (double)((float)(*(pAa_0 + 32L))));
			}
			else
			{
				num2 = (float)((double)float_1);
			}
			float num3 = num2;
			<Module>.a(*(pAa_0 + 8L), (DFTI_CONFIG_PARAM)5, (double)num3);
			float num4;
			if ((double)float_0 == 0.0)
			{
				num4 = 1f;
			}
			else
			{
				num4 = float_0;
			}
			<Module>.a(*(pAa_0 + 8L), (DFTI_CONFIG_PARAM)4, (double)num4);
			result = <Module>.a(*(pAa_0 + 8L));
		}
		else
		{
			result = 0;
		}
		return result;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00062550 File Offset: 0x0005B150
	internal unsafe static int b(aa* pAa_0, float* pFloat_0, VecType vecType_0, float* pFloat_1)
	{
		float* pVoid_;
		if (*(pAa_0 + 36L) != 0 && (VecType)1 == vecType_0)
		{
			<Module>.a(pAa_0 + 16L, *(pAa_0 + 32L) * 2, 0f);
			float* ptr = *(pAa_0 + 24L);
			for (int i = 0; i < *(pAa_0 + 32L); i++)
			{
				*ptr = *pFloat_0;
				ptr += 4L / 4L;
				pFloat_0 += 4L / 4L;
				ptr += 4L / 4L;
			}
			pVoid_ = *(pAa_0 + 24L);
		}
		else
		{
			pVoid_ = pFloat_0;
		}
		int result;
		if (*(pAa_0 + 37L) != 0)
		{
			result = <Module>.a(*(pAa_0 + 8L), (void*)pVoid_);
		}
		else if (pFloat_1 != null)
		{
			result = <Module>.a(*(pAa_0 + 8L), (void*)pVoid_, pFloat_1);
		}
		else
		{
			result = 1;
		}
		return result;
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00062634 File Offset: 0x0005B234
	internal unsafe static int a(aa* pAa_0, float* pFloat_0, VecType vecType_0, float* pFloat_1)
	{
		float* pVoid_;
		if (*(pAa_0 + 36L) != 0 && (VecType)1 == vecType_0)
		{
			<Module>.a(pAa_0 + 16L, *(pAa_0 + 32L) * 2, 0f);
			float* ptr = *(pAa_0 + 24L);
			for (int i = 0; i < *(pAa_0 + 32L); i++)
			{
				*ptr = *pFloat_0;
				ptr += 4L / 4L;
				pFloat_0 += 4L / 4L;
				ptr += 4L / 4L;
			}
			pVoid_ = *(pAa_0 + 24L);
		}
		else
		{
			pVoid_ = pFloat_0;
		}
		int result;
		if (*(pAa_0 + 37L) != 0)
		{
			result = <Module>.b(*(pAa_0 + 8L), (void*)pVoid_);
		}
		else if (pFloat_1 != null)
		{
			result = <Module>.b(*(pAa_0 + 8L), (void*)pVoid_, pFloat_1);
		}
		else
		{
			result = 1;
		}
		return result;
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00001850 File Offset: 0x00000C50
	internal unsafe static ad* a(ac* pAc_0)
	{
		return <Module>.b2();
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00001764 File Offset: 0x00000B64
	internal unsafe static ad* b2()
	{
		<Module>.c((int*)(&<Module>.b6));
		if (<Module>.b6 == -1)
		{
			try
			{
				ay ay = 0L;
				cpblk(ref <Module>.b7 + 24, ref ay, 8);
			}
			catch
			{
				<Module>.a(ldftn(b), (void*)(&<Module>.b6));
				throw;
			}
			<Module>.a((int*)(&<Module>.b6));
		}
		return ref <Module>.b5;
	}

	// Token: 0x0600000C RID: 12 RVA: 0x000017D8 File Offset: 0x00000BD8
	internal unsafe static ac* c(ac* pAc_0)
	{
		<Module>.a(pAc_0, null);
		try
		{
			*pAc_0 = ref <Module>.b4;
		}
		catch
		{
			<Module>.a(ldftn(a), pAc_0);
			throw;
		}
		return pAc_0;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00062718 File Offset: 0x0005B318
	internal unsafe static void* a(ac* pAc_0, uint uint_0)
	{
		void* result;
		if ((uint_0 & 2U) != 0U)
		{
			<Module>.b(pAc_0, 376UL, (ulong)(*(pAc_0 - 8L)), ldftn(b));
			if ((uint_0 & 1U) != 0U)
			{
				<Module>.b(pAc_0 - 8L, (ulong)(*(pAc_0 - 8L) * 376L + 8L));
			}
			result = pAc_0 - 8L;
		}
		else
		{
			<Module>.b(pAc_0);
			if ((uint_0 & 1U) != 0U)
			{
				if ((uint_0 & 4U) == 0U)
				{
					<Module>.g(pAc_0);
				}
				else
				{
					<Module>.a(pAc_0, 376UL);
				}
			}
			result = pAc_0;
		}
		return result;
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00001824 File Offset: 0x00000C24
	internal unsafe static void b(ac* pAc_0)
	{
		<Module>.a(pAc_0);
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00001000 File Offset: 0x00000400
	internal static void b1()
	{
		<Module>.c(ref <Module>.b2);
		<Module>.a(ldftn(b0));
	}

	// Token: 0x06000010 RID: 16 RVA: 0x0001E1CC File Offset: 0x0001D5CC
	internal static void b0()
	{
		<Module>.b(ref <Module>.b2);
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00001838 File Offset: 0x00000C38
	internal unsafe static int a(ac* pAc_0)
	{
		<Module>.b(pAc_0);
		return 1;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x000019D8 File Offset: 0x00000DD8
	internal unsafe static uint e(ap* pAp_0)
	{
		return 5000;
	}

	// Token: 0x06000013 RID: 19 RVA: 0x000627B8 File Offset: 0x0005B3B8
	internal unsafe static void* d(ap* pAp_0)
	{
		return 0L;
	}

	// Token: 0x06000014 RID: 20 RVA: 0x000019B4 File Offset: 0x00000DB4
	internal unsafe static uint c(ap* pAp_0)
	{
		return 0;
	}

	// Token: 0x06000015 RID: 21 RVA: 0x000627D0 File Offset: 0x0005B3D0
	internal unsafe static int f(ap* pAp_0)
	{
		return *(pAp_0 + 332L) & 32;
	}

	// Token: 0x06000016 RID: 22 RVA: 0x000627F0 File Offset: 0x0005B3F0
	internal unsafe static int e(ap* pAp_0)
	{
		return *(pAp_0 + 332L) & 16;
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00062810 File Offset: 0x0005B410
	internal unsafe static int d(ap* pAp_0)
	{
		return *(pAp_0 + 332L) & 8;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00062830 File Offset: 0x0005B430
	internal unsafe static int c(ap* pAp_0)
	{
		return *(pAp_0 + 332L) & 4;
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00062850 File Offset: 0x0005B450
	internal unsafe static int b(ap* pAp_0)
	{
		return *(pAp_0 + 332L) & 2;
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00062870 File Offset: 0x0005B470
	internal unsafe static int a(ap* pAp_0)
	{
		return *(pAp_0 + 332L) & 1;
	}

	// Token: 0x0600001B RID: 27 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(au* pAu_0, at* pAt_0)
	{
	}

	// Token: 0x0600001C RID: 28 RVA: 0x000018FC File Offset: 0x00000CFC
	internal unsafe static void a(au* pAu_0)
	{
	}

	// Token: 0x0600001D RID: 29 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(au* pAu_0, av* pAv_0)
	{
	}

	// Token: 0x0600001E RID: 30 RVA: 0x000018D8 File Offset: 0x00000CD8
	internal unsafe static void g(void* pVoid_0)
	{
		<Module>.c(pVoid_0);
	}

	// Token: 0x0600001F RID: 31 RVA: 0x000620AD File Offset: 0x0005ACAD
	internal unsafe static exception* a(exception* pException_0, sbyte* pSbyte_0, int int_0)
	{
		*pException_0 = ref <Module>.d2;
		initblk(pException_0 + 8L, 0, 16L);
		*(pException_0 + 8L) = pSbyte_0;
		return pException_0;
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00001A24 File Offset: 0x00000E24
	internal unsafe static void a(exception* pException_0)
	{
		*pException_0 = ref <Module>.d2;
		<Module>.a(pException_0 + 8L);
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00062890 File Offset: 0x0005B490
	internal unsafe static void* a(exception* pException_0, uint uint_0)
	{
		void* result;
		if ((uint_0 & 2U) != 0U)
		{
			<Module>.b(pException_0, 24UL, (ulong)(*(pException_0 - 8L)), ldftn(a));
			if ((uint_0 & 1U) != 0U)
			{
				<Module>.b(pException_0 - 8L, (ulong)(*(pException_0 - 8L) * 24L + 8L));
			}
			result = pException_0 - 8L;
		}
		else
		{
			<Module>.a(pException_0);
			if ((uint_0 & 1U) != 0U)
			{
				<Module>.a(pException_0, 24UL);
			}
			result = pException_0;
		}
		return result;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00001A44 File Offset: 0x00000E44
	internal unsafe static bad_alloc* a(bad_alloc* pBad_alloc_0, sbyte* pSbyte_0)
	{
		<Module>.a(pBad_alloc_0, pSbyte_0, 1);
		try
		{
			*pBad_alloc_0 = ref <Module>.d1;
		}
		catch
		{
			<Module>.a(ldftn(a), pBad_alloc_0);
			throw;
		}
		return pBad_alloc_0;
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00062924 File Offset: 0x0005B524
	internal unsafe static void* a(bad_alloc* pBad_alloc_0, uint uint_0)
	{
		void* result;
		if ((uint_0 & 2U) != 0U)
		{
			<Module>.b(pBad_alloc_0, 24UL, (ulong)(*(pBad_alloc_0 - 8L)), ldftn(a));
			if ((uint_0 & 1U) != 0U)
			{
				<Module>.b(pBad_alloc_0 - 8L, (ulong)(*(pBad_alloc_0 - 8L) * 24L + 8L));
			}
			result = pBad_alloc_0 - 8L;
		}
		else
		{
			<Module>.a(pBad_alloc_0);
			if ((uint_0 & 1U) != 0U)
			{
				<Module>.a(pBad_alloc_0, 24UL);
			}
			result = pBad_alloc_0;
		}
		return result;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00001A90 File Offset: 0x00000E90
	internal unsafe static void a(bad_alloc* pBad_alloc_0)
	{
		<Module>.a(pBad_alloc_0);
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00001AA4 File Offset: 0x00000EA4
	internal unsafe static bad_array_new_length* b(bad_array_new_length* pBad_array_new_length_0)
	{
		<Module>.a(pBad_array_new_length_0, ref <Module>.co);
		try
		{
			*pBad_array_new_length_0 = ref <Module>.d0;
		}
		catch
		{
			<Module>.a(ldftn(a), pBad_array_new_length_0);
			throw;
		}
		return pBad_array_new_length_0;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x000629B8 File Offset: 0x0005B5B8
	internal unsafe static void* a(bad_array_new_length* pBad_array_new_length_0, uint uint_0)
	{
		void* result;
		if ((uint_0 & 2U) != 0U)
		{
			<Module>.b(pBad_array_new_length_0, 24UL, (ulong)(*(pBad_array_new_length_0 - 8L)), ldftn(a));
			if ((uint_0 & 1U) != 0U)
			{
				<Module>.b(pBad_array_new_length_0 - 8L, (ulong)(*(pBad_array_new_length_0 - 8L) * 24L + 8L));
			}
			result = pBad_array_new_length_0 - 8L;
		}
		else
		{
			<Module>.a(pBad_array_new_length_0);
			if ((uint_0 & 1U) != 0U)
			{
				<Module>.a(pBad_array_new_length_0, 24UL);
			}
			result = pBad_array_new_length_0;
		}
		return result;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x00002FC0 File Offset: 0x000023C0
	internal unsafe static void a(bad_array_new_length* pBad_array_new_length_0)
	{
		<Module>.a(pBad_array_new_length_0);
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00001AF0 File Offset: 0x00000EF0
	internal unsafe static void bz()
	{
		bad_array_new_length bad_array_new_length;
		<Module>.b(ref bad_array_new_length);
		<Module>.a((void*)(&bad_array_new_length), (bb*)(&<Module>.dx));
	}

	// Token: 0x06000029 RID: 41 RVA: 0x00001B14 File Offset: 0x00000F14
	internal unsafe static void* j(ulong ulong_0)
	{
		return <Module>.a(ulong_0);
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00062A4C File Offset: 0x0005B64C
	internal unsafe static void a(void** ppVoid_0, ulong* pUlong_0)
	{
		*pUlong_0 += 39L;
		ulong* ptr = *ppVoid_0;
		ulong num = *(ptr + -8L);
		ulong num2 = *ppVoid_0 - num;
		if (num2 < 8L || num2 > 39L)
		{
			<Module>.a(null, null, null, 0U, 0UL);
		}
		*ppVoid_0 = num;
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00001B78 File Offset: 0x00000F78
	internal unsafe static void a(_Container_base0* p_Container_base0_0)
	{
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00001B88 File Offset: 0x00000F88
	internal unsafe static _Fake_proxy_ptr_impl* a(_Fake_proxy_ptr_impl* p_Fake_proxy_ptr_impl_0, _Fake_allocator* p_Fake_allocator_0, _Container_base0* p_Container_base0_0)
	{
		return p_Fake_proxy_ptr_impl_0;
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00001B98 File Offset: 0x00000F98
	internal unsafe static void a(_Fake_proxy_ptr_impl* p_Fake_proxy_ptr_impl_0)
	{
	}

	// Token: 0x0600002E RID: 46 RVA: 0x0000285C File Offset: 0x00001C5C
	internal unsafe static void a(int int_0, a3* pA3_0, a3* pA3_1, a3* pA3_2, a3* pA3_3, int* pInt_0)
	{
		int num = int_0;
		int num2 = int_0;
		int num3 = int_0;
		int num4 = int_0 * 2;
		Struct1 @struct;
		allocator<_MKL_Complex16> allocator<_MKL_Complex16>;
		<Module>.a(ref @struct, (long)num4, <Module>.a(ref allocator<_MKL_Complex16>));
		try
		{
			Struct0 struct2;
			allocator<double> allocator<double>;
			<Module>.a(ref struct2, (long)num4, <Module>.a(ref allocator<double>));
			try
			{
				<Module>.a((sbyte*)(&<Module>.cq), (sbyte*)(&<Module>.cp), (int*)(&int_0), pA3_0, (int*)(&num), pA3_1, pA3_2, (int*)(&num2), pA3_3, (int*)(&num3), <Module>.e(ref @struct), (int*)(&num4), <Module>.f(ref struct2), pInt_0);
			}
			catch
			{
				<Module>.a(ldftn(e), (void*)(&struct2));
				throw;
			}
			<Module>.e(ref struct2);
		}
		catch
		{
			<Module>.a(ldftn(d), (void*)(&@struct));
			throw;
		}
		<Module>.d(ref @struct);
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00062AC4 File Offset: 0x0005B6C4
	internal unsafe static double a(a4* pA4_0, int int_0)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		double result;
		try
		{
			double num = 0.0;
			for (int i = 0; i < int_0; i++)
			{
				double num2 = <Module>.b(*(double*)(pA4_0 + (long)i * 16L / (long)sizeof(a4)) * *(double*)(pA4_0 + (long)i * 16L / (long)sizeof(a4)) + *(double*)(pA4_0 + (long)i * 16L / (long)sizeof(a4) + 8L / (long)sizeof(a4)) * *(double*)(pA4_0 + (long)i * 16L / (long)sizeof(a4) + 8L / (long)sizeof(a4)));
				if (num < num2)
				{
					num = num2;
				}
			}
			result = num;
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
		return result;
	}

	// Token: 0x06000030 RID: 48 RVA: 0x00062B88 File Offset: 0x0005B788
	internal unsafe static void a(double* pDouble_0, double* pDouble_1, double* pDouble_2, int int_0)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			for (int i = 0; i <= int_0 / 2; i++)
			{
				pDouble_2[(long)(i * 2) * 8L / 8L] = pDouble_0[(long)i * 8L / 8L];
				pDouble_2[(long)(i * 2 + 1) * 8L / 8L] = 0.0;
			}
			<Module>.c(pDouble_2, pDouble_2, &int_0);
			for (int i = int_0 / 2 + 1; i < int_0; i++)
			{
				pDouble_2[(long)i * 8L / 8L] = -pDouble_2[(long)i * 8L / 8L];
			}
			pDouble_2[0L / 8L] = 0.0;
			pDouble_2[(long)(int_0 / 2) * 8L / 8L] = 0.0;
			<Module>.a(pDouble_2, pDouble_2, &int_0);
			for (int i = 0; i <= int_0 / 2; i++)
			{
				pDouble_1[(long)i * 8L / 8L] = pDouble_2[(long)(i * 2 + 1) * 8L / 8L];
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00001BA8 File Offset: 0x00000FA8
	internal unsafe static int a(double double_0, Complex[] complex_0, Complex[] complex_1, int* pInt_0)
	{
		int num = complex_0.Length;
		for (int i = 0; i < num; i++)
		{
			if (<Module>.a(complex_0[i].Real - complex_1[i].Real) + <Module>.a(complex_0[i].Imaginary - complex_1[i].Imaginary) > double_0)
			{
				*pInt_0 = i;
				return 0;
			}
		}
		return 1;
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00002240 File Offset: 0x00001640
	internal unsafe static double* f(Struct0* pStruct0_0)
	{
		return <Module>.d(*pStruct0_0);
	}

	// Token: 0x06000033 RID: 51 RVA: 0x000025F4 File Offset: 0x000019F4
	internal unsafe static void e(Struct0* pStruct0_0)
	{
		<Module>.d(pStruct0_0);
	}

	// Token: 0x06000034 RID: 52 RVA: 0x0000281C File Offset: 0x00001C1C
	internal unsafe static Struct0* a(Struct0* pStruct0_0, ulong ulong_0, allocator<double>* pAllocator<double>_0)
	{
		_One_then_variadic_args_t one_then_variadic_args_t_;
		<Module>.a(pStruct0_0, one_then_variadic_args_t_, pAllocator<double>_0);
		<Module>.e(pStruct0_0, ulong_0);
		return pStruct0_0;
	}

	// Token: 0x06000035 RID: 53 RVA: 0x00001C9C File Offset: 0x0000109C
	internal unsafe static allocator<double>* a(allocator<double>* pAllocator<double>_0)
	{
		return pAllocator<double>_0;
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00002258 File Offset: 0x00001658
	internal unsafe static a3* e(Struct1* pStruct1_0)
	{
		return <Module>.b(*pStruct1_0);
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00002608 File Offset: 0x00001A08
	internal unsafe static void d(Struct1* pStruct1_0)
	{
		<Module>.c(pStruct1_0);
	}

	// Token: 0x06000038 RID: 56 RVA: 0x0000283C File Offset: 0x00001C3C
	internal unsafe static Struct1* a(Struct1* pStruct1_0, ulong ulong_0, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		_One_then_variadic_args_t one_then_variadic_args_t_;
		<Module>.a(pStruct1_0, one_then_variadic_args_t_, pAllocator<_MKL_Complex16>_0);
		<Module>.e(pStruct1_0, ulong_0);
		return pStruct1_0;
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00001CAC File Offset: 0x000010AC
	internal unsafe static allocator<_MKL_Complex16>* a(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		return pAllocator<_MKL_Complex16>_0;
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00001CBC File Offset: 0x000010BC
	internal unsafe static double* d(double* pDouble_0)
	{
		return pDouble_0;
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00002270 File Offset: 0x00001670
	internal unsafe static Struct2* a(Struct2* pStruct2_0, _One_then_variadic_args_t _One_then_variadic_args_t_0, allocator<double>* pAllocator<double>_0)
	{
		<Module>.b(pAllocator<double>_0);
		<Module>.a(pStruct2_0);
		return pStruct2_0;
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00062CBC File Offset: 0x0005B8BC
	internal unsafe static void e(Struct0* pStruct0_0, ulong ulong_0)
	{
		allocator<double>* pAllocator<double>_ = <Module>.c(pStruct0_0);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		_Fake_proxy_ptr_impl fake_proxy_ptr_impl;
		_Fake_allocator fake_allocator2;
		<Module>.a(ref fake_proxy_ptr_impl, ref fake_allocator2, pStruct0_0);
		if (ulong_0 != null)
		{
			<Module>.d(pStruct0_0, ulong_0);
			Struct5 @struct = pStruct0_0;
			try
			{
				*(pStruct0_0 + 8L) = <Module>.a(*pStruct0_0, ulong_0, pAllocator<double>_);
				@struct = 0L;
			}
			catch
			{
				<Module>.a(ldftn(a), (void*)(&@struct));
				throw;
			}
			<Module>.a(ref @struct);
		}
		<Module>.a(ref fake_proxy_ptr_impl);
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00001CCC File Offset: 0x000010CC
	internal unsafe static a3* b(a3* pA3_0)
	{
		return pA3_0;
	}

	// Token: 0x0600003E RID: 62 RVA: 0x0000228C File Offset: 0x0000168C
	internal unsafe static Struct3* a(Struct3* pStruct3_0, _One_then_variadic_args_t _One_then_variadic_args_t_0, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		<Module>.b(pAllocator<_MKL_Complex16>_0);
		<Module>.a(pStruct3_0);
		return pStruct3_0;
	}

	// Token: 0x0600003F RID: 63 RVA: 0x00062D50 File Offset: 0x0005B950
	internal unsafe static void e(Struct1* pStruct1_0, ulong ulong_0)
	{
		allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_ = <Module>.b(pStruct1_0);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		_Fake_proxy_ptr_impl fake_proxy_ptr_impl;
		_Fake_allocator fake_allocator2;
		<Module>.a(ref fake_proxy_ptr_impl, ref fake_allocator2, pStruct1_0);
		if (ulong_0 != null)
		{
			<Module>.d(pStruct1_0, ulong_0);
			Struct7 @struct = pStruct1_0;
			try
			{
				*(pStruct1_0 + 8L) = <Module>.a(*pStruct1_0, ulong_0, pAllocator<_MKL_Complex16>_);
				@struct = 0L;
			}
			catch
			{
				<Module>.a(ldftn(a), (void*)(&@struct));
				throw;
			}
			<Module>.a(ref @struct);
		}
		<Module>.a(ref fake_proxy_ptr_impl);
	}

	// Token: 0x06000040 RID: 64 RVA: 0x00062DE4 File Offset: 0x0005B9E4
	internal unsafe static void d(Struct0* pStruct0_0)
	{
		allocator<double>* pAllocator<double>_ = <Module>.c(pStruct0_0);
		double** ptr = pStruct0_0 + 8L;
		double** ptr2 = pStruct0_0 + 16L;
		<Module>.a(pStruct0_0);
		if (*pStruct0_0 != 0L)
		{
			<Module>.a(*pStruct0_0, *ptr, pAllocator<double>_);
			<Module>.a(pAllocator<double>_, *pStruct0_0, *ptr2 - *pStruct0_0 >> 3);
			*pStruct0_0 = 0L;
			*ptr = 0L;
			*ptr2 = 0L;
		}
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00062E5C File Offset: 0x0005BA5C
	internal unsafe static void c(Struct1* pStruct1_0)
	{
		allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_ = <Module>.b(pStruct1_0);
		a3** ptr = pStruct1_0 + 8L;
		a3** ptr2 = pStruct1_0 + 16L;
		<Module>.a(pStruct1_0);
		if (*pStruct1_0 != 0L)
		{
			<Module>.a(*pStruct1_0, *ptr, pAllocator<_MKL_Complex16>_);
			<Module>.a(pAllocator<_MKL_Complex16>_, *pStruct1_0, *ptr2 - *pStruct1_0 >> 4);
			*pStruct1_0 = 0L;
			*ptr = 0L;
			*ptr2 = 0L;
		}
	}

	// Token: 0x06000042 RID: 66 RVA: 0x00001CDC File Offset: 0x000010DC
	internal unsafe static allocator<double>* b(allocator<double>* pAllocator<double>_0)
	{
		return pAllocator<double>_0;
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00002478 File Offset: 0x00001878
	internal unsafe static double* a(double* pDouble_0, ulong ulong_0, allocator<double>* pAllocator<double>_0)
	{
		double* ptr = <Module>.c(pDouble_0);
		double* ptr2 = ptr;
		<Module>.b(ptr2, ptr2 + ulong_0 * 8UL / 8UL);
		return pDouble_0 + ulong_0 * 8UL / 8UL;
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00001CEC File Offset: 0x000010EC
	internal unsafe static allocator<_MKL_Complex16>* b(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		return pAllocator<_MKL_Complex16>_0;
	}

	// Token: 0x06000045 RID: 69 RVA: 0x000024C8 File Offset: 0x000018C8
	internal unsafe static a3* a(a3* pA3_0, ulong ulong_0, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		Struct9 @struct;
		<Module>.a(ref @struct, pA3_0, pAllocator<_MKL_Complex16>_0);
		a3* result;
		try
		{
			while (0UL < ulong_0)
			{
				<Module>.c(ref @struct);
				ulong_0 -= 1UL;
			}
			result = <Module>.b(ref @struct);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&@struct));
			throw;
		}
		<Module>.a(ref @struct);
		return result;
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00001CFC File Offset: 0x000010FC
	internal unsafe static void a(double* pDouble_0, double* pDouble_1, allocator<double>* pAllocator<double>_0)
	{
	}

	// Token: 0x06000047 RID: 71 RVA: 0x00001D0C File Offset: 0x0000110C
	internal unsafe static void a(a3* pA3_0, a3* pA3_1, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
	}

	// Token: 0x06000048 RID: 72 RVA: 0x000620DB File Offset: 0x0005ACDB
	internal unsafe static Struct4* a(Struct4* pStruct4_0)
	{
		*pStruct4_0 = 0L;
		*(pStruct4_0 + 8L) = 0L;
		*(pStruct4_0 + 16L) = 0L;
		return pStruct4_0;
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00002534 File Offset: 0x00001934
	internal unsafe static void a(Struct5* pStruct5_0)
	{
		if (*pStruct5_0 != 0L)
		{
			<Module>.d(*pStruct5_0);
		}
	}

	// Token: 0x0600004A RID: 74 RVA: 0x000022A8 File Offset: 0x000016A8
	internal unsafe static allocator<double>* c(Struct0* pStruct0_0)
	{
		return <Module>.a(pStruct0_0);
	}

	// Token: 0x0600004B RID: 75 RVA: 0x000026C4 File Offset: 0x00001AC4
	internal unsafe static void d(Struct0* pStruct0_0, ulong ulong_0)
	{
		if (ulong_0 > <Module>.e(pStruct0_0))
		{
			<Module>.by();
		}
		<Module>.a(pStruct0_0, ulong_0);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x000022C0 File Offset: 0x000016C0
	internal unsafe static void a(allocator<double>* pAllocator<double>_0, double* pDouble_0, ulong ulong_0)
	{
		<Module>.c(pDouble_0, ulong_0 * 8L);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x000620DB File Offset: 0x0005ACDB
	internal unsafe static Struct6* a(Struct6* pStruct6_0)
	{
		*pStruct6_0 = 0L;
		*(pStruct6_0 + 8L) = 0L;
		*(pStruct6_0 + 16L) = 0L;
		return pStruct6_0;
	}

	// Token: 0x0600004E RID: 78 RVA: 0x0000254C File Offset: 0x0000194C
	internal unsafe static void a(Struct7* pStruct7_0)
	{
		if (*pStruct7_0 != 0L)
		{
			<Module>.c(*pStruct7_0);
		}
	}

	// Token: 0x0600004F RID: 79 RVA: 0x000022D8 File Offset: 0x000016D8
	internal unsafe static allocator<_MKL_Complex16>* b(Struct1* pStruct1_0)
	{
		return <Module>.a(pStruct1_0);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x000026E8 File Offset: 0x00001AE8
	internal unsafe static void d(Struct1* pStruct1_0, ulong ulong_0)
	{
		if (ulong_0 > <Module>.e(pStruct1_0))
		{
			<Module>.bx();
		}
		<Module>.a(pStruct1_0, ulong_0);
	}

	// Token: 0x06000051 RID: 81 RVA: 0x000022F0 File Offset: 0x000016F0
	internal unsafe static void a(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0, a3* pA3_0, ulong ulong_0)
	{
		<Module>.c(pA3_0, ulong_0 * 16L);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x00001D64 File Offset: 0x00001164
	internal unsafe static double* c(double* pDouble_0)
	{
		return pDouble_0;
	}

	// Token: 0x06000053 RID: 83 RVA: 0x00001D88 File Offset: 0x00001188
	internal unsafe static double* b(double* pDouble_0, double* pDouble_1)
	{
		sbyte* ptr = <Module>.c(ref pDouble_0);
		sbyte* ptr2 = <Module>.c(ref pDouble_1);
		<Module>.a(ptr, 0, ptr2 - ptr);
		return pDouble_1;
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00001D74 File Offset: 0x00001174
	internal unsafe static double* c(double** ppDouble_0)
	{
		return *ppDouble_0;
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00062ED4 File Offset: 0x0005BAD4
	internal unsafe static void c(Struct8* pStruct8_0)
	{
		<Module>.a(*(pStruct8_0 + 16L), <Module>.c(*(pStruct8_0 + 8L)));
		*(pStruct8_0 + 8L) = *(pStruct8_0 + 8L) + 8L;
	}

	// Token: 0x06000056 RID: 86 RVA: 0x00062F28 File Offset: 0x0005BB28
	internal unsafe static void c(Struct9* pStruct9_0)
	{
		<Module>.a(*(pStruct9_0 + 16L), <Module>.a(*(pStruct9_0 + 8L)));
		*(pStruct9_0 + 8L) = *(pStruct9_0 + 8L) + 16L;
	}

	// Token: 0x06000057 RID: 87 RVA: 0x00001DB4 File Offset: 0x000011B4
	internal unsafe static void c(void* pVoid_0, ulong ulong_0)
	{
		if (ulong_0 >= 4096UL)
		{
			<Module>.a(ref pVoid_0, ref ulong_0);
		}
		<Module>.a(pVoid_0, ulong_0);
	}

	// Token: 0x06000058 RID: 88 RVA: 0x00062F7C File Offset: 0x0005BB7C
	internal unsafe static a3* b(Struct9* pStruct9_0)
	{
		*pStruct9_0 = *(pStruct9_0 + 8L);
		return *(pStruct9_0 + 8L);
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00062113 File Offset: 0x0005AD13
	internal unsafe static void a(Struct9* pStruct9_0)
	{
		<Module>.a(*pStruct9_0, *(pStruct9_0 + 8L), *(pStruct9_0 + 16L));
	}

	// Token: 0x0600005A RID: 90 RVA: 0x00062134 File Offset: 0x0005AD34
	internal unsafe static Struct9* a(Struct9* pStruct9_0, a3* pA3_0, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		*pStruct9_0 = pA3_0;
		*(pStruct9_0 + 8L) = pA3_0;
		*(pStruct9_0 + 16L) = pAllocator<_MKL_Complex16>_0;
		return pStruct9_0;
	}

	// Token: 0x0600005B RID: 91 RVA: 0x00062FA8 File Offset: 0x0005BBA8
	internal unsafe static double* b(Struct8* pStruct8_0)
	{
		*pStruct8_0 = *(pStruct8_0 + 8L);
		return *(pStruct8_0 + 8L);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x00062154 File Offset: 0x0005AD54
	internal unsafe static void a(Struct8* pStruct8_0)
	{
		<Module>.a(*pStruct8_0, *(pStruct8_0 + 8L), *(pStruct8_0 + 16L));
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00062134 File Offset: 0x0005AD34
	internal unsafe static Struct8* a(Struct8* pStruct8_0, double* pDouble_0, allocator<double>* pAllocator<double>_0)
	{
		*pStruct8_0 = pDouble_0;
		*(pStruct8_0 + 8L) = pDouble_0;
		*(pStruct8_0 + 16L) = pAllocator<double>_0;
		return pStruct8_0;
	}

	// Token: 0x0600005E RID: 94 RVA: 0x00001E94 File Offset: 0x00001294
	internal unsafe static allocator<double>* a(Struct2* pStruct2_0)
	{
		return pStruct2_0;
	}

	// Token: 0x0600005F RID: 95 RVA: 0x00001EA4 File Offset: 0x000012A4
	internal unsafe static void by()
	{
		<Module>.c((sbyte*)(&<Module>.cr));
	}

	// Token: 0x06000060 RID: 96 RVA: 0x00062FD4 File Offset: 0x0005BBD4
	internal unsafe static void a(Struct0* pStruct0_0, ulong ulong_0)
	{
		double** ptr = pStruct0_0 + 8L;
		double** ptr2 = pStruct0_0 + 16L;
		double* ptr3 = <Module>.a(<Module>.c(pStruct0_0), ref ulong_0);
		*pStruct0_0 = ptr3;
		*ptr = ptr3;
		*ptr2 = ptr3 + ulong_0 * 8UL;
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00002564 File Offset: 0x00001964
	internal unsafe static ulong e(Struct0* pStruct0_0)
	{
		ulong num = <Module>.a(<Module>.d(pStruct0_0));
		ulong num2 = <Module>.bw();
		return *<Module>.b(ref num2, ref num);
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00001EBC File Offset: 0x000012BC
	internal unsafe static allocator<_MKL_Complex16>* a(Struct3* pStruct3_0)
	{
		return pStruct3_0;
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00001ECC File Offset: 0x000012CC
	internal unsafe static void bx()
	{
		<Module>.c((sbyte*)(&<Module>.cr));
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00063024 File Offset: 0x0005BC24
	internal unsafe static void a(Struct1* pStruct1_0, ulong ulong_0)
	{
		a3** ptr = pStruct1_0 + 8L;
		a3** ptr2 = pStruct1_0 + 16L;
		a3* ptr3 = <Module>.a(<Module>.b(pStruct1_0), ref ulong_0);
		*pStruct1_0 = ptr3;
		*ptr = ptr3;
		*ptr2 = ptr3 + ulong_0 * 16UL;
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00002590 File Offset: 0x00001990
	internal unsafe static ulong e(Struct1* pStruct1_0)
	{
		ulong num = <Module>.a(<Module>.d(pStruct1_0));
		ulong num2 = <Module>.bw();
		return *<Module>.b(ref num2, ref num);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00063074 File Offset: 0x0005BC74
	internal unsafe static void a(allocator<double>* pAllocator<double>_0, double* pDouble_0)
	{
		initblk(<Module>.a(8UL, pDouble_0), 0, 8L);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00001F00 File Offset: 0x00001300
	internal unsafe static a3* a(a3* pA3_0)
	{
		return pA3_0;
	}

	// Token: 0x06000068 RID: 104 RVA: 0x00062175 File Offset: 0x0005AD75
	internal unsafe static void a(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0, a3* pA3_0)
	{
		initblk(<Module>.a(16UL, pA3_0), 0, 16L);
	}

	// Token: 0x06000069 RID: 105 RVA: 0x0000261C File Offset: 0x00001A1C
	internal unsafe static double* a(allocator<double>* pAllocator<double>_0, ulong* pUlong_0)
	{
		return <Module>.a(pAllocator<double>_0, *pUlong_0);
	}

	// Token: 0x0600006A RID: 106 RVA: 0x00001F2C File Offset: 0x0000132C
	internal static long bw()
	{
		return long.MaxValue;
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00001F50 File Offset: 0x00001350
	internal unsafe static ulong* b(ulong* pUlong_0, ulong* pUlong_1)
	{
		return (*pUlong_1 >= *pUlong_0) ? pUlong_0 : pUlong_1;
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00002634 File Offset: 0x00001A34
	internal unsafe static a3* a(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0, ulong* pUlong_0)
	{
		return <Module>.a(pAllocator<_MKL_Complex16>_0, *pUlong_0);
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00001F6C File Offset: 0x0000136C
	internal unsafe static ulong a(allocator<double>* pAllocator<double>_0)
	{
		return 2305843009213693951L;
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00002368 File Offset: 0x00001768
	internal unsafe static allocator<double>* d(Struct0* pStruct0_0)
	{
		return <Module>.a(pStruct0_0);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x00001F84 File Offset: 0x00001384
	internal unsafe static ulong a(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		return 1152921504606846975L;
	}

	// Token: 0x06000070 RID: 112 RVA: 0x00002380 File Offset: 0x00001780
	internal unsafe static allocator<_MKL_Complex16>* d(Struct1* pStruct1_0)
	{
		return <Module>.a(pStruct1_0);
	}

	// Token: 0x06000071 RID: 113 RVA: 0x00001F9C File Offset: 0x0000139C
	internal unsafe static allocator<double>* a(Struct2* pStruct2_0)
	{
		return pStruct2_0;
	}

	// Token: 0x06000072 RID: 114 RVA: 0x000025BC File Offset: 0x000019BC
	internal unsafe static double* a(allocator<double>* pAllocator<double>_0, ulong ulong_0)
	{
		return <Module>.h(<Module>.i(ulong_0));
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00001FAC File Offset: 0x000013AC
	internal unsafe static allocator<_MKL_Complex16>* a(Struct3* pStruct3_0)
	{
		return pStruct3_0;
	}

	// Token: 0x06000074 RID: 116 RVA: 0x000025D8 File Offset: 0x000019D8
	internal unsafe static a3* a(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0, ulong ulong_0)
	{
		return <Module>.h(<Module>.g(ulong_0));
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00001FBC File Offset: 0x000013BC
	internal static ulong i(ulong ulong_0)
	{
		if (ulong_0 > 2305843009213693951L)
		{
			<Module>.bz();
		}
		return ulong_0 * 8L;
	}

	// Token: 0x06000076 RID: 118 RVA: 0x0006309C File Offset: 0x0005BC9C
	internal unsafe static void* h(ulong ulong_0)
	{
		void* result;
		if (ulong_0 == null)
		{
			result = null;
		}
		else if (ulong_0 >= 4096L)
		{
			result = <Module>.f(ulong_0);
		}
		else
		{
			result = <Module>.j(ulong_0);
		}
		return result;
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00001FEC File Offset: 0x000013EC
	internal static ulong g(ulong ulong_0)
	{
		if (ulong_0 > 1152921504606846975L)
		{
			<Module>.bz();
		}
		return ulong_0 * 16L;
	}

	// Token: 0x06000078 RID: 120 RVA: 0x000630D8 File Offset: 0x0005BCD8
	internal unsafe static void* f(ulong ulong_0)
	{
		ulong num = ulong_0 + 39L;
		if (num <= ulong_0)
		{
			<Module>.bz();
		}
		ulong num2 = <Module>.j(num);
		if (num2 == null)
		{
			<Module>.a(null, null, null, 0U, 0UL);
		}
		void* ptr = num2 + 39L & -32L;
		*(ptr + -8L) = num2;
		return ptr;
	}

	// Token: 0x06000079 RID: 121 RVA: 0x000019EC File Offset: 0x00000DEC
	internal unsafe static void* a(ulong ulong_0, void* pVoid_0)
	{
		return pVoid_0;
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00002078 File Offset: 0x00001478
	internal static int bv()
	{
		return 0;
	}

	// Token: 0x0600007B RID: 123 RVA: 0x00063154 File Offset: 0x0005BD54
	internal unsafe static void b(int int_0, double* pDouble_0)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			pDouble_0 -= 8L;
			int num = 4;
			int num2 = 2;
			int num3 = 1 << int_0;
			for (int i = 4; i <= num3; i += 2)
			{
				if (num - i > 0)
				{
					double num4 = *(pDouble_0 + (long)i * 8L);
					*(pDouble_0 + (long)i * 8L) = *(pDouble_0 + (long)num * 8L);
					*(pDouble_0 + (long)num * 8L) = num4;
				}
				num -= 2;
				if (num - num2 <= 0)
				{
					num = i * 2;
					num2 = i;
				}
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
	}

	// Token: 0x0600007C RID: 124 RVA: 0x00063214 File Offset: 0x0005BE14
	internal unsafe static void a(int int_0, double* pDouble_0)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			pDouble_0 -= 8L;
			int num = 1 << int_0;
			be be;
			*(ref be + 4) = num;
			for (int i = 2; i <= int_0; i++)
			{
				*(ref be + (long)i * 4L) = *(ref be + (long)(i - 1) * 4L) / 2;
			}
			for (int i = int_0 + 1; i <= 30; i++)
			{
				*(ref be + (long)i * 4L) = 2;
			}
			int num2 = 2;
			bf bf;
			*(ref bf + 4) = 2;
			while (*(ref bf + 4) <= *(ref be + 120L))
			{
				*(ref bf + 8L) = *(ref bf + 4);
				while (*(ref bf + 8L) <= *(ref be + 116L))
				{
					*(ref bf + 12L) = *(ref bf + 8L);
					while (*(ref bf + 12L) <= *(ref be + 112L))
					{
						*(ref bf + 16L) = *(ref bf + 12L);
						while (*(ref bf + 16L) <= *(ref be + 108L))
						{
							*(ref bf + 20L) = *(ref bf + 16L);
							while (*(ref bf + 20L) <= *(ref be + 104L))
							{
								*(ref bf + 24L) = *(ref bf + 20L);
								while (*(ref bf + 24L) <= *(ref be + 100L))
								{
									*(ref bf + 28L) = *(ref bf + 24L);
									while (*(ref bf + 28L) <= *(ref be + 96L))
									{
										*(ref bf + 32L) = *(ref bf + 28L);
										while (*(ref bf + 32L) <= *(ref be + 92L))
										{
											*(ref bf + 36L) = *(ref bf + 32L);
											while (*(ref bf + 36L) <= *(ref be + 88L))
											{
												*(ref bf + 40L) = *(ref bf + 36L);
												while (*(ref bf + 40L) <= *(ref be + 84L))
												{
													*(ref bf + 44L) = *(ref bf + 40L);
													while (*(ref bf + 44L) <= *(ref be + 80L))
													{
														*(ref bf + 48L) = *(ref bf + 44L);
														while (*(ref bf + 48L) <= *(ref be + 76L))
														{
															*(ref bf + 52L) = *(ref bf + 48L);
															while (*(ref bf + 52L) <= *(ref be + 72L))
															{
																*(ref bf + 56L) = *(ref bf + 52L);
																while (*(ref bf + 56L) <= *(ref be + 68L))
																{
																	*(ref bf + 60L) = *(ref bf + 56L);
																	while (*(ref bf + 60L) <= *(ref be + 64L))
																	{
																		<Module>.a(pDouble_0, ref bf, ref be, &num2);
																		*(ref bf + 60L) = *(ref bf + 60L) + *(ref be + 68L);
																	}
																	*(ref bf + 56L) = *(ref bf + 56L) + *(ref be + 72L);
																}
																*(ref bf + 52L) = *(ref bf + 52L) + *(ref be + 76L);
															}
															*(ref bf + 48L) = *(ref bf + 48L) + *(ref be + 80L);
														}
														*(ref bf + 44L) = *(ref bf + 44L) + *(ref be + 84L);
													}
													*(ref bf + 40L) = *(ref bf + 40L) + *(ref be + 88L);
												}
												*(ref bf + 36L) = *(ref bf + 36L) + *(ref be + 92L);
											}
											*(ref bf + 32L) = *(ref bf + 32L) + *(ref be + 96L);
										}
										*(ref bf + 28L) = *(ref bf + 28L) + *(ref be + 100L);
									}
									*(ref bf + 24L) = *(ref bf + 24L) + *(ref be + 104L);
								}
								*(ref bf + 20L) = *(ref bf + 20L) + *(ref be + 108L);
							}
							*(ref bf + 16L) = *(ref bf + 16L) + *(ref be + 112L);
						}
						*(ref bf + 12L) = *(ref bf + 12L) + *(ref be + 116L);
					}
					*(ref bf + 8L) = *(ref bf + 8L) + *(ref be + 120L);
				}
				*(ref bf + 4) = *(ref bf + 4) + 2;
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00063890 File Offset: 0x0005C490
	internal unsafe static void a(double* pDouble_0, int* pInt_0, int* pInt_1, int* pInt_2)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			int num = *pInt_2;
			*(pInt_0 + 64L) = *(pInt_0 + 60L);
			while (*(pInt_0 + 64L) <= *(pInt_1 + 60L))
			{
				*(pInt_0 + 68L) = *(pInt_0 + 64L);
				while (*(pInt_0 + 68L) <= *(pInt_1 + 56L))
				{
					*(pInt_0 + 72L) = *(pInt_0 + 68L);
					while (*(pInt_0 + 72L) <= *(pInt_1 + 52L))
					{
						*(pInt_0 + 76L) = *(pInt_0 + 72L);
						while (*(pInt_0 + 76L) <= *(pInt_1 + 48L))
						{
							*(pInt_0 + 80L) = *(pInt_0 + 76L);
							while (*(pInt_0 + 80L) <= *(pInt_1 + 44L))
							{
								*(pInt_0 + 84L) = *(pInt_0 + 80L);
								while (*(pInt_0 + 84L) <= *(pInt_1 + 40L))
								{
									*(pInt_0 + 88L) = *(pInt_0 + 84L);
									while (*(pInt_0 + 88L) <= *(pInt_1 + 36L))
									{
										*(pInt_0 + 92L) = *(pInt_0 + 88L);
										while (*(pInt_0 + 92L) <= *(pInt_1 + 32L))
										{
											*(pInt_0 + 96L) = *(pInt_0 + 92L);
											while (*(pInt_0 + 96L) <= *(pInt_1 + 28L))
											{
												*(pInt_0 + 100L) = *(pInt_0 + 96L);
												while (*(pInt_0 + 100L) <= *(pInt_1 + 24L))
												{
													*(pInt_0 + 104L) = *(pInt_0 + 100L);
													while (*(pInt_0 + 104L) <= *(pInt_1 + 20L))
													{
														*(pInt_0 + 108L) = *(pInt_0 + 104L);
														while (*(pInt_0 + 108L) <= *(pInt_1 + 16L))
														{
															*(pInt_0 + 112L) = *(pInt_0 + 108L);
															while (*(pInt_0 + 112L) <= *(pInt_1 + 12L))
															{
																*(pInt_0 + 116L) = *(pInt_0 + 112L);
																while (*(pInt_0 + 116L) <= *(pInt_1 + 8L))
																{
																	for (int i = *(pInt_0 + 116L); i <= *(pInt_1 + 4L); i += *(pInt_1 + 8L))
																	{
																		if (num - i < 0)
																		{
																			double num2 = *(pDouble_0 + (long)(num - 1) * 8L);
																			*(pDouble_0 + (long)(num - 1) * 8L) = *(pDouble_0 + (long)(i - 1) * 8L);
																			*(pDouble_0 + (long)(i - 1) * 8L) = num2;
																			num2 = *(pDouble_0 + (long)num * 8L);
																			*(pDouble_0 + (long)num * 8L) = *(pDouble_0 + (long)i * 8L);
																			*(pDouble_0 + (long)i * 8L) = num2;
																		}
																		num += 2;
																	}
																	*(pInt_0 + 116L) = *(pInt_0 + 116L) + *(pInt_1 + 12L);
																}
																*(pInt_0 + 112L) = *(pInt_0 + 112L) + *(pInt_1 + 16L);
															}
															*(pInt_0 + 108L) = *(pInt_0 + 108L) + *(pInt_1 + 20L);
														}
														*(pInt_0 + 104L) = *(pInt_0 + 104L) + *(pInt_1 + 24L);
													}
													*(pInt_0 + 100L) = *(pInt_0 + 100L) + *(pInt_1 + 28L);
												}
												*(pInt_0 + 96L) = *(pInt_0 + 96L) + *(pInt_1 + 32L);
											}
											*(pInt_0 + 92L) = *(pInt_0 + 92L) + *(pInt_1 + 36L);
										}
										*(pInt_0 + 88L) = *(pInt_0 + 88L) + *(pInt_1 + 40L);
									}
									*(pInt_0 + 84L) = *(pInt_0 + 84L) + *(pInt_1 + 44L);
								}
								*(pInt_0 + 80L) = *(pInt_0 + 80L) + *(pInt_1 + 48L);
							}
							*(pInt_0 + 76L) = *(pInt_0 + 76L) + *(pInt_1 + 52L);
						}
						*(pInt_0 + 72L) = *(pInt_0 + 72L) + *(pInt_1 + 56L);
					}
					*(pInt_0 + 68L) = *(pInt_0 + 68L) + *(pInt_1 + 60L);
				}
				*(pInt_0 + 64L) = *(pInt_0 + 64L) + *(pInt_1 + 64L);
			}
			*pInt_2 = num;
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00063EE0 File Offset: 0x0005CAE0
	internal unsafe static void b(double* pDouble_0, double* pDouble_1, int* pInt_0)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			pDouble_0 -= 8L;
			pDouble_1 -= 8L;
			if (*pInt_0 <= 1073741824)
			{
				goto IL_54;
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
		return;
		IL_54:
		try
		{
			int num = 1;
			for (int i = 1; i <= 30; i++)
			{
				int num2 = i;
				num *= 2;
				if (num == *pInt_0)
				{
					break;
				}
			}
			if (num == *pInt_0)
			{
				goto IL_95;
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
		return;
		IL_95:
		try
		{
			*(pDouble_1 + 8L) = *(pDouble_0 + 8L);
			*(pDouble_1 + 16L) = *(pDouble_0 + (long)(*pInt_0 + 1) * 8L);
			for (int i = 3; i <= *pInt_0; i += 2)
			{
				*(pDouble_1 + (long)i * 8L) = *(pDouble_0 + (long)i * 8L);
				*(pDouble_1 + (long)(i + 1) * 8L) = -(*(pDouble_0 + (long)(i + 1) * 8L));
			}
			int num2;
			int num3 = num2 / 3;
			<Module>.a(num2, pDouble_1 + 8L);
			<Module>.b(num2, pDouble_1 + 8L);
			if (num3 != 0)
			{
				int num;
				int num4 = num;
				for (int j = 1; j <= num3; j++)
				{
					int num5 = num / num4;
					<Module>.b(num5, num4, pDouble_1 + 8L, pDouble_1 + (long)(num5 + 1) * 8L, pDouble_1 + (long)(num5 * 2 + 1) * 8L, pDouble_1 + (long)(num5 * 3 + 1) * 8L, pDouble_1 + (long)(num5 * 4 + 1) * 8L, pDouble_1 + (long)(num5 * 5 + 1) * 8L, pDouble_1 + (long)(num5 * 6 + 1) * 8L, pDouble_1 + (long)(num5 * 7 + 1) * 8L, pDouble_1 + 8L, pDouble_1 + (long)(num5 + 1) * 8L, pDouble_1 + (long)(num5 * 2 + 1) * 8L, pDouble_1 + (long)(num5 * 3 + 1) * 8L, pDouble_1 + (long)(num5 * 4 + 1) * 8L, pDouble_1 + (long)(num5 * 5 + 1) * 8L, pDouble_1 + (long)(num5 * 6 + 1) * 8L, pDouble_1 + (long)(num5 * 7 + 1) * 8L);
					num4 /= 8;
				}
			}
			int num6 = num2 - num3 * 3 - 1;
			if (num6 >= 0)
			{
				goto IL_2AF;
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
		return;
		IL_2AF:
		try
		{
			int num6;
			if (num6 == 0)
			{
				int num;
				int num5 = num / 2;
				<Module>.a(num5, pDouble_1 + 8L, pDouble_1 + (long)(num5 + 1) * 8L);
			}
			else
			{
				int num;
				int num5 = num / 4;
				<Module>.b(num5, pDouble_1 + 8L, pDouble_1 + (long)(num5 + 1) * 8L, pDouble_1 + (long)(num5 * 2 + 1) * 8L, pDouble_1 + (long)(num5 * 3 + 1) * 8L);
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x0006428C File Offset: 0x0005CE8C
	internal unsafe static void a(int int_0, double* pDouble_0, double* pDouble_1)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			int i = 0;
			double* ptr = pDouble_0 / 8 + null;
			double* ptr2 = pDouble_1 / 8 + null;
			while (i < int_0)
			{
				double num = *ptr + *ptr2;
				*ptr2 = *ptr - *ptr2;
				*ptr = num;
				i++;
				ptr += 8L / 8L;
				ptr2 += 8L / 8L;
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00064320 File Offset: 0x0005CF20
	internal unsafe static void b(int int_0, int int_1, double* pDouble_0, double* pDouble_1, double* pDouble_2, double* pDouble_3, double* pDouble_4, double* pDouble_5, double* pDouble_6, double* pDouble_7, double* pDouble_8, double* pDouble_9, double* pDouble_10, double* pDouble_11, double* pDouble_12, double* pDouble_13, double* pDouble_14, double* pDouble_15)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			pDouble_8 -= 8L;
			pDouble_9 -= 8L;
			pDouble_10 -= 8L;
			pDouble_11 -= 8L;
			pDouble_12 -= 8L;
			pDouble_13 -= 8L;
			pDouble_14 -= 8L;
			pDouble_15 -= 8L;
			pDouble_0 -= 8L;
			pDouble_1 -= 8L;
			pDouble_2 -= 8L;
			pDouble_3 -= 8L;
			pDouble_4 -= 8L;
			pDouble_5 -= 8L;
			pDouble_6 -= 8L;
			pDouble_7 -= 8L;
			be be;
			*(ref be + 4) = int_1 / 8;
			for (int i = 2; i <= 30; i++)
			{
				int num = *(ref be + (long)(i - 1) * 4L) - 2;
				if (num < 0)
				{
					*(ref be + (long)(i - 1) * 4L) = 2;
					*(ref be + (long)i * 4L) = 2;
				}
				else if (num == 0)
				{
					*(ref be + (long)i * 4L) = 2;
				}
				else
				{
					*(ref be + (long)i * 4L) = *(ref be + (long)(i - 1) * 4L) / 2;
				}
			}
			double double_ = 3.141592653589793 / (double)int_1;
			int num2 = 3;
			int num3 = 2;
			int num4 = 2;
			bf bf;
			*(ref bf + 4) = 2;
			while (*(ref bf + 4) <= *(ref be + 120L))
			{
				*(ref bf + 8L) = *(ref bf + 4);
				while (*(ref bf + 8L) <= *(ref be + 116L))
				{
					*(ref bf + 12L) = *(ref bf + 8L);
					while (*(ref bf + 12L) <= *(ref be + 112L))
					{
						*(ref bf + 16L) = *(ref bf + 12L);
						while (*(ref bf + 16L) <= *(ref be + 108L))
						{
							*(ref bf + 20L) = *(ref bf + 16L);
							while (*(ref bf + 20L) <= *(ref be + 104L))
							{
								*(ref bf + 24L) = *(ref bf + 20L);
								while (*(ref bf + 24L) <= *(ref be + 100L))
								{
									*(ref bf + 28L) = *(ref bf + 24L);
									while (*(ref bf + 28L) <= *(ref be + 96L))
									{
										*(ref bf + 32L) = *(ref bf + 28L);
										while (*(ref bf + 32L) <= *(ref be + 92L))
										{
											*(ref bf + 36L) = *(ref bf + 32L);
											while (*(ref bf + 36L) <= *(ref be + 88L))
											{
												*(ref bf + 40L) = *(ref bf + 36L);
												while (*(ref bf + 40L) <= *(ref be + 84L))
												{
													*(ref bf + 44L) = *(ref bf + 40L);
													while (*(ref bf + 44L) <= *(ref be + 80L))
													{
														*(ref bf + 48L) = *(ref bf + 44L);
														while (*(ref bf + 48L) <= *(ref be + 76L))
														{
															*(ref bf + 52L) = *(ref bf + 48L);
															while (*(ref bf + 52L) <= *(ref be + 72L))
															{
																*(ref bf + 56L) = *(ref bf + 52L);
																while (*(ref bf + 56L) <= *(ref be + 68L))
																{
																	*(ref bf + 60L) = *(ref bf + 56L);
																	while (*(ref bf + 60L) <= *(ref be + 64L))
																	{
																		<Module>.b(ref bf, ref be, double_, pDouble_0, pDouble_1, pDouble_2, pDouble_3, pDouble_4, pDouble_5, pDouble_6, pDouble_7, pDouble_8, pDouble_9, pDouble_10, pDouble_11, pDouble_12, pDouble_13, pDouble_14, pDouble_15, &num2, &num3, &num4, int_1, int_0);
																		*(ref bf + 60L) = *(ref bf + 60L) + *(ref be + 68L);
																	}
																	*(ref bf + 56L) = *(ref bf + 56L) + *(ref be + 72L);
																}
																*(ref bf + 52L) = *(ref bf + 52L) + *(ref be + 76L);
															}
															*(ref bf + 48L) = *(ref bf + 48L) + *(ref be + 80L);
														}
														*(ref bf + 44L) = *(ref bf + 44L) + *(ref be + 84L);
													}
													*(ref bf + 40L) = *(ref bf + 40L) + *(ref be + 88L);
												}
												*(ref bf + 36L) = *(ref bf + 36L) + *(ref be + 92L);
											}
											*(ref bf + 32L) = *(ref bf + 32L) + *(ref be + 96L);
										}
										*(ref bf + 28L) = *(ref bf + 28L) + *(ref be + 100L);
									}
									*(ref bf + 24L) = *(ref bf + 24L) + *(ref be + 104L);
								}
								*(ref bf + 20L) = *(ref bf + 20L) + *(ref be + 108L);
							}
							*(ref bf + 16L) = *(ref bf + 16L) + *(ref be + 112L);
						}
						*(ref bf + 12L) = *(ref bf + 12L) + *(ref be + 116L);
					}
					*(ref bf + 8L) = *(ref bf + 8L) + *(ref be + 120L);
				}
				*(ref bf + 4) = *(ref bf + 4) + 2;
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00064ADC File Offset: 0x0005D6DC
	internal unsafe static void b(int* pInt_0, int* pInt_1, double double_0, double* pDouble_0, double* pDouble_1, double* pDouble_2, double* pDouble_3, double* pDouble_4, double* pDouble_5, double* pDouble_6, double* pDouble_7, double* pDouble_8, double* pDouble_9, double* pDouble_10, double* pDouble_11, double* pDouble_12, double* pDouble_13, double* pDouble_14, double* pDouble_15, int* pInt_2, int* pInt_3, int* pInt_4, int int_0, int int_1)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			int num = *pInt_2;
			int num2 = *pInt_3;
			int num3 = *pInt_4;
			*(pInt_0 + 64L) = *(pInt_0 + 60L);
			while (*(pInt_0 + 64L) <= *(pInt_1 + 60L))
			{
				*(pInt_0 + 68L) = *(pInt_0 + 64L);
				while (*(pInt_0 + 68L) <= *(pInt_1 + 56L))
				{
					*(pInt_0 + 72L) = *(pInt_0 + 68L);
					while (*(pInt_0 + 72L) <= *(pInt_1 + 52L))
					{
						*(pInt_0 + 76L) = *(pInt_0 + 72L);
						while (*(pInt_0 + 76L) <= *(pInt_1 + 48L))
						{
							*(pInt_0 + 80L) = *(pInt_0 + 76L);
							while (*(pInt_0 + 80L) <= *(pInt_1 + 44L))
							{
								*(pInt_0 + 84L) = *(pInt_0 + 80L);
								while (*(pInt_0 + 84L) <= *(pInt_1 + 40L))
								{
									*(pInt_0 + 88L) = *(pInt_0 + 84L);
									while (*(pInt_0 + 88L) <= *(pInt_1 + 36L))
									{
										*(pInt_0 + 92L) = *(pInt_0 + 88L);
										while (*(pInt_0 + 92L) <= *(pInt_1 + 32L))
										{
											*(pInt_0 + 96L) = *(pInt_0 + 92L);
											while (*(pInt_0 + 96L) <= *(pInt_1 + 28L))
											{
												*(pInt_0 + 100L) = *(pInt_0 + 96L);
												while (*(pInt_0 + 100L) <= *(pInt_1 + 24L))
												{
													*(pInt_0 + 104L) = *(pInt_0 + 100L);
													while (*(pInt_0 + 104L) <= *(pInt_1 + 20L))
													{
														*(pInt_0 + 108L) = *(pInt_0 + 104L);
														while (*(pInt_0 + 108L) <= *(pInt_1 + 16L))
														{
															*(pInt_0 + 112L) = *(pInt_0 + 108L);
															while (*(pInt_0 + 112L) <= *(pInt_1 + 12L))
															{
																*(pInt_0 + 116L) = *(pInt_0 + 112L);
																while (*(pInt_0 + 116L) <= *(pInt_1 + 8L))
																{
																	for (int i = *(pInt_0 + 116L); i <= *(pInt_1 + 4L); i += *(pInt_1 + 8L))
																	{
																		double num4 = (double)(i - 2);
																		if (num4 <= 0.0)
																		{
																			for (int j = 1; j <= int_1; j++)
																			{
																				double num5 = *(pDouble_0 + (long)j * 8L) + *(pDouble_1 + (long)j * 8L);
																				double num6 = *(pDouble_0 + (long)j * 8L) - *(pDouble_1 + (long)j * 8L);
																				double num7 = *(pDouble_2 + (long)j * 8L) + *(pDouble_2 + (long)j * 8L);
																				double num8 = *(pDouble_3 + (long)j * 8L) + *(pDouble_3 + (long)j * 8L);
																				double num9 = *(pDouble_4 + (long)j * 8L) + *(pDouble_6 + (long)j * 8L);
																				double num10 = *(pDouble_7 + (long)j * 8L) - *(pDouble_5 + (long)j * 8L);
																				double num11 = *(pDouble_4 + (long)j * 8L) - *(pDouble_6 + (long)j * 8L);
																				double num12 = *(pDouble_7 + (long)j * 8L) + *(pDouble_5 + (long)j * 8L);
																				double num13 = 0.7071067811865476 * (num12 + num11);
																				double num14 = 0.7071067811865476 * (num12 - num11);
																				double num15 = num5 + num7;
																				double num16 = num6 + num8;
																				num7 = num5 - num7;
																				num8 = num6 - num8;
																				double num17 = num9;
																				num9 = num17 + num17;
																				double num18 = num13;
																				num11 = num18 + num18;
																				double num19 = num10;
																				num10 = num19 + num19;
																				double num20 = num14;
																				num12 = num20 + num20;
																				*(pDouble_0 + (long)j * 8L) = num15 + num9;
																				*(pDouble_1 + (long)j * 8L) = num16 + num11;
																				*(pDouble_2 + (long)j * 8L) = num7 + num10;
																				*(pDouble_3 + (long)j * 8L) = num8 + num12;
																				*(pDouble_4 + (long)j * 8L) = num15 - num9;
																				*(pDouble_5 + (long)j * 8L) = num16 - num11;
																				*(pDouble_6 + (long)j * 8L) = num7 - num10;
																				*(pDouble_7 + (long)j * 8L) = num8 - num12;
																			}
																			if (int_0 - 8 > 0)
																			{
																				int num21 = int_1 * 8 + 1;
																				int num22 = num21 + int_1 - 1;
																				for (int j = num21; j <= num22; j++)
																				{
																					double num6 = *(pDouble_8 + (long)j * 8L) + *(pDouble_14 + (long)j * 8L);
																					double num7 = *(pDouble_15 + (long)j * 8L) - *(pDouble_9 + (long)j * 8L);
																					double num8 = *(pDouble_8 + (long)j * 8L) - *(pDouble_14 + (long)j * 8L);
																					double num9 = *(pDouble_15 + (long)j * 8L) + *(pDouble_9 + (long)j * 8L);
																					double num13 = num8 * 0.9238795325112897 + num9 * 0.38268343236508273;
																					double num14 = num9 * 0.9238795325112897 - num8 * 0.38268343236508273;
																					double num11 = *(pDouble_10 + (long)j * 8L) + *(pDouble_12 + (long)j * 8L);
																					double num10 = *(pDouble_13 + (long)j * 8L) - *(pDouble_11 + (long)j * 8L);
																					double num12 = *(pDouble_10 + (long)j * 8L) - *(pDouble_12 + (long)j * 8L);
																					double num23 = *(pDouble_13 + (long)j * 8L) + *(pDouble_11 + (long)j * 8L);
																					double num24 = num23 * 0.9238795325112897 - num12 * 0.38268343236508273;
																					double num25 = -num23 * 0.38268343236508273 - num12 * 0.9238795325112897;
																					*(pDouble_8 + (long)j * 8L) = num6 + num11 + (num6 + num11);
																					*(pDouble_12 + (long)j * 8L) = num7 + num10 + (num7 + num10);
																					*(pDouble_9 + (long)j * 8L) = num13 + num24 + (num13 + num24);
																					*(pDouble_13 + (long)j * 8L) = num14 + num25 + (num14 + num25);
																					num11 = num6 - num11;
																					num10 = num7 - num10;
																					*(pDouble_10 + (long)j * 8L) = 1.4142135623730951 * (num10 + num11);
																					*(pDouble_14 + (long)j * 8L) = 1.4142135623730951 * (num10 - num11);
																					num24 = num13 - num24;
																					num25 = num14 - num25;
																					*(pDouble_11 + (long)j * 8L) = 1.4142135623730951 * (num25 + num24);
																					*(pDouble_15 + (long)j * 8L) = 1.4142135623730951 * (num25 - num24);
																				}
																			}
																		}
																		else
																		{
																			double double_ = num4 * double_0;
																			double num26 = <Module>.d(double_);
																			double num27 = -<Module>.e(double_);
																			double num28 = num26;
																			double num29 = num28 * num28;
																			double num30 = num27;
																			double num31 = num29 - num30 * num30;
																			double num32 = num26 * num27 + num26 * num27;
																			double num33 = num26 * num31 - num27 * num32;
																			double num34 = num31 * num27 + num32 * num26;
																			double num35 = num31;
																			double num36 = num35 * num35;
																			double num37 = num32;
																			double num38 = num36 - num37 * num37;
																			double num39 = num31 * num32 + num31 * num32;
																			double num40 = num31 * num33 - num32 * num34;
																			double num41 = num33 * num32 + num34 * num31;
																			double num42 = num33;
																			double num43 = num42 * num42;
																			double num44 = num34;
																			double num45 = num43 - num44 * num44;
																			double num46 = num33 * num34 + num33 * num34;
																			double num47 = num33 * num38 - num34 * num39;
																			double num48 = num38 * num34 + num39 * num33;
																			int num49 = int_1 * 8;
																			int num50 = num3 * num49 + 1;
																			int num21 = num * num49 + 1;
																			int num51 = num50 + int_1 - 1;
																			for (int k = num50; k <= num51; k++)
																			{
																				int j = num21 + k - num50;
																				double num52 = *(pDouble_0 + (long)k * 8L) + *(pDouble_14 + (long)j * 8L);
																				double num53 = *(pDouble_15 + (long)j * 8L) - *(pDouble_1 + (long)k * 8L);
																				double num54 = *(pDouble_0 + (long)k * 8L) - *(pDouble_14 + (long)j * 8L);
																				double num55 = *(pDouble_15 + (long)j * 8L) + *(pDouble_1 + (long)k * 8L);
																				double num56 = *(pDouble_2 + (long)k * 8L) + *(pDouble_12 + (long)j * 8L);
																				double num57 = *(pDouble_13 + (long)j * 8L) - *(pDouble_3 + (long)k * 8L);
																				double num58 = *(pDouble_13 + (long)j * 8L) + *(pDouble_3 + (long)k * 8L);
																				double num59 = *(pDouble_12 + (long)j * 8L) - *(pDouble_2 + (long)k * 8L);
																				double num60 = *(pDouble_4 + (long)k * 8L) + *(pDouble_10 + (long)j * 8L);
																				double num61 = *(pDouble_11 + (long)j * 8L) - *(pDouble_5 + (long)k * 8L);
																				double num5 = *(pDouble_4 + (long)k * 8L) - *(pDouble_10 + (long)j * 8L);
																				double num6 = *(pDouble_11 + (long)j * 8L) + *(pDouble_5 + (long)k * 8L);
																				double num62 = 0.7071067811865476 * (num5 + num6);
																				double num63 = 0.7071067811865476 * (num6 - num5);
																				double num64 = *(pDouble_6 + (long)k * 8L) + *(pDouble_8 + (long)j * 8L);
																				double num65 = *(pDouble_9 + (long)j * 8L) - *(pDouble_7 + (long)k * 8L);
																				num5 = *(pDouble_6 + (long)k * 8L) - *(pDouble_8 + (long)j * 8L);
																				num6 = *(pDouble_9 + (long)j * 8L) + *(pDouble_7 + (long)k * 8L);
																				double num66 = -0.7071067811865476 * (num5 - num6);
																				double num67 = -0.7071067811865476 * (num6 + num5);
																				num5 = num52 + num56;
																				num6 = num53 + num57;
																				double num7 = num54 + num58;
																				double num8 = num55 + num59;
																				num56 = num52 - num56;
																				num57 = num53 - num57;
																				num58 = num54 - num58;
																				num59 = num55 - num59;
																				double num9 = num60 + num64;
																				double num11 = num61 + num65;
																				double num10 = num62 + num66;
																				double num12 = num63 + num67;
																				double num68 = num61 - num65;
																				num65 = num64 - num60;
																				double num69 = num63 - num67;
																				num67 = num66 - num62;
																				*(pDouble_0 + (long)k * 8L) = num5 + num9;
																				*(pDouble_8 + (long)j * 8L) = num6 + num11;
																				*(pDouble_1 + (long)k * 8L) = num26 * (num7 + num10) - num27 * (num8 + num12);
																				*(pDouble_9 + (long)j * 8L) = num26 * (num8 + num12) + num27 * (num7 + num10);
																				*(pDouble_2 + (long)k * 8L) = num31 * (num56 + num68) - num32 * (num57 + num65);
																				*(pDouble_10 + (long)j * 8L) = num31 * (num57 + num65) + num32 * (num56 + num68);
																				*(pDouble_3 + (long)k * 8L) = num33 * (num58 + num69) - num34 * (num59 + num67);
																				*(pDouble_11 + (long)j * 8L) = num33 * (num59 + num67) + num34 * (num58 + num69);
																				*(pDouble_4 + (long)k * 8L) = num38 * (num5 - num9) - num39 * (num6 - num11);
																				*(pDouble_12 + (long)j * 8L) = num38 * (num6 - num11) + num39 * (num5 - num9);
																				*(pDouble_5 + (long)k * 8L) = num40 * (num7 - num10) - num41 * (num8 - num12);
																				*(pDouble_13 + (long)j * 8L) = num40 * (num8 - num12) + num41 * (num7 - num10);
																				*(pDouble_6 + (long)k * 8L) = num45 * (num56 - num68) - num46 * (num57 - num65);
																				*(pDouble_14 + (long)j * 8L) = num45 * (num57 - num65) + num46 * (num56 - num68);
																				*(pDouble_7 + (long)k * 8L) = num47 * (num58 - num69) - num48 * (num59 - num67);
																				*(pDouble_15 + (long)j * 8L) = num47 * (num59 - num67) + num48 * (num58 - num69);
																			}
																			num3 += 2;
																			num -= 2;
																			if (num - num2 <= 0)
																			{
																				num = num3 * 2 - 1;
																				num2 = num3;
																			}
																		}
																	}
																	*(pInt_0 + 116L) = *(pInt_0 + 116L) + *(pInt_1 + 12L);
																}
																*(pInt_0 + 112L) = *(pInt_0 + 112L) + *(pInt_1 + 16L);
															}
															*(pInt_0 + 108L) = *(pInt_0 + 108L) + *(pInt_1 + 20L);
														}
														*(pInt_0 + 104L) = *(pInt_0 + 104L) + *(pInt_1 + 24L);
													}
													*(pInt_0 + 100L) = *(pInt_0 + 100L) + *(pInt_1 + 28L);
												}
												*(pInt_0 + 96L) = *(pInt_0 + 96L) + *(pInt_1 + 32L);
											}
											*(pInt_0 + 92L) = *(pInt_0 + 92L) + *(pInt_1 + 36L);
										}
										*(pInt_0 + 88L) = *(pInt_0 + 88L) + *(pInt_1 + 40L);
									}
									*(pInt_0 + 84L) = *(pInt_0 + 84L) + *(pInt_1 + 44L);
								}
								*(pInt_0 + 80L) = *(pInt_0 + 80L) + *(pInt_1 + 48L);
							}
							*(pInt_0 + 76L) = *(pInt_0 + 76L) + *(pInt_1 + 52L);
						}
						*(pInt_0 + 72L) = *(pInt_0 + 72L) + *(pInt_1 + 56L);
					}
					*(pInt_0 + 68L) = *(pInt_0 + 68L) + *(pInt_1 + 60L);
				}
				*(pInt_0 + 64L) = *(pInt_0 + 64L) + *(pInt_1 + 64L);
			}
			*pInt_2 = num;
			*pInt_3 = num2;
			*pInt_4 = num3;
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00065B74 File Offset: 0x0005E774
	internal unsafe static void b(int int_0, double* pDouble_0, double* pDouble_1, double* pDouble_2, double* pDouble_3)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			for (int i = 0; i < int_0; i++)
			{
				double num = *(pDouble_0 + (long)i * 8L) + *(pDouble_1 + (long)i * 8L);
				double num2 = *(pDouble_0 + (long)i * 8L) - *(pDouble_1 + (long)i * 8L);
				double num3 = *(pDouble_2 + (long)i * 8L) + *(pDouble_2 + (long)i * 8L);
				double num4 = *(pDouble_3 + (long)i * 8L) + *(pDouble_3 + (long)i * 8L);
				*(pDouble_0 + (long)i * 8L) = num + num3;
				*(pDouble_2 + (long)i * 8L) = num - num3;
				*(pDouble_1 + (long)i * 8L) = num2 + num4;
				*(pDouble_3 + (long)i * 8L) = num2 - num4;
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00065C9C File Offset: 0x0005E89C
	internal unsafe static void a(double* pDouble_0, double* pDouble_1, int* pInt_0)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			pDouble_0 -= 8L;
			pDouble_1 -= 8L;
			if (*pInt_0 <= 1073741824)
			{
				goto IL_54;
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
		return;
		IL_54:
		try
		{
			int num = 1;
			for (int i = 1; i <= 30; i++)
			{
				int num2 = i;
				num *= 2;
				if (num == *pInt_0)
				{
					break;
				}
			}
			if (num == *pInt_0)
			{
				goto IL_95;
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
		return;
		IL_95:
		try
		{
			int num2;
			int num3 = num2 / 3;
			double num4 = 1.0 / (double)(*pInt_0);
			int i = 1;
			double* ptr = pDouble_0 + 8L;
			double* ptr2 = pDouble_1 + 8L;
			while (i <= *pInt_0)
			{
				*ptr2 = *ptr * num4;
				ptr2 += 8L / 8L;
				ptr += 8L / 8L;
				i++;
			}
			int num5 = num2 - num3 * 3 - 1;
			int num;
			int num6;
			if (num5 > 0)
			{
				num6 = 4;
				int num7 = num / 4;
				<Module>.a(num7, pDouble_1 + 8L, pDouble_1 + (long)(num7 + 1) * 8L, pDouble_1 + (long)(num7 * 2 + 1) * 8L, pDouble_1 + (long)(num7 * 3 + 1) * 8L);
			}
			else if (num5 == 0)
			{
				num6 = 2;
				int num7 = num / 2;
				<Module>.a(num7, pDouble_1 + 8L, pDouble_1 + (long)(num7 + 1) * 8L);
			}
			else
			{
				num6 = 1;
			}
			if (num3 > 0)
			{
				for (i = 1; i <= num3; i++)
				{
					num6 *= 8;
					int num7 = num / num6;
					<Module>.a(num7, num6, pDouble_1 + 8L, pDouble_1 + (long)(num7 + 1) * 8L, pDouble_1 + (long)(num7 * 2 + 1) * 8L, pDouble_1 + (long)(num7 * 3 + 1) * 8L, pDouble_1 + (long)(num7 * 4 + 1) * 8L, pDouble_1 + (long)(num7 * 5 + 1) * 8L, pDouble_1 + (long)(num7 * 6 + 1) * 8L, pDouble_1 + (long)(num7 * 7 + 1) * 8L, pDouble_1 + 8L, pDouble_1 + (long)(num7 + 1) * 8L, pDouble_1 + (long)(num7 * 2 + 1) * 8L, pDouble_1 + (long)(num7 * 3 + 1) * 8L, pDouble_1 + (long)(num7 * 4 + 1) * 8L, pDouble_1 + (long)(num7 * 5 + 1) * 8L, pDouble_1 + (long)(num7 * 6 + 1) * 8L, pDouble_1 + (long)(num7 * 7 + 1) * 8L);
				}
			}
			<Module>.b(num2, pDouble_1 + 8L);
			<Module>.a(num2, pDouble_1 + 8L);
			*(pDouble_1 + (long)(*pInt_0 + 1) * 8L) = *(pDouble_1 + 16L);
			*(pDouble_1 + (long)(*pInt_0 + 2) * 8L) = 0.0;
			*(pDouble_1 + 16L) = 0.0;
			for (i = 4; i <= *pInt_0; i += 2)
			{
				*(pDouble_1 + (long)i * 8L) = -(*(pDouble_1 + (long)i * 8L));
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x00066068 File Offset: 0x0005EC68
	internal unsafe static void a(int int_0, double* pDouble_0, double* pDouble_1, double* pDouble_2, double* pDouble_3)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			double* ptr = pDouble_0 / 8 + null;
			double* ptr2 = pDouble_1 / 8 + null;
			double* ptr3 = pDouble_2 / 8 + null;
			double* ptr4 = pDouble_3 / 8 + null;
			for (int i = 0; i < int_0; i++)
			{
				double num = *ptr + *ptr3;
				double num2 = *ptr2 + *ptr4;
				*ptr3 = *ptr - *ptr3;
				*ptr4 = *ptr2 - *ptr4;
				*ptr = num + num2;
				ptr += 8L / 8L;
				*ptr2 = num - num2;
				ptr2 += 8L / 8L;
				ptr3 += 8L / 8L;
				ptr4 += 8L / 8L;
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x0006614C File Offset: 0x0005ED4C
	internal unsafe static void a(int int_0, int int_1, double* pDouble_0, double* pDouble_1, double* pDouble_2, double* pDouble_3, double* pDouble_4, double* pDouble_5, double* pDouble_6, double* pDouble_7, double* pDouble_8, double* pDouble_9, double* pDouble_10, double* pDouble_11, double* pDouble_12, double* pDouble_13, double* pDouble_14, double* pDouble_15)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			pDouble_8 -= 8L;
			pDouble_9 -= 8L;
			pDouble_10 -= 8L;
			pDouble_11 -= 8L;
			pDouble_12 -= 8L;
			pDouble_13 -= 8L;
			pDouble_14 -= 8L;
			pDouble_15 -= 8L;
			pDouble_0 -= 8L;
			pDouble_1 -= 8L;
			pDouble_2 -= 8L;
			pDouble_3 -= 8L;
			pDouble_4 -= 8L;
			pDouble_5 -= 8L;
			pDouble_6 -= 8L;
			pDouble_7 -= 8L;
			be be;
			*(ref be + 4) = int_1 / 8;
			for (int i = 2; i <= 30; i++)
			{
				int num = *(ref be + (long)(i - 1) * 4L) - 2;
				if (num < 0)
				{
					*(ref be + (long)(i - 1) * 4L) = 2;
					*(ref be + (long)i * 4L) = 2;
				}
				else if (num == 0)
				{
					*(ref be + (long)i * 4L) = 2;
				}
				else
				{
					*(ref be + (long)i * 4L) = *(ref be + (long)(i - 1) * 4L) / 2;
				}
			}
			double double_ = 3.141592653589793 / (double)int_1;
			int num2 = 3;
			int num3 = 2;
			int num4 = 2;
			bf bf;
			*(ref bf + 4) = 2;
			while (*(ref bf + 4) <= *(ref be + 120L))
			{
				*(ref bf + 8L) = *(ref bf + 4);
				while (*(ref bf + 8L) <= *(ref be + 116L))
				{
					*(ref bf + 12L) = *(ref bf + 8L);
					while (*(ref bf + 12L) <= *(ref be + 112L))
					{
						*(ref bf + 16L) = *(ref bf + 12L);
						while (*(ref bf + 16L) <= *(ref be + 108L))
						{
							*(ref bf + 20L) = *(ref bf + 16L);
							while (*(ref bf + 20L) <= *(ref be + 104L))
							{
								*(ref bf + 24L) = *(ref bf + 20L);
								while (*(ref bf + 24L) <= *(ref be + 100L))
								{
									*(ref bf + 28L) = *(ref bf + 24L);
									while (*(ref bf + 28L) <= *(ref be + 96L))
									{
										*(ref bf + 32L) = *(ref bf + 28L);
										while (*(ref bf + 32L) <= *(ref be + 92L))
										{
											*(ref bf + 36L) = *(ref bf + 32L);
											while (*(ref bf + 36L) <= *(ref be + 88L))
											{
												*(ref bf + 40L) = *(ref bf + 36L);
												while (*(ref bf + 40L) <= *(ref be + 84L))
												{
													*(ref bf + 44L) = *(ref bf + 40L);
													while (*(ref bf + 44L) <= *(ref be + 80L))
													{
														*(ref bf + 48L) = *(ref bf + 44L);
														while (*(ref bf + 48L) <= *(ref be + 76L))
														{
															*(ref bf + 52L) = *(ref bf + 48L);
															while (*(ref bf + 52L) <= *(ref be + 72L))
															{
																*(ref bf + 56L) = *(ref bf + 52L);
																while (*(ref bf + 56L) <= *(ref be + 68L))
																{
																	*(ref bf + 60L) = *(ref bf + 56L);
																	while (*(ref bf + 60L) <= *(ref be + 64L))
																	{
																		<Module>.a(ref bf, ref be, double_, pDouble_0, pDouble_1, pDouble_2, pDouble_3, pDouble_4, pDouble_5, pDouble_6, pDouble_7, pDouble_8, pDouble_9, pDouble_10, pDouble_11, pDouble_12, pDouble_13, pDouble_14, pDouble_15, &num2, &num3, &num4, int_1, int_0);
																		*(ref bf + 60L) = *(ref bf + 60L) + *(ref be + 68L);
																	}
																	*(ref bf + 56L) = *(ref bf + 56L) + *(ref be + 72L);
																}
																*(ref bf + 52L) = *(ref bf + 52L) + *(ref be + 76L);
															}
															*(ref bf + 48L) = *(ref bf + 48L) + *(ref be + 80L);
														}
														*(ref bf + 44L) = *(ref bf + 44L) + *(ref be + 84L);
													}
													*(ref bf + 40L) = *(ref bf + 40L) + *(ref be + 88L);
												}
												*(ref bf + 36L) = *(ref bf + 36L) + *(ref be + 92L);
											}
											*(ref bf + 32L) = *(ref bf + 32L) + *(ref be + 96L);
										}
										*(ref bf + 28L) = *(ref bf + 28L) + *(ref be + 100L);
									}
									*(ref bf + 24L) = *(ref bf + 24L) + *(ref be + 104L);
								}
								*(ref bf + 20L) = *(ref bf + 20L) + *(ref be + 108L);
							}
							*(ref bf + 16L) = *(ref bf + 16L) + *(ref be + 112L);
						}
						*(ref bf + 12L) = *(ref bf + 12L) + *(ref be + 116L);
					}
					*(ref bf + 8L) = *(ref bf + 8L) + *(ref be + 120L);
				}
				*(ref bf + 4) = *(ref bf + 4) + 2;
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
	}

	// Token: 0x06000086 RID: 134 RVA: 0x00066908 File Offset: 0x0005F508
	internal unsafe static void a(int* pInt_0, int* pInt_1, double double_0, double* pDouble_0, double* pDouble_1, double* pDouble_2, double* pDouble_3, double* pDouble_4, double* pDouble_5, double* pDouble_6, double* pDouble_7, double* pDouble_8, double* pDouble_9, double* pDouble_10, double* pDouble_11, double* pDouble_12, double* pDouble_13, double* pDouble_14, double* pDouble_15, int* pInt_2, int* pInt_3, int* pInt_4, int int_0, int int_1)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			int num = *pInt_2;
			int num2 = *pInt_3;
			int num3 = *pInt_4;
			*(pInt_0 + 64L) = *(pInt_0 + 60L);
			while (*(pInt_0 + 64L) <= *(pInt_1 + 60L))
			{
				*(pInt_0 + 68L) = *(pInt_0 + 64L);
				while (*(pInt_0 + 68L) <= *(pInt_1 + 56L))
				{
					*(pInt_0 + 72L) = *(pInt_0 + 68L);
					while (*(pInt_0 + 72L) <= *(pInt_1 + 52L))
					{
						*(pInt_0 + 76L) = *(pInt_0 + 72L);
						while (*(pInt_0 + 76L) <= *(pInt_1 + 48L))
						{
							*(pInt_0 + 80L) = *(pInt_0 + 76L);
							while (*(pInt_0 + 80L) <= *(pInt_1 + 44L))
							{
								*(pInt_0 + 84L) = *(pInt_0 + 80L);
								while (*(pInt_0 + 84L) <= *(pInt_1 + 40L))
								{
									*(pInt_0 + 88L) = *(pInt_0 + 84L);
									while (*(pInt_0 + 88L) <= *(pInt_1 + 36L))
									{
										*(pInt_0 + 92L) = *(pInt_0 + 88L);
										while (*(pInt_0 + 92L) <= *(pInt_1 + 32L))
										{
											*(pInt_0 + 96L) = *(pInt_0 + 92L);
											while (*(pInt_0 + 96L) <= *(pInt_1 + 28L))
											{
												*(pInt_0 + 100L) = *(pInt_0 + 96L);
												while (*(pInt_0 + 100L) <= *(pInt_1 + 24L))
												{
													*(pInt_0 + 104L) = *(pInt_0 + 100L);
													while (*(pInt_0 + 104L) <= *(pInt_1 + 20L))
													{
														*(pInt_0 + 108L) = *(pInt_0 + 104L);
														while (*(pInt_0 + 108L) <= *(pInt_1 + 16L))
														{
															*(pInt_0 + 112L) = *(pInt_0 + 108L);
															while (*(pInt_0 + 112L) <= *(pInt_1 + 12L))
															{
																*(pInt_0 + 116L) = *(pInt_0 + 112L);
																while (*(pInt_0 + 116L) <= *(pInt_1 + 8L))
																{
																	for (int i = *(pInt_0 + 116L); i <= *(pInt_1 + 4L); i += *(pInt_1 + 8L))
																	{
																		double num4 = (double)(i - 2);
																		if (num4 <= 0.0)
																		{
																			double* ptr = pDouble_0 + 8L;
																			double* ptr2 = pDouble_1 + 8L;
																			double* ptr3 = pDouble_2 + 8L;
																			double* ptr4 = pDouble_3 + 8L;
																			double* ptr5 = pDouble_4 + 8L;
																			double* ptr6 = pDouble_5 + 8L;
																			double* ptr7 = pDouble_6 + 8L;
																			double* ptr8 = pDouble_7 + 8L;
																			for (int j = 1; j <= int_1; j++)
																			{
																				double num5 = *ptr + *ptr5;
																				double num6 = *ptr2 + *ptr6;
																				double num7 = *ptr3 + *ptr7;
																				double num8 = *ptr4 + *ptr8;
																				double num9 = *ptr - *ptr5;
																				double num10 = *ptr2 - *ptr6;
																				double num11 = *ptr3 - *ptr7;
																				double num12 = *ptr4 - *ptr8;
																				*ptr3 = num5 - num7;
																				ptr3 += 8L / 8L;
																				*ptr4 = num6 - num8;
																				ptr4 += 8L / 8L;
																				num5 += num7;
																				num6 += num8;
																				*ptr = num5 + num6;
																				ptr += 8L / 8L;
																				*ptr2 = num5 - num6;
																				ptr2 += 8L / 8L;
																				double num13 = 0.7071067811865476 * (num10 - num12);
																				double num14 = 0.7071067811865476 * (num10 + num12);
																				*ptr5 = num9 + num13;
																				ptr5 += 8L / 8L;
																				*ptr8 = num11 + num14;
																				ptr8 += 8L / 8L;
																				*ptr7 = num9 - num13;
																				ptr7 += 8L / 8L;
																				*ptr6 = num14 - num11;
																				ptr6 += 8L / 8L;
																			}
																			if (int_0 - 8 > 0)
																			{
																				int num15 = int_1 * 8 + 1;
																				int num16 = num15 + int_1 - 1;
																				double* ptr9 = pDouble_8 + (long)num15 * 8L;
																				double* ptr10 = pDouble_9 + (long)num15 * 8L;
																				double* ptr11 = pDouble_10 + (long)num15 * 8L;
																				double* ptr12 = pDouble_11 + (long)num15 * 8L;
																				double* ptr13 = pDouble_12 + (long)num15 * 8L;
																				double* ptr14 = pDouble_13 + (long)num15 * 8L;
																				double* ptr15 = pDouble_14 + (long)num15 * 8L;
																				double* ptr16 = pDouble_15 + (long)num15 * 8L;
																				for (int j = num15; j <= num16; j++)
																				{
																					double num13 = 0.7071067811865476 * (*ptr11 - *ptr15);
																					double num14 = 0.7071067811865476 * (*ptr11 + *ptr15);
																					double num17 = *ptr9 + num13;
																					double num18 = *ptr13 + num14;
																					double num19 = *ptr9 - num13;
																					double num20 = *ptr13 - num14;
																					num13 = 0.7071067811865476 * (*ptr12 - *ptr16);
																					num14 = 0.7071067811865476 * (*ptr12 + *ptr16);
																					double num21 = *ptr10 + num13;
																					double num22 = *ptr14 + num14;
																					double num23 = *ptr10 - num13;
																					double num24 = *ptr14 - num14;
																					num13 = num21 * 0.9238795325112897 - num22 * 0.38268343236508273;
																					num14 = num22 * 0.9238795325112897 + num21 * 0.38268343236508273;
																					*ptr9 = num17 + num13;
																					ptr9 += 8L / 8L;
																					*ptr15 = num17 - num13;
																					ptr15 += 8L / 8L;
																					*ptr16 = num18 + num14;
																					ptr16 += 8L / 8L;
																					*ptr10 = num14 - num18;
																					ptr10 += 8L / 8L;
																					num13 = -num23 * 0.38268343236508273 - num24 * 0.9238795325112897;
																					num14 = num23 * 0.9238795325112897 - num24 * 0.38268343236508273;
																					*ptr11 = num19 + num13;
																					ptr11 += 8L / 8L;
																					*ptr13 = num19 - num13;
																					ptr13 += 8L / 8L;
																					*ptr14 = num20 + num14;
																					ptr14 += 8L / 8L;
																					*ptr12 = num14 - num20;
																					ptr12 += 8L / 8L;
																				}
																			}
																		}
																		else
																		{
																			double double_ = num4 * double_0;
																			double num25 = <Module>.d(double_);
																			double num26 = <Module>.e(double_);
																			double num27 = num25;
																			double num28 = num27 * num27;
																			double num29 = num26;
																			double num30 = num28 - num29 * num29;
																			double num31 = num25 * num26 + num25 * num26;
																			double num32 = num25 * num30 - num26 * num31;
																			double num33 = num30 * num26 + num31 * num25;
																			double num34 = num30;
																			double num35 = num34 * num34;
																			double num36 = num31;
																			double num37 = num35 - num36 * num36;
																			double num38 = num30 * num31 + num30 * num31;
																			double num39 = num30 * num32 - num31 * num33;
																			double num40 = num32 * num31 + num33 * num30;
																			double num41 = num32;
																			double num42 = num41 * num41;
																			double num43 = num33;
																			double num44 = num42 - num43 * num43;
																			double num45 = num32 * num33 + num32 * num33;
																			double num46 = num32 * num37 - num33 * num38;
																			double num47 = num37 * num33 + num38 * num32;
																			int num48 = int_1 * 8;
																			int num49 = num3 * num48 + 1;
																			int num15 = num * num48 + 1;
																			int num50 = num49 + int_1 - 1;
																			double* ptr = pDouble_0 + (long)num49 * 8L;
																			double* ptr2 = pDouble_1 + (long)num49 * 8L;
																			double* ptr3 = pDouble_2 + (long)num49 * 8L;
																			double* ptr4 = pDouble_3 + (long)num49 * 8L;
																			double* ptr5 = pDouble_4 + (long)num49 * 8L;
																			double* ptr6 = pDouble_5 + (long)num49 * 8L;
																			double* ptr7 = pDouble_6 + (long)num49 * 8L;
																			double* ptr8 = pDouble_7 + (long)num49 * 8L;
																			for (int k = num49; k <= num50; k++)
																			{
																				int j = num15 + k - num49;
																				double* ptr9 = pDouble_8 + (long)j * 8L;
																				double* ptr10 = pDouble_9 + (long)j * 8L;
																				double* ptr11 = pDouble_10 + (long)j * 8L;
																				double* ptr12 = pDouble_11 + (long)j * 8L;
																				double* ptr13 = pDouble_12 + (long)j * 8L;
																				double* ptr14 = pDouble_13 + (long)j * 8L;
																				double* ptr15 = pDouble_14 + (long)j * 8L;
																				double* ptr16 = pDouble_15 + (long)j * 8L;
																				double num21 = *ptr2 * num25 - *ptr10 * num26;
																				double num22 = *ptr2 * num26 + *ptr10 * num25;
																				double num19 = *ptr3 * num30 - *ptr11 * num31;
																				double num20 = *ptr3 * num31 + *ptr11 * num30;
																				double num23 = *ptr4 * num32 - *ptr12 * num33;
																				double num24 = *ptr4 * num33 + *ptr12 * num32;
																				double num51 = *ptr5 * num37 - *ptr13 * num38;
																				double num52 = *ptr5 * num38 + *ptr13 * num37;
																				double num53 = *ptr6 * num39 - *ptr14 * num40;
																				double num54 = *ptr6 * num40 + *ptr14 * num39;
																				double num55 = *ptr7 * num44 - *ptr15 * num45;
																				double num56 = *ptr7 * num45 + *ptr15 * num44;
																				double num57 = *ptr8 * num46 - *ptr16 * num47;
																				double num58 = *ptr8 * num47 + *ptr16 * num46;
																				double num5 = *ptr + num51;
																				double num6 = *ptr9 + num52;
																				num51 = *ptr - num51;
																				num52 = *ptr9 - num52;
																				double num7 = num21 + num53;
																				double num8 = num22 + num54;
																				num53 = num21 - num53;
																				num54 = num22 - num54;
																				double num9 = num19 + num55;
																				double num10 = num20 + num56;
																				num55 = num19 - num55;
																				num56 = num20 - num56;
																				double num11 = num23 + num57;
																				double num12 = num24 + num58;
																				num57 = num23 - num57;
																				num58 = num24 - num58;
																				double num17 = num5 + num9;
																				double num18 = num6 + num10;
																				num19 = num5 - num9;
																				num20 = num6 - num10;
																				num21 = num7 + num11;
																				num22 = num8 + num12;
																				num23 = num7 - num11;
																				num24 = num8 - num12;
																				num5 = num51 - num56;
																				num6 = num52 + num55;
																				num9 = num51 + num56;
																				num10 = num52 - num55;
																				num7 = num53 - num58;
																				num8 = num54 + num57;
																				num11 = num53 + num58;
																				num12 = num54 - num57;
																				*ptr = num17 + num21;
																				ptr += 8L / 8L;
																				*ptr16 = num18 + num22;
																				ptr16 += 8L / 8L;
																				*ptr15 = num17 - num21;
																				ptr15 += 8L / 8L;
																				*ptr2 = num22 - num18;
																				ptr2 += 8L / 8L;
																				*ptr3 = num19 - num24;
																				ptr3 += 8L / 8L;
																				*ptr14 = num20 + num23;
																				ptr14 += 8L / 8L;
																				*ptr13 = num19 + num24;
																				ptr13 += 8L / 8L;
																				*ptr4 = num23 - num20;
																				ptr4 += 8L / 8L;
																				double num13 = 0.7071067811865476 * (num7 - num8);
																				double num14 = 0.7071067811865476 * (num7 + num8);
																				*ptr5 = num5 + num13;
																				ptr5 += 8L / 8L;
																				*ptr12 = num6 + num14;
																				ptr12 += 8L / 8L;
																				*ptr11 = num5 - num13;
																				ptr11 += 8L / 8L;
																				*ptr6 = num14 - num6;
																				ptr6 += 8L / 8L;
																				num13 = -0.7071067811865476 * (num11 + num12);
																				num14 = 0.7071067811865476 * (num11 - num12);
																				*ptr7 = num9 + num13;
																				ptr7 += 8L / 8L;
																				*ptr10 = num10 + num14;
																				ptr10 += 8L / 8L;
																				*ptr9 = num9 - num13;
																				ptr9 += 8L / 8L;
																				*ptr8 = num14 - num10;
																				ptr8 += 8L / 8L;
																			}
																			num3 += 2;
																			num -= 2;
																			if (num - num2 <= 0)
																			{
																				num = num3 * 2 - 1;
																				num2 = num3;
																			}
																		}
																	}
																	*(pInt_0 + 116L) = *(pInt_0 + 116L) + *(pInt_1 + 12L);
																}
																*(pInt_0 + 112L) = *(pInt_0 + 112L) + *(pInt_1 + 16L);
															}
															*(pInt_0 + 108L) = *(pInt_0 + 108L) + *(pInt_1 + 20L);
														}
														*(pInt_0 + 104L) = *(pInt_0 + 104L) + *(pInt_1 + 24L);
													}
													*(pInt_0 + 100L) = *(pInt_0 + 100L) + *(pInt_1 + 28L);
												}
												*(pInt_0 + 96L) = *(pInt_0 + 96L) + *(pInt_1 + 32L);
											}
											*(pInt_0 + 92L) = *(pInt_0 + 92L) + *(pInt_1 + 36L);
										}
										*(pInt_0 + 88L) = *(pInt_0 + 88L) + *(pInt_1 + 40L);
									}
									*(pInt_0 + 84L) = *(pInt_0 + 84L) + *(pInt_1 + 44L);
								}
								*(pInt_0 + 80L) = *(pInt_0 + 80L) + *(pInt_1 + 48L);
							}
							*(pInt_0 + 76L) = *(pInt_0 + 76L) + *(pInt_1 + 52L);
						}
						*(pInt_0 + 72L) = *(pInt_0 + 72L) + *(pInt_1 + 56L);
					}
					*(pInt_0 + 68L) = *(pInt_0 + 68L) + *(pInt_1 + 60L);
				}
				*(pInt_0 + 64L) = *(pInt_0 + 64L) + *(pInt_1 + 64L);
			}
			*pInt_2 = num;
			*pInt_3 = num2;
			*pInt_4 = num3;
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
	}

	// Token: 0x06000087 RID: 135 RVA: 0x000067D8 File Offset: 0x00005BD8
	internal unsafe static void a(_Container_base0* p_Container_base0_0, _Container_base0* p_Container_base0_1)
	{
	}

	// Token: 0x06000088 RID: 136 RVA: 0x000067E8 File Offset: 0x00005BE8
	internal unsafe static void a(_Container_base0* p_Container_base0_0, _Fake_allocator* p_Fake_allocator_0)
	{
	}

	// Token: 0x06000089 RID: 137 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(_Iterator_base0* p_Iterator_base0_0, void* pVoid_0)
	{
	}

	// Token: 0x0600008A RID: 138 RVA: 0x000067F8 File Offset: 0x00005BF8
	internal unsafe static void bu()
	{
		<Module>.c((sbyte*)(&<Module>.eu));
	}

	// Token: 0x0600008B RID: 139 RVA: 0x000079E4 File Offset: 0x00006DE4
	internal unsafe static complex<double>* a(complex<double>* pComplex<double>_0, double* pDouble_0, double* pDouble_1)
	{
		<Module>.a(pComplex<double>_0, pDouble_0, pDouble_1);
		return pComplex<double>_0;
	}

	// Token: 0x0600008C RID: 140 RVA: 0x0006785C File Offset: 0x0006045C
	internal unsafe static void* a(bk* pBk_0, uint uint_0)
	{
		<Module>.c(pBk_0);
		if ((uint_0 & 1U) != 0U)
		{
			<Module>.a(pBk_0, 1368UL);
		}
		return pBk_0;
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00067888 File Offset: 0x00060488
	internal unsafe static void c(bk* pBk_0)
	{
		try
		{
			try
			{
				try
				{
					try
					{
						try
						{
							try
							{
								try
								{
									try
									{
										try
										{
											try
											{
												try
												{
													try
													{
														try
														{
															try
															{
																try
																{
																	try
																	{
																		try
																		{
																			try
																			{
																				try
																				{
																					try
																					{
																						try
																						{
																							try
																							{
																								try
																								{
																									try
																									{
																										try
																										{
																											try
																											{
																												try
																												{
																													try
																													{
																														try
																														{
																															try
																															{
																																try
																																{
																																	try
																																	{
																																		try
																																		{
																																			try
																																			{
																																				try
																																				{
																																					try
																																					{
																																						try
																																						{
																																							try
																																							{
																																								try
																																								{
																																									try
																																									{
																																										try
																																										{
																																											try
																																											{
																																												try
																																												{
																																													try
																																													{
																																														try
																																														{
																																															try
																																															{
																																																try
																																																{
																																																	try
																																																	{
																																																		try
																																																		{
																																																			try
																																																			{
																																																				try
																																																				{
																																																					try
																																																					{
																																																						try
																																																						{
																																																							try
																																																							{
																																																								<Module>.e(pBk_0 + 1344L);
																																																							}
																																																							catch
																																																							{
																																																								<Module>.a(ldftn(e), pBk_0 + 1320L);
																																																								throw;
																																																							}
																																																							<Module>.e(pBk_0 + 1320L);
																																																						}
																																																						catch
																																																						{
																																																							<Module>.a(ldftn(e), pBk_0 + 1296L);
																																																							throw;
																																																						}
																																																						<Module>.e(pBk_0 + 1296L);
																																																					}
																																																					catch
																																																					{
																																																						<Module>.a(ldftn(d), pBk_0 + 1272L);
																																																						throw;
																																																					}
																																																					<Module>.d(pBk_0 + 1272L);
																																																				}
																																																				catch
																																																				{
																																																					<Module>.a(ldftn(d), pBk_0 + 1248L);
																																																					throw;
																																																				}
																																																				<Module>.d(pBk_0 + 1248L);
																																																			}
																																																			catch
																																																			{
																																																				<Module>.a(ldftn(d), pBk_0 + 1224L);
																																																				throw;
																																																			}
																																																			<Module>.d(pBk_0 + 1224L);
																																																		}
																																																		catch
																																																		{
																																																			<Module>.a(ldftn(d), pBk_0 + 1200L);
																																																			throw;
																																																		}
																																																		<Module>.d(pBk_0 + 1200L);
																																																	}
																																																	catch
																																																	{
																																																		<Module>.a(ldftn(e), pBk_0 + 1176L);
																																																		throw;
																																																	}
																																																	<Module>.e(pBk_0 + 1176L);
																																																}
																																																catch
																																																{
																																																	<Module>.a(ldftn(e), pBk_0 + 1152L);
																																																	throw;
																																																}
																																																<Module>.e(pBk_0 + 1152L);
																																															}
																																															catch
																																															{
																																																<Module>.a(ldftn(e), pBk_0 + 1128L);
																																																throw;
																																															}
																																															<Module>.e(pBk_0 + 1128L);
																																														}
																																														catch
																																														{
																																															<Module>.a(ldftn(e), pBk_0 + 1104L);
																																															throw;
																																														}
																																														<Module>.e(pBk_0 + 1104L);
																																													}
																																													catch
																																													{
																																														<Module>.a(ldftn(e), pBk_0 + 1080L);
																																														throw;
																																													}
																																													<Module>.e(pBk_0 + 1080L);
																																												}
																																												catch
																																												{
																																													<Module>.a(ldftn(d), pBk_0 + 1056L);
																																													throw;
																																												}
																																												<Module>.d(pBk_0 + 1056L);
																																											}
																																											catch
																																											{
																																												<Module>.a(ldftn(d), pBk_0 + 1032L);
																																												throw;
																																											}
																																											<Module>.d(pBk_0 + 1032L);
																																										}
																																										catch
																																										{
																																											<Module>.a(ldftn(d), pBk_0 + 1008L);
																																											throw;
																																										}
																																										<Module>.d(pBk_0 + 1008L);
																																									}
																																									catch
																																									{
																																										<Module>.a(ldftn(d), pBk_0 + 984L);
																																										throw;
																																									}
																																									<Module>.d(pBk_0 + 984L);
																																								}
																																								catch
																																								{
																																									<Module>.a(ldftn(e), pBk_0 + 960L);
																																									throw;
																																								}
																																								<Module>.e(pBk_0 + 960L);
																																							}
																																							catch
																																							{
																																								<Module>.a(ldftn(e), pBk_0 + 936L);
																																								throw;
																																							}
																																							<Module>.e(pBk_0 + 936L);
																																						}
																																						catch
																																						{
																																							<Module>.a(ldftn(e), pBk_0 + 912L);
																																							throw;
																																						}
																																						<Module>.e(pBk_0 + 912L);
																																					}
																																					catch
																																					{
																																						<Module>.a(ldftn(d), pBk_0 + 888L);
																																						throw;
																																					}
																																					<Module>.d(pBk_0 + 888L);
																																				}
																																				catch
																																				{
																																					<Module>.a(ldftn(d), pBk_0 + 864L);
																																					throw;
																																				}
																																				<Module>.d(pBk_0 + 864L);
																																			}
																																			catch
																																			{
																																				<Module>.a(ldftn(d), pBk_0 + 840L);
																																				throw;
																																			}
																																			<Module>.d(pBk_0 + 840L);
																																		}
																																		catch
																																		{
																																			<Module>.a(ldftn(d), pBk_0 + 816L);
																																			throw;
																																		}
																																		<Module>.d(pBk_0 + 816L);
																																	}
																																	catch
																																	{
																																		<Module>.a(ldftn(d), pBk_0 + 792L);
																																		throw;
																																	}
																																	<Module>.d(pBk_0 + 792L);
																																}
																																catch
																																{
																																	<Module>.a(ldftn(e), pBk_0 + 760L);
																																	throw;
																																}
																																<Module>.e(pBk_0 + 760L);
																															}
																															catch
																															{
																																<Module>.a(ldftn(e), pBk_0 + 728L);
																																throw;
																															}
																															<Module>.e(pBk_0 + 728L);
																														}
																														catch
																														{
																															<Module>.a(ldftn(d), pBk_0 + 704L);
																															throw;
																														}
																														<Module>.d(pBk_0 + 704L);
																													}
																													catch
																													{
																														<Module>.a(ldftn(d), pBk_0 + 680L);
																														throw;
																													}
																													<Module>.d(pBk_0 + 680L);
																												}
																												catch
																												{
																													<Module>.a(ldftn(e), pBk_0 + 656L);
																													throw;
																												}
																												<Module>.e(pBk_0 + 656L);
																											}
																											catch
																											{
																												<Module>.a(ldftn(d), pBk_0 + 632L);
																												throw;
																											}
																											<Module>.d(pBk_0 + 632L);
																										}
																										catch
																										{
																											<Module>.a(ldftn(e), pBk_0 + 608L);
																											throw;
																										}
																										<Module>.e(pBk_0 + 608L);
																									}
																									catch
																									{
																										<Module>.a(ldftn(e), pBk_0 + 584L);
																										throw;
																									}
																									<Module>.e(pBk_0 + 584L);
																								}
																								catch
																								{
																									<Module>.a(ldftn(e), pBk_0 + 560L);
																									throw;
																								}
																								<Module>.e(pBk_0 + 560L);
																							}
																							catch
																							{
																								<Module>.a(ldftn(d), pBk_0 + 536L);
																								throw;
																							}
																							<Module>.d(pBk_0 + 536L);
																						}
																						catch
																						{
																							<Module>.a(ldftn(d), pBk_0 + 512L);
																							throw;
																						}
																						<Module>.d(pBk_0 + 512L);
																					}
																					catch
																					{
																						<Module>.a(ldftn(d), pBk_0 + 488L);
																						throw;
																					}
																					<Module>.d(pBk_0 + 488L);
																				}
																				catch
																				{
																					<Module>.a(ldftn(d), pBk_0 + 464L);
																					throw;
																				}
																				<Module>.d(pBk_0 + 464L);
																			}
																			catch
																			{
																				<Module>.a(ldftn(d), pBk_0 + 440L);
																				throw;
																			}
																			<Module>.d(pBk_0 + 440L);
																		}
																		catch
																		{
																			<Module>.a(ldftn(d), pBk_0 + 416L);
																			throw;
																		}
																		<Module>.d(pBk_0 + 416L);
																	}
																	catch
																	{
																		<Module>.a(ldftn(d), pBk_0 + 392L);
																		throw;
																	}
																	<Module>.d(pBk_0 + 392L);
																}
																catch
																{
																	<Module>.a(ldftn(d), pBk_0 + 368L);
																	throw;
																}
																<Module>.d(pBk_0 + 368L);
															}
															catch
															{
																<Module>.a(ldftn(d), pBk_0 + 344L);
																throw;
															}
															<Module>.d(pBk_0 + 344L);
														}
														catch
														{
															<Module>.a(ldftn(d), pBk_0 + 320L);
															throw;
														}
														<Module>.d(pBk_0 + 320L);
													}
													catch
													{
														<Module>.a(ldftn(d), pBk_0 + 296L);
														throw;
													}
													<Module>.d(pBk_0 + 296L);
												}
												catch
												{
													<Module>.a(ldftn(d), pBk_0 + 272L);
													throw;
												}
												<Module>.d(pBk_0 + 272L);
											}
											catch
											{
												<Module>.a(ldftn(d), pBk_0 + 248L);
												throw;
											}
											<Module>.d(pBk_0 + 248L);
										}
										catch
										{
											<Module>.a(ldftn(d), pBk_0 + 224L);
											throw;
										}
										<Module>.d(pBk_0 + 224L);
									}
									catch
									{
										<Module>.a(ldftn(d), pBk_0 + 200L);
										throw;
									}
									<Module>.d(pBk_0 + 200L);
								}
								catch
								{
									<Module>.a(ldftn(d), pBk_0 + 176L);
									throw;
								}
								<Module>.d(pBk_0 + 176L);
							}
							catch
							{
								<Module>.a(ldftn(d), pBk_0 + 152L);
								throw;
							}
							<Module>.d(pBk_0 + 152L);
						}
						catch
						{
							<Module>.a(ldftn(d), pBk_0 + 128L);
							throw;
						}
						<Module>.d(pBk_0 + 128L);
					}
					catch
					{
						<Module>.a(ldftn(d), pBk_0 + 104L);
						throw;
					}
					<Module>.d(pBk_0 + 104L);
				}
				catch
				{
					<Module>.a(ldftn(e), pBk_0 + 80L);
					throw;
				}
				<Module>.e(pBk_0 + 80L);
			}
			catch
			{
				<Module>.a(ldftn(d), pBk_0 + 40L);
				throw;
			}
			<Module>.d(pBk_0 + 40L);
		}
		catch
		{
			<Module>.a(ldftn(e), pBk_0 + 16L);
			throw;
		}
		<Module>.e(pBk_0 + 16L);
	}

	// Token: 0x0600008E RID: 142 RVA: 0x00068660 File Offset: 0x00061260
	internal unsafe static Struct13* a(Struct13* pStruct13_0)
	{
		uint num = 0U;
		bq bq;
		initblk(ref bq, 0, 260L);
		<Module>.a(null, (sbyte*)(&bq), 260);
		Struct13 @struct;
		<Module>.a(ref @struct, ref bq);
		try
		{
			try
			{
				ulong num2 = <Module>.b(ref @struct, ref <Module>.ev, -1L);
				Struct13 struct2;
				Struct13* ptr2;
				if (num2 != 18446744073709551615UL)
				{
					Struct13* ptr = <Module>.a(ref @struct, &struct2, num2 + 1UL, -1L);
					try
					{
						num |= 1U;
						ptr2 = ptr;
						goto IL_DB;
					}
					catch
					{
						if ((num & 1U) != 0U)
						{
							num &= 4294967294U;
							<Module>.a(ldftn(c), (void*)(&struct2));
						}
						throw;
					}
				}
				Struct13 struct3;
				Struct13* ptr3 = <Module>.a(ref struct3, ref @struct);
				try
				{
					try
					{
						num |= 2U;
						ptr2 = ptr3;
					}
					catch
					{
						if ((num & 2U) != 0U)
						{
							num &= 4294967293U;
							<Module>.a(ldftn(c), (void*)(&struct3));
						}
						throw;
					}
				}
				catch
				{
					if ((num & 1U) != 0U)
					{
						num &= 4294967294U;
						<Module>.a(ldftn(c), (void*)(&struct2));
					}
					throw;
				}
				IL_DB:
				Struct13 struct4;
				try
				{
					try
					{
						Struct13* pStruct13_ = ptr2;
						<Module>.a(ref struct4, pStruct13_);
					}
					catch
					{
						if ((num & 2U) != 0U)
						{
							num &= 4294967293U;
							<Module>.a(ldftn(c), (void*)(&struct3));
						}
						throw;
					}
					try
					{
						if ((num & 2U) != 0U)
						{
							num &= 4294967293U;
							<Module>.c(ref struct3);
						}
					}
					catch
					{
						<Module>.a(ldftn(c), (void*)(&struct4));
						throw;
					}
				}
				catch
				{
					if ((num & 1U) != 0U)
					{
						num &= 4294967294U;
						<Module>.a(ldftn(c), (void*)(&struct2));
					}
					throw;
				}
				try
				{
					if ((num & 1U) != 0U)
					{
						num &= 4294967294U;
						<Module>.c(ref struct2);
					}
					<Module>.a(pStruct13_0, ref struct4);
					num |= 4U;
				}
				catch
				{
					<Module>.a(ldftn(c), (void*)(&struct4));
					throw;
				}
				<Module>.c(ref struct4);
			}
			catch
			{
				<Module>.a(ldftn(c), (void*)(&@struct));
				throw;
			}
			<Module>.c(ref @struct);
		}
		catch
		{
			if ((num & 4U) != 0U)
			{
				num &= 4294967291U;
				<Module>.a(ldftn(c), (void*)pStruct13_0);
			}
			throw;
		}
		return pStruct13_0;
	}

	// Token: 0x0600008F RID: 143 RVA: 0x000688F8 File Offset: 0x000614F8
	internal unsafe static bk* b(bk* pBk_0)
	{
		<Module>.a(pBk_0 + 16L);
		try
		{
			<Module>.a(pBk_0 + 40L);
			try
			{
				<Module>.a(pBk_0 + 80L);
				try
				{
					<Module>.c(pBk_0 + 104L);
					try
					{
						<Module>.c(pBk_0 + 128L);
						try
						{
							<Module>.c(pBk_0 + 152L);
							try
							{
								<Module>.c(pBk_0 + 176L);
								try
								{
									<Module>.c(pBk_0 + 200L);
									try
									{
										<Module>.c(pBk_0 + 224L);
										try
										{
											<Module>.c(pBk_0 + 248L);
											try
											{
												<Module>.c(pBk_0 + 272L);
												try
												{
													<Module>.c(pBk_0 + 296L);
													try
													{
														<Module>.c(pBk_0 + 320L);
														try
														{
															<Module>.c(pBk_0 + 344L);
															try
															{
																<Module>.c(pBk_0 + 368L);
																try
																{
																	<Module>.c(pBk_0 + 392L);
																	try
																	{
																		<Module>.c(pBk_0 + 416L);
																		try
																		{
																			<Module>.c(pBk_0 + 440L);
																			try
																			{
																				<Module>.c(pBk_0 + 464L);
																				try
																				{
																					<Module>.c(pBk_0 + 488L);
																					try
																					{
																						<Module>.c(pBk_0 + 512L);
																						try
																						{
																							<Module>.a(pBk_0 + 536L);
																							try
																							{
																								<Module>.a(pBk_0 + 560L);
																								try
																								{
																									<Module>.a(pBk_0 + 584L);
																									try
																									{
																										<Module>.a(pBk_0 + 608L);
																										try
																										{
																											<Module>.a(pBk_0 + 632L);
																											try
																											{
																												<Module>.a(pBk_0 + 656L);
																												try
																												{
																													<Module>.a(pBk_0 + 680L);
																													try
																													{
																														<Module>.a(pBk_0 + 704L);
																														try
																														{
																															<Module>.a(pBk_0 + 728L);
																															try
																															{
																																<Module>.a(pBk_0 + 760L);
																																try
																																{
																																	<Module>.c(pBk_0 + 792L);
																																	try
																																	{
																																		<Module>.c(pBk_0 + 816L);
																																		try
																																		{
																																			<Module>.c(pBk_0 + 840L);
																																			try
																																			{
																																				<Module>.c(pBk_0 + 864L);
																																				try
																																				{
																																					<Module>.a(pBk_0 + 888L);
																																					try
																																					{
																																						<Module>.a(pBk_0 + 912L);
																																						try
																																						{
																																							<Module>.a(pBk_0 + 936L);
																																							try
																																							{
																																								<Module>.a(pBk_0 + 960L);
																																								try
																																								{
																																									<Module>.a(pBk_0 + 984L);
																																									try
																																									{
																																										<Module>.a(pBk_0 + 1008L);
																																										try
																																										{
																																											<Module>.a(pBk_0 + 1032L);
																																											try
																																											{
																																												<Module>.a(pBk_0 + 1056L);
																																												try
																																												{
																																													<Module>.a(pBk_0 + 1080L);
																																													try
																																													{
																																														<Module>.a(pBk_0 + 1104L);
																																														try
																																														{
																																															<Module>.a(pBk_0 + 1128L);
																																															try
																																															{
																																																<Module>.a(pBk_0 + 1152L);
																																																try
																																																{
																																																	<Module>.a(pBk_0 + 1176L);
																																																	try
																																																	{
																																																		<Module>.a(pBk_0 + 1200L);
																																																		try
																																																		{
																																																			<Module>.a(pBk_0 + 1224L);
																																																			try
																																																			{
																																																				<Module>.a(pBk_0 + 1248L);
																																																				try
																																																				{
																																																					<Module>.a(pBk_0 + 1272L);
																																																					try
																																																					{
																																																						<Module>.a(pBk_0 + 1296L);
																																																						try
																																																						{
																																																							<Module>.a(pBk_0 + 1320L);
																																																							try
																																																							{
																																																								<Module>.a(pBk_0 + 1344L);
																																																								try
																																																								{
																																																									*(pBk_0 + 64L) = 1E-06;
																																																									Struct13 @struct;
																																																									<Module>.a(&@struct);
																																																									try
																																																									{
																																																										ulong num = <Module>.a(ref @struct, ref <Module>.ew, 0L);
																																																										int num2;
																																																										if (num != 18446744073709551615UL)
																																																										{
																																																											num2 = 1;
																																																										}
																																																										else
																																																										{
																																																											num2 = 0;
																																																										}
																																																										*(pBk_0 + 72L) = (byte)num2;
																																																										if (*(pBk_0 + 72L) == 0)
																																																										{
																																																											goto IL_479;
																																																										}
																																																										aq* ptr = <Module>.a((char*)(&<Module>.ex));
																																																										if (ptr != null)
																																																										{
																																																											method system.Int32_u0020modopt(System.Runtime.CompilerServices.IsLong)_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Void**) = <Module>.a(ptr, (sbyte*)(&<Module>.ey));
																																																											if (system.Int32_u0020modopt(System.Runtime.CompilerServices.IsLong)_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Void**) != null)
																																																											{
																																																												*(pBk_0 + 72L) = 1;
																																																											}
																																																											else
																																																											{
																																																												*(pBk_0 + 72L) = 0;
																																																											}
																																																											<Module>.a(ptr);
																																																										}
																																																										else
																																																										{
																																																											*(pBk_0 + 72L) = 0;
																																																										}
																																																									}
																																																									catch
																																																									{
																																																										<Module>.a(ldftn(c), (void*)(&@struct));
																																																										throw;
																																																									}
																																																									<Module>.c(ref @struct);
																																																									return pBk_0;
																																																									IL_479:
																																																									try
																																																									{
																																																										ulong num = <Module>.a(ref @struct, ref <Module>.ez, 0L);
																																																										int num3;
																																																										if (num != 18446744073709551615UL)
																																																										{
																																																											num3 = 1;
																																																										}
																																																										else
																																																										{
																																																											num3 = 0;
																																																										}
																																																										*(pBk_0 + 72L) = (byte)num3;
																																																										if (*(pBk_0 + 72L) != 0)
																																																										{
																																																											aq* ptr2 = <Module>.a((char*)(&<Module>.e0));
																																																											if (ptr2 != null)
																																																											{
																																																												method system.Int32_u0020modopt(System.Runtime.CompilerServices.IsLong)_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Void**)2 = <Module>.a(ptr2, (sbyte*)(&<Module>.e1));
																																																												if (system.Int32_u0020modopt(System.Runtime.CompilerServices.IsLong)_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Void**)2 != null)
																																																												{
																																																													*(pBk_0 + 72L) = 1;
																																																												}
																																																												else
																																																												{
																																																													*(pBk_0 + 72L) = 0;
																																																												}
																																																												<Module>.a(ptr2);
																																																											}
																																																											else
																																																											{
																																																												*(pBk_0 + 72L) = 0;
																																																											}
																																																										}
																																																									}
																																																									catch
																																																									{
																																																										<Module>.a(ldftn(c), (void*)(&@struct));
																																																										throw;
																																																									}
																																																									<Module>.c(ref @struct);
																																																								}
																																																								catch
																																																								{
																																																									<Module>.a(ldftn(e), pBk_0 + 1344L);
																																																									throw;
																																																								}
																																																							}
																																																							catch
																																																							{
																																																								<Module>.a(ldftn(e), pBk_0 + 1320L);
																																																								throw;
																																																							}
																																																						}
																																																						catch
																																																						{
																																																							<Module>.a(ldftn(e), pBk_0 + 1296L);
																																																							throw;
																																																						}
																																																					}
																																																					catch
																																																					{
																																																						<Module>.a(ldftn(d), pBk_0 + 1272L);
																																																						throw;
																																																					}
																																																				}
																																																				catch
																																																				{
																																																					<Module>.a(ldftn(d), pBk_0 + 1248L);
																																																					throw;
																																																				}
																																																			}
																																																			catch
																																																			{
																																																				<Module>.a(ldftn(d), pBk_0 + 1224L);
																																																				throw;
																																																			}
																																																		}
																																																		catch
																																																		{
																																																			<Module>.a(ldftn(d), pBk_0 + 1200L);
																																																			throw;
																																																		}
																																																	}
																																																	catch
																																																	{
																																																		<Module>.a(ldftn(e), pBk_0 + 1176L);
																																																		throw;
																																																	}
																																																}
																																																catch
																																																{
																																																	<Module>.a(ldftn(e), pBk_0 + 1152L);
																																																	throw;
																																																}
																																															}
																																															catch
																																															{
																																																<Module>.a(ldftn(e), pBk_0 + 1128L);
																																																throw;
																																															}
																																														}
																																														catch
																																														{
																																															<Module>.a(ldftn(e), pBk_0 + 1104L);
																																															throw;
																																														}
																																													}
																																													catch
																																													{
																																														<Module>.a(ldftn(e), pBk_0 + 1080L);
																																														throw;
																																													}
																																												}
																																												catch
																																												{
																																													<Module>.a(ldftn(d), pBk_0 + 1056L);
																																													throw;
																																												}
																																											}
																																											catch
																																											{
																																												<Module>.a(ldftn(d), pBk_0 + 1032L);
																																												throw;
																																											}
																																										}
																																										catch
																																										{
																																											<Module>.a(ldftn(d), pBk_0 + 1008L);
																																											throw;
																																										}
																																									}
																																									catch
																																									{
																																										<Module>.a(ldftn(d), pBk_0 + 984L);
																																										throw;
																																									}
																																								}
																																								catch
																																								{
																																									<Module>.a(ldftn(e), pBk_0 + 960L);
																																									throw;
																																								}
																																							}
																																							catch
																																							{
																																								<Module>.a(ldftn(e), pBk_0 + 936L);
																																								throw;
																																							}
																																						}
																																						catch
																																						{
																																							<Module>.a(ldftn(e), pBk_0 + 912L);
																																							throw;
																																						}
																																					}
																																					catch
																																					{
																																						<Module>.a(ldftn(d), pBk_0 + 888L);
																																						throw;
																																					}
																																				}
																																				catch
																																				{
																																					<Module>.a(ldftn(d), pBk_0 + 864L);
																																					throw;
																																				}
																																			}
																																			catch
																																			{
																																				<Module>.a(ldftn(d), pBk_0 + 840L);
																																				throw;
																																			}
																																		}
																																		catch
																																		{
																																			<Module>.a(ldftn(d), pBk_0 + 816L);
																																			throw;
																																		}
																																	}
																																	catch
																																	{
																																		<Module>.a(ldftn(d), pBk_0 + 792L);
																																		throw;
																																	}
																																}
																																catch
																																{
																																	<Module>.a(ldftn(e), pBk_0 + 760L);
																																	throw;
																																}
																															}
																															catch
																															{
																																<Module>.a(ldftn(e), pBk_0 + 728L);
																																throw;
																															}
																														}
																														catch
																														{
																															<Module>.a(ldftn(d), pBk_0 + 704L);
																															throw;
																														}
																													}
																													catch
																													{
																														<Module>.a(ldftn(d), pBk_0 + 680L);
																														throw;
																													}
																												}
																												catch
																												{
																													<Module>.a(ldftn(e), pBk_0 + 656L);
																													throw;
																												}
																											}
																											catch
																											{
																												<Module>.a(ldftn(d), pBk_0 + 632L);
																												throw;
																											}
																										}
																										catch
																										{
																											<Module>.a(ldftn(e), pBk_0 + 608L);
																											throw;
																										}
																									}
																									catch
																									{
																										<Module>.a(ldftn(e), pBk_0 + 584L);
																										throw;
																									}
																								}
																								catch
																								{
																									<Module>.a(ldftn(e), pBk_0 + 560L);
																									throw;
																								}
																							}
																							catch
																							{
																								<Module>.a(ldftn(d), pBk_0 + 536L);
																								throw;
																							}
																						}
																						catch
																						{
																							<Module>.a(ldftn(d), pBk_0 + 512L);
																							throw;
																						}
																					}
																					catch
																					{
																						<Module>.a(ldftn(d), pBk_0 + 488L);
																						throw;
																					}
																				}
																				catch
																				{
																					<Module>.a(ldftn(d), pBk_0 + 464L);
																					throw;
																				}
																			}
																			catch
																			{
																				<Module>.a(ldftn(d), pBk_0 + 440L);
																				throw;
																			}
																		}
																		catch
																		{
																			<Module>.a(ldftn(d), pBk_0 + 416L);
																			throw;
																		}
																	}
																	catch
																	{
																		<Module>.a(ldftn(d), pBk_0 + 392L);
																		throw;
																	}
																}
																catch
																{
																	<Module>.a(ldftn(d), pBk_0 + 368L);
																	throw;
																}
															}
															catch
															{
																<Module>.a(ldftn(d), pBk_0 + 344L);
																throw;
															}
														}
														catch
														{
															<Module>.a(ldftn(d), pBk_0 + 320L);
															throw;
														}
													}
													catch
													{
														<Module>.a(ldftn(d), pBk_0 + 296L);
														throw;
													}
												}
												catch
												{
													<Module>.a(ldftn(d), pBk_0 + 272L);
													throw;
												}
											}
											catch
											{
												<Module>.a(ldftn(d), pBk_0 + 248L);
												throw;
											}
										}
										catch
										{
											<Module>.a(ldftn(d), pBk_0 + 224L);
											throw;
										}
									}
									catch
									{
										<Module>.a(ldftn(d), pBk_0 + 200L);
										throw;
									}
								}
								catch
								{
									<Module>.a(ldftn(d), pBk_0 + 176L);
									throw;
								}
							}
							catch
							{
								<Module>.a(ldftn(d), pBk_0 + 152L);
								throw;
							}
						}
						catch
						{
							<Module>.a(ldftn(d), pBk_0 + 128L);
							throw;
						}
					}
					catch
					{
						<Module>.a(ldftn(d), pBk_0 + 104L);
						throw;
					}
				}
				catch
				{
					<Module>.a(ldftn(e), pBk_0 + 80L);
					throw;
				}
			}
			catch
			{
				<Module>.a(ldftn(d), pBk_0 + 40L);
				throw;
			}
		}
		catch
		{
			<Module>.a(ldftn(e), pBk_0 + 16L);
			throw;
		}
		return pBk_0;
	}

	// Token: 0x06000090 RID: 144 RVA: 0x000698E8 File Offset: 0x000624E8
	internal unsafe static void a(bk* pBk_0, int int_0, int int_1)
	{
		if (*(pBk_0 + 72L) != 0)
		{
			*pBk_0 = int_0;
			*(pBk_0 + 4L) = int_1 + 1;
			double num = 0.0;
			<Module>.d(pBk_0 + 80L, (long)(*(pBk_0 + 4L)), ref num);
			<Module>.a(pBk_0, pBk_0 + 104L, (ulong)((long)(*pBk_0)), (ulong)((long)(*pBk_0)), (ulong)((long)(*(pBk_0 + 4L))));
			<Module>.a(pBk_0, pBk_0 + 320L, (ulong)((long)(*pBk_0)), (ulong)((long)(*pBk_0)), (ulong)((long)(*(pBk_0 + 4L))));
			if (*pBk_0 == 4)
			{
				<Module>.a(pBk_0, pBk_0 + 128L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 152L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 176L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 200L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 224L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 248L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 272L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 296L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 344L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 368L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 392L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 416L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 440L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 464L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 488L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
				<Module>.a(pBk_0, pBk_0 + 512L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
			}
			<Module>.b(pBk_0 + 536L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 560L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 584L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 608L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 632L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 656L, (long)(*(pBk_0 + 4L) * 2 - 2));
			<Module>.b(pBk_0 + 680L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 704L, (long)(*(pBk_0 + 4L)));
			double num2 = 1.0;
			<Module>.d(pBk_0 + 16L, (long)(*(pBk_0 + 4L)), ref num2);
			a3 a = 1.0;
			*(ref a + 8) = 0.0;
			<Module>.c(pBk_0 + 40L, (long)(*(pBk_0 + 4L)), ref a);
			<Module>.a(pBk_0, pBk_0 + 792L, 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
			<Module>.b(pBk_0 + 912L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 936L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 960L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 984L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 1008L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 1032L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 1056L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 1080L, (long)(*(pBk_0 + 4L) * 2));
			<Module>.b(pBk_0 + 1104L, (long)(*(pBk_0 + 4L) * 2));
			<Module>.b(pBk_0 + 1128L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 1152L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 1176L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 1200L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 1224L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 1248L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 1272L, (long)(*(pBk_0 + 4L)));
			<Module>.b(pBk_0 + 1296L, (long)(*(pBk_0 + 4L) * 2));
			double num3 = 1.0;
			<Module>.d(pBk_0 + 1320L, (long)(*(pBk_0 + 4L) * 4), ref num3);
		}
	}

	// Token: 0x06000091 RID: 145 RVA: 0x0006A030 File Offset: 0x00062C30
	internal unsafe static void a(bk* pBk_0, Complex[][] complex_0, Complex[][] complex_1, double[] double_0, [MarshalAs(UnmanagedType.U1)] bool bool_0, [MarshalAs(UnmanagedType.U1)] bool bool_1, [MarshalAs(UnmanagedType.U1)] bool bool_2, [MarshalAs(UnmanagedType.U1)] bool bool_3, [MarshalAs(UnmanagedType.U1)] bool bool_4)
	{
		if (*(pBk_0 + 72L) != 0)
		{
			double num = <Module>.b(complex_0.GetLength(0));
			int num2 = (int)num;
			int length = double_0.GetLength(0);
			ref double pDouble_ = ref double_0[0];
			<Module>.a(length, ref pDouble_, 1, <Module>.f(pBk_0 + 80L) + 8L, 1);
			<Module>.a(pBk_0, complex_0, pBk_0 + 104L, num2, length);
			<Module>.a(pBk_0, complex_1, pBk_0 + 320L, num2, length);
			if (num2 == 4)
			{
				<Module>.a(pBk_0, pBk_0 + 104L, true, pBk_0 + 128L, pBk_0 + 152L, pBk_0 + 176L, pBk_0 + 200L, pBk_0 + 224L, pBk_0 + 248L, pBk_0 + 272L, pBk_0 + 296L);
				<Module>.a(pBk_0, pBk_0 + 320L, false, pBk_0 + 344L, pBk_0 + 368L, pBk_0 + 392L, pBk_0 + 416L, pBk_0 + 440L, pBk_0 + 464L, pBk_0 + 488L, pBk_0 + 512L);
				bool flag = <Module>.a(pBk_0, pBk_0 + 224L, pBk_0 + 440L, pBk_0 + 80L, bool_0, bool_2, bool_3, bool_4) != null;
				bool flag2 = <Module>.a(pBk_0, pBk_0 + 296L, pBk_0 + 512L, pBk_0 + 80L, bool_0, bool_2, bool_3, bool_4) != null;
				if (bool_1 && flag && flag2)
				{
					<Module>.a(pBk_0, pBk_0 + 128L, pBk_0 + 344L, pBk_0 + 80L, bool_0, bool_2, bool_3, bool_4);
					<Module>.a(pBk_0, pBk_0 + 152L, pBk_0 + 368L, pBk_0 + 80L, bool_0, bool_2, bool_3, bool_4);
					<Module>.a(pBk_0, pBk_0 + 176L, pBk_0 + 392L, pBk_0 + 80L, bool_0, bool_2, bool_3, bool_4);
					<Module>.a(pBk_0, pBk_0 + 200L, pBk_0 + 416L, pBk_0 + 80L, bool_0, bool_2, bool_3, bool_4);
					a3 a = 1.0;
					*(ref a + 8) = 0.0;
					a3 a2 = -1.0;
					*(ref a2 + 8) = 0.0;
					<Module>.a(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pBk_0 + 392L, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 0L), 0L)), 1);
					<Module>.a(*(pBk_0 + 4L), (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pBk_0 + 416L, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 0L), 0L)), 1);
					<Module>.a(*(pBk_0 + 4L), 0.5, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 0L), 0L)), 1);
					<Module>.a(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pBk_0 + 344L, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 0L), 1L)), 1);
					<Module>.a(*(pBk_0 + 4L), (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pBk_0 + 368L, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 0L), 1L)), 1);
					<Module>.a(*(pBk_0 + 4L), 0.5, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 0L), 1L)), 1);
					<Module>.a(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pBk_0 + 392L, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 1L), 0L)), 1);
					<Module>.a(*(pBk_0 + 4L), (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pBk_0 + 416L, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 1L), 0L)), 1);
					<Module>.a(*(pBk_0 + 4L), 0.5, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 1L), 0L)), 1);
					<Module>.a(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pBk_0 + 344L, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 1L), 1L)), 1);
					<Module>.a(*(pBk_0 + 4L), (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pBk_0 + 368L, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 1L), 1L)), 1);
					<Module>.a(*(pBk_0 + 4L), 0.5, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 1L), 1L)), 1);
					<Module>.a(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 488L, 0L), 0L)), 1);
					<Module>.a(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 488L, 0L), 1L)), 1);
					<Module>.a(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 488L, 1L), 0L)), 1);
					<Module>.a(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pBk_0 + 464L, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pBk_0 + 488L, 1L), 1L)), 1);
				}
				<Module>.a(pBk_0, pBk_0 + 440L, pBk_0 + 464L, pBk_0 + 488L, pBk_0 + 512L, pBk_0 + 320L);
			}
			else
			{
				<Module>.a(pBk_0, pBk_0 + 104L, pBk_0 + 320L, pBk_0 + 80L, bool_0, bool_2, bool_3, bool_4);
			}
			<Module>.a(pBk_0, pBk_0 + 320L, complex_1, num2, length);
		}
	}

	// Token: 0x06000092 RID: 146 RVA: 0x0006A9AC File Offset: 0x000635AC
	internal unsafe static void a(bk* pBk_0)
	{
		double num = 1.0;
		<Module>.c(pBk_0 + 1104L, (long)(*(pBk_0 + 4L) * 2), ref num);
		int num2 = *(pBk_0 + 4L) * 2 - 1;
		double double_ = 6.0 / ((double)num2 / 2.0);
		<Module>.a(<Module>.f(pBk_0 + 1104L), <Module>.f(pBk_0 + 1080L), num2, double_);
		Struct10 @struct;
		Struct10 struct2;
		Struct10 struct3;
		Struct10 struct4;
		<Module>.a(pBk_0 + 560L, *<Module>.b(<Module>.a(<Module>.a(pBk_0 + 1080L, &@struct), &struct2, (long)(*(pBk_0 + 4L))), &struct3, 1L), *<Module>.b(pBk_0 + 1080L, &struct4));
		double num3 = <Module>.a(*(pBk_0 + 4L), <Module>.f(pBk_0 + 560L), 1);
		double double_2 = (double)(*(pBk_0 + 4L)) / num3;
		<Module>.a(*(pBk_0 + 4L), double_2, <Module>.f(pBk_0 + 560L), 1);
	}

	// Token: 0x06000093 RID: 147 RVA: 0x0006AAF0 File Offset: 0x000636F0
	internal unsafe static void a(bk* pBk_0, Struct1* pStruct1_0, Struct0* pStruct0_0, [MarshalAs(UnmanagedType.U1)] bool bool_0)
	{
		Struct1 @struct;
		Struct11 struct2;
		Struct11 struct3;
		allocator<_MKL_Complex16> allocator<_MKL_Complex16>;
		<Module>.a(ref @struct, *<Module>.a(pStruct1_0, &struct2), *<Module>.b(pStruct1_0, &struct3), <Module>.a(ref allocator<_MKL_Complex16>));
		try
		{
			if (bool_0)
			{
				<Module>.a(pBk_0);
				for (int i = 0; i < *(pBk_0 + 4L); i++)
				{
					*<Module>.c(ref @struct, (long)i) = *<Module>.b(pStruct1_0, (long)i) * *<Module>.c(pBk_0 + 560L, (long)i);
					*(<Module>.c(ref @struct, (long)i) + 8L) = *(<Module>.b(pStruct1_0, (long)i) + 8L) * *<Module>.c(pBk_0 + 560L, (long)i);
				}
			}
			Struct1 struct4;
			allocator<_MKL_Complex16> allocator<_MKL_Complex16>2;
			<Module>.a(ref struct4, (long)(*(pBk_0 + 4L) - 2), <Module>.a(ref allocator<_MKL_Complex16>2));
			try
			{
				for (int j = 0; j < *(pBk_0 + 4L) - 2; j++)
				{
					*<Module>.c(ref struct4, (long)j) = *<Module>.c(ref @struct, (long)(*(pBk_0 + 4L) - 2 - j));
					*(<Module>.c(ref struct4, (long)j) + 8L) = -(*(<Module>.c(ref @struct, (long)(*(pBk_0 + 4L) - 2 - j)) + 8L));
				}
				Struct1 struct5;
				allocator<_MKL_Complex16> allocator<_MKL_Complex16>3;
				<Module>.a(ref struct5, (long)(*(pBk_0 + 4L) * 2 - 2), <Module>.a(ref allocator<_MKL_Complex16>3));
				try
				{
					<Module>.a(*(pBk_0 + 4L), <Module>.e(ref @struct), 1, <Module>.e(ref struct5), 1);
					<Module>.a(*(pBk_0 + 4L) - 2, <Module>.e(ref struct4), 1, <Module>.e(ref struct5) + (long)(*(pBk_0 + 4L)) * 16L, 1);
					Struct14 struct6;
					Struct21 struct7;
					<Module>.a(ref struct6, (long)(*(pBk_0 + 4L) * 2 - 2), <Module>.a(ref struct7));
					try
					{
						ab* pAb_;
						<Module>.b(&pAb_, (DFTI_CONFIG_VALUE)32, *(pBk_0 + 4L) * 2 - 2);
						<Module>.a(pAb_, (DFTI_CONFIG_PARAM)5, 1.0 / (double)(*(pBk_0 + 4L) * 2 - 2));
						<Module>.a(pAb_, (DFTI_CONFIG_PARAM)11, 44);
						<Module>.a(pAb_);
						<Module>.b(pAb_, <Module>.e(ref struct5), <Module>.d(ref struct6));
						<Module>.a(&pAb_);
						<Module>.a(*(pBk_0 + 4L) * 2 - 2, <Module>.d(ref struct6), 2, <Module>.f(pStruct0_0), 1);
					}
					catch
					{
						<Module>.a(ldftn(c), (void*)(&struct6));
						throw;
					}
					<Module>.c(ref struct6);
				}
				catch
				{
					<Module>.a(ldftn(d), (void*)(&struct5));
					throw;
				}
				<Module>.d(ref struct5);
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
			<Module>.a(ldftn(d), (void*)(&@struct));
			throw;
		}
		<Module>.d(ref @struct);
	}

	// Token: 0x06000094 RID: 148 RVA: 0x0006AE28 File Offset: 0x00063A28
	internal unsafe static void a(bk* pBk_0, Complex[][] complex_0, Struct15* pStruct15_0, int int_0, int int_1)
	{
		for (int i = 0; i < int_0; i++)
		{
			for (int j = 0; j < int_0; j++)
			{
				Complex[] array = complex_0[i * int_0 + j];
				ref Complex complex& = ref array[0];
				<Module>.a(int_1, ref complex&, 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, (long)i), (long)j)) + 16L, 1);
			}
		}
	}

	// Token: 0x06000095 RID: 149 RVA: 0x0006AE8C File Offset: 0x00063A8C
	internal unsafe static void a(bk* pBk_0, Struct15* pStruct15_0, Complex[][] complex_0, int int_0, int int_1)
	{
		for (int i = 0; i < int_0; i++)
		{
			for (int j = 0; j < int_0; j++)
			{
				Complex[] array = complex_0[i * int_0 + j];
				ref Complex complex& = ref array[0];
				<Module>.a(int_1, <Module>.b(<Module>.b(<Module>.b(pStruct15_0, (long)i), (long)j)) + 16L, 1, ref complex&, 1);
			}
		}
	}

	// Token: 0x06000096 RID: 150 RVA: 0x0006AEF0 File Offset: 0x00063AF0
	internal unsafe static void a(bk* pBk_0, Struct15* pStruct15_0, [MarshalAs(UnmanagedType.U1)] bool bool_0, Struct15* pStruct15_1, Struct15* pStruct15_2, Struct15* pStruct15_3, Struct15* pStruct15_4, Struct15* pStruct15_5, Struct15* pStruct15_6, Struct15* pStruct15_7, Struct15* pStruct15_8)
	{
		int int_ = <Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L));
		a3 a = 0.5;
		*(ref a + 8) = 0.0;
		a3 a2 = -0.5;
		*(ref a2 + 8) = 0.0;
		a3 a3 = 1.0;
		*(ref a3 + 8) = 0.0;
		a3 a4 = -1.0;
		*(ref a4 + 8) = 0.0;
		if (bool_0)
		{
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 1L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 1L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 1L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 0L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 0L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 1L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 1L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 1L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 0L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 0L), 1L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 0L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 1L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 1L), 1L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 1L), 1L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 1L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 1L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 1L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 1L)), 1);
		}
		else
		{
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L)), 1);
			<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L)), 1);
			<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 1L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 1L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 1L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 0L)), 1);
			<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 0L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 0L)), 1);
			<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 0L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 1L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 1L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_2, 1L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 0L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 0L), 1L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 0L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 1L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 1L), 1L)), 1);
			<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 1L), 1L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 1L), 1L)), 1);
			<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 1L), 1L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_3, 1L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1);
			<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 0L)), 1);
			<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 1L)), 1);
			<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 1L)), 1);
			<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 1L)), 1);
			<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 1L)), 1);
			<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 1L)), 1);
		}
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 0L), 0L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 0L), 0L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 0L), 1L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 0L), 1L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 1L), 0L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 1L), 0L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 1L), 1L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_5, 1L), 1L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 0L), 0L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 0L), 0L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 0L), 1L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 0L), 1L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 1L), 0L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 1L), 0L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 1L), 1L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_6, 1L), 1L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 0L), 0L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 0L), 0L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 0L), 1L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 0L), 1L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 1L), 0L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 1L), 0L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 1L), 1L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_7, 1L), 1L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 0L), 0L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 0L), 0L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 0L), 1L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 2L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 0L), 1L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 1L), 0L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 2L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 1L), 0L)), 1);
		<Module>.a(int_, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 1L), 1L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 3L), 3L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_8, 1L), 1L)), 1);
	}

	// Token: 0x06000097 RID: 151 RVA: 0x0006DD08 File Offset: 0x00066908
	internal unsafe static void a(bk* pBk_0, Struct15* pStruct15_0, Struct15* pStruct15_1, Struct15* pStruct15_2, Struct15* pStruct15_3, Struct15* pStruct15_4)
	{
		int int_ = <Module>.c(<Module>.b(<Module>.b(pStruct15_0, 0L), 0L));
		a3 a = 0.5;
		*(ref a + 8) = 0.0;
		a3 a2 = -0.5;
		*(ref a2 + 8) = 0.0;
		a3 a3 = 1.0;
		*(ref a3 + 8) = 0.0;
		a3 a4 = -1.0;
		*(ref a4 + 8) = 0.0;
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 0L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 0L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 1L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 2L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 2L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 2L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 2L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 2L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 3L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 3L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 3L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 3L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 0L), 3L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 0L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 0L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 1L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 1L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 2L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 2L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 2L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 2L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 2L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 3L)), 1);
		<Module>.a(int_, (void*)(&a3), <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 3L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 3L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 3L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 1L), 3L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 0L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 0L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 0L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 0L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 1L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 1L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 1L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 1L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 2L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 2L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 2L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 2L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 2L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 3L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 3L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 3L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 3L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 0L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 2L), 3L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 0L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 0L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 0L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 0L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 0L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 1L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 1L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 1L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 1L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 1L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 2L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 2L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 2L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 2L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 2L)), 1);
		<Module>.a(int_, <Module>.b(<Module>.b(<Module>.b(pStruct15_3, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 3L)), 1);
		<Module>.a(int_, (void*)(&a4), <Module>.b(<Module>.b(<Module>.b(pStruct15_1, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 3L)), 1);
		<Module>.a(int_, 0.5, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 3L)), 1);
		<Module>.a(int_, (void*)(&a), <Module>.b(<Module>.b(<Module>.b(pStruct15_0, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 3L)), 1);
		<Module>.a(int_, (void*)(&a2), <Module>.b(<Module>.b(<Module>.b(pStruct15_2, 1L), 1L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_4, 3L), 3L)), 1);
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00011590 File Offset: 0x00010990
	internal unsafe static Struct16* a(bk* pBk_0, Struct16* pStruct16_0, Struct0* pStruct0_0, Struct0* pStruct0_1, int int_0, int int_1, int int_2)
	{
		uint num = 0U;
		try
		{
			try
			{
				try
				{
					int num2 = int_2;
					int num3 = int_0;
					Struct0 @struct;
					Struct0* ptr2;
					if (int_0 == int_1)
					{
						Struct0* ptr = <Module>.a(ref @struct, pStruct0_0);
						try
						{
							num |= 1U;
							ptr2 = ptr;
							goto IL_8A;
						}
						catch
						{
							if ((num & 1U) != 0U)
							{
								num &= 4294967294U;
								<Module>.a(ldftn(e), (void*)(&@struct));
							}
							throw;
						}
					}
					Struct0 struct2;
					allocator<double> allocator<double>;
					Struct0* ptr3 = <Module>.a(ref struct2, (long)(num3 * num2), <Module>.a(ref allocator<double>));
					try
					{
						try
						{
							num |= 2U;
							ptr2 = ptr3;
						}
						catch
						{
							if ((num & 2U) != 0U)
							{
								num &= 4294967293U;
								<Module>.a(ldftn(e), (void*)(&struct2));
							}
							throw;
						}
					}
					catch
					{
						if ((num & 1U) != 0U)
						{
							num &= 4294967294U;
							<Module>.a(ldftn(e), (void*)(&@struct));
						}
						throw;
					}
					IL_8A:
					Struct0 struct3;
					try
					{
						try
						{
							Struct0* pStruct0_2 = ptr2;
							<Module>.a(ref struct3, pStruct0_2);
							try
							{
							}
							catch
							{
								<Module>.a(ldftn(e), (void*)(&struct3));
								throw;
							}
						}
						catch
						{
							if ((num & 2U) != 0U)
							{
								num &= 4294967293U;
								<Module>.a(ldftn(e), (void*)(&struct2));
							}
							throw;
						}
						try
						{
							if ((num & 2U) != 0U)
							{
								num &= 4294967293U;
								<Module>.e(ref struct2);
							}
						}
						catch
						{
							<Module>.a(ldftn(e), (void*)(&struct3));
							throw;
						}
					}
					catch
					{
						if ((num & 1U) != 0U)
						{
							num &= 4294967294U;
							<Module>.a(ldftn(e), (void*)(&@struct));
						}
						throw;
					}
					try
					{
						if ((num & 1U) != 0U)
						{
							num &= 4294967294U;
							<Module>.e(ref @struct);
						}
						if (int_0 != int_1)
						{
							for (int i = 0; i < num3; i++)
							{
								for (int j = 0; j < num2; j++)
								{
									*<Module>.c(ref struct3, (long)(j * num3 + i)) = *<Module>.c(pStruct0_0, (long)(j * int_1 + i));
								}
							}
						}
						int num4 = num3;
						int num5 = (num3 <= num2) ? num2 : num3;
						int num6 = 1;
						int num7 = -1;
						int num8;
						if (num3 < num2)
						{
							num8 = num3;
						}
						else
						{
							num8 = num2;
						}
						Struct0 struct4;
						allocator<double> allocator<double>2;
						<Module>.a(ref struct4, (long)num8, <Module>.a(ref allocator<double>2));
						try
						{
							double num9 = -1.0;
							int num10;
							double num11;
							int num12;
							<Module>.a((int*)(&num3), (int*)(&num2), (int*)(&num6), <Module>.f(ref struct3), (int*)(&num4), <Module>.f(pStruct0_1), (int*)(&num5), <Module>.f(ref struct4), (double*)(&num9), &num10, &num11, (int*)(&num7), &num12);
							num7 = (int)num11;
							Struct0 struct5;
							allocator<double> allocator<double>3;
							<Module>.a(ref struct5, (long)num7, <Module>.a(ref allocator<double>3));
							try
							{
								<Module>.a((int*)(&num3), (int*)(&num2), (int*)(&num6), <Module>.f(ref struct3), (int*)(&num4), <Module>.f(pStruct0_1), (int*)(&num5), <Module>.f(ref struct4), (double*)(&num9), &num10, <Module>.f(ref struct5), (int*)(&num7), &num12);
								Struct0 struct6;
								Struct10 struct7;
								Struct10 struct8;
								Struct10 struct9;
								allocator<double> allocator<double>4;
								<Module>.a(ref struct6, *<Module>.a(pStruct0_1, &struct7), *<Module>.a(<Module>.a(pStruct0_1, &struct8), &struct9, (long)num2), <Module>.a(ref allocator<double>4));
								try
								{
									<Module>.a(pStruct16_0, ref struct6, ref num12);
									num |= 4U;
								}
								catch
								{
									<Module>.a(ldftn(e), (void*)(&struct6));
									throw;
								}
								<Module>.e(ref struct6);
							}
							catch
							{
								<Module>.a(ldftn(e), (void*)(&struct5));
								throw;
							}
							<Module>.e(ref struct5);
						}
						catch
						{
							<Module>.a(ldftn(e), (void*)(&struct4));
							throw;
						}
						<Module>.e(ref struct4);
					}
					catch
					{
						<Module>.a(ldftn(e), (void*)(&struct3));
						throw;
					}
					<Module>.e(ref struct3);
				}
				catch
				{
					<Module>.a(ldftn(e), (void*)pStruct0_0);
					throw;
				}
				<Module>.e(pStruct0_0);
			}
			catch
			{
				<Module>.a(ldftn(e), (void*)pStruct0_1);
				throw;
			}
			<Module>.e(pStruct0_1);
		}
		catch
		{
			if ((num & 4U) != 0U)
			{
				num &= 4294967291U;
				<Module>.a(ldftn(b), (void*)pStruct16_0);
			}
			throw;
		}
		return pStruct16_0;
	}

	// Token: 0x06000099 RID: 153 RVA: 0x0000EF8C File Offset: 0x0000E38C
	internal unsafe static void b(Struct16* pStruct16_0)
	{
		<Module>.a(pStruct16_0 + 8L);
	}

	// Token: 0x0600009A RID: 154 RVA: 0x0000E644 File Offset: 0x0000DA44
	internal unsafe static void a(Struct17* pStruct17_0)
	{
		<Module>.e(pStruct17_0);
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00001024 File Offset: 0x00000424
	internal static void bt()
	{
		<Module>.c(ref <Module>.f3);
		<Module>.a(ldftn(bs));
	}

	// Token: 0x0600009C RID: 156 RVA: 0x0001E22C File Offset: 0x0001D62C
	internal static void bs()
	{
		<Module>.d(ref <Module>.f3);
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00001048 File Offset: 0x00000448
	internal static void br()
	{
		<Module>.c(ref <Module>.f1);
		<Module>.a(ldftn(bq));
	}

	// Token: 0x0600009E RID: 158 RVA: 0x0001E244 File Offset: 0x0001D644
	internal static void bq()
	{
		<Module>.d(ref <Module>.f1);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x0000106C File Offset: 0x0000046C
	internal static void bp()
	{
		<Module>.c(ref <Module>.fz);
		<Module>.a(ldftn(bo));
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x0001E25C File Offset: 0x0001D65C
	internal static void bo()
	{
		<Module>.d(ref <Module>.fz);
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00001090 File Offset: 0x00000490
	internal static void bn()
	{
		<Module>.c(ref <Module>.fx);
		<Module>.a(ldftn(bm));
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x0001E274 File Offset: 0x0001D674
	internal static void bm()
	{
		<Module>.d(ref <Module>.fx);
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x000010B4 File Offset: 0x000004B4
	internal static void bl()
	{
		<Module>.a(ref <Module>.fv);
		<Module>.a(ldftn(bk));
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x0001E1E4 File Offset: 0x0001D5E4
	internal static void bk()
	{
		<Module>.d(ref <Module>.fv);
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x000010D8 File Offset: 0x000004D8
	internal static void bj()
	{
		<Module>.a(ref <Module>.ft);
		<Module>.a(ldftn(bi));
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x0001E1FC File Offset: 0x0001D5FC
	internal static void bi()
	{
		<Module>.d(ref <Module>.ft);
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x000010FC File Offset: 0x000004FC
	internal static void bh()
	{
		<Module>.a(ref <Module>.fr);
		<Module>.a(ldftn(bg));
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x0001E214 File Offset: 0x0001D614
	internal static void bg()
	{
		<Module>.d(ref <Module>.fr);
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x0006F484 File Offset: 0x00068084
	internal unsafe static void a(Struct15* pStruct15_0, [MarshalAs(UnmanagedType.U1)] bool bool_0, Struct15* pStruct15_1, [MarshalAs(UnmanagedType.U1)] bool bool_1, Struct15* pStruct15_2, Struct1* pStruct1_0, Struct1* pStruct1_1, Struct1* pStruct1_2, int int_0)
	{
		try
		{
			Struct1* pStruct1_3 = (!bool_0) ? <Module>.b(<Module>.b(pStruct15_0, 0L), 0L) : <Module>.b(<Module>.b(pStruct15_0, 1L), 1L);
			Struct1* pStruct1_4 = (!bool_0) ? <Module>.b(<Module>.b(pStruct15_0, 0L), 1L) : <Module>.b(<Module>.b(pStruct15_0, 1L), 0L);
			Struct1* pStruct1_5 = (!bool_0) ? <Module>.b(<Module>.b(pStruct15_0, 1L), 0L) : <Module>.b(<Module>.b(pStruct15_0, 0L), 1L);
			Struct1* pStruct1_6 = (!bool_0) ? <Module>.b(<Module>.b(pStruct15_0, 1L), 1L) : <Module>.b(<Module>.b(pStruct15_0, 0L), 0L);
			Struct1* pStruct1_7 = (!bool_1) ? <Module>.b(<Module>.b(pStruct15_1, 0L), 0L) : <Module>.b(<Module>.b(pStruct15_1, 1L), 1L);
			Struct1* pStruct1_8 = (!bool_1) ? <Module>.b(<Module>.b(pStruct15_1, 0L), 1L) : <Module>.b(<Module>.b(pStruct15_1, 1L), 0L);
			Struct1* pStruct1_9 = (!bool_1) ? <Module>.b(<Module>.b(pStruct15_1, 1L), 0L) : <Module>.b(<Module>.b(pStruct15_1, 0L), 1L);
			Struct1* pStruct1_10 = (!bool_1) ? <Module>.b(<Module>.b(pStruct15_1, 1L), 1L) : <Module>.b(<Module>.b(pStruct15_1, 0L), 0L);
			Struct1* pStruct1_11 = <Module>.d(<Module>.c(pStruct15_2, 0L), 0L);
			Struct1* pStruct1_12 = <Module>.d(<Module>.c(pStruct15_2, 0L), 1L);
			Struct1* pStruct1_13 = <Module>.d(<Module>.c(pStruct15_2, 1L), 0L);
			Struct1* pStruct1_14 = <Module>.d(<Module>.c(pStruct15_2, 1L), 1L);
			<Module>.a(int_0, <Module>.b(pStruct1_5), <Module>.b(pStruct1_7), <Module>.e(pStruct1_0));
			<Module>.a(int_0, <Module>.e(pStruct1_0), <Module>.b(pStruct1_4), <Module>.e(pStruct1_0));
			<Module>.a(int_0, <Module>.b(pStruct1_6), <Module>.b(pStruct1_7), <Module>.e(pStruct1_1));
			<Module>.b(int_0, <Module>.e(pStruct1_2), <Module>.e(pStruct1_1), <Module>.e(pStruct1_1));
			<Module>.c(int_0, <Module>.e(pStruct1_0), <Module>.e(pStruct1_1), <Module>.e(pStruct1_0));
			<Module>.d(int_0, <Module>.b(pStruct1_3), <Module>.e(pStruct1_0), <Module>.e(pStruct1_11));
			<Module>.a(int_0, <Module>.b(pStruct1_8), <Module>.b(pStruct1_6), <Module>.e(pStruct1_0));
			<Module>.a(int_0, <Module>.e(pStruct1_0), <Module>.b(pStruct1_9), <Module>.e(pStruct1_0));
			<Module>.a(int_0, <Module>.b(pStruct1_7), <Module>.b(pStruct1_6), <Module>.e(pStruct1_1));
			<Module>.b(int_0, <Module>.e(pStruct1_2), <Module>.e(pStruct1_1), <Module>.e(pStruct1_1));
			<Module>.c(int_0, <Module>.e(pStruct1_0), <Module>.e(pStruct1_1), <Module>.e(pStruct1_0));
			<Module>.d(int_0, <Module>.b(pStruct1_10), <Module>.e(pStruct1_0), <Module>.e(pStruct1_14));
			<Module>.a(int_0, <Module>.b(pStruct1_7), <Module>.b(pStruct1_6), <Module>.e(pStruct1_0));
			<Module>.b(int_0, <Module>.e(pStruct1_2), <Module>.e(pStruct1_0), <Module>.e(pStruct1_0));
			<Module>.a(int_0, <Module>.b(pStruct1_8), <Module>.b(pStruct1_4), <Module>.e(pStruct1_1));
			<Module>.c(int_0, <Module>.e(pStruct1_1), <Module>.e(pStruct1_0), <Module>.e(pStruct1_12));
			<Module>.a(int_0, <Module>.b(pStruct1_6), <Module>.b(pStruct1_7), <Module>.e(pStruct1_0));
			<Module>.b(int_0, <Module>.e(pStruct1_2), <Module>.e(pStruct1_0), <Module>.e(pStruct1_0));
			<Module>.a(int_0, <Module>.b(pStruct1_5), <Module>.b(pStruct1_9), <Module>.e(pStruct1_1));
			<Module>.c(int_0, <Module>.e(pStruct1_1), <Module>.e(pStruct1_0), <Module>.e(pStruct1_13));
		}
		catch
		{
			<Module>.a(ldftn(d), (void*)pStruct1_2);
			throw;
		}
		<Module>.d(pStruct1_2);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x0006F96C File Offset: 0x0006856C
	internal unsafe static void a(Struct15* pStruct15_0, double double_0, double double_1, Struct15* pStruct15_1)
	{
		double num = (double_0 - double_1) / (double_0 + double_1);
		a3 a = num;
		*(ref a + 8) = 0.0;
		Struct12 @struct;
		Struct12 struct2;
		<Module>.a(*<Module>.a(<Module>.d(<Module>.c(ref <Module>.fz, 0L), 0L), &@struct), *<Module>.b(<Module>.d(<Module>.c(ref <Module>.fz, 0L), 0L), &struct2), ref a);
		a3 a2 = (1.0 - num) * <Module>.b(double_0 / double_1);
		*(ref a2 + 8) = 0.0;
		Struct12 struct3;
		Struct12 struct4;
		<Module>.a(*<Module>.a(<Module>.d(<Module>.c(ref <Module>.fz, 0L), 1L), &struct3), *<Module>.b(<Module>.d(<Module>.c(ref <Module>.fz, 0L), 1L), &struct4), ref a2);
		a3 a3 = (1.0 + num) * <Module>.b(double_1 / double_0);
		*(ref a3 + 8) = 0.0;
		Struct12 struct5;
		Struct12 struct6;
		<Module>.a(*<Module>.a(<Module>.d(<Module>.c(ref <Module>.fz, 1L), 0L), &struct5), *<Module>.b(<Module>.d(<Module>.c(ref <Module>.fz, 1L), 0L), &struct6), ref a3);
		a3 a4 = -num;
		*(ref a4 + 8) = 0.0;
		Struct12 struct7;
		Struct12 struct8;
		<Module>.a(*<Module>.a(<Module>.d(<Module>.c(ref <Module>.fz, 1L), 1L), &struct7), *<Module>.b(<Module>.d(<Module>.c(ref <Module>.fz, 1L), 1L), &struct8), ref a4);
		Struct1 struct9;
		Struct1* pStruct1_ = <Module>.a(ref struct9, ref <Module>.fr);
		int int_;
		try
		{
			int_ = <Module>.c(<Module>.d(<Module>.c(ref <Module>.fz, 0L), 0L));
		}
		catch
		{
			<Module>.a(ldftn(d), (void*)(&struct9));
			throw;
		}
		<Module>.a(ref <Module>.fz, false, pStruct15_0, false, ref <Module>.fx, ref <Module>.fv, ref <Module>.ft, (Struct1*)pStruct1_, int_);
		Struct1 struct10;
		Struct1* pStruct1_2 = <Module>.a(ref struct10, ref <Module>.fr);
		int int_2;
		try
		{
			int_2 = <Module>.c(<Module>.d(<Module>.c(ref <Module>.fz, 0L), 0L));
		}
		catch
		{
			<Module>.a(ldftn(d), (void*)(&struct10));
			throw;
		}
		<Module>.a(ref <Module>.fx, false, ref <Module>.fz, true, pStruct15_1, ref <Module>.fv, ref <Module>.ft, (Struct1*)pStruct1_2, int_2);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x0006FC60 File Offset: 0x00068860
	internal unsafe static void a(int* pInt_0, int* pInt_1, double* pDouble_0, double* pDouble_1)
	{
		<Module>.a(ref <Module>.f3, <Module>.fq, pDouble_0[0L / 8L], ref <Module>.f1);
		double num = 0.0;
		ulong num2 = <Module>.c(<Module>.d(<Module>.c(ref <Module>.f1, 0L), 0L));
		int num3 = 1;
		while ((long)num3 < (long)num2)
		{
			num += *<Module>.c(<Module>.d(<Module>.c(ref <Module>.f1, 0L), 0L), (long)num3) * *<Module>.c(<Module>.d(<Module>.c(ref <Module>.f1, 0L), 0L), (long)num3) + *(<Module>.c(<Module>.d(<Module>.c(ref <Module>.f1, 0L), 0L), (long)num3) + 8L) * *(<Module>.c(<Module>.d(<Module>.c(ref <Module>.f1, 0L), 0L), (long)num3) + 8L);
			num += *<Module>.c(<Module>.d(<Module>.c(ref <Module>.f1, 1L), 1L), (long)num3) * *<Module>.c(<Module>.d(<Module>.c(ref <Module>.f1, 1L), 1L), (long)num3) + *(<Module>.c(<Module>.d(<Module>.c(ref <Module>.f1, 1L), 1L), (long)num3) + 8L) * *(<Module>.c(<Module>.d(<Module>.c(ref <Module>.f1, 1L), 1L), (long)num3) + 8L);
			num3++;
		}
		pDouble_1[0L / 8L] = num;
	}

	// Token: 0x060000AC RID: 172 RVA: 0x0006FE5C File Offset: 0x00068A5C
	internal unsafe static double a(bk* pBk_0, Struct15* pStruct15_0, double double_0)
	{
		<Module>.a(ref <Module>.f3, pStruct15_0);
		<Module>.a(ref <Module>.f1, pStruct15_0);
		<Module>.a(ref <Module>.fz, pStruct15_0);
		<Module>.a(ref <Module>.fx, pStruct15_0);
		<Module>.b(ref <Module>.fv, <Module>.d(<Module>.c(ref <Module>.fz, 0L), 0L));
		<Module>.b(ref <Module>.ft, <Module>.d(<Module>.c(ref <Module>.fz, 0L), 0L));
		a3 a = 1.0;
		*(ref a + 8) = 0.0;
		<Module>.c(ref <Module>.fr, <Module>.c(<Module>.d(<Module>.c(ref <Module>.fz, 0L), 0L)), ref a);
		<Module>.fq = double_0;
		int num = 1;
		int num2 = 1;
		bo bo = *(pBk_0 + 64L);
		*(ref bo + 8) = *(pBk_0 + 64L);
		*(ref bo + 16) = *(pBk_0 + 64L);
		*(ref bo + 24) = *(pBk_0 + 64L);
		*(ref bo + 32) = *(pBk_0 + 64L);
		*(ref bo + 40) = *(pBk_0 + 64L);
		bp bp = double_0;
		int num3 = 250;
		int num4 = 25;
		double num5 = 30.0;
		bp bp2 = double_0 - 30.0;
		bp bp3 = double_0 + 30.0;
		bp bp4 = 0.0;
		bp bp5 = 0.0;
		void* ptr;
		double result;
		if (<Module>.a(&ptr, (int*)(&num), (int*)(&num2), (double*)(&bp), (double*)(&bp2), (double*)(&bp3), (double*)(&bo), (int*)(&num3), (int*)(&num4), (double*)(&num5)) != 1501)
		{
			result = double_0;
		}
		else
		{
			int num6 = 0;
			int num7 = 0;
			while (num7 == 0)
			{
				if (<Module>.a(&ptr, (double*)(&bp4), (double*)(&bp5), &num6) != 1501)
				{
					return double_0;
				}
				if (num6 == -1 || num6 == -2 || num6 == -3 || num6 == -4 || num6 == -5 || num6 == -6)
				{
					num7 = 1;
				}
				if (num6 == 1)
				{
					<Module>.a(&num2, &num, (double*)(&bp), (double*)(&bp4));
				}
				if (num6 == 2)
				{
					int num8 = <Module>.a(<Module>.f6, (int*)(&num), (int*)(&num2), (double*)(&bp5), (double*)(&bp), (double*)(&bo));
					if (num8 != 1501)
					{
						return double_0;
					}
				}
			}
			int num9;
			int num10;
			double num11;
			double num12;
			if (<Module>.a(&ptr, &num9, &num10, &num11, &num12) != 1501)
			{
				result = double_0;
			}
			else if (<Module>.a(&ptr) != 1501)
			{
				result = double_0;
			}
			else
			{
				result = *(ref bp + 0L);
			}
		}
		return result;
	}

	// Token: 0x060000AD RID: 173 RVA: 0x000700E0 File Offset: 0x00068CE0
	internal unsafe static void a(bk* pBk_0, Struct0* pStruct0_0, int int_0, double double_0, Struct1* pStruct1_0)
	{
		int num = <Module>.c(pStruct0_0);
		<Module>.a(num, <Module>.b(pStruct0_0), <Module>.f(pBk_0 + 16L), 6.283185307179586 * (double)int_0 * double_0, 0.0, 1.0, 0.0, <Module>.f(pBk_0 + 912L));
		<Module>.a(num, <Module>.f(pBk_0 + 912L), <Module>.f(pBk_0 + 936L));
		<Module>.b(num, <Module>.f(pBk_0 + 912L), <Module>.f(pBk_0 + 960L));
		for (int i = 0; i < num; i++)
		{
			*<Module>.c(pStruct1_0, (long)i) = *<Module>.c(pBk_0 + 936L, (long)i);
			*(<Module>.c(pStruct1_0, (long)i) + 8L) = *<Module>.c(pBk_0 + 960L, (long)i);
		}
	}

	// Token: 0x060000AE RID: 174 RVA: 0x000701E8 File Offset: 0x00068DE8
	internal unsafe static void a(bk* pBk_0, Struct1* pStruct1_0, Struct1* pStruct1_1)
	{
		ulong num = <Module>.c(pStruct1_1);
		for (ulong num2 = 0UL; num2 < num; num2 += 1UL)
		{
			double num3 = *<Module>.c(pStruct1_0, num2) * *<Module>.b(pStruct1_1, num2) - *(<Module>.c(pStruct1_0, num2) + 8L) * *(<Module>.b(pStruct1_1, num2) + 8L);
			double num4 = *<Module>.c(pStruct1_0, num2) * *(<Module>.b(pStruct1_1, num2) + 8L) + *(<Module>.c(pStruct1_0, num2) + 8L) * *<Module>.b(pStruct1_1, num2);
			*<Module>.c(pStruct1_0, num2) = num3;
			*(<Module>.c(pStruct1_0, num2) + 8L) = num4;
		}
	}

	// Token: 0x060000AF RID: 175 RVA: 0x000702AC File Offset: 0x00068EAC
	internal unsafe static double a(bk* pBk_0, a3* pA3_0, a3* pA3_1, a3* pA3_2)
	{
		double double_ = 0.0;
		double num = *(double*)pA3_0;
		double num2 = *(double*)(pA3_0 + 8L / (long)sizeof(a3));
		double num3 = *(double*)pA3_1;
		double num4 = *(double*)(pA3_1 + 8L / (long)sizeof(a3));
		double num5 = *(double*)pA3_2;
		double num6 = *(double*)(pA3_2 + 8L / (long)sizeof(a3));
		double num7 = <Module>.a(num - num3);
		double num8 = <Module>.a(num3 - num5);
		double num9 = <Module>.a(num5 - num);
		int num10 = 0;
		if (num7 < 0.002)
		{
			num10++;
		}
		if (num8 < 0.002)
		{
			num10++;
		}
		if (num9 < 0.002)
		{
			num10++;
		}
		double num11;
		double num12;
		double num14;
		if (num10 > 1)
		{
			num11 = 0.0;
		}
		else
		{
			num12 = num;
			double num13 = num2;
			num14 = num3;
			double num15 = num4;
			double num16 = num5;
			double num17 = num6;
			if (num7 < 0.002)
			{
				num14 = num5;
				num15 = num6;
				num16 = num3;
				num17 = num4;
			}
			if (num8 < 0.002)
			{
				num12 = num3;
				num13 = num4;
				num14 = num;
				num15 = num2;
			}
			double num18 = (num15 - num13) / (num14 - num12);
			double num19 = (num17 - num15) / (num16 - num14);
			if (num18 - num19 == 0.0)
			{
				num11 = 0.0;
			}
			else
			{
				num11 = -num19 * (num14 + num12) + num18 * (num14 + num16) + num18 * num19 * (num17 - num13);
				num11 /= 2.0 * (num18 - num19);
				double_ = -(2.0 * num11 - num14 - num16) / (2.0 * num19) + (num15 + num17) / 2.0;
			}
			if (<Module>.a(num11) >= 1.0 || <Module>.a(double_) > 1.0)
			{
				num11 = 0.0;
			}
		}
		num12 = num - num11;
		num14 = num3 - num11;
		double num20 = num12;
		double num21 = num20 * num20;
		double num22 = num2;
		double num23 = <Module>.b(num21 + num22 * num22);
		double num24 = <Module>.a(num2, num12);
		double num25 = <Module>.a(num4, num14);
		double double_2 = 2.0 * num24 - num25;
		double result;
		if (<Module>.d(double_2) >= 0.0)
		{
			result = num11 + num23;
		}
		else
		{
			result = num11 - num23;
		}
		return result;
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x000704E0 File Offset: 0x000690E0
	internal unsafe static void a(bk* pBk_0, Struct1* pStruct1_0, Struct0* pStruct0_0)
	{
		for (ulong num = 0UL; num < (ulong)((long)(*(pBk_0 + 4L))); num += 1UL)
		{
			*<Module>.c(pBk_0 + 912L, num) = *<Module>.b(pStruct1_0, num);
			*<Module>.c(pBk_0 + 936L, num) = *(<Module>.b(pStruct1_0, num) + 8L);
		}
		<Module>.a(*(pBk_0 + 4L), <Module>.f(pBk_0 + 936L), <Module>.f(pBk_0 + 912L), <Module>.f(pBk_0 + 960L));
		*<Module>.c(pStruct0_0, 0L) = *<Module>.c(pBk_0 + 960L, 0L);
		double num2 = 3.141592653589793;
		for (ulong num3 = 1UL; num3 < <Module>.c(pBk_0 + 960L); num3 += 1UL)
		{
			double num4 = *<Module>.c(pBk_0 + 960L, num3) - *<Module>.c(pBk_0 + 960L, num3 - 1UL);
			if (num4 > num2)
			{
				num4 -= 2.0 * num2;
			}
			else if (num4 < -num2)
			{
				num4 += 2.0 * num2;
			}
			*<Module>.c(pStruct0_0, num3) = *<Module>.c(pStruct0_0, num3 - 1UL) + num4;
		}
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x0007066C File Offset: 0x0006926C
	internal unsafe static void a(bk* pBk_0, Struct1* pStruct1_0, Struct1* pStruct1_1, Struct0* pStruct0_0, Struct0* pStruct0_1, Struct1* pStruct1_2)
	{
		<Module>.a(pBk_0, pStruct1_0, pStruct0_0);
		<Module>.a(*(pBk_0 + 4L), -1.0, <Module>.f(pStruct0_0), 1);
		<Module>.a(*(pBk_0 + 4L), <Module>.b(pStruct1_0), <Module>.f(pBk_0 + 912L));
		<Module>.a(*(pBk_0 + 4L), <Module>.b(pStruct1_1), <Module>.f(pBk_0 + 936L));
		<Module>.c(*(pBk_0 + 4L), <Module>.f(pBk_0 + 912L), <Module>.f(pBk_0 + 912L));
		<Module>.c(*(pBk_0 + 4L), <Module>.f(pBk_0 + 936L), <Module>.f(pBk_0 + 936L));
		<Module>.b(*(pBk_0 + 4L), <Module>.f(pBk_0 + 16L), <Module>.f(pBk_0 + 936L), <Module>.f(pBk_0 + 936L));
		<Module>.c(*(pBk_0 + 4L), <Module>.f(pBk_0 + 912L), <Module>.f(pBk_0 + 936L), <Module>.f(pStruct0_1));
		<Module>.d(*(pBk_0 + 4L), <Module>.f(pStruct0_1), <Module>.f(pStruct0_1));
		double double_ = 10.0 / (<Module>.c(10.0) * -8.686);
		<Module>.a(*(pBk_0 + 4L), double_, <Module>.f(pStruct0_1), 1);
		for (int i = 0; i < *(pBk_0 + 4L); i++)
		{
			*<Module>.c(pStruct1_2, (long)i) = *<Module>.c(pStruct0_1, (long)i);
			*(<Module>.c(pStruct1_2, (long)i) + 8L) = *<Module>.c(pStruct0_0, (long)i);
		}
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00070870 File Offset: 0x00069470
	internal unsafe static int a(bk* pBk_0, Struct0* pStruct0_0)
	{
		<Module>.e(*(pBk_0 + 4L) * 2 - 2, <Module>.b(pStruct0_0), <Module>.f(pBk_0 + 1080L));
		Struct10 @struct;
		Struct10 struct2;
		Struct10 struct3;
		Struct10 struct4;
		Struct10 struct5;
		Struct10 struct6;
		long num = <Module>.a(*<Module>.a(pBk_0 + 1080L, &@struct), *<Module>.a(&struct2, *<Module>.a(pBk_0 + 1080L, &struct3), *<Module>.b(<Module>.a(<Module>.a(pBk_0 + 1080L, &struct4), &struct5, (long)(*(pBk_0 + 4L) * 2)), &struct6, 2L)));
		return (int)num;
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x0007092C File Offset: 0x0006952C
	internal unsafe static void a(bk* pBk_0, double double_0, Struct15* pStruct15_0, Struct1* pStruct1_0, Struct1* pStruct1_1)
	{
		Struct1* pStruct1_2 = pBk_0 + 984L;
		Struct1* pStruct1_3 = pBk_0 + 1008L;
		Struct1* pStruct1_4 = pBk_0 + 1032L;
		for (int i = 0; i < *(pBk_0 + 4L); i++)
		{
			a3 a = double_0;
			*(ref a + 8) = 0.0;
			cpblk(<Module>.c(pStruct1_2, (long)i), ref a, 16);
		}
		<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_2), <Module>.e(pStruct1_3));
		<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_3), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)));
		<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.b(pStruct1_0), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)));
		<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_3), <Module>.b(pStruct1_0), <Module>.e(pStruct1_4));
		<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_4), <Module>.e(pStruct1_4));
		<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_2), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)));
		<Module>.c(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), <Module>.e(pStruct1_4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)));
		<Module>.a(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)), <Module>.b(pStruct1_1), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)));
		<Module>.c(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)), <Module>.e(pStruct1_4), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)));
		<Module>.a(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L)), 1);
		<Module>.a(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)), 1, <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L)), 1);
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00070CB4 File Offset: 0x000698B4
	internal unsafe static double a(bk* pBk_0, Struct1* pStruct1_0, Struct0* pStruct0_0, Struct1* pStruct1_1)
	{
		Struct1* pStruct1_2 = pBk_0 + 984L;
		Struct1* pStruct1_3 = pBk_0 + 1008L;
		Struct1* pStruct1_4 = pBk_0 + 1032L;
		Struct1* pStruct1_5 = pBk_0 + 1056L;
		Struct0* pStruct0_ = pBk_0 + 912L;
		a3 a = 0.0;
		*(ref a + 8) = 0.0;
		Struct12 @struct;
		Struct12 struct2;
		<Module>.a(*<Module>.a(pStruct1_2, &@struct), *<Module>.b(pStruct1_2, &struct2), ref a);
		for (int i = *(pBk_0 + 8L) - 1; i >= 0; i--)
		{
			a3 a2 = *<Module>.b(pStruct0_0, (long)i);
			*(ref a2 + 8) = 0.0;
			Struct12 struct3;
			Struct12 struct4;
			<Module>.a(*<Module>.a(pStruct1_3, &struct3), *<Module>.b(pStruct1_3, &struct4), ref a2);
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_3), <Module>.e(pStruct1_2), <Module>.e(pStruct1_4));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_4), <Module>.e(pStruct1_4));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_3), <Module>.e(pStruct1_5));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_5), <Module>.e(pStruct1_2));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_3), <Module>.e(pStruct1_5));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_5), <Module>.e(pStruct1_2));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_4), <Module>.e(pStruct1_2));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_3), <Module>.e(pStruct1_2));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_2), <Module>.b(pStruct1_1), <Module>.e(pStruct1_4));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_3), <Module>.e(pStruct1_4), <Module>.e(pStruct1_5));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_5), <Module>.e(pStruct1_5));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_4), <Module>.e(pStruct1_5), <Module>.e(pStruct1_2));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_3), <Module>.e(pStruct1_4));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_3), <Module>.e(pStruct1_5));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_4), <Module>.e(pStruct1_4));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_4), <Module>.e(pStruct1_5), <Module>.e(pStruct1_4));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pStruct1_3), <Module>.e(pStruct1_4), <Module>.e(pStruct1_2));
		}
		<Module>.b(*(pBk_0 + 4L), <Module>.b(pStruct1_0), <Module>.e(pStruct1_2), <Module>.e(pStruct1_4));
		<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_4), <Module>.f(pStruct0_));
		return <Module>.a(*(pBk_0 + 4L), <Module>.f(pStruct0_), 1, <Module>.f(pStruct0_), 1);
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00071094 File Offset: 0x00069C94
	internal unsafe static void a(bk* pBk_0, Struct1* pStruct1_0, Struct15* pStruct15_0)
	{
		Struct1* pStruct1_ = <Module>.b(<Module>.b(pStruct15_0, 0L), 0L);
		Struct1* pStruct1_2 = <Module>.b(<Module>.b(pStruct15_0, 0L), 1L);
		Struct1* pStruct1_3 = <Module>.b(<Module>.b(pStruct15_0, 1L), 0L);
		Struct1* pStruct1_4 = <Module>.b(<Module>.b(pStruct15_0, 1L), 1L);
		Struct1* pStruct1_5 = pBk_0 + 1008L;
		Struct1* pStruct1_6 = pBk_0 + 1032L;
		<Module>.b(*(pBk_0 + 4L), <Module>.e(pStruct1_0), <Module>.b(pStruct1_), <Module>.e(pStruct1_5));
		<Module>.a(*(pBk_0 + 4L), <Module>.b(pStruct1_4), <Module>.e(pStruct1_5), <Module>.e(pStruct1_6));
		<Module>.a(*(pBk_0 + 4L), <Module>.b(pStruct1_2), <Module>.b(pStruct1_3), <Module>.e(pStruct1_0));
		<Module>.d(*(pBk_0 + 4L), <Module>.e(pStruct1_6), <Module>.e(pStruct1_0), <Module>.e(pStruct1_0));
		<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_5), <Module>.e(pStruct1_0), <Module>.e(pStruct1_0));
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x000711E4 File Offset: 0x00069DE4
	internal unsafe static void a(bk* pBk_0, Struct15* pStruct15_0, Struct15* pStruct15_1, Struct15* pStruct15_2)
	{
		Struct1 @struct;
		Struct1* pStruct1_ = <Module>.a(ref @struct, pBk_0 + 40L);
		bk* pStruct1_2;
		bk* pStruct1_3;
		int int_;
		try
		{
			pStruct1_2 = pBk_0 + 984L;
			pStruct1_3 = pBk_0 + 1008L;
			int_ = *(pBk_0 + 4L);
		}
		catch
		{
			<Module>.a(ldftn(d), (void*)(&@struct));
			throw;
		}
		<Module>.a(pStruct15_0, false, pStruct15_1, false, pStruct15_2, pStruct1_2, pStruct1_3, (Struct1*)pStruct1_, int_);
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x0007125C File Offset: 0x00069E5C
	internal unsafe static void a(bk* pBk_0, Struct15* pStruct15_0, ulong ulong_0, ulong ulong_1, ulong ulong_2)
	{
		ulong num = <Module>.e(pStruct15_0);
		if (<Module>.d(pStruct15_0) == null)
		{
			<Module>.e(<Module>.c(pStruct15_0, 0L));
		}
		if (<Module>.d(pStruct15_0) == null && <Module>.d(<Module>.c(pStruct15_0, 0L)) == null)
		{
			<Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L));
		}
		if (num != ulong_0)
		{
			<Module>.b(pStruct15_0, ulong_0);
		}
		Struct20* ptr = <Module>.e(pStruct15_0);
		Struct20* ptr2 = <Module>.f(pStruct15_0);
		while (ptr != ptr2)
		{
			Struct20* ptr3 = ptr;
			if (<Module>.e(ptr3) != ulong_1)
			{
				<Module>.c(ptr3, ulong_1);
			}
			Struct20* pStruct20_ = ptr3;
			Struct1* ptr4 = <Module>.e(pStruct20_);
			Struct1* ptr5 = <Module>.f(pStruct20_);
			while (ptr4 != ptr5)
			{
				Struct1* pStruct1_ = ptr4;
				if (<Module>.c(pStruct1_) != ulong_2)
				{
					<Module>.b(pStruct1_, ulong_2);
				}
				ptr4 += 24L / (long)sizeof(Struct1);
			}
			ptr += 24L / (long)sizeof(Struct20);
		}
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00071360 File Offset: 0x00069F60
	internal unsafe static void a(bk* pBk_0, Struct18* pStruct18_0, ulong ulong_0, ulong ulong_1, ulong ulong_2, ulong ulong_3)
	{
		ulong num = <Module>.e(pStruct18_0);
		if (<Module>.d(pStruct18_0) == null)
		{
			<Module>.e(<Module>.b(pStruct18_0, 0L));
		}
		if (<Module>.d(pStruct18_0) == null && <Module>.d(<Module>.b(pStruct18_0, 0L)) == null)
		{
			<Module>.e(<Module>.c(<Module>.b(pStruct18_0, 0L), 0L));
		}
		if (<Module>.d(pStruct18_0) == null && <Module>.d(<Module>.b(pStruct18_0, 0L)) == null && <Module>.d(<Module>.c(<Module>.b(pStruct18_0, 0L), 0L)) == null)
		{
			<Module>.c(<Module>.d(<Module>.c(<Module>.b(pStruct18_0, 0L), 0L), 0L));
		}
		if (num != ulong_0)
		{
			<Module>.a(pStruct18_0, ulong_0);
		}
		Struct15* ptr = <Module>.e(pStruct18_0);
		Struct15* ptr2 = <Module>.f(pStruct18_0);
		while (ptr != ptr2)
		{
			Struct15* ptr3 = ptr;
			if (<Module>.e(ptr3) != ulong_1)
			{
				<Module>.b(ptr3, ulong_1);
			}
			Struct15* pStruct15_ = ptr3;
			Struct20* ptr4 = <Module>.e(pStruct15_);
			Struct20* ptr5 = <Module>.f(pStruct15_);
			while (ptr4 != ptr5)
			{
				Struct20* ptr6 = ptr4;
				if (<Module>.e(ptr6) != ulong_2)
				{
					<Module>.c(ptr6, ulong_2);
				}
				Struct20* pStruct20_ = ptr6;
				Struct1* ptr7 = <Module>.e(pStruct20_);
				Struct1* ptr8 = <Module>.f(pStruct20_);
				while (ptr7 != ptr8)
				{
					Struct1* pStruct1_ = ptr7;
					if (<Module>.c(pStruct1_) != ulong_3)
					{
						<Module>.b(pStruct1_, ulong_3);
					}
					ptr7 += 24L / (long)sizeof(Struct1);
				}
				ptr4 += 24L / (long)sizeof(Struct20);
			}
			ptr += 24L / (long)sizeof(Struct15);
		}
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00071520 File Offset: 0x0006A120
	internal unsafe static void d(bk* pBk_0, double double_0, int int_0, Struct1* pStruct1_0)
	{
		Struct1* pStruct1_ = pBk_0 + 984L;
		Struct1* pStruct1_2 = pBk_0 + 1008L;
		<Module>.a(pBk_0, double_0, pBk_0 + 792L, pBk_0 + 680L, pBk_0 + 704L);
		if (int_0 == 0)
		{
			Struct1* pStruct1_3 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 0L);
			Struct1* pStruct1_4 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 1L);
			Struct1* pStruct1_5 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 0L);
			Struct1* pStruct1_6 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 1L);
			Struct1* pStruct1_7 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 0L), 0L);
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_5), <Module>.e(pStruct1_7), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_4), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_6), <Module>.e(pStruct1_7), <Module>.e(pStruct1_2));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_2));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_2), <Module>.e(pStruct1_));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pStruct1_3), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
		}
		else if (int_0 == *(pBk_0 + 8L) - 1)
		{
			Struct1* pStruct1_8 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 0L), 0L);
			Struct1* pStruct1_9 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 0L), 1L);
			Struct1* pStruct1_10 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 1L), 0L);
			Struct1* pStruct1_11 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 1L), 1L);
			Struct1* pStruct1_12 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 0L);
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_10), <Module>.e(pStruct1_12), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_9), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_11), <Module>.e(pStruct1_12), <Module>.e(pStruct1_2));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_2));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_2), <Module>.e(pStruct1_));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pStruct1_8), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
		}
		else
		{
			Struct1* pStruct1_13 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 0L), 0L);
			Struct1* pStruct1_14 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 0L), 1L);
			Struct1* pStruct1_15 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 1L), 0L);
			Struct1* pStruct1_16 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 1L), 1L);
			Struct1* pStruct1_17 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 0L);
			Struct1* pStruct1_18 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 1L);
			Struct1* pStruct1_19 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 0L);
			Struct1* pStruct1_20 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 1L);
			Struct1* pStruct1_21 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 0L), 0L);
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_19), <Module>.e(pStruct1_21), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_18), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_20), <Module>.e(pStruct1_21), <Module>.e(pStruct1_2));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_2));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_2), <Module>.e(pStruct1_));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pStruct1_17), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_15), <Module>.e(pStruct1_0), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_14), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_16), <Module>.e(pStruct1_0), <Module>.e(pStruct1_2));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_2));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_2), <Module>.e(pStruct1_));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pStruct1_13), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
		}
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00071C78 File Offset: 0x0006A878
	internal unsafe static void c(bk* pBk_0, double double_0, int int_0, Struct1* pStruct1_0)
	{
		Struct1* pStruct1_ = pBk_0 + 984L;
		Struct1* pStruct1_2 = pBk_0 + 1008L;
		<Module>.a(pBk_0, double_0, pBk_0 + 792L, pBk_0 + 680L, pBk_0 + 704L);
		if (int_0 == 0)
		{
			Struct1* pStruct1_3 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 1L);
			Struct1* pStruct1_4 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 1L);
			Struct1* pStruct1_5 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 0L), 0L);
			Struct1* pStruct1_6 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 0L), 1L);
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_6), <Module>.e(pStruct1_3), <Module>.e(pStruct1_0));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_4), <Module>.e(pStruct1_5), <Module>.e(pStruct1_));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_), <Module>.e(pStruct1_));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_0), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
		}
		else if (int_0 == *(pBk_0 + 8L) - 1)
		{
			Struct1* pStruct1_7 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 0L), 1L);
			Struct1* pStruct1_8 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 1L), 1L);
			Struct1* pStruct1_9 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 0L);
			Struct1* pStruct1_10 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 1L);
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_10), <Module>.e(pStruct1_7), <Module>.e(pStruct1_0));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_9), <Module>.e(pStruct1_8), <Module>.e(pStruct1_));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_), <Module>.e(pStruct1_));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_0), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
		}
		else
		{
			Struct1* pStruct1_11 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 0L), 1L);
			Struct1* pStruct1_12 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 1L), 1L);
			Struct1* pStruct1_13 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 0L);
			Struct1* pStruct1_14 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 1L);
			Struct1* pStruct1_15 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 0L);
			Struct1* pStruct1_16 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 1L);
			Struct1* pStruct1_17 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 0L), 0L);
			Struct1* pStruct1_18 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 0L), 1L);
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_15), <Module>.e(pStruct1_17), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_14), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_17), <Module>.e(pStruct1_16), <Module>.e(pStruct1_2));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_2));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_2), <Module>.e(pStruct1_));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pStruct1_13), <Module>.e(pStruct1_), <Module>.e(pStruct1_2));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_18), <Module>.e(pStruct1_14), <Module>.e(pStruct1_0));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_16), <Module>.e(pStruct1_17), <Module>.e(pStruct1_));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_), <Module>.e(pStruct1_));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_0), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_0), <Module>.e(pStruct1_11), <Module>.e(pStruct1_0));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_12), <Module>.e(pStruct1_));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_), <Module>.e(pStruct1_));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_0), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
		}
	}

	// Token: 0x060000BB RID: 187 RVA: 0x00072304 File Offset: 0x0006AF04
	internal unsafe static void b(bk* pBk_0, double double_0, int int_0, Struct1* pStruct1_0)
	{
		Struct1* pStruct1_ = pBk_0 + 984L;
		Struct1* pStruct1_2 = pBk_0 + 1008L;
		<Module>.a(pBk_0, double_0, pBk_0 + 792L, pBk_0 + 680L, pBk_0 + 704L);
		if (int_0 == 0)
		{
			Struct1* pStruct1_3 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 0L);
			Struct1* pStruct1_4 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 1L);
			Struct1* pStruct1_5 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 0L), 0L);
			Struct1* pStruct1_6 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 1L), 0L);
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_3), <Module>.e(pStruct1_6), <Module>.e(pStruct1_0));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_4), <Module>.e(pStruct1_5), <Module>.e(pStruct1_));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_), <Module>.e(pStruct1_));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_0), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
		}
		else if (int_0 == *(pBk_0 + 8L) - 1)
		{
			Struct1* pStruct1_7 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 1L), 0L);
			Struct1* pStruct1_8 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 1L), 1L);
			Struct1* pStruct1_9 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 0L);
			Struct1* pStruct1_10 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 0L);
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_7), <Module>.e(pStruct1_10), <Module>.e(pStruct1_0));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_9), <Module>.e(pStruct1_8), <Module>.e(pStruct1_));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_), <Module>.e(pStruct1_));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_0), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
		}
		else
		{
			Struct1* pStruct1_11 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 1L), 0L);
			Struct1* pStruct1_12 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 1L), 1L);
			Struct1* pStruct1_13 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 0L);
			Struct1* pStruct1_14 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 1L);
			Struct1* pStruct1_15 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 0L);
			Struct1* pStruct1_16 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 1L);
			Struct1* pStruct1_17 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 0L), 0L);
			Struct1* pStruct1_18 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 1L), 0L);
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_14), <Module>.e(pStruct1_12), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_15), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_12), <Module>.e(pStruct1_13), <Module>.e(pStruct1_2));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_2));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_2), <Module>.e(pStruct1_));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pStruct1_16), <Module>.e(pStruct1_), <Module>.e(pStruct1_2));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_11), <Module>.e(pStruct1_15), <Module>.e(pStruct1_0));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_13), <Module>.e(pStruct1_12), <Module>.e(pStruct1_));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_), <Module>.e(pStruct1_));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_0), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_0), <Module>.e(pStruct1_18), <Module>.e(pStruct1_0));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_17), <Module>.e(pStruct1_2), <Module>.e(pStruct1_));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_), <Module>.e(pStruct1_));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_0), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
		}
	}

	// Token: 0x060000BC RID: 188 RVA: 0x00072990 File Offset: 0x0006B590
	internal unsafe static void a(bk* pBk_0, double double_0, int int_0, Struct1* pStruct1_0)
	{
		Struct1* pStruct1_ = pBk_0 + 984L;
		Struct1* pStruct1_2 = pBk_0 + 1008L;
		<Module>.a(pBk_0, double_0, pBk_0 + 792L, pBk_0 + 680L, pBk_0 + 704L);
		if (int_0 == 0)
		{
			Struct1* pStruct1_3 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 1L);
			Struct1* pStruct1_4 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 0L), 0L);
			Struct1* pStruct1_5 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 0L), 1L);
			Struct1* pStruct1_6 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 1L), 0L);
			Struct1* pStruct1_7 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 1L), 1L);
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_5), <Module>.e(pStruct1_3), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_6), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_4), <Module>.e(pStruct1_3), <Module>.e(pStruct1_2));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_2));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_2), <Module>.e(pStruct1_));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pStruct1_7), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
		}
		else if (int_0 == *(pBk_0 + 8L) - 1)
		{
			Struct1* pStruct1_8 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 - 1)), 1L), 1L);
			Struct1* pStruct1_9 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 0L);
			Struct1* pStruct1_10 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 1L);
			Struct1* pStruct1_11 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 0L);
			Struct1* pStruct1_12 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 1L);
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_10), <Module>.e(pStruct1_8), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_11), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_8), <Module>.e(pStruct1_9), <Module>.e(pStruct1_2));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_2));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_2), <Module>.e(pStruct1_));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pStruct1_12), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
		}
		else
		{
			Struct1* pStruct1_13 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 840L, (long)(int_0 - 1)), 1L), 1L);
			Struct1* pStruct1_14 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 0L);
			Struct1* pStruct1_15 = <Module>.d(<Module>.c(pBk_0 + 792L, 0L), 1L);
			Struct1* pStruct1_16 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 0L);
			Struct1* pStruct1_17 = <Module>.d(<Module>.c(pBk_0 + 792L, 1L), 1L);
			Struct1* pStruct1_18 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 0L), 0L);
			Struct1* pStruct1_19 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 0L), 1L);
			Struct1* pStruct1_20 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 1L), 0L);
			Struct1* pStruct1_21 = <Module>.d(<Module>.c(<Module>.b(pBk_0 + 864L, (long)(int_0 + 1)), 1L), 1L);
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_15), <Module>.e(pStruct1_13), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_16), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_13), <Module>.e(pStruct1_14), <Module>.e(pStruct1_2));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_2));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_2), <Module>.e(pStruct1_));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pStruct1_17), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_19), <Module>.e(pStruct1_0), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_20), <Module>.e(pStruct1_));
			<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_0), <Module>.e(pStruct1_18), <Module>.e(pStruct1_2));
			<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 40L), <Module>.e(pStruct1_2), <Module>.e(pStruct1_2));
			<Module>.c(*(pBk_0 + 4L), <Module>.e(pStruct1_), <Module>.e(pStruct1_2), <Module>.e(pStruct1_));
			<Module>.d(*(pBk_0 + 4L), <Module>.e(pStruct1_21), <Module>.e(pStruct1_), <Module>.e(pStruct1_0));
		}
	}

	// Token: 0x060000BD RID: 189 RVA: 0x000730E8 File Offset: 0x0006BCE8
	internal unsafe static void a(bk* pBk_0, [MarshalAs(UnmanagedType.U1)] bool bool_0, [MarshalAs(UnmanagedType.U1)] bool bool_1, [MarshalAs(UnmanagedType.U1)] bool bool_2, double double_0, double double_1, Struct15* pStruct15_0)
	{
		if (bool_0)
		{
			double double_2 = 0.5 / *<Module>.b(pBk_0 + 80L);
			<Module>.a(pBk_0, pBk_0 + 80L, 2, double_2, pBk_0 + 536L);
			<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_0, 0L), 0L), pBk_0 + 536L);
			<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_0, 0L), 0L), pBk_0 + 536L);
			<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_0, 0L), 1L), pBk_0 + 536L);
			<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_0, 1L), 0L), pBk_0 + 536L);
		}
		if (!bool_1)
		{
			<Module>.a(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L), <Module>.d(<Module>.c(pStruct15_0, 1L), 1L));
			<Module>.a(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L), <Module>.d(<Module>.c(pStruct15_0, 0L), 1L));
		}
		if (bool_2)
		{
			<Module>.a(pStruct15_0, double_1, double_0, pStruct15_0);
		}
	}

	// Token: 0x060000BE RID: 190 RVA: 0x0007328C File Offset: 0x0006BE8C
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool a(bk* pBk_0, Struct15* pStruct15_0, Struct15* pStruct15_1, Struct0* pStruct0_0, [MarshalAs(UnmanagedType.U1)] bool bool_0, [MarshalAs(UnmanagedType.U1)] bool bool_1, [MarshalAs(UnmanagedType.U1)] bool bool_2, [MarshalAs(UnmanagedType.U1)] bool bool_3)
	{
		bool result;
		if (<Module>.e(pStruct15_0) != 2L)
		{
			result = false;
		}
		else
		{
			Struct20* ptr = <Module>.e(pStruct15_0);
			Struct20* ptr2 = <Module>.f(pStruct15_0);
			while (ptr != ptr2)
			{
				Struct20* pStruct20_ = ptr;
				if (<Module>.e(pStruct20_) != 2L)
				{
					return 0;
				}
				ptr += 24L / (long)sizeof(Struct20);
			}
			if (<Module>.e(pStruct15_1) != 2L)
			{
				result = false;
			}
			else
			{
				Struct20* ptr3 = <Module>.e(pStruct15_1);
				Struct20* ptr4 = <Module>.f(pStruct15_1);
				while (ptr3 != ptr4)
				{
					Struct20* pStruct20_2 = ptr3;
					if (<Module>.e(pStruct20_2) != 2L)
					{
						return 0;
					}
					ptr3 += 24L / (long)sizeof(Struct20);
				}
				double num = 50.0;
				double double_ = num;
				if (bool_3)
				{
					double_ = <Module>.a(pBk_0, pStruct15_0, num);
					<Module>.a(pStruct15_0, num, double_, pStruct15_0);
					<Module>.a(pStruct15_1, num, double_, pStruct15_1);
				}
				if (!bool_0)
				{
					<Module>.a(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L), <Module>.d(<Module>.c(pStruct15_0, 1L), 1L));
					<Module>.a(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L), <Module>.d(<Module>.c(pStruct15_0, 0L), 1L));
					<Module>.a(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L), <Module>.d(<Module>.c(pStruct15_1, 1L), 1L));
					<Module>.a(<Module>.d(<Module>.c(pStruct15_1, 1L), 0L), <Module>.d(<Module>.c(pStruct15_1, 0L), 1L));
				}
				bool bool_4 = true;
				double double_2 = -0.5 / *<Module>.b(pBk_0 + 80L);
				<Module>.a(pBk_0, pBk_0 + 80L, 2, double_2, pBk_0 + 536L);
				<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_0, 0L), 0L), pBk_0 + 536L);
				<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_0, 0L), 0L), pBk_0 + 536L);
				<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_0, 0L), 1L), pBk_0 + 536L);
				<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_0, 1L), 0L), pBk_0 + 536L);
				<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_1, 0L), 0L), pBk_0 + 536L);
				<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_1, 0L), 0L), pBk_0 + 536L);
				<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_1, 0L), 1L), pBk_0 + 536L);
				<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_1, 1L), 0L), pBk_0 + 536L);
				*<Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L), 0L) = <Module>.a(pBk_0, <Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L), 1L), <Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L), 2L), <Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L), 3L));
				*(<Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L), 0L) + 8L) = 0.0;
				*<Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L), 0L) = <Module>.a(pBk_0, <Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L), 1L), <Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L), 2L), <Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L), 3L));
				*(<Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L), 0L) + 8L) = 0.0;
				*<Module>.c(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L), 0L) = <Module>.a(pBk_0, <Module>.c(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L), 1L), <Module>.c(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L), 2L), <Module>.c(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L), 3L));
				*(<Module>.c(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L), 0L) + 8L) = 0.0;
				*<Module>.c(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L), 0L) = <Module>.a(pBk_0, <Module>.c(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L), 1L), <Module>.c(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L), 2L), <Module>.c(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L), 3L));
				*(<Module>.c(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L), 0L) + 8L) = 0.0;
				*<Module>.c(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L), 0L) = <Module>.a(pBk_0, <Module>.c(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L), 1L), <Module>.c(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L), 2L), <Module>.c(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L), 3L));
				*(<Module>.c(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L), 0L) + 8L) = 0.0;
				<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_0, 1L), 0L), <Module>.d(<Module>.c(pStruct15_0, 0L), 0L), pBk_0 + 584L, pBk_0 + 608L, pBk_0 + 632L);
				<Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_0, 1L), 0L), pBk_0 + 656L, false);
				int num2 = <Module>.a(pBk_0, pBk_0 + 656L);
				*(pBk_0 + 8L) = num2 * 2;
				<Module>.a(*(pBk_0 + 4L), -1.0 / (double)(*(pBk_0 + 8L)), <Module>.e(pBk_0 + 632L), 1);
				<Module>.a(*(pBk_0 + 4L), <Module>.e(pBk_0 + 632L), <Module>.e(pBk_0 + 704L));
				<Module>.a(*(pBk_0 + 4L), <Module>.e(pBk_0 + 704L), <Module>.e(pBk_0 + 704L), <Module>.e(pBk_0 + 680L));
				double num3 = 0.0;
				<Module>.d(pBk_0 + 728L, (long)(*(pBk_0 + 8L)), ref num3);
				*(pBk_0 + 752L) = double.MaxValue;
				double num4 = 0.0;
				<Module>.d(pBk_0 + 760L, (long)(*(pBk_0 + 8L)), ref num4);
				*(pBk_0 + 784L) = double.MaxValue;
				int i = 0;
				int num5 = 3;
				bool flag = false;
				bool flag2 = false;
				double num6 = 0.1;
				<Module>.a(pBk_0);
				while (i < num5)
				{
					Struct1* pStruct1_ = pBk_0 + 1200L;
					Struct0* pStruct0_ = pBk_0 + 1128L;
					Struct0* pStruct0_2 = pBk_0 + 1152L;
					Struct0* pStruct0_3 = pBk_0 + 1176L;
					Struct1* pStruct1_2 = pBk_0 + 1224L;
					Struct0* ptr5 = pBk_0 + 1320L;
					Struct1* ptr6 = pBk_0 + 1248L;
					Struct1* ptr7 = pBk_0 + 1272L;
					double num7 = 1.0 - (double)i * num6;
					int num8 = (int)(num7 * (double)(*(pBk_0 + 4L)));
					<Module>.a(*(pBk_0 + 4L), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L)), 1, <Module>.e(pStruct1_), 1);
					if (num7 < 1.0)
					{
						Struct10 @struct;
						Struct10 struct2;
						<Module>.a(*<Module>.a(pStruct0_, &@struct), *<Module>.b(pStruct0_, &struct2), 1);
						<Module>.a(*(pBk_0 + 4L), (double)(*(pBk_0 + 4L)), <Module>.f(pStruct0_), 1);
						<Module>.c(*(pBk_0 + 4L), <Module>.f(pStruct0_), <Module>.f(ptr5));
						<Module>.a(*(pBk_0 + 4L), <Module>.f(pStruct0_), 1, <Module>.f(ptr5) + (long)(*(pBk_0 + 4L)) * 8L, 1);
						<Module>.f(*(pBk_0 + 4L), <Module>.f(pStruct0_), <Module>.f(ptr5) + (long)(*(pBk_0 + 4L) * 2) * 8L);
						double num9 = 1.0;
						Struct10 struct3;
						Struct10 struct4;
						Struct10 struct5;
						<Module>.a(*<Module>.a(<Module>.a(ptr5, &struct3), &struct4, (long)(*(pBk_0 + 4L) * 3)), *<Module>.b(ptr5, &struct5), ref num9);
						Struct0 struct6;
						Struct0* pStruct0_4 = <Module>.a(ref struct6, pBk_0 + 608L);
						Struct0* pStruct0_5;
						int int_;
						try
						{
							Struct0 struct7;
							pStruct0_5 = <Module>.a(ref struct7, ptr5);
							try
							{
								int_ = *(pBk_0 + 4L);
							}
							catch
							{
								<Module>.a(ldftn(e), (void*)(&struct7));
								throw;
							}
						}
						catch
						{
							<Module>.a(ldftn(e), (void*)(&struct6));
							throw;
						}
						Struct16 struct8;
						<Module>.a(pBk_0, &struct8, (Struct0*)pStruct0_5, (Struct0*)pStruct0_4, num8, int_, 4);
						try
						{
							if (*<Module>.b(ref struct8) != 0)
							{
							}
							Struct0 struct9;
							<Module>.a(ref struct9, <Module>.a(ref struct8));
							try
							{
								double num10 = 0.0;
								<Module>.c(pStruct0_2, (long)(*(pBk_0 + 4L)), ref num10);
								for (int j = 0; j < 3; j++)
								{
									<Module>.a(*(pBk_0 + 4L), *<Module>.c(ref struct9, (long)j), <Module>.f(ptr5) + (long)(j * *(pBk_0 + 4L)) * 8L, 1, <Module>.f(pStruct0_2), 1);
								}
								for (int k = 0; k < *(pBk_0 + 4L); k++)
								{
									*<Module>.c(pStruct0_2, (long)k) += *<Module>.c(ref struct9, 3L);
								}
								<Module>.a(*(pBk_0 + 4L), <Module>.f(pStruct0_), 1, <Module>.f(ptr5), 1);
								double num11 = 1.0;
								Struct10 struct10;
								Struct10 struct11;
								Struct10 struct12;
								Struct10 struct13;
								<Module>.a(*<Module>.a(<Module>.a(ptr5, &struct10), &struct11, (long)(*(pBk_0 + 4L))), *<Module>.a(<Module>.a(ptr5, &struct12), &struct13, (long)(*(pBk_0 + 4L) * 2)), ref num11);
								Struct0 struct14;
								Struct0* pStruct0_6 = <Module>.a(ref struct14, pBk_0 + 584L);
								Struct0* pStruct0_7;
								int int_2;
								try
								{
									Struct0 struct15;
									pStruct0_7 = <Module>.a(ref struct15, ptr5);
									try
									{
										int_2 = *(pBk_0 + 4L);
									}
									catch
									{
										<Module>.a(ldftn(e), (void*)(&struct15));
										throw;
									}
								}
								catch
								{
									<Module>.a(ldftn(e), (void*)(&struct14));
									throw;
								}
								Struct16 struct16;
								Struct16* pStruct16_ = <Module>.a(pBk_0, &struct16, (Struct0*)pStruct0_7, (Struct0*)pStruct0_6, num8, int_2, 2);
								try
								{
									<Module>.a(ref struct8, pStruct16_);
								}
								catch
								{
									<Module>.a(ldftn(b), (void*)(&struct16));
									throw;
								}
								<Module>.b(ref struct16);
								if (*<Module>.b(ref struct8) != 0)
								{
								}
								<Module>.b(ref struct9, <Module>.a(ref struct8));
								double num12 = 0.0;
								<Module>.c(pStruct0_3, (long)(*(pBk_0 + 4L)), ref num12);
								<Module>.a(*(pBk_0 + 4L), *<Module>.c(ref struct9, 0L), <Module>.f(ptr5), 1, <Module>.f(pStruct0_3), 1);
								for (int l = 0; l < *(pBk_0 + 4L); l++)
								{
									*<Module>.c(pStruct0_3, (long)l) += *<Module>.c(ref struct9, 1L);
								}
								for (int m = 0; m < *(pBk_0 + 4L); m++)
								{
									*<Module>.c(pStruct1_2, (long)m) = *<Module>.c(pStruct0_2, (long)m);
									*(<Module>.c(pStruct1_2, (long)m) + 8L) = *<Module>.c(pStruct0_3, (long)m);
								}
								<Module>.a(*(pBk_0 + 4L), -1.0 / (double)(*(pBk_0 + 8L)), <Module>.e(pStruct1_2), 1);
								<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_2), <Module>.e(ptr6));
								<Module>.a(*(pBk_0 + 4L), <Module>.e(ptr6), <Module>.e(ptr6), <Module>.e(ptr7));
								if (flag2)
								{
									for (int n = 0; n < *(pBk_0 + 4L); n++)
									{
										*<Module>.c(pStruct1_, (long)n) = *<Module>.c(pStruct1_, (long)n) * *<Module>.c(pBk_0 + 560L, (long)n);
										*(<Module>.c(pStruct1_, (long)n) + 8L) = *(<Module>.c(pStruct1_, (long)n) + 8L) * *<Module>.c(pBk_0 + 560L, (long)n);
									}
								}
							}
							catch
							{
								<Module>.a(ldftn(e), (void*)(&struct9));
								throw;
							}
							<Module>.e(ref struct9);
						}
						catch
						{
							<Module>.a(ldftn(b), (void*)(&struct8));
							throw;
						}
						<Module>.b(ref struct8);
					}
					for (int num13 = 0; num13 < *(pBk_0 + 8L); num13++)
					{
						*<Module>.c(pBk_0 + 760L, (long)num13) = *<Module>.c(pStruct1_, 0L) + *<Module>.c(pStruct1_, (long)(num8 - 1));
						for (int num14 = 1; num14 < num8 - 1; num14++)
						{
							*<Module>.c(pBk_0 + 760L, (long)num13) += 2.0 * *<Module>.c(pStruct1_, (long)num14);
						}
						*<Module>.c(pBk_0 + 760L, (long)num13) /= (double)(num8 * 2 - 2);
						Struct1* pStruct1_3 = (num7 >= 1.0) ? (pBk_0 + 704L) : ptr6;
						Struct1* pStruct1_4 = (num7 >= 1.0) ? (pBk_0 + 680L) : ptr7;
						<Module>.a(pBk_0, *<Module>.c(pBk_0 + 760L, (long)num13), pBk_0 + 792L, pStruct1_4, pStruct1_3);
						<Module>.a(pBk_0, pStruct1_, pBk_0 + 792L);
					}
					Struct1* pStruct1_5 = (num7 >= 1.0) ? (pBk_0 + 680L) : ptr7;
					*(pBk_0 + 784L) = <Module>.a(pBk_0, <Module>.d(<Module>.c(pStruct15_0, 0L), 0L), pBk_0 + 760L, pStruct1_5);
					flag = (<Module>.g(*(pBk_0 + 784L)) != null);
					*(pBk_0 + 752L) = *(pBk_0 + 784L);
					<Module>.b(pBk_0 + 728L, pBk_0 + 760L);
					if (num7 < 1.0)
					{
						<Module>.a(*(pBk_0 + 4L), <Module>.e(pStruct1_2), 1, <Module>.e(pBk_0 + 632L), 1);
						<Module>.a(*(pBk_0 + 4L), <Module>.e(ptr7), 1, <Module>.e(pBk_0 + 680L), 1);
						<Module>.a(*(pBk_0 + 4L), <Module>.e(ptr6), 1, <Module>.e(pBk_0 + 704L), 1);
					}
					if (*(pBk_0 + 752L) < 200.0)
					{
						break;
					}
					i++;
					if (i == num5 && (flag || *(pBk_0 + 752L) > 1000.0) && !flag2)
					{
						i = 0;
						flag2 = true;
						num6 = 0.05;
					}
				}
				if (*(pBk_0 + 752L) < 1.7976931348623157E+308 && !flag)
				{
					<Module>.a(pBk_0, pBk_0 + 816L, (ulong)((long)(*(pBk_0 + 8L))), 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
					for (int num15 = 0; num15 < *(pBk_0 + 8L); num15++)
					{
						<Module>.a(pBk_0, *<Module>.c(pBk_0 + 728L, (long)num15), <Module>.b(pBk_0 + 816L, (long)num15), pBk_0 + 680L, pBk_0 + 704L);
					}
					<Module>.a(pBk_0, pBk_0 + 840L, (ulong)((long)(*(pBk_0 + 8L))), 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
					<Module>.a(<Module>.b(pBk_0 + 840L, 0L), <Module>.b(pBk_0 + 816L, 0L));
					for (int num16 = 1; num16 < *(pBk_0 + 8L); num16++)
					{
						<Module>.a(pBk_0, <Module>.b(pBk_0 + 840L, (long)(num16 - 1)), <Module>.b(pBk_0 + 816L, (long)num16), <Module>.b(pBk_0 + 840L, (long)num16));
					}
					<Module>.a(pBk_0, pBk_0 + 864L, (ulong)((long)(*(pBk_0 + 8L))), 2UL, 2UL, (ulong)((long)(*(pBk_0 + 4L))));
					<Module>.a(<Module>.b(pBk_0 + 864L, (long)(*(pBk_0 + 8L) - 1)), <Module>.b(pBk_0 + 816L, (long)(*(pBk_0 + 8L) - 1)));
					for (int num17 = *(pBk_0 + 8L) - 2; num17 >= 0; num17--)
					{
						<Module>.a(pBk_0, <Module>.b(pBk_0 + 816L, (long)num17), <Module>.b(pBk_0 + 864L, (long)(num17 + 1)), <Module>.b(pBk_0 + 864L, (long)num17));
					}
					<Module>.a(pBk_0, pBk_0 + 888L, (ulong)((long)(*(pBk_0 + 8L))), (ulong)((long)(*(pBk_0 + 4L))));
					for (int num18 = 0; num18 < *(pBk_0 + 8L); num18++)
					{
						<Module>.d(pBk_0, *<Module>.c(pBk_0 + 728L, (long)num18) + *(pBk_0 + 64L), num18, pBk_0 + 1200L);
						<Module>.d(pBk_0, *<Module>.c(pBk_0 + 728L, (long)num18) - *(pBk_0 + 64L), num18, pBk_0 + 1224L);
						<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 1200L), <Module>.e(pBk_0 + 1224L), <Module>.e(pBk_0 + 888L) + (long)(num18 * *(pBk_0 + 4L)) * 16L);
						<Module>.a(*(pBk_0 + 4L), 1.0 / (2.0 * *(pBk_0 + 64L)), <Module>.e(pBk_0 + 888L) + (long)(num18 * *(pBk_0 + 4L)) * 16L, 1);
					}
					<Module>.a(pBk_0, pBk_0 + 1344L, (ulong)((long)(*(pBk_0 + 8L))), (ulong)((long)(*(pBk_0 + 4L) * 2)));
					for (ulong num19 = 0UL; num19 < (ulong)((long)(*(pBk_0 + 8L))); num19 += 1UL)
					{
						ulong num20 = num19 * 2UL * (ulong)((long)(*(pBk_0 + 4L)));
						ulong num21 = num19 * (ulong)((long)(*(pBk_0 + 4L)));
						for (ulong num22 = 0UL; num22 < (ulong)((long)(*(pBk_0 + 4L))); num22 += 1UL)
						{
							*<Module>.c(pBk_0 + 1344L, num20 + num22) = *<Module>.c(pBk_0 + 888L, num21 + num22);
							*<Module>.c(pBk_0 + 1344L, num20 + num22 + (ulong)((long)(*(pBk_0 + 4L)))) = *(<Module>.c(pBk_0 + 888L, num21 + num22) + 8L);
							*<Module>.c(pBk_0 + 1296L, num22) = *<Module>.c(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L), num22) - *<Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L), num22);
							*<Module>.c(pBk_0 + 1296L, num22 + (ulong)((long)(*(pBk_0 + 4L)))) = *(<Module>.c(<Module>.d(<Module>.c(pStruct15_1, 0L), 0L), num22) + 8L) - *(<Module>.c(<Module>.d(<Module>.c(pStruct15_0, 0L), 0L), num22) + 8L);
						}
					}
					Struct0 struct17;
					Struct0* pStruct0_8 = <Module>.a(ref struct17, pBk_0 + 1296L);
					Struct0* pStruct0_9;
					int int_3;
					int int_4;
					int int_5;
					try
					{
						Struct0 struct18;
						pStruct0_9 = <Module>.a(ref struct18, pBk_0 + 1344L);
						try
						{
							int_3 = *(pBk_0 + 4L) * 2;
							int_4 = *(pBk_0 + 4L) * 2;
							int_5 = *(pBk_0 + 8L);
						}
						catch
						{
							<Module>.a(ldftn(e), (void*)(&struct18));
							throw;
						}
					}
					catch
					{
						<Module>.a(ldftn(e), (void*)(&struct17));
						throw;
					}
					Struct16 struct19;
					<Module>.a(pBk_0, &struct19, (Struct0*)pStruct0_9, (Struct0*)pStruct0_8, int_3, int_4, int_5);
					bool flag3;
					try
					{
						Struct0 struct20;
						<Module>.a(ref struct20, <Module>.a(ref struct19));
						try
						{
							if (bool_1)
							{
								for (int num23 = 0; num23 < *(pBk_0 + 8L); num23++)
								{
									<Module>.b(pBk_0, *<Module>.c(pBk_0 + 728L, (long)num23) + *(pBk_0 + 64L), num23, pBk_0 + 1200L);
									<Module>.b(pBk_0, *<Module>.c(pBk_0 + 728L, (long)num23) - *(pBk_0 + 64L), num23, pBk_0 + 1224L);
									<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 1200L), <Module>.e(pBk_0 + 1224L), <Module>.e(pBk_0 + 888L) + (long)(num23 * *(pBk_0 + 4L)) * 16L);
									<Module>.a(*(pBk_0 + 4L), 1.0 / (2.0 * *(pBk_0 + 64L)), <Module>.e(pBk_0 + 888L) + (long)(num23 * *(pBk_0 + 4L)) * 16L, 1);
								}
								for (int num24 = 0; num24 < *(pBk_0 + 8L); num24++)
								{
									<Module>.a(*(pBk_0 + 4L), *<Module>.c(ref struct20, (long)num24), <Module>.e(pBk_0 + 888L) + (long)(num24 * *(pBk_0 + 4L)) * 16L, 1);
								}
								<Module>.a(*(pBk_0 + 4L), 0.0, <Module>.e(pBk_0 + 1200L), 1);
								for (int num25 = 0; num25 < *(pBk_0 + 8L); num25++)
								{
									<Module>.d(*(pBk_0 + 4L), <Module>.e(pBk_0 + 888L) + (long)(num25 * *(pBk_0 + 4L)) * 16L, <Module>.e(pBk_0 + 1200L), <Module>.e(pBk_0 + 1200L));
								}
								<Module>.d(*(pBk_0 + 4L), <Module>.e(pBk_0 + 1200L), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 0L)), <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 1L), 0L)));
								for (int num26 = 0; num26 < *(pBk_0 + 8L); num26++)
								{
									<Module>.c(pBk_0, *<Module>.c(pBk_0 + 728L, (long)num26) + *(pBk_0 + 64L), num26, pBk_0 + 1200L);
									<Module>.c(pBk_0, *<Module>.c(pBk_0 + 728L, (long)num26) - *(pBk_0 + 64L), num26, pBk_0 + 1224L);
									<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 1200L), <Module>.e(pBk_0 + 1224L), <Module>.e(pBk_0 + 888L) + (long)(num26 * *(pBk_0 + 4L)) * 16L);
									<Module>.a(*(pBk_0 + 4L), 1.0 / (2.0 * *(pBk_0 + 64L)), <Module>.e(pBk_0 + 888L) + (long)(num26 * *(pBk_0 + 4L)) * 16L, 1);
								}
								for (int num27 = 0; num27 < *(pBk_0 + 8L); num27++)
								{
									<Module>.a(*(pBk_0 + 4L), *<Module>.c(ref struct20, (long)num27), <Module>.e(pBk_0 + 888L) + (long)(num27 * *(pBk_0 + 4L)) * 16L, 1);
								}
								<Module>.a(*(pBk_0 + 4L), 0.0, <Module>.e(pBk_0 + 1200L), 1);
								for (int num28 = 0; num28 < *(pBk_0 + 8L); num28++)
								{
									<Module>.d(*(pBk_0 + 4L), <Module>.e(pBk_0 + 888L) + (long)(num28 * *(pBk_0 + 4L)) * 16L, <Module>.e(pBk_0 + 1200L), <Module>.e(pBk_0 + 1200L));
								}
								<Module>.d(*(pBk_0 + 4L), <Module>.e(pBk_0 + 1200L), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 0L), 1L)), <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 0L), 1L)));
							}
							for (int num29 = 0; num29 < *(pBk_0 + 8L); num29++)
							{
								<Module>.a(pBk_0, *<Module>.c(pBk_0 + 728L, (long)num29) + *(pBk_0 + 64L), num29, pBk_0 + 1200L);
								<Module>.a(pBk_0, *<Module>.c(pBk_0 + 728L, (long)num29) - *(pBk_0 + 64L), num29, pBk_0 + 1224L);
								<Module>.b(*(pBk_0 + 4L), <Module>.e(pBk_0 + 1200L), <Module>.e(pBk_0 + 1224L), <Module>.e(pBk_0 + 888L) + (long)(num29 * *(pBk_0 + 4L)) * 16L);
								<Module>.a(*(pBk_0 + 4L), 1.0 / (2.0 * *(pBk_0 + 64L)), <Module>.e(pBk_0 + 888L) + (long)(num29 * *(pBk_0 + 4L)) * 16L, 1);
							}
							for (int num30 = 0; num30 < *(pBk_0 + 8L); num30++)
							{
								<Module>.a(*(pBk_0 + 4L), *<Module>.c(ref struct20, (long)num30), <Module>.e(pBk_0 + 888L) + (long)(num30 * *(pBk_0 + 4L)) * 16L, 1);
							}
							<Module>.a(*(pBk_0 + 4L), 0.0, <Module>.e(pBk_0 + 1200L), 1);
							for (int num31 = 0; num31 < *(pBk_0 + 8L); num31++)
							{
								<Module>.d(*(pBk_0 + 4L), <Module>.e(pBk_0 + 888L) + (long)(num31 * *(pBk_0 + 4L)) * 16L, <Module>.e(pBk_0 + 1200L), <Module>.e(pBk_0 + 1200L));
							}
							<Module>.d(*(pBk_0 + 4L), <Module>.e(pBk_0 + 1200L), <Module>.e(<Module>.d(<Module>.c(pStruct15_0, 1L), 1L)), <Module>.e(<Module>.d(<Module>.c(pStruct15_1, 1L), 1L)));
							<Module>.a(pBk_0, bool_4, bool_0, bool_3, num, double_, pStruct15_1);
							flag3 = true;
						}
						catch
						{
							<Module>.a(ldftn(e), (void*)(&struct20));
							throw;
						}
						<Module>.e(ref struct20);
					}
					catch
					{
						<Module>.a(ldftn(b), (void*)(&struct19));
						throw;
					}
					<Module>.b(ref struct19);
					result = flag3;
				}
				else
				{
					<Module>.a(pBk_0, bool_4, bool_0, bool_3, num, double_, pStruct15_1);
					result = false;
				}
			}
		}
		return result;
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00006A58 File Offset: 0x00005E58
	internal static double b(int int_0)
	{
		return <Module>.b((double)int_0);
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00010780 File Offset: 0x0000FB80
	internal unsafe static void a(Struct0* pStruct0_0, Struct10 struct10_0, Struct10 struct10_1)
	{
		<Module>.a(ref struct10_0, ref struct10_1);
		double* pDouble_ = <Module>.a(ref struct10_0);
		double* pDouble_2 = <Module>.a(ref struct10_1);
		ulong ulong_ = <Module>.a(pDouble_, pDouble_2);
		ulong ulong_2 = <Module>.e(ulong_);
		<Module>.a(pStruct0_0, pDouble_, ulong_2);
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00007A8C File Offset: 0x00006E8C
	internal unsafe static double* a(Struct10* pStruct10_0)
	{
		return <Module>.a(pStruct10_0);
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x0000F91C File Offset: 0x0000ED1C
	internal unsafe static Struct1* a(Struct1* pStruct1_0, Struct11 struct11_0, Struct11 struct11_1, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		_One_then_variadic_args_t one_then_variadic_args_t_;
		<Module>.a(pStruct1_0, one_then_variadic_args_t_, pAllocator<_MKL_Complex16>_0);
		<Module>.a(ref struct11_0, ref struct11_1);
		a3* pA3_ = <Module>.a(ref struct11_0);
		a3* pA3_2 = <Module>.a(ref struct11_1);
		ulong ulong_ = <Module>.a(pA3_, pA3_2);
		ulong ulong_2 = <Module>.e(ulong_);
		<Module>.a(pStruct1_0, ulong_2, <Module>.b(ref pA3_), <Module>.b(ref pA3_2));
		return pStruct1_0;
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00007AA4 File Offset: 0x00006EA4
	internal unsafe static a3* a(Struct11* pStruct11_0)
	{
		return <Module>.a(pStruct11_0);
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x000107C0 File Offset: 0x0000FBC0
	internal unsafe static Struct0* a(Struct0* pStruct0_0, Struct10 struct10_0, Struct10 struct10_1, allocator<double>* pAllocator<double>_0)
	{
		_One_then_variadic_args_t one_then_variadic_args_t_;
		<Module>.a(pStruct0_0, one_then_variadic_args_t_, pAllocator<double>_0);
		<Module>.a(ref struct10_0, ref struct10_1);
		double* pDouble_ = <Module>.a(ref struct10_0);
		double* pDouble_2 = <Module>.a(ref struct10_1);
		ulong ulong_ = <Module>.a(pDouble_, pDouble_2);
		ulong ulong_2 = <Module>.e(ulong_);
		<Module>.a(pStruct0_0, ulong_2, <Module>.b(ref pDouble_), <Module>.b(ref pDouble_2));
		return pStruct0_0;
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00011380 File Offset: 0x00010780
	internal unsafe static Struct16* a(Struct16* pStruct16_0, Struct0* pStruct0_0, int* pInt_0)
	{
		uint num = 0U;
		<Module>.a(pStruct16_0, <Module>.c(pStruct0_0), <Module>.b(pInt_0));
		try
		{
			num |= 1U;
		}
		catch
		{
			if ((num & 1U) != 0U)
			{
				num &= 4294967294U;
				<Module>.a(ldftn(b), (void*)pStruct16_0);
			}
			throw;
		}
		return pStruct16_0;
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x000755DC File Offset: 0x0006E1DC
	internal unsafe static void a(Struct12 struct12_0, Struct12 struct12_1, a3* pA3_0)
	{
		<Module>.a(ref struct12_0, ref struct12_1);
		a3* ptr = <Module>.a(ref struct12_0);
		a3* ptr2 = <Module>.a(ref struct12_1);
		while (ptr != ptr2)
		{
			cpblk(ptr, pA3_0, 16);
			ptr += 16L / (long)sizeof(a3);
		}
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00007ABC File Offset: 0x00006EBC
	internal unsafe static a3* a(Struct12* pStruct12_0)
	{
		return <Module>.a(pStruct12_0);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x0007561C File Offset: 0x0006E21C
	internal unsafe static Struct10* a(Struct10* pStruct10_0, Struct10 struct10_0, Struct10 struct10_1)
	{
		less<void> less<void>_;
		initblk(ref less<void>_, 0, 1L);
		<Module>.a(pStruct10_0, struct10_0, struct10_1, less<void>_);
		return pStruct10_0;
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x0000D1B4 File Offset: 0x0000C5B4
	internal static long a(Struct10 struct10_0, Struct10 struct10_1)
	{
		return <Module>.b(ref struct10_1, ref struct10_0);
	}

	// Token: 0x060000CA RID: 202 RVA: 0x0000E160 File Offset: 0x0000D560
	internal unsafe static void a(Struct1* pStruct1_0, Struct1* pStruct1_1)
	{
		<Module>.a(pStruct1_0, pStruct1_1);
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00075650 File Offset: 0x0006E250
	internal unsafe static void a(Struct10 struct10_0, Struct10 struct10_1, int int_0)
	{
		<Module>.a(ref struct10_0, ref struct10_1);
		double* ptr = <Module>.a(ref struct10_0);
		double* ptr2 = <Module>.a(ref struct10_1);
		double* ptr3 = <Module>.c(ref ptr);
		ulong num = ptr2 - ptr >> 3;
		if (<Module>.d(num) != null)
		{
			int num2 = num;
			for (int num3 = 0; num3 != num2; num3++)
			{
				*(ptr3 + (long)num3 * 8L) = (double)(int_0 + num3);
			}
		}
		else
		{
			while (ptr != ptr2)
			{
				*ptr = (double)int_0;
				ptr += 8L / 8L;
				int_0++;
			}
		}
	}

	// Token: 0x060000CC RID: 204 RVA: 0x000756D0 File Offset: 0x0006E2D0
	internal unsafe static void a(Struct10 struct10_0, Struct10 struct10_1, double* pDouble_0)
	{
		<Module>.a(ref struct10_0, ref struct10_1);
		double* ptr = <Module>.a(ref struct10_0);
		double* ptr2 = <Module>.a(ref struct10_1);
		if (<Module>.b(pDouble_0) != null)
		{
			<Module>.a(ptr, ptr2 - ptr >> 3);
		}
		else
		{
			while (ptr != ptr2)
			{
				*ptr = *pDouble_0;
				ptr += 8L / 8L;
			}
		}
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00007A8C File Offset: 0x00006E8C
	internal unsafe static double* a(Struct10* pStruct10_0)
	{
		return <Module>.a(pStruct10_0);
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00006A70 File Offset: 0x00005E70
	internal unsafe static int* b(Struct16* pStruct16_0)
	{
		return pStruct16_0;
	}

	// Token: 0x060000CF RID: 207 RVA: 0x00075724 File Offset: 0x0006E324
	internal unsafe static Struct0* a(Struct16* pStruct16_0)
	{
		return pStruct16_0 + 8L;
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x00075740 File Offset: 0x0006E340
	internal unsafe static Struct16* a(Struct16* pStruct16_0, Struct16* pStruct16_1)
	{
		<Module>.a(pStruct16_0 + 8L, <Module>.b(pStruct16_1 + 8L));
		<Module>.a(<Module>.a(pStruct16_0), <Module>.a(<Module>.a(pStruct16_1)));
		return pStruct16_0;
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00006A94 File Offset: 0x00005E94
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool g(double double_0)
	{
		return (<Module>.f(double_0) != 2) ? 0 : 1;
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00010818 File Offset: 0x0000FC18
	internal unsafe static void a(bk* pBk_0, Struct1* pStruct1_0, ulong ulong_0, ulong ulong_1)
	{
		ulong num = <Module>.c(pStruct1_0);
		ulong num2 = ulong_0 * ulong_1;
		if (num != num2)
		{
			<Module>.b(pStruct1_0, num2);
		}
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x0001083C File Offset: 0x0000FC3C
	internal unsafe static void a(bk* pBk_0, Struct0* pStruct0_0, ulong ulong_0, ulong ulong_1)
	{
		ulong num = <Module>.c(pStruct0_0);
		ulong num2 = ulong_0 * ulong_1;
		if (num != num2)
		{
			<Module>.b(pStruct0_0, num2);
		}
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x0000EA7C File Offset: 0x0000DE7C
	internal unsafe static Struct10* b(Struct10* pStruct10_0, Struct10* pStruct10_1, long long_0)
	{
		Struct10 @struct;
		cpblk(ref @struct, pStruct10_0, 8);
		<Module>.b(ref @struct, long_0);
		cpblk(pStruct10_1, ref @struct, 8);
		return pStruct10_1;
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x0000E1B0 File Offset: 0x0000D5B0
	internal unsafe static Struct10* a(Struct10* pStruct10_0, Struct10* pStruct10_1, long long_0)
	{
		Struct10 @struct;
		cpblk(ref @struct, pStruct10_0, 8);
		<Module>.a(ref @struct, long_0);
		cpblk(pStruct10_1, ref @struct, 8);
		return pStruct10_1;
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00075788 File Offset: 0x0006E388
	internal unsafe static Struct15* b(Struct18* pStruct18_0, ulong ulong_0)
	{
		return *pStruct18_0 + ulong_0 * 24L;
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x000757A8 File Offset: 0x0006E3A8
	internal unsafe static ulong e(Struct18* pStruct18_0)
	{
		return (*(pStruct18_0 + 8L) - *pStruct18_0) / 24L;
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x000757D4 File Offset: 0x0006E3D4
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool d(Struct18* pStruct18_0)
	{
		return (*pStruct18_0 != *(pStruct18_0 + 8L)) ? 0 : 1;
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x000757F8 File Offset: 0x0006E3F8
	internal unsafe static Struct15* f(Struct18* pStruct18_0)
	{
		return <Module>.b(*(pStruct18_0 + 8L));
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00007BF0 File Offset: 0x00006FF0
	internal unsafe static Struct15* e(Struct18* pStruct18_0)
	{
		return <Module>.b(*pStruct18_0);
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00014450 File Offset: 0x00013850
	internal unsafe static void a(Struct18* pStruct18_0, ulong ulong_0)
	{
		_Value_init_tag value_init_tag;
		<Module>.b(pStruct18_0, ulong_0, ref value_init_tag);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00012768 File Offset: 0x00011B68
	internal unsafe static void d(Struct18* pStruct18_0)
	{
		<Module>.b(pStruct18_0);
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00075818 File Offset: 0x0006E418
	internal unsafe static Struct18* c(Struct18* pStruct18_0)
	{
		_Zero_then_variadic_args_t zero_then_variadic_args_t_;
		<Module>.a(pStruct18_0, zero_then_variadic_args_t_);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		<Module>.a(pStruct18_0, ref fake_allocator);
		return pStruct18_0;
	}

	// Token: 0x060000DE RID: 222 RVA: 0x00075848 File Offset: 0x0006E448
	internal unsafe static Struct20* b(Struct15* pStruct15_0, ulong ulong_0)
	{
		return *pStruct15_0 + ulong_0 * 24L;
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00075868 File Offset: 0x0006E468
	internal unsafe static Struct20* c(Struct15* pStruct15_0, ulong ulong_0)
	{
		return *pStruct15_0 + ulong_0 * 24L;
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00075888 File Offset: 0x0006E488
	internal unsafe static ulong e(Struct15* pStruct15_0)
	{
		return (*(pStruct15_0 + 8L) - *pStruct15_0) / 24L;
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x000758B4 File Offset: 0x0006E4B4
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool d(Struct15* pStruct15_0)
	{
		return (*pStruct15_0 != *(pStruct15_0 + 8L)) ? 0 : 1;
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x000758D8 File Offset: 0x0006E4D8
	internal unsafe static Struct20* f(Struct15* pStruct15_0)
	{
		return <Module>.b(*(pStruct15_0 + 8L));
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00007C24 File Offset: 0x00007024
	internal unsafe static Struct20* e(Struct15* pStruct15_0)
	{
		return <Module>.b(*pStruct15_0);
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00011C98 File Offset: 0x00011098
	internal unsafe static void b(Struct15* pStruct15_0, ulong ulong_0)
	{
		_Value_init_tag value_init_tag;
		<Module>.b(pStruct15_0, ulong_0, ref value_init_tag);
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x000758F8 File Offset: 0x0006E4F8
	internal unsafe static Struct15* a(Struct15* pStruct15_0, Struct15* pStruct15_1)
	{
		Struct15* result;
		if (pStruct15_0 == <Module>.a(pStruct15_1))
		{
			result = pStruct15_0;
		}
		else
		{
			Struct25* pStruct25_ = <Module>.b(pStruct15_0);
			Struct25* pStruct25_2 = <Module>.c(pStruct15_1);
			<Module>.a(pStruct25_, pStruct25_2);
			<Module>.a(pStruct15_0, *pStruct15_1, (*(pStruct15_1 + 8L) - *pStruct15_1) / 24L);
			result = pStruct15_0;
		}
		return result;
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x000119F0 File Offset: 0x00010DF0
	internal unsafe static void d(Struct15* pStruct15_0)
	{
		<Module>.a(pStruct15_0);
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00075950 File Offset: 0x0006E550
	internal unsafe static Struct15* c(Struct15* pStruct15_0)
	{
		_Zero_then_variadic_args_t zero_then_variadic_args_t_;
		<Module>.a(pStruct15_0, zero_then_variadic_args_t_);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		<Module>.a(pStruct15_0, ref fake_allocator);
		return pStruct15_0;
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00075980 File Offset: 0x0006E580
	internal unsafe static Struct1* b(Struct20* pStruct20_0, ulong ulong_0)
	{
		return *pStruct20_0 + ulong_0 * 24L;
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x000759A0 File Offset: 0x0006E5A0
	internal unsafe static Struct1* d(Struct20* pStruct20_0, ulong ulong_0)
	{
		return *pStruct20_0 + ulong_0 * 24L;
	}

	// Token: 0x060000EA RID: 234 RVA: 0x000759C0 File Offset: 0x0006E5C0
	internal unsafe static ulong e(Struct20* pStruct20_0)
	{
		return (*(pStruct20_0 + 8L) - *pStruct20_0) / 24L;
	}

	// Token: 0x060000EB RID: 235 RVA: 0x000759EC File Offset: 0x0006E5EC
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool d(Struct20* pStruct20_0)
	{
		return (*pStruct20_0 != *(pStruct20_0 + 8L)) ? 0 : 1;
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00075A10 File Offset: 0x0006E610
	internal unsafe static Struct1* f(Struct20* pStruct20_0)
	{
		return <Module>.b(*(pStruct20_0 + 8L));
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00007C58 File Offset: 0x00007058
	internal unsafe static Struct1* e(Struct20* pStruct20_0)
	{
		return <Module>.b(*pStruct20_0);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x000110D4 File Offset: 0x000104D4
	internal unsafe static void c(Struct20* pStruct20_0, ulong ulong_0)
	{
		_Value_init_tag value_init_tag;
		<Module>.b(pStruct20_0, ulong_0, ref value_init_tag);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00007C70 File Offset: 0x00007070
	internal unsafe static complex<double>* d(Struct14* pStruct14_0)
	{
		return <Module>.b(*pStruct14_0);
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x0000E1D8 File Offset: 0x0000D5D8
	internal unsafe static void c(Struct14* pStruct14_0)
	{
		<Module>.a(pStruct14_0);
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x0000F974 File Offset: 0x0000ED74
	internal unsafe static Struct14* a(Struct14* pStruct14_0, ulong ulong_0, Struct21* pStruct21_0)
	{
		_One_then_variadic_args_t one_then_variadic_args_t_;
		<Module>.a(pStruct14_0, one_then_variadic_args_t_, pStruct21_0);
		<Module>.b(pStruct14_0, ulong_0);
		return pStruct14_0;
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00006BFC File Offset: 0x00005FFC
	internal unsafe static Struct21* a(Struct21* pStruct21_0)
	{
		return pStruct21_0;
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x00075A30 File Offset: 0x0006E630
	internal unsafe static double* b(Struct0* pStruct0_0)
	{
		return *(pStruct0_0 + 8L) + -8L;
	}

	// Token: 0x060000F4 RID: 244 RVA: 0x00075A58 File Offset: 0x0006E658
	internal unsafe static double* b(Struct0* pStruct0_0, ulong ulong_0)
	{
		return *pStruct0_0 + ulong_0 * 8L;
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00075A78 File Offset: 0x0006E678
	internal unsafe static double* c(Struct0* pStruct0_0, ulong ulong_0)
	{
		return *pStruct0_0 + ulong_0 * 8L;
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x00075A98 File Offset: 0x0006E698
	internal unsafe static ulong c(Struct0* pStruct0_0)
	{
		return *(pStruct0_0 + 8L) - *pStruct0_0 >> 3;
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x00075ABC File Offset: 0x0006E6BC
	internal unsafe static Struct10* b(Struct0* pStruct0_0, Struct10* pStruct10_0)
	{
		<Module>.a(pStruct10_0, *(pStruct0_0 + 8L), <Module>.a(pStruct0_0));
		return pStruct10_0;
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x0000D240 File Offset: 0x0000C640
	internal unsafe static Struct10* a(Struct0* pStruct0_0, Struct10* pStruct10_0)
	{
		<Module>.a(pStruct10_0, *pStruct0_0, <Module>.a(pStruct0_0));
		return pStruct10_0;
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x00007C88 File Offset: 0x00007088
	internal unsafe static double* b(Struct0* pStruct0_0)
	{
		return <Module>.d(*pStruct0_0);
	}

	// Token: 0x060000FA RID: 250 RVA: 0x0000F994 File Offset: 0x0000ED94
	internal unsafe static void d(Struct0* pStruct0_0, ulong ulong_0, double* pDouble_0)
	{
		<Module>.b(pStruct0_0, ulong_0, pDouble_0);
	}

	// Token: 0x060000FB RID: 251 RVA: 0x0000F9AC File Offset: 0x0000EDAC
	internal unsafe static void b(Struct0* pStruct0_0, ulong ulong_0)
	{
		_Value_init_tag value_init_tag;
		<Module>.b(pStruct0_0, ulong_0, ref value_init_tag);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x00075AE8 File Offset: 0x0006E6E8
	internal unsafe static Struct0* b(Struct0* pStruct0_0, Struct0* pStruct0_1)
	{
		Struct0* result;
		if (pStruct0_0 == <Module>.a(pStruct0_1))
		{
			result = pStruct0_0;
		}
		else
		{
			allocator<double>* pAllocator<double>_ = <Module>.c(pStruct0_0);
			allocator<double>* pAllocator<double>_2 = <Module>.d(pStruct0_1);
			<Module>.a(pAllocator<double>_, pAllocator<double>_2);
			<Module>.a(pStruct0_0, *pStruct0_1, *(pStruct0_1 + 8L) - *pStruct0_1 >> 3);
			result = pStruct0_0;
		}
		return result;
	}

	// Token: 0x060000FD RID: 253 RVA: 0x00075B38 File Offset: 0x0006E738
	internal unsafe static void c(Struct0* pStruct0_0, ulong ulong_0, double* pDouble_0)
	{
		allocator<double>* pAllocator<double>_ = <Module>.c(pStruct0_0);
		double** ptr = pStruct0_0 + 8L;
		<Module>.a(pStruct0_0);
		ulong num = *(pStruct0_0 + 16L) - *pStruct0_0 >> 3;
		if (ulong_0 > num)
		{
			<Module>.a(pStruct0_0, ulong_0);
			*ptr = <Module>.a(*pStruct0_0, ulong_0, pDouble_0, pAllocator<double>_);
		}
		else
		{
			ulong num2 = *ptr - *pStruct0_0 >> 3;
			if (ulong_0 > num2)
			{
				<Module>.a(*pStruct0_0, *ptr, pDouble_0);
				double** ptr2 = ptr;
				*ptr2 = <Module>.a(*ptr2, ulong_0 - num2, pDouble_0, pAllocator<double>_);
			}
			else
			{
				double* ptr3 = *pStruct0_0 + ulong_0 * 8L;
				<Module>.a(*pStruct0_0, ptr3, pDouble_0);
				<Module>.a(ptr3, *ptr, pAllocator<double>_);
				*ptr = ptr3;
			}
		}
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00075BE0 File Offset: 0x0006E7E0
	internal unsafe static Struct0* b(Struct0* pStruct0_0, Struct0* pStruct0_1)
	{
		void* ptr = null;
		double* ptr2 = <Module>.a(pStruct0_1 + 16L, ref ptr);
		void* ptr3 = null;
		double* ptr4 = <Module>.a(pStruct0_1 + 8L, ref ptr3);
		void* ptr5 = null;
		double* ptr6 = <Module>.a(pStruct0_1, ref ptr5);
		_One_then_variadic_args_t one_then_variadic_args_t_;
		<Module>.a(pStruct0_0, one_then_variadic_args_t_, <Module>.b(<Module>.c(pStruct0_1)), ref ptr6, ref ptr4, ref ptr2);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		<Module>.a(pStruct0_0, ref fake_allocator);
		<Module>.a(pStruct0_0, pStruct0_1);
		return pStruct0_0;
	}

	// Token: 0x060000FF RID: 255 RVA: 0x00075C78 File Offset: 0x0006E878
	internal unsafe static Struct0* a(Struct0* pStruct0_0, Struct0* pStruct0_1)
	{
		_One_then_variadic_args_t one_then_variadic_args_t_;
		allocator<double> allocator<double>;
		<Module>.a(pStruct0_0, one_then_variadic_args_t_, <Module>.a(&allocator<double>, <Module>.d(pStruct0_1)));
		ulong ulong_ = *(pStruct0_1 + 8L) - *pStruct0_1 >> 3;
		<Module>.a(pStruct0_0, ulong_, pStruct0_1, pStruct0_1 + 8L);
		return pStruct0_0;
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00075CC4 File Offset: 0x0006E8C4
	internal unsafe static Struct0* a(Struct0* pStruct0_0)
	{
		_Zero_then_variadic_args_t zero_then_variadic_args_t_;
		<Module>.a(pStruct0_0, zero_then_variadic_args_t_);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		<Module>.a(pStruct0_0, ref fake_allocator);
		return pStruct0_0;
	}

	// Token: 0x06000101 RID: 257 RVA: 0x00075CF4 File Offset: 0x0006E8F4
	internal unsafe static a3* b(Struct1* pStruct1_0, ulong ulong_0)
	{
		return *pStruct1_0 + ulong_0 * 16L;
	}

	// Token: 0x06000102 RID: 258 RVA: 0x00075D14 File Offset: 0x0006E914
	internal unsafe static a3* c(Struct1* pStruct1_0, ulong ulong_0)
	{
		return *pStruct1_0 + ulong_0 * 16L;
	}

	// Token: 0x06000103 RID: 259 RVA: 0x00075D34 File Offset: 0x0006E934
	internal unsafe static ulong c(Struct1* pStruct1_0)
	{
		return *(pStruct1_0 + 8L) - *pStruct1_0 >> 4;
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00075D58 File Offset: 0x0006E958
	internal unsafe static Struct11* b(Struct1* pStruct1_0, Struct11* pStruct11_0)
	{
		<Module>.a(pStruct11_0, *(pStruct1_0 + 8L), <Module>.a(pStruct1_0));
		return pStruct11_0;
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00075D84 File Offset: 0x0006E984
	internal unsafe static Struct12* b(Struct1* pStruct1_0, Struct12* pStruct12_0)
	{
		<Module>.a(pStruct12_0, *(pStruct1_0 + 8L), <Module>.a(pStruct1_0));
		return pStruct12_0;
	}

	// Token: 0x06000106 RID: 262 RVA: 0x00007CC4 File Offset: 0x000070C4
	internal unsafe static Struct11* a(Struct1* pStruct1_0, Struct11* pStruct11_0)
	{
		<Module>.a(pStruct11_0, *pStruct1_0, <Module>.a(pStruct1_0));
		return pStruct11_0;
	}

	// Token: 0x06000107 RID: 263 RVA: 0x0000D320 File Offset: 0x0000C720
	internal unsafe static Struct12* a(Struct1* pStruct1_0, Struct12* pStruct12_0)
	{
		<Module>.a(pStruct12_0, *pStruct1_0, <Module>.a(pStruct1_0));
		return pStruct12_0;
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00006F44 File Offset: 0x00006344
	internal unsafe static a3* b(Struct1* pStruct1_0)
	{
		return <Module>.b(*pStruct1_0);
	}

	// Token: 0x06000109 RID: 265 RVA: 0x0000FA5C File Offset: 0x0000EE5C
	internal unsafe static void c(Struct1* pStruct1_0, ulong ulong_0, a3* pA3_0)
	{
		<Module>.b(pStruct1_0, ulong_0, pA3_0);
	}

	// Token: 0x0600010A RID: 266 RVA: 0x0000FA74 File Offset: 0x0000EE74
	internal unsafe static void b(Struct1* pStruct1_0, ulong ulong_0)
	{
		_Value_init_tag value_init_tag;
		<Module>.b(pStruct1_0, ulong_0, ref value_init_tag);
	}

	// Token: 0x0600010B RID: 267 RVA: 0x00075DB0 File Offset: 0x0006E9B0
	internal unsafe static Struct1* b(Struct1* pStruct1_0, Struct1* pStruct1_1)
	{
		Struct1* result;
		if (pStruct1_0 == <Module>.a(pStruct1_1))
		{
			result = pStruct1_0;
		}
		else
		{
			allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_ = <Module>.b(pStruct1_0);
			allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_2 = <Module>.d(pStruct1_1);
			<Module>.a(pAllocator<_MKL_Complex16>_, pAllocator<_MKL_Complex16>_2);
			<Module>.a(pStruct1_0, *pStruct1_1, *(pStruct1_1 + 8L) - *pStruct1_1 >> 4);
			result = pStruct1_0;
		}
		return result;
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00075E00 File Offset: 0x0006EA00
	internal unsafe static Struct1* a(Struct1* pStruct1_0, Struct1* pStruct1_1)
	{
		void* ptr = null;
		a3* ptr2 = <Module>.a(pStruct1_1 + 16L, ref ptr);
		void* ptr3 = null;
		a3* ptr4 = <Module>.a(pStruct1_1 + 8L, ref ptr3);
		void* ptr5 = null;
		a3* ptr6 = <Module>.a(pStruct1_1, ref ptr5);
		_One_then_variadic_args_t one_then_variadic_args_t_;
		<Module>.a(pStruct1_0, one_then_variadic_args_t_, <Module>.b(<Module>.b(pStruct1_1)), ref ptr6, ref ptr4, ref ptr2);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		<Module>.a(pStruct1_0, ref fake_allocator);
		<Module>.a(pStruct1_0, pStruct1_1);
		return pStruct1_0;
	}

	// Token: 0x0600010D RID: 269 RVA: 0x00075E98 File Offset: 0x0006EA98
	internal unsafe static Struct1* a(Struct1* pStruct1_0, Struct1* pStruct1_1)
	{
		_One_then_variadic_args_t one_then_variadic_args_t_;
		allocator<_MKL_Complex16> allocator<_MKL_Complex16>;
		<Module>.a(pStruct1_0, one_then_variadic_args_t_, <Module>.a(&allocator<_MKL_Complex16>, <Module>.d(pStruct1_1)));
		ulong ulong_ = *(pStruct1_1 + 8L) - *pStruct1_1 >> 4;
		<Module>.a(pStruct1_0, ulong_, pStruct1_1, pStruct1_1 + 8L);
		return pStruct1_0;
	}

	// Token: 0x0600010E RID: 270 RVA: 0x00075EE4 File Offset: 0x0006EAE4
	internal unsafe static Struct1* a(Struct1* pStruct1_0)
	{
		_Zero_then_variadic_args_t zero_then_variadic_args_t_;
		<Module>.a(pStruct1_0, zero_then_variadic_args_t_);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		<Module>.a(pStruct1_0, ref fake_allocator);
		return pStruct1_0;
	}

	// Token: 0x0600010F RID: 271 RVA: 0x00006CD0 File Offset: 0x000060D0
	internal unsafe static Struct19* a(Struct19* pStruct19_0, double* pDouble_0, double* pDouble_1)
	{
		*pStruct19_0 = *pDouble_0;
		*(pStruct19_0 + 8L) = *pDouble_1;
		return pStruct19_0;
	}

	// Token: 0x06000110 RID: 272 RVA: 0x0000FB10 File Offset: 0x0000EF10
	internal unsafe static Struct13* a(Struct13* pStruct13_0, Struct13* pStruct13_1, ulong ulong_0, ulong ulong_1)
	{
		uint num = 0U;
		allocator<char> allocator<char>;
		<Module>.a(pStruct13_1, pStruct13_0, ulong_0, ulong_1, <Module>.a(ref allocator<char>));
		try
		{
			num |= 1U;
		}
		catch
		{
			if ((num & 1U) != 0U)
			{
				num &= 4294967294U;
				<Module>.a(ldftn(c), (void*)pStruct13_1);
			}
			throw;
		}
		return pStruct13_1;
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00075F14 File Offset: 0x0006EB14
	internal unsafe static ulong b(Struct13* pStruct13_0, sbyte* pSbyte_0, ulong ulong_0)
	{
		return <Module>.b(<Module>.b(pStruct13_0), *(pStruct13_0 + 16L), ulong_0, pSbyte_0, <Module>.a(pSbyte_0));
	}

	// Token: 0x06000112 RID: 274 RVA: 0x00075F44 File Offset: 0x0006EB44
	internal unsafe static ulong a(Struct13* pStruct13_0, sbyte* pSbyte_0, ulong ulong_0)
	{
		return <Module>.a(<Module>.b(pStruct13_0), *(pStruct13_0 + 16L), ulong_0, pSbyte_0, <Module>.a(pSbyte_0));
	}

	// Token: 0x06000113 RID: 275 RVA: 0x0000E1EC File Offset: 0x0000D5EC
	internal unsafe static void c(Struct13* pStruct13_0)
	{
		try
		{
			<Module>.a(pStruct13_0);
		}
		catch
		{
			<Module>.a(ldftn(b), pStruct13_0);
			throw;
		}
		<Module>.b(pStruct13_0);
	}

	// Token: 0x06000114 RID: 276 RVA: 0x0000E230 File Offset: 0x0000D630
	internal unsafe static Struct13* a(Struct13* pStruct13_0, Struct13* pStruct13_1)
	{
		_One_then_variadic_args_t one_then_variadic_args_t_;
		<Module>.a(pStruct13_0, one_then_variadic_args_t_, <Module>.b(<Module>.b(pStruct13_1)));
		try
		{
			_Fake_allocator fake_allocator;
			initblk(ref fake_allocator, 0, 1L);
			<Module>.a(pStruct13_0, ref fake_allocator);
			<Module>.a(pStruct13_0, pStruct13_1);
		}
		catch
		{
			<Module>.a(ldftn(b), pStruct13_0);
			throw;
		}
		return pStruct13_0;
	}

	// Token: 0x06000115 RID: 277 RVA: 0x0000FB70 File Offset: 0x0000EF70
	internal unsafe static Struct13* a(Struct13* pStruct13_0, sbyte* pSbyte_0)
	{
		_Zero_then_variadic_args_t zero_then_variadic_args_t_;
		<Module>.a(pStruct13_0, zero_then_variadic_args_t_);
		try
		{
			<Module>.b(pStruct13_0, pSbyte_0, <Module>.e(<Module>.a(pSbyte_0)));
		}
		catch
		{
			<Module>.a(ldftn(b), pStruct13_0);
			throw;
		}
		return pStruct13_0;
	}

	// Token: 0x06000116 RID: 278 RVA: 0x0000FBC4 File Offset: 0x0000EFC4
	internal unsafe static Struct13* a(Struct13* pStruct13_0, Struct13* pStruct13_1)
	{
		_One_then_variadic_args_t one_then_variadic_args_t_;
		allocator<char> allocator<char>;
		<Module>.a(pStruct13_0, one_then_variadic_args_t_, <Module>.a(&allocator<char>, <Module>.b(pStruct13_1)));
		try
		{
			<Module>.a(pStruct13_0, <Module>.b(pStruct13_1), *(pStruct13_1 + 16L));
		}
		catch
		{
			<Module>.a(ldftn(b), pStruct13_0);
			throw;
		}
		return pStruct13_0;
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00007CE8 File Offset: 0x000070E8
	internal unsafe static Struct10* a(Struct10* pStruct10_0, double* pDouble_0, _Container_base0* p_Container_base0_0)
	{
		<Module>.a(pStruct10_0, pDouble_0, p_Container_base0_0);
		return pStruct10_0;
	}

	// Token: 0x06000118 RID: 280 RVA: 0x00007D00 File Offset: 0x00007100
	internal unsafe static Struct12* a(Struct12* pStruct12_0, a3* pA3_0, _Container_base0* p_Container_base0_0)
	{
		<Module>.a(pStruct12_0, pA3_0, p_Container_base0_0);
		return pStruct12_0;
	}

	// Token: 0x06000119 RID: 281 RVA: 0x0000D42C File Offset: 0x0000C82C
	internal unsafe static void b(Struct22* pStruct22_0)
	{
		<Module>.c(pStruct22_0);
	}

	// Token: 0x0600011A RID: 282 RVA: 0x00007D18 File Offset: 0x00007118
	internal unsafe static void c(Struct23* pStruct23_0)
	{
		<Module>.c(pStruct23_0);
	}

	// Token: 0x0600011B RID: 283 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(Struct10* pStruct10_0, Struct10* pStruct10_1)
	{
	}

	// Token: 0x0600011C RID: 284 RVA: 0x00006CEC File Offset: 0x000060EC
	internal unsafe static long a(double* pDouble_0, double* pDouble_1)
	{
		return pDouble_1 - pDouble_0 >> 3;
	}

	// Token: 0x0600011D RID: 285 RVA: 0x00006D00 File Offset: 0x00006100
	internal static ulong e(ulong ulong_0)
	{
		return ulong_0;
	}

	// Token: 0x0600011E RID: 286 RVA: 0x0000FC24 File Offset: 0x0000F024
	internal unsafe static void a(Struct0* pStruct0_0, double* pDouble_0, ulong ulong_0)
	{
		allocator<double>* pAllocator<double>_ = <Module>.c(pStruct0_0);
		double** ptr = pStruct0_0 + 8L;
		double** ptr2 = pStruct0_0 + 16L;
		<Module>.a(pStruct0_0);
		ulong num = *ptr2 - *pStruct0_0 >> 3;
		if (ulong_0 > num)
		{
			<Module>.a(pStruct0_0, ulong_0);
			*ptr = <Module>.a(*<Module>.b(ref pDouble_0), ulong_0, *pStruct0_0, pAllocator<double>_);
		}
		else
		{
			ulong num2 = *ptr - *pStruct0_0 >> 3;
			if (ulong_0 > num2)
			{
				<Module>.a(pDouble_0, num2, *pStruct0_0);
				pDouble_0 += num2 * 8L / 8;
				*ptr = <Module>.a(*<Module>.b(ref pDouble_0), ulong_0 - num2, *ptr, pAllocator<double>_);
			}
			else
			{
				double* ptr3 = *pStruct0_0 + ulong_0 * 8L;
				<Module>.a(*<Module>.b(ref pDouble_0), ulong_0, *pStruct0_0);
				<Module>.a(ptr3, *ptr, pAllocator<double>_);
				*ptr = ptr3;
			}
		}
	}

	// Token: 0x0600011F RID: 287 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(Struct11* pStruct11_0, Struct11* pStruct11_1)
	{
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00006D10 File Offset: 0x00006110
	internal unsafe static long a(a3* pA3_0, a3* pA3_1)
	{
		return pA3_1 - pA3_0 >> 4;
	}

	// Token: 0x06000121 RID: 289 RVA: 0x00006D24 File Offset: 0x00006124
	internal unsafe static a3** b(a3** ppA3_0)
	{
		return ppA3_0;
	}

	// Token: 0x06000122 RID: 290 RVA: 0x00075F74 File Offset: 0x0006EB74
	internal unsafe static void a(Struct1* pStruct1_0, ulong ulong_0, a3** ppA3_0, a3** ppA3_1)
	{
		allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_ = <Module>.b(pStruct1_0);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		_Fake_proxy_ptr_impl fake_proxy_ptr_impl;
		_Fake_allocator fake_allocator2;
		<Module>.a(ref fake_proxy_ptr_impl, ref fake_allocator2, pStruct1_0);
		if (ulong_0 != null)
		{
			<Module>.d(pStruct1_0, ulong_0);
			Struct7 @struct = pStruct1_0;
			try
			{
				*(pStruct1_0 + 8L) = <Module>.a(*<Module>.a(ppA3_0), *<Module>.a(ppA3_1), *pStruct1_0, pAllocator<_MKL_Complex16>_);
				@struct = 0L;
			}
			catch
			{
				<Module>.a(ldftn(a), (void*)(&@struct));
				throw;
			}
			<Module>.a(ref @struct);
		}
		<Module>.a(ref fake_proxy_ptr_impl);
	}

	// Token: 0x06000123 RID: 291 RVA: 0x00006D34 File Offset: 0x00006134
	internal unsafe static double** b(double** ppDouble_0)
	{
		return ppDouble_0;
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00076014 File Offset: 0x0006EC14
	internal unsafe static void a(Struct0* pStruct0_0, ulong ulong_0, double** ppDouble_0, double** ppDouble_1)
	{
		allocator<double>* pAllocator<double>_ = <Module>.c(pStruct0_0);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		_Fake_proxy_ptr_impl fake_proxy_ptr_impl;
		_Fake_allocator fake_allocator2;
		<Module>.a(ref fake_proxy_ptr_impl, ref fake_allocator2, pStruct0_0);
		if (ulong_0 != null)
		{
			<Module>.d(pStruct0_0, ulong_0);
			Struct5 @struct = pStruct0_0;
			try
			{
				*(pStruct0_0 + 8L) = <Module>.a(*<Module>.a(ppDouble_0), *<Module>.a(ppDouble_1), *pStruct0_0, pAllocator<double>_);
				@struct = 0L;
			}
			catch
			{
				<Module>.a(ldftn(a), (void*)(&@struct));
				throw;
			}
			<Module>.a(ref @struct);
		}
		<Module>.a(ref fake_proxy_ptr_impl);
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00006D44 File Offset: 0x00006144
	internal unsafe static Struct0* c(Struct0* pStruct0_0)
	{
		return pStruct0_0;
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00006A70 File Offset: 0x00005E70
	internal unsafe static int* b(int* pInt_0)
	{
		return pInt_0;
	}

	// Token: 0x06000127 RID: 295 RVA: 0x000110EC File Offset: 0x000104EC
	internal unsafe static Struct16* a(Struct16* pStruct16_0, Struct0* pStruct0_0, int* pInt_0)
	{
		_Exact_args_t exact_args_t_;
		<Module>.a(pStruct16_0, exact_args_t_, <Module>.c(pStruct0_0), <Module>.b(pInt_0));
		return pStruct16_0;
	}

	// Token: 0x06000128 RID: 296 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(Struct12* pStruct12_0, Struct12* pStruct12_1)
	{
	}

	// Token: 0x06000129 RID: 297 RVA: 0x0000E298 File Offset: 0x0000D698
	internal unsafe static Struct10* a(Struct10* pStruct10_0, Struct10 struct10_0, Struct10 struct10_1, less<void> less<void>_0)
	{
		<Module>.a(ref struct10_0, ref struct10_1);
		less<void> less<void>_ = <Module>.a(ref less<void>_0);
		double* ptr = <Module>.a(<Module>.a(ref struct10_0), <Module>.a(ref struct10_1), less<void>_);
		<Module>.a(ref struct10_0, ref ptr);
		cpblk(pStruct10_0, ref struct10_0, 8);
		return pStruct10_0;
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00006D54 File Offset: 0x00006154
	internal unsafe static less<void> a(less<void>* pLess<void>_0)
	{
		less<void> result;
		cpblk(ref result, pLess<void>_0, 1);
		return result;
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00006D70 File Offset: 0x00006170
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool d(ulong ulong_0)
	{
		return ulong_0 <= 2147483647L;
	}

	// Token: 0x0600012C RID: 300 RVA: 0x000760B4 File Offset: 0x0006ECB4
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool b(double* pDouble_0)
	{
		double num = 0.0;
		return (<Module>.a(pDouble_0, (void*)(&num), 8UL) != null) ? 0 : 1;
	}

	// Token: 0x0600012D RID: 301 RVA: 0x00006DD4 File Offset: 0x000061D4
	internal unsafe static void a(double* pDouble_0, ulong ulong_0)
	{
		<Module>.a(<Module>.c(ref pDouble_0), 0, ulong_0 * 8L);
	}

	// Token: 0x0600012E RID: 302 RVA: 0x00006DF4 File Offset: 0x000061F4
	internal unsafe static Struct0* b(Struct0* pStruct0_0)
	{
		return pStruct0_0;
	}

	// Token: 0x0600012F RID: 303 RVA: 0x00006E04 File Offset: 0x00006204
	internal unsafe static tuple<int>* a(tuple<int>* pTuple<int>_0)
	{
		return pTuple<int>_0;
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00007D2C File Offset: 0x0000712C
	internal unsafe static tuple<int>* a(tuple<int>* pTuple<int>_0, tuple<int>* pTuple<int>_1)
	{
		*pTuple<int>_0 = *<Module>.a(pTuple<int>_1);
		<Module>.a(<Module>.a(pTuple<int>_1));
		<Module>.a(pTuple<int>_0);
		return pTuple<int>_0;
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00006E14 File Offset: 0x00006214
	internal unsafe static Struct15* b(Struct15* pStruct15_0)
	{
		return pStruct15_0;
	}

	// Token: 0x06000132 RID: 306 RVA: 0x000760E4 File Offset: 0x0006ECE4
	internal unsafe static void b(Struct18* pStruct18_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		Struct30* pStruct30_ = <Module>.a(pStruct18_0);
		Struct15** ptr = pStruct18_0 + 8L;
		ulong num = (*ptr - *pStruct18_0) / 24L;
		if (ulong_0 < num)
		{
			Struct15* ptr2 = *pStruct18_0 + ulong_0 * 24L;
			<Module>.a(pStruct18_0, ptr2, *ptr);
			<Module>.a(ptr2, *ptr, pStruct30_);
			*ptr = ptr2;
		}
		else if (ulong_0 > num)
		{
			ulong num2 = (*(pStruct18_0 + 16L) - *pStruct18_0) / 24L;
			if (ulong_0 > num2)
			{
				<Module>.a(pStruct18_0, ulong_0, p_Value_init_tag_0);
			}
			else
			{
				Struct15* ptr3 = *ptr;
				*ptr = <Module>.a(ptr3, ulong_0 - num, pStruct30_);
				Struct15* ptr4 = ptr3;
				<Module>.a(pStruct18_0, ptr4, ptr4);
			}
		}
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00007D58 File Offset: 0x00007158
	internal unsafe static Struct24* a(Struct24* pStruct24_0, _Zero_then_variadic_args_t _Zero_then_variadic_args_t_0)
	{
		<Module>.a(pStruct24_0);
		<Module>.a(pStruct24_0);
		return pStruct24_0;
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00006E24 File Offset: 0x00006224
	internal unsafe static Struct20* b(Struct20* pStruct20_0)
	{
		return pStruct20_0;
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00076194 File Offset: 0x0006ED94
	internal unsafe static void b(Struct15* pStruct15_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		Struct25* pStruct25_ = <Module>.b(pStruct15_0);
		Struct20** ptr = pStruct15_0 + 8L;
		ulong num = (*ptr - *pStruct15_0) / 24L;
		if (ulong_0 < num)
		{
			Struct20* ptr2 = *pStruct15_0 + ulong_0 * 24L;
			<Module>.a(pStruct15_0, ptr2, *ptr);
			<Module>.a(ptr2, *ptr, pStruct25_);
			*ptr = ptr2;
		}
		else if (ulong_0 > num)
		{
			ulong num2 = (*(pStruct15_0 + 16L) - *pStruct15_0) / 24L;
			if (ulong_0 > num2)
			{
				<Module>.a(pStruct15_0, ulong_0, p_Value_init_tag_0);
			}
			else
			{
				Struct20* ptr3 = *ptr;
				*ptr = <Module>.a(ptr3, ulong_0 - num, pStruct25_);
				Struct20* ptr4 = ptr3;
				<Module>.a(pStruct15_0, ptr4, ptr4);
			}
		}
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00006E34 File Offset: 0x00006234
	internal unsafe static Struct15* a(Struct15* pStruct15_0)
	{
		return pStruct15_0;
	}

	// Token: 0x06000137 RID: 311 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(Struct25* pStruct25_0, Struct25* pStruct25_1)
	{
	}

	// Token: 0x06000138 RID: 312 RVA: 0x00076244 File Offset: 0x0006EE44
	internal unsafe static void a(Struct15* pStruct15_0, Struct20* pStruct20_0, ulong ulong_0)
	{
		Struct25* pStruct25_ = <Module>.b(pStruct15_0);
		Struct20** ptr = pStruct15_0 + 8L;
		Struct20** ptr2 = pStruct15_0 + 16L;
		<Module>.a(pStruct15_0);
		ulong num = (*ptr2 - *pStruct15_0) / 24L;
		if (ulong_0 > num)
		{
			<Module>.a(pStruct15_0, ulong_0);
			*ptr = <Module>.a(*<Module>.b(ref pStruct20_0), ulong_0, *pStruct15_0, pStruct25_);
		}
		else
		{
			ulong num2 = (*ptr - *pStruct15_0) / 24L;
			if (ulong_0 > num2)
			{
				Struct20* ptr3 = *pStruct15_0;
				while (ptr3 != *ptr)
				{
					<Module>.b(ptr3, pStruct20_0);
					ptr3 += 24L / (long)sizeof(Struct20);
					pStruct20_0 += 24L / (long)sizeof(Struct20);
				}
				*ptr = <Module>.a(*<Module>.b(ref pStruct20_0), ulong_0 - num2, *ptr, pStruct25_);
			}
			else
			{
				Struct20* ptr4 = *pStruct15_0 + ulong_0 * 24L;
				<Module>.a(*<Module>.b(ref pStruct20_0), ulong_0, *pStruct15_0);
				<Module>.a(ptr4, *ptr, pStruct25_);
				*ptr = ptr4;
			}
		}
	}

	// Token: 0x06000139 RID: 313 RVA: 0x00007D74 File Offset: 0x00007174
	internal unsafe static Struct26* a(Struct26* pStruct26_0, _Zero_then_variadic_args_t _Zero_then_variadic_args_t_0)
	{
		<Module>.a(pStruct26_0);
		<Module>.a(pStruct26_0);
		return pStruct26_0;
	}

	// Token: 0x0600013A RID: 314 RVA: 0x00006E44 File Offset: 0x00006244
	internal unsafe static Struct1* b(Struct1* pStruct1_0)
	{
		return pStruct1_0;
	}

	// Token: 0x0600013B RID: 315 RVA: 0x00076340 File Offset: 0x0006EF40
	internal unsafe static void b(Struct20* pStruct20_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		Struct31* pStruct31_ = <Module>.d(pStruct20_0);
		Struct1** ptr = pStruct20_0 + 8L;
		ulong num = (*ptr - *pStruct20_0) / 24L;
		if (ulong_0 < num)
		{
			Struct1* ptr2 = *pStruct20_0 + ulong_0 * 24L;
			<Module>.a(pStruct20_0, ptr2, *ptr);
			<Module>.a(ptr2, *ptr, pStruct31_);
			*ptr = ptr2;
		}
		else if (ulong_0 > num)
		{
			ulong num2 = (*(pStruct20_0 + 16L) - *pStruct20_0) / 24L;
			if (ulong_0 > num2)
			{
				<Module>.a(pStruct20_0, ulong_0, p_Value_init_tag_0);
			}
			else
			{
				Struct1* ptr3 = *ptr;
				*ptr = <Module>.a(ptr3, ulong_0 - num, pStruct31_);
				Struct1* ptr4 = ptr3;
				<Module>.a(pStruct20_0, ptr4, ptr4);
			}
		}
	}

	// Token: 0x0600013C RID: 316 RVA: 0x00006E54 File Offset: 0x00006254
	internal unsafe static complex<double>* b(complex<double>* pComplex<double>_0)
	{
		return pComplex<double>_0;
	}

	// Token: 0x0600013D RID: 317 RVA: 0x00007D90 File Offset: 0x00007190
	internal unsafe static Struct27* a(Struct27* pStruct27_0, _One_then_variadic_args_t _One_then_variadic_args_t_0, Struct21* pStruct21_0)
	{
		<Module>.b(pStruct21_0);
		<Module>.a(pStruct27_0);
		return pStruct27_0;
	}

	// Token: 0x0600013E RID: 318 RVA: 0x000763F0 File Offset: 0x0006EFF0
	internal unsafe static void b(Struct14* pStruct14_0, ulong ulong_0)
	{
		Struct21* pStruct21_ = <Module>.b(pStruct14_0);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		_Fake_proxy_ptr_impl fake_proxy_ptr_impl;
		_Fake_allocator fake_allocator2;
		<Module>.a(ref fake_proxy_ptr_impl, ref fake_allocator2, pStruct14_0);
		if (ulong_0 != null)
		{
			<Module>.a(pStruct14_0, ulong_0);
			Struct33 @struct = pStruct14_0;
			try
			{
				*(pStruct14_0 + 8L) = <Module>.a(*pStruct14_0, ulong_0, pStruct21_);
				@struct = 0L;
			}
			catch
			{
				<Module>.a(ldftn(a), (void*)(&@struct));
				throw;
			}
			<Module>.a(ref @struct);
		}
		<Module>.a(ref fake_proxy_ptr_impl);
	}

	// Token: 0x0600013F RID: 319 RVA: 0x00006E64 File Offset: 0x00006264
	internal unsafe static Struct4* a(Struct4* pStruct4_0)
	{
		return pStruct4_0;
	}

	// Token: 0x06000140 RID: 320 RVA: 0x00076484 File Offset: 0x0006F084
	internal unsafe static void b(Struct0* pStruct0_0, ulong ulong_0, double* pDouble_0)
	{
		allocator<double>* pAllocator<double>_ = <Module>.c(pStruct0_0);
		double** ptr = pStruct0_0 + 8L;
		ulong num = *ptr - *pStruct0_0 >> 3;
		if (ulong_0 < num)
		{
			double* ptr2 = *pStruct0_0 + ulong_0 * 8L;
			<Module>.a(pStruct0_0, ptr2, *ptr);
			<Module>.a(ptr2, *ptr, pAllocator<double>_);
			*ptr = ptr2;
		}
		else if (ulong_0 > num)
		{
			ulong num2 = *(pStruct0_0 + 16L) - *pStruct0_0 >> 3;
			if (ulong_0 > num2)
			{
				<Module>.a(pStruct0_0, ulong_0, pDouble_0);
			}
			else
			{
				double* ptr3 = *ptr;
				*ptr = <Module>.a(ptr3, ulong_0 - num, pDouble_0, pAllocator<double>_);
				double* ptr4 = ptr3;
				<Module>.a(pStruct0_0, ptr4, ptr4);
			}
		}
	}

	// Token: 0x06000141 RID: 321 RVA: 0x00076524 File Offset: 0x0006F124
	internal unsafe static void b(Struct0* pStruct0_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		allocator<double>* pAllocator<double>_ = <Module>.c(pStruct0_0);
		double** ptr = pStruct0_0 + 8L;
		ulong num = *ptr - *pStruct0_0 >> 3;
		if (ulong_0 < num)
		{
			double* ptr2 = *pStruct0_0 + ulong_0 * 8L;
			<Module>.a(pStruct0_0, ptr2, *ptr);
			<Module>.a(ptr2, *ptr, pAllocator<double>_);
			*ptr = ptr2;
		}
		else if (ulong_0 > num)
		{
			ulong num2 = *(pStruct0_0 + 16L) - *pStruct0_0 >> 3;
			if (ulong_0 > num2)
			{
				<Module>.a(pStruct0_0, ulong_0, p_Value_init_tag_0);
			}
			else
			{
				double* ptr3 = *ptr;
				*ptr = <Module>.a(ptr3, ulong_0 - num, pAllocator<double>_);
				double* ptr4 = ptr3;
				<Module>.a(pStruct0_0, ptr4, ptr4);
			}
		}
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00006E74 File Offset: 0x00006274
	internal unsafe static Struct0* a(Struct0* pStruct0_0)
	{
		return pStruct0_0;
	}

	// Token: 0x06000143 RID: 323 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(allocator<double>* pAllocator<double>_0, allocator<double>* pAllocator<double>_1)
	{
	}

	// Token: 0x06000144 RID: 324 RVA: 0x000765C4 File Offset: 0x0006F1C4
	internal unsafe static double* a(double* pDouble_0, ulong ulong_0, double* pDouble_1, allocator<double>* pAllocator<double>_0)
	{
		double* result;
		if (<Module>.b(pDouble_1) != null)
		{
			<Module>.a(<Module>.c(pDouble_0), ulong_0);
			result = pDouble_0 + ulong_0 * 8UL / 8UL;
		}
		else
		{
			Struct8 @struct;
			<Module>.a(ref @struct, pDouble_0, pAllocator<double>_0);
			double* ptr;
			try
			{
				while (0UL < ulong_0)
				{
					<Module>.a(ref @struct, pDouble_1);
					ulong_0 -= 1UL;
				}
				ptr = <Module>.b(ref @struct);
			}
			catch
			{
				<Module>.a(ldftn(a), (void*)(&@struct));
				throw;
			}
			<Module>.a(ref @struct);
			result = ptr;
		}
		return result;
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00076658 File Offset: 0x0006F258
	internal unsafe static void a(double* pDouble_0, double* pDouble_1, double* pDouble_2)
	{
		<Module>.a(ref pDouble_0, ref pDouble_1);
		double* ptr = <Module>.b(ref pDouble_0);
		double* ptr2 = <Module>.b(ref pDouble_1);
		if (<Module>.b(pDouble_2) != null)
		{
			<Module>.a(ptr, ptr2 - ptr >> 3);
		}
		else
		{
			while (ptr != ptr2)
			{
				*ptr = *pDouble_2;
				ptr += 8L / 8L;
			}
		}
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00006E84 File Offset: 0x00006284
	internal unsafe static double* b(double** ppDouble_0)
	{
		return *ppDouble_0;
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00006E98 File Offset: 0x00006298
	internal unsafe static allocator<double>* b(allocator<double>* pAllocator<double>_0)
	{
		return pAllocator<double>_0;
	}

	// Token: 0x06000148 RID: 328 RVA: 0x00006EA8 File Offset: 0x000062A8
	internal unsafe static double* a(double** ppDouble_0, void** ppVoid_0)
	{
		double* result = *ppDouble_0;
		*ppDouble_0 = *ppVoid_0;
		return result;
	}

	// Token: 0x06000149 RID: 329 RVA: 0x00007DF8 File Offset: 0x000071F8
	internal unsafe static Struct2* a(Struct2* pStruct2_0, _One_then_variadic_args_t _One_then_variadic_args_t_0, allocator<double>* pAllocator<double>_0, double** ppDouble_0, double** ppDouble_1, double** ppDouble_2)
	{
		<Module>.a(pAllocator<double>_0);
		<Module>.a(pStruct2_0, *<Module>.a(ppDouble_0), *<Module>.a(ppDouble_1), *<Module>.a(ppDouble_2));
		return pStruct2_0;
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00007E2C File Offset: 0x0000722C
	internal unsafe static Struct2* a(Struct2* pStruct2_0, _One_then_variadic_args_t _One_then_variadic_args_t_0, allocator<double>* pAllocator<double>_0)
	{
		<Module>.a(pAllocator<double>_0);
		<Module>.a(pStruct2_0);
		return pStruct2_0;
	}

	// Token: 0x0600014B RID: 331 RVA: 0x000766AC File Offset: 0x0006F2AC
	internal unsafe static void a(Struct0* pStruct0_0, ulong ulong_0, double** ppDouble_0, double** ppDouble_1)
	{
		allocator<double>* pAllocator<double>_ = <Module>.c(pStruct0_0);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		_Fake_proxy_ptr_impl fake_proxy_ptr_impl;
		_Fake_allocator fake_allocator2;
		<Module>.a(ref fake_proxy_ptr_impl, ref fake_allocator2, pStruct0_0);
		if (ulong_0 != null)
		{
			<Module>.d(pStruct0_0, ulong_0);
			Struct5 @struct = pStruct0_0;
			try
			{
				*(pStruct0_0 + 8L) = <Module>.a(*<Module>.a(ppDouble_0), *<Module>.a(ppDouble_1), *pStruct0_0, pAllocator<double>_);
				@struct = 0L;
			}
			catch
			{
				<Module>.a(ldftn(a), (void*)(&@struct));
				throw;
			}
			<Module>.a(ref @struct);
		}
		<Module>.a(ref fake_proxy_ptr_impl);
	}

	// Token: 0x0600014C RID: 332 RVA: 0x00007E48 File Offset: 0x00007248
	internal unsafe static Struct2* a(Struct2* pStruct2_0, _Zero_then_variadic_args_t _Zero_then_variadic_args_t_0)
	{
		<Module>.a(pStruct2_0);
		<Module>.a(pStruct2_0);
		return pStruct2_0;
	}

	// Token: 0x0600014D RID: 333 RVA: 0x00006EC0 File Offset: 0x000062C0
	internal unsafe static Struct6* a(Struct6* pStruct6_0)
	{
		return pStruct6_0;
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00006ED0 File Offset: 0x000062D0
	internal unsafe static Struct6* a(Struct6* pStruct6_0)
	{
		return pStruct6_0;
	}

	// Token: 0x0600014F RID: 335 RVA: 0x0007674C File Offset: 0x0006F34C
	internal unsafe static void b(Struct1* pStruct1_0, ulong ulong_0, a3* pA3_0)
	{
		allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_ = <Module>.b(pStruct1_0);
		a3** ptr = pStruct1_0 + 8L;
		ulong num = *ptr - *pStruct1_0 >> 4;
		if (ulong_0 < num)
		{
			a3* ptr2 = *pStruct1_0 + ulong_0 * 16L;
			<Module>.a(pStruct1_0, ptr2, *ptr);
			<Module>.a(ptr2, *ptr, pAllocator<_MKL_Complex16>_);
			*ptr = ptr2;
		}
		else if (ulong_0 > num)
		{
			ulong num2 = *(pStruct1_0 + 16L) - *pStruct1_0 >> 4;
			if (ulong_0 > num2)
			{
				<Module>.a(pStruct1_0, ulong_0, pA3_0);
			}
			else
			{
				a3* ptr3 = *ptr;
				*ptr = <Module>.a(ptr3, ulong_0 - num, pA3_0, pAllocator<_MKL_Complex16>_);
				a3* ptr4 = ptr3;
				<Module>.a(pStruct1_0, ptr4, ptr4);
			}
		}
	}

	// Token: 0x06000150 RID: 336 RVA: 0x000767EC File Offset: 0x0006F3EC
	internal unsafe static void b(Struct1* pStruct1_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_ = <Module>.b(pStruct1_0);
		a3** ptr = pStruct1_0 + 8L;
		ulong num = *ptr - *pStruct1_0 >> 4;
		if (ulong_0 < num)
		{
			a3* ptr2 = *pStruct1_0 + ulong_0 * 16L;
			<Module>.a(pStruct1_0, ptr2, *ptr);
			<Module>.a(ptr2, *ptr, pAllocator<_MKL_Complex16>_);
			*ptr = ptr2;
		}
		else if (ulong_0 > num)
		{
			ulong num2 = *(pStruct1_0 + 16L) - *pStruct1_0 >> 4;
			if (ulong_0 > num2)
			{
				<Module>.a(pStruct1_0, ulong_0, p_Value_init_tag_0);
			}
			else
			{
				a3* ptr3 = *ptr;
				*ptr = <Module>.a(ptr3, ulong_0 - num, pAllocator<_MKL_Complex16>_);
				a3* ptr4 = ptr3;
				<Module>.a(pStruct1_0, ptr4, ptr4);
			}
		}
	}

	// Token: 0x06000151 RID: 337 RVA: 0x00006EE0 File Offset: 0x000062E0
	internal unsafe static Struct1* a(Struct1* pStruct1_0)
	{
		return pStruct1_0;
	}

	// Token: 0x06000152 RID: 338 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_1)
	{
	}

	// Token: 0x06000153 RID: 339 RVA: 0x0000F38C File Offset: 0x0000E78C
	internal unsafe static void a(Struct1* pStruct1_0, a3* pA3_0, ulong ulong_0)
	{
		allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_ = <Module>.b(pStruct1_0);
		a3** ptr = pStruct1_0 + 8L;
		a3** ptr2 = pStruct1_0 + 16L;
		<Module>.a(pStruct1_0);
		ulong num = *ptr2 - *pStruct1_0 >> 4;
		if (ulong_0 > num)
		{
			<Module>.a(pStruct1_0, ulong_0);
			*ptr = <Module>.a(*<Module>.b(ref pA3_0), ulong_0, *pStruct1_0, pAllocator<_MKL_Complex16>_);
		}
		else
		{
			ulong num2 = *ptr - *pStruct1_0 >> 4;
			if (ulong_0 > num2)
			{
				<Module>.a(pA3_0, num2, *pStruct1_0);
				pA3_0 += num2 * 16L / sizeof(a3);
				*ptr = <Module>.a(*<Module>.b(ref pA3_0), ulong_0 - num2, *ptr, pAllocator<_MKL_Complex16>_);
			}
			else
			{
				a3* ptr3 = *pStruct1_0 + ulong_0 * 16L;
				<Module>.a(*<Module>.b(ref pA3_0), ulong_0, *pStruct1_0);
				<Module>.a(ptr3, *ptr, pAllocator<_MKL_Complex16>_);
				*ptr = ptr3;
			}
		}
	}

	// Token: 0x06000154 RID: 340 RVA: 0x00006EF0 File Offset: 0x000062F0
	internal unsafe static allocator<_MKL_Complex16>* b(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		return pAllocator<_MKL_Complex16>_0;
	}

	// Token: 0x06000155 RID: 341 RVA: 0x00006F00 File Offset: 0x00006300
	internal unsafe static a3* a(a3** ppA3_0, void** ppVoid_0)
	{
		a3* result = *ppA3_0;
		*ppA3_0 = *ppVoid_0;
		return result;
	}

	// Token: 0x06000156 RID: 342 RVA: 0x00007E64 File Offset: 0x00007264
	internal unsafe static Struct3* a(Struct3* pStruct3_0, _One_then_variadic_args_t _One_then_variadic_args_t_0, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0, a3** ppA3_0, a3** ppA3_1, a3** ppA3_2)
	{
		<Module>.a(pAllocator<_MKL_Complex16>_0);
		<Module>.a(pStruct3_0, *<Module>.a(ppA3_0), *<Module>.a(ppA3_1), *<Module>.a(ppA3_2));
		return pStruct3_0;
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00007E98 File Offset: 0x00007298
	internal unsafe static Struct3* a(Struct3* pStruct3_0, _One_then_variadic_args_t _One_then_variadic_args_t_0, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		<Module>.a(pAllocator<_MKL_Complex16>_0);
		<Module>.a(pStruct3_0);
		return pStruct3_0;
	}

	// Token: 0x06000158 RID: 344 RVA: 0x0007688C File Offset: 0x0006F48C
	internal unsafe static void a(Struct1* pStruct1_0, ulong ulong_0, a3** ppA3_0, a3** ppA3_1)
	{
		allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_ = <Module>.b(pStruct1_0);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		_Fake_proxy_ptr_impl fake_proxy_ptr_impl;
		_Fake_allocator fake_allocator2;
		<Module>.a(ref fake_proxy_ptr_impl, ref fake_allocator2, pStruct1_0);
		if (ulong_0 != null)
		{
			<Module>.d(pStruct1_0, ulong_0);
			Struct7 @struct = pStruct1_0;
			try
			{
				*(pStruct1_0 + 8L) = <Module>.a(*<Module>.b(ppA3_0), *<Module>.b(ppA3_1), *pStruct1_0, pAllocator<_MKL_Complex16>_);
				@struct = 0L;
			}
			catch
			{
				<Module>.a(ldftn(a), (void*)(&@struct));
				throw;
			}
			<Module>.a(ref @struct);
		}
		<Module>.a(ref fake_proxy_ptr_impl);
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00007EB4 File Offset: 0x000072B4
	internal unsafe static Struct3* a(Struct3* pStruct3_0, _Zero_then_variadic_args_t _Zero_then_variadic_args_t_0)
	{
		<Module>.a(pStruct3_0);
		<Module>.a(pStruct3_0);
		return pStruct3_0;
	}

	// Token: 0x0600015A RID: 346 RVA: 0x0007692C File Offset: 0x0006F52C
	internal unsafe static ulong b(sbyte* pSbyte_0, ulong ulong_0, ulong ulong_1, sbyte* pSbyte_1, ulong ulong_2)
	{
		ulong result;
		if (ulong_2 != null && ulong_0 != null)
		{
			ulong num = ulong_0 - 1L;
			ulong num2 = *<Module>.b(ref ulong_1, ref num);
			if (<Module>.ba() == null)
			{
				ulong num3 = num2 + 1L;
				if (num3 + ulong_2 >= 16L)
				{
					return <Module>.a(pSbyte_0, num3, pSbyte_1, ulong_2);
				}
			}
			Struct28 @struct;
			<Module>.a(ref @struct);
			if (<Module>.a(ref @struct, pSbyte_1, pSbyte_1 + ulong_2) != null)
			{
				sbyte* ptr = pSbyte_0 + num2;
				while (<Module>.a(ref @struct, *(sbyte*)ptr) == null)
				{
					if (ptr == pSbyte_0)
					{
						return -1L;
					}
					ptr -= 1L / (long)sizeof(sbyte);
				}
				result = ptr - pSbyte_0 / sizeof(sbyte);
			}
			else
			{
				sbyte* ptr2 = pSbyte_0 + num2;
				while (<Module>.a(pSbyte_1, ulong_2, ptr2) == null)
				{
					if (ptr2 == pSbyte_0)
					{
						return -1L;
					}
					ptr2 -= 1L / (long)sizeof(sbyte);
				}
				result = ptr2 - pSbyte_0 / sizeof(sbyte);
			}
		}
		else
		{
			result = ulong.MaxValue;
		}
		return result;
	}

	// Token: 0x0600015B RID: 347 RVA: 0x00006F18 File Offset: 0x00006318
	internal unsafe static Struct28* a(Struct28* pStruct28_0)
	{
		initblk(pStruct28_0, 0, 256L);
		return pStruct28_0;
	}

	// Token: 0x0600015C RID: 348 RVA: 0x00076A20 File Offset: 0x0006F620
	internal unsafe static ulong a(sbyte* pSbyte_0, ulong ulong_0, ulong ulong_1, sbyte* pSbyte_1, ulong ulong_2)
	{
		ulong result;
		if (ulong_2 <= ulong_0 && ulong_1 <= ulong_0 - ulong_2)
		{
			if (ulong_2 == null)
			{
				result = ulong_1;
			}
			else if (<Module>.ba() == null)
			{
				sbyte* ptr = pSbyte_0 + ulong_0;
				sbyte* ptr2 = <Module>.a(pSbyte_0 + ulong_1, ptr, pSbyte_1, ulong_2);
				if (ptr2 != ptr)
				{
					result = ptr2 - pSbyte_0;
				}
				else
				{
					result = ulong.MaxValue;
				}
			}
			else
			{
				sbyte* ptr3 = pSbyte_0 + (ulong_0 - ulong_2) + 1L;
				sbyte* ptr4 = pSbyte_0 + ulong_1;
				for (;;)
				{
					ptr4 = <Module>.a(ptr4, ptr3 - ptr4, pSbyte_1);
					if (ptr4 == null)
					{
						break;
					}
					if (<Module>.a(ptr4, pSbyte_1, ulong_2) == null)
					{
						goto IL_95;
					}
					ptr4 += 1L / (long)sizeof(sbyte);
				}
				return -1L;
				IL_95:
				result = ptr4 - pSbyte_0 / sizeof(sbyte);
			}
		}
		else
		{
			result = ulong.MaxValue;
		}
		return result;
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00006F34 File Offset: 0x00006334
	internal unsafe static allocator<char>* b(allocator<char>* pAllocator<char>_0)
	{
		return pAllocator<char>_0;
	}

	// Token: 0x0600015E RID: 350 RVA: 0x0000D4CC File Offset: 0x0000C8CC
	internal unsafe static Struct22* a(Struct22* pStruct22_0, _One_then_variadic_args_t _One_then_variadic_args_t_0, allocator<char>* pAllocator<char>_0)
	{
		<Module>.a(pAllocator<char>_0);
		<Module>.a(pStruct22_0);
		return pStruct22_0;
	}

	// Token: 0x0600015F RID: 351 RVA: 0x0000D4E8 File Offset: 0x0000C8E8
	internal unsafe static Struct22* a(Struct22* pStruct22_0, _Zero_then_variadic_args_t _Zero_then_variadic_args_t_0)
	{
		<Module>.a(pStruct22_0);
		<Module>.a(pStruct22_0);
		return pStruct22_0;
	}

	// Token: 0x06000160 RID: 352 RVA: 0x00076AD4 File Offset: 0x0006F6D4
	internal unsafe static void b(Struct13* pStruct13_0, sbyte* pSbyte_0, ulong ulong_0)
	{
		if (ulong_0 > <Module>.a(pStruct13_0))
		{
			<Module>.bu();
		}
		allocator<char>* pAllocator<char>_ = <Module>.b(pStruct13_0);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		_Fake_proxy_ptr_impl fake_proxy_ptr_impl;
		_Fake_allocator fake_allocator2;
		<Module>.a(ref fake_proxy_ptr_impl, ref fake_allocator2, pStruct13_0);
		if (ulong_0 <= 15L)
		{
			*(pStruct13_0 + 16L) = ulong_0;
			*(pStruct13_0 + 24L) = 15L;
			<Module>.a(pStruct13_0, pSbyte_0, ulong_0);
			sbyte b = 0;
			<Module>.a(pStruct13_0 + ulong_0, ref b);
			<Module>.a(ref fake_proxy_ptr_impl);
		}
		else
		{
			ulong num = <Module>.a(ulong_0, 15L, <Module>.a(pStruct13_0));
			sbyte* pSbyte_ = <Module>.b(pAllocator<char>_, ref num);
			<Module>.a(pStruct13_0, ref pSbyte_);
			*(pStruct13_0 + 16L) = ulong_0;
			*(pStruct13_0 + 24L) = (long)num;
			<Module>.a(<Module>.a(pSbyte_), pSbyte_0, ulong_0);
			sbyte b2 = 0;
			<Module>.a(<Module>.a(pSbyte_) + ulong_0, ref b2);
			<Module>.a(ref fake_proxy_ptr_impl);
		}
	}

	// Token: 0x06000161 RID: 353 RVA: 0x00076BD0 File Offset: 0x0006F7D0
	internal unsafe static void a(Struct13* pStruct13_0, sbyte* pSbyte_0, ulong ulong_0)
	{
		if (ulong_0 > <Module>.a(pStruct13_0))
		{
			<Module>.bu();
		}
		allocator<char>* pAllocator<char>_ = <Module>.b(pStruct13_0);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		_Fake_proxy_ptr_impl fake_proxy_ptr_impl;
		_Fake_allocator fake_allocator2;
		<Module>.a(ref fake_proxy_ptr_impl, ref fake_allocator2, pStruct13_0);
		if (ulong_0 <= 15L)
		{
			*(pStruct13_0 + 16L) = ulong_0;
			*(pStruct13_0 + 24L) = 15L;
			<Module>.a(pStruct13_0, pSbyte_0, 16L);
			<Module>.a(ref fake_proxy_ptr_impl);
		}
		else
		{
			ulong num = <Module>.a(ulong_0, 15L, <Module>.a(pStruct13_0));
			sbyte* pSbyte_ = <Module>.b(pAllocator<char>_, ref num);
			<Module>.a(pStruct13_0, ref pSbyte_);
			*(pStruct13_0 + 16L) = ulong_0;
			*(pStruct13_0 + 24L) = (long)num;
			<Module>.a(<Module>.a(pSbyte_), pSbyte_0, ulong_0 + 1L);
			<Module>.a(ref fake_proxy_ptr_impl);
		}
	}

	// Token: 0x06000162 RID: 354 RVA: 0x00006F44 File Offset: 0x00006344
	internal unsafe static a3* a(Struct11* pStruct11_0)
	{
		return <Module>.b(*pStruct11_0);
	}

	// Token: 0x06000163 RID: 355 RVA: 0x00006F5C File Offset: 0x0000635C
	internal unsafe static Struct11* a(Struct11* pStruct11_0, a3* pA3_0, _Container_base0* p_Container_base0_0)
	{
		*pStruct11_0 = pA3_0;
		<Module>.a(pStruct11_0, (void*)p_Container_base0_0);
		return pStruct11_0;
	}

	// Token: 0x06000164 RID: 356 RVA: 0x00006F74 File Offset: 0x00006374
	internal unsafe static a3* a(Struct12* pStruct12_0)
	{
		return <Module>.b(*pStruct12_0);
	}

	// Token: 0x06000165 RID: 357 RVA: 0x00006F8C File Offset: 0x0000638C
	internal unsafe static allocator<_MKL_Complex16>* a(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_1)
	{
		return pAllocator<_MKL_Complex16>_0;
	}

	// Token: 0x06000166 RID: 358 RVA: 0x00008040 File Offset: 0x00007440
	internal unsafe static long b(Struct29* pStruct29_0, Struct29* pStruct29_1)
	{
		<Module>.a(pStruct29_0, pStruct29_1);
		return *pStruct29_0 - *pStruct29_1 >> 3;
	}

	// Token: 0x06000167 RID: 359 RVA: 0x00006F5C File Offset: 0x0000635C
	internal unsafe static Struct29* a(Struct29* pStruct29_0, double* pDouble_0, _Container_base0* p_Container_base0_0)
	{
		*pStruct29_0 = pDouble_0;
		<Module>.a(pStruct29_0, (void*)p_Container_base0_0);
		return pStruct29_0;
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00006F9C File Offset: 0x0000639C
	internal unsafe static double* a(Struct10* pStruct10_0)
	{
		return <Module>.d(*pStruct10_0);
	}

	// Token: 0x06000169 RID: 361 RVA: 0x0000E2E0 File Offset: 0x0000D6E0
	internal unsafe static Struct10* b(Struct10* pStruct10_0, long long_0)
	{
		<Module>.b(pStruct10_0, long_0);
		return pStruct10_0;
	}

	// Token: 0x0600016A RID: 362 RVA: 0x0000D504 File Offset: 0x0000C904
	internal unsafe static Struct10* a(Struct10* pStruct10_0, long long_0)
	{
		<Module>.a(pStruct10_0, long_0);
		return pStruct10_0;
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00006FB4 File Offset: 0x000063B4
	internal unsafe static allocator<double>* a(allocator<double>* pAllocator<double>_0, allocator<double>* pAllocator<double>_1)
	{
		return pAllocator<double>_0;
	}

	// Token: 0x0600016C RID: 364 RVA: 0x00076CBC File Offset: 0x0006F8BC
	internal unsafe static void b(Struct18* pStruct18_0)
	{
		Struct30* pStruct30_ = <Module>.a(pStruct18_0);
		Struct15** ptr = pStruct18_0 + 8L;
		Struct15** ptr2 = pStruct18_0 + 16L;
		<Module>.a(pStruct18_0);
		if (*pStruct18_0 != 0L)
		{
			<Module>.a(*pStruct18_0, *ptr, pStruct30_);
			<Module>.a(pStruct30_, *pStruct18_0, (*ptr2 - *pStruct18_0) / 24L);
			*pStruct18_0 = 0L;
			*ptr = 0L;
			*ptr2 = 0L;
		}
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00006FC4 File Offset: 0x000063C4
	internal unsafe static tuple<int>* a(Struct16* pStruct16_0)
	{
		return pStruct16_0;
	}

	// Token: 0x0600016E RID: 366 RVA: 0x00008060 File Offset: 0x00007460
	internal unsafe static Struct25* c(Struct15* pStruct15_0)
	{
		return <Module>.a(pStruct15_0);
	}

	// Token: 0x0600016F RID: 367 RVA: 0x00008078 File Offset: 0x00007478
	internal unsafe static Struct25* b(Struct15* pStruct15_0)
	{
		return <Module>.a(pStruct15_0);
	}

	// Token: 0x06000170 RID: 368 RVA: 0x00076D3C File Offset: 0x0006F93C
	internal unsafe static void a(Struct15* pStruct15_0)
	{
		Struct25* pStruct25_ = <Module>.b(pStruct15_0);
		Struct20** ptr = pStruct15_0 + 8L;
		Struct20** ptr2 = pStruct15_0 + 16L;
		<Module>.a(pStruct15_0);
		if (*pStruct15_0 != 0L)
		{
			<Module>.a(*pStruct15_0, *ptr, pStruct25_);
			<Module>.a(pStruct25_, *pStruct15_0, (*ptr2 - *pStruct15_0) / 24L);
			*pStruct15_0 = 0L;
			*ptr = 0L;
			*ptr2 = 0L;
		}
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00008090 File Offset: 0x00007490
	internal unsafe static Struct21* b(Struct14* pStruct14_0)
	{
		return <Module>.a(pStruct14_0);
	}

	// Token: 0x06000172 RID: 370 RVA: 0x00076DBC File Offset: 0x0006F9BC
	internal unsafe static void a(Struct14* pStruct14_0)
	{
		Struct21* pStruct21_ = <Module>.b(pStruct14_0);
		complex<double>** ptr = pStruct14_0 + 8L;
		complex<double>** ptr2 = pStruct14_0 + 16L;
		<Module>.a(pStruct14_0);
		if (*pStruct14_0 != 0L)
		{
			<Module>.a(*pStruct14_0, *ptr, pStruct21_);
			<Module>.a(pStruct21_, *pStruct14_0, *ptr2 - *pStruct14_0 >> 4);
			*pStruct14_0 = 0L;
			*ptr = 0L;
			*ptr2 = 0L;
		}
	}

	// Token: 0x06000173 RID: 371 RVA: 0x00076E34 File Offset: 0x0006FA34
	internal unsafe static void a(Struct0* pStruct0_0, ulong ulong_0)
	{
		allocator<double>* pAllocator<double>_ = <Module>.c(pStruct0_0);
		double** ptr = pStruct0_0 + 8L;
		double** ptr2 = pStruct0_0 + 16L;
		if (ulong_0 > <Module>.e(pStruct0_0))
		{
			<Module>.by();
		}
		ulong ulong_ = <Module>.a(pStruct0_0, ulong_0);
		if (*pStruct0_0 != 0L)
		{
			<Module>.a(*pStruct0_0, *ptr, pAllocator<double>_);
			<Module>.a(pAllocator<double>_, *pStruct0_0, *ptr2 - *pStruct0_0 >> 3);
			*pStruct0_0 = 0L;
			*ptr = 0L;
			*ptr2 = 0L;
		}
		<Module>.a(pStruct0_0, ulong_);
	}

	// Token: 0x06000174 RID: 372 RVA: 0x0000D574 File Offset: 0x0000C974
	internal unsafe static Struct0* a(Struct0* pStruct0_0, Struct0* pStruct0_1)
	{
		Struct0* result;
		if (pStruct0_0 == <Module>.a(pStruct0_1))
		{
			result = pStruct0_0;
		}
		else
		{
			allocator<double>* pAllocator<double>_ = <Module>.c(pStruct0_0);
			allocator<double>* pAllocator<double>_2 = <Module>.c(pStruct0_1);
			<Module>.d(pStruct0_0);
			<Module>.a(pAllocator<double>_, pAllocator<double>_2);
			<Module>.a(pStruct0_0, pStruct0_1);
			result = pStruct0_0;
		}
		return result;
	}

	// Token: 0x06000175 RID: 373 RVA: 0x0000D5B8 File Offset: 0x0000C9B8
	internal unsafe static void a(Struct1* pStruct1_0, Struct1* pStruct1_1)
	{
		if (pStruct1_0 != <Module>.d(pStruct1_1))
		{
			<Module>.a(<Module>.b(pStruct1_0), <Module>.b(pStruct1_1));
			<Module>.a(pStruct1_0, pStruct1_1);
		}
	}

	// Token: 0x06000176 RID: 374 RVA: 0x00006FD4 File Offset: 0x000063D4
	internal unsafe static void c(Struct23._Bxty* p_Bxty_0)
	{
	}

	// Token: 0x06000177 RID: 375 RVA: 0x000080A8 File Offset: 0x000074A8
	internal unsafe static sbyte* b(Struct23* pStruct23_0)
	{
		sbyte* result = pStruct23_0;
		if (<Module>.a(pStruct23_0) != null)
		{
			result = <Module>.a(*pStruct23_0);
		}
		return result;
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00006FE4 File Offset: 0x000063E4
	internal unsafe static allocator<char>* a(allocator<char>* pAllocator<char>_0, allocator<char>* pAllocator<char>_1)
	{
		return pAllocator<char>_0;
	}

	// Token: 0x06000179 RID: 377 RVA: 0x000080CC File Offset: 0x000074CC
	internal unsafe static allocator<char>* b(Struct13* pStruct13_0)
	{
		return <Module>.a(pStruct13_0);
	}

	// Token: 0x0600017A RID: 378 RVA: 0x000080E4 File Offset: 0x000074E4
	internal unsafe static allocator<char>* b(Struct13* pStruct13_0)
	{
		return <Module>.a(pStruct13_0);
	}

	// Token: 0x0600017B RID: 379 RVA: 0x00076EC4 File Offset: 0x0006FAC4
	internal unsafe static void a(Struct13* pStruct13_0)
	{
		<Module>.a(pStruct13_0);
		if (<Module>.a(pStruct13_0) != null)
		{
			allocator<char>* pAllocator<char>_ = <Module>.b(pStruct13_0);
			<Module>.a(pAllocator<char>_, *pStruct13_0, *(pStruct13_0 + 24L));
			<Module>.b(pStruct13_0);
		}
		*(pStruct13_0 + 16L) = 0L;
		*(pStruct13_0 + 24L) = 15L;
		sbyte b = 0;
		<Module>.a(pStruct13_0 + 0L, ref b);
	}

	// Token: 0x0600017C RID: 380 RVA: 0x00076F40 File Offset: 0x0006FB40
	internal unsafe static void a(Struct13* pStruct13_0, Struct13* pStruct13_1)
	{
		byte* pVoid_ = <Module>.a(pStruct13_0);
		byte* pVoid_2 = <Module>.a(pStruct13_1);
		<Module>.a(pVoid_, pVoid_2, 32UL);
		*(pStruct13_1 + 16L) = 0L;
		*(pStruct13_1 + 24L) = 15L;
		<Module>.b(pStruct13_1);
		sbyte b = 0;
		<Module>.a(pStruct13_1 + 0L, ref b);
	}

	// Token: 0x0600017D RID: 381 RVA: 0x0000F6F8 File Offset: 0x0000EAF8
	internal unsafe static Struct13* a(Struct13* pStruct13_0, Struct13* pStruct13_1, ulong ulong_0, ulong ulong_1, allocator<char>* pAllocator<char>_0)
	{
		_One_then_variadic_args_t one_then_variadic_args_t_;
		<Module>.a(pStruct13_0, one_then_variadic_args_t_, pAllocator<char>_0);
		try
		{
			<Module>.a(pStruct13_1, ulong_0);
			<Module>.b(pStruct13_0, <Module>.b(pStruct13_1) + ulong_0, <Module>.a(pStruct13_1, ulong_0, ulong_1));
		}
		catch
		{
			<Module>.a(ldftn(b), pStruct13_0);
			throw;
		}
		return pStruct13_0;
	}

	// Token: 0x0600017E RID: 382 RVA: 0x00006FF4 File Offset: 0x000063F4
	internal unsafe static sbyte* a(sbyte* pSbyte_0, sbyte* pSbyte_1, ulong ulong_0)
	{
		<Module>.a(pSbyte_0, pSbyte_1, ulong_0);
		return pSbyte_0;
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00007010 File Offset: 0x00006410
	internal unsafe static ulong a(sbyte* pSbyte_0)
	{
		return <Module>.a(pSbyte_0);
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00006BFC File Offset: 0x00005FFC
	internal unsafe static allocator<char>* a(allocator<char>* pAllocator<char>_0)
	{
		return pAllocator<char>_0;
	}

	// Token: 0x06000181 RID: 385 RVA: 0x0000D698 File Offset: 0x0000CA98
	internal unsafe static Struct22* a(Struct22* pStruct22_0, _One_then_variadic_args_t _One_then_variadic_args_t_0, allocator<char>* pAllocator<char>_0)
	{
		<Module>.b(pAllocator<char>_0);
		<Module>.a(pStruct22_0);
		return pStruct22_0;
	}

	// Token: 0x06000182 RID: 386 RVA: 0x0000D6B4 File Offset: 0x0000CAB4
	internal unsafe static double* a(double* pDouble_0, ulong ulong_0, double* pDouble_1, allocator<double>* pAllocator<double>_0)
	{
		double* pDouble_2 = <Module>.a(<Module>.b(ref pDouble_0));
		<Module>.a(pDouble_2, ulong_0, <Module>.c(pDouble_1));
		pDouble_1 += ulong_0 * 8UL / 8UL;
		return pDouble_1;
	}

	// Token: 0x06000183 RID: 387 RVA: 0x00006E84 File Offset: 0x00006284
	internal unsafe static double* a(double** ppDouble_0)
	{
		return *ppDouble_0;
	}

	// Token: 0x06000184 RID: 388 RVA: 0x00076FB4 File Offset: 0x0006FBB4
	internal unsafe static double* a(double* pDouble_0, ulong ulong_0, double* pDouble_1)
	{
		double* ptr = <Module>.c(ref pDouble_0);
		sbyte* pSbyte_ = ptr;
		ulong ulong_ = ulong_0 * 8L;
		return <Module>.a(pSbyte_, *<Module>.b(ref pDouble_1), ulong_, ulong_0);
	}

	// Token: 0x06000185 RID: 389 RVA: 0x0000812C File Offset: 0x0000752C
	internal unsafe static double* a(double* pDouble_0, ulong ulong_0, double* pDouble_1)
	{
		return <Module>.a(pDouble_0, ulong_0, pDouble_1);
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00006D24 File Offset: 0x00006124
	internal unsafe static a3** a(a3** ppA3_0)
	{
		return ppA3_0;
	}

	// Token: 0x06000187 RID: 391 RVA: 0x0000D718 File Offset: 0x0000CB18
	internal unsafe static a3* a(a3* pA3_0, a3* pA3_1, a3* pA3_2, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		a3* ptr = <Module>.a(<Module>.b(ref pA3_0));
		a3* ptr2 = <Module>.a(<Module>.b(ref pA3_1));
		<Module>.a(<Module>.a(ref ptr), <Module>.a(ref ptr2), <Module>.a(pA3_2));
		pA3_2 += (ptr2 - ptr >> 4) * 16 / (IntPtr)sizeof(a3);
		return pA3_2;
	}

	// Token: 0x06000188 RID: 392 RVA: 0x00007028 File Offset: 0x00006428
	internal unsafe static a3* a(a3** ppA3_0)
	{
		return *ppA3_0;
	}

	// Token: 0x06000189 RID: 393 RVA: 0x00007028 File Offset: 0x00006428
	internal unsafe static a3* a(a3** ppA3_0)
	{
		return *ppA3_0;
	}

	// Token: 0x0600018A RID: 394 RVA: 0x00006D34 File Offset: 0x00006134
	internal unsafe static double** a(double** ppDouble_0)
	{
		return ppDouble_0;
	}

	// Token: 0x0600018B RID: 395 RVA: 0x0000D794 File Offset: 0x0000CB94
	internal unsafe static double* a(double* pDouble_0, double* pDouble_1, double* pDouble_2, allocator<double>* pAllocator<double>_0)
	{
		double* ptr = <Module>.a(<Module>.b(ref pDouble_0));
		double* ptr2 = <Module>.a(<Module>.b(ref pDouble_1));
		<Module>.a(<Module>.c(ref ptr), <Module>.c(ref ptr2), <Module>.c(pDouble_2));
		pDouble_2 += (ptr2 - ptr >> 3) * 8 / 8;
		return pDouble_2;
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00076FEC File Offset: 0x0006FBEC
	internal unsafe static Struct16* a(Struct16* pStruct16_0, _Exact_args_t _Exact_args_t_0, Struct0* pStruct0_0, int* pInt_0)
	{
		_Exact_args_t exact_args_t_;
		<Module>.a(pStruct16_0, exact_args_t_, <Module>.b(pInt_0));
		<Module>.a(pStruct16_0 + 8L, <Module>.c(pStruct0_0));
		return pStruct16_0;
	}

	// Token: 0x0600018D RID: 397 RVA: 0x00077020 File Offset: 0x0006FC20
	internal unsafe static double* a(double* pDouble_0, double* pDouble_1, less<void> less<void>_0)
	{
		double* result;
		if (<Module>.ba() == null)
		{
			double* pDouble_2 = <Module>.c(ref pDouble_0);
			double* ptr = <Module>.a(pDouble_2, <Module>.c(ref pDouble_1));
			result = ptr;
		}
		else
		{
			double* ptr2 = pDouble_0;
			if (pDouble_0 != pDouble_1)
			{
				for (;;)
				{
					pDouble_0 += 8L / 8L;
					if (pDouble_0 == pDouble_1)
					{
						break;
					}
					if (<Module>.a(ref less<void>_0, ptr2, pDouble_0) != null)
					{
						ptr2 = pDouble_0;
					}
				}
			}
			result = ptr2;
		}
		return result;
	}

	// Token: 0x0600018E RID: 398 RVA: 0x0000D810 File Offset: 0x0000CC10
	internal unsafe static void a(Struct10* pStruct10_0, double** ppDouble_0)
	{
		<Module>.a(pStruct10_0, *<Module>.a(ppDouble_0));
	}

	// Token: 0x0600018F RID: 399 RVA: 0x0000703C File Offset: 0x0000643C
	internal unsafe static int* a(int* pInt_0)
	{
		return pInt_0;
	}

	// Token: 0x06000190 RID: 400 RVA: 0x0000704C File Offset: 0x0000644C
	internal unsafe static tuple<>* a(tuple<>* pTuple<>_0)
	{
		return pTuple<>_0;
	}

	// Token: 0x06000191 RID: 401 RVA: 0x00011D8C File Offset: 0x0001118C
	internal unsafe static void a(Struct15* pStruct15_0, Struct15* pStruct15_1, Struct30* pStruct30_0)
	{
		while (pStruct15_0 != pStruct15_1)
		{
			<Module>.b(pStruct30_0, <Module>.a(pStruct15_0));
			pStruct15_0 += 24L / (long)sizeof(Struct15);
		}
	}

	// Token: 0x06000192 RID: 402 RVA: 0x0007707C File Offset: 0x0006FC7C
	internal unsafe static void a(Struct18* pStruct18_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		if (ulong_0 > <Module>.c(pStruct18_0))
		{
			<Module>.bf();
		}
		Struct30* ptr = <Module>.a(pStruct18_0);
		Struct15** ptr2 = pStruct18_0 + 8L;
		ulong num = (*ptr2 - *pStruct18_0) / 24L;
		ulong num2 = <Module>.a(pStruct18_0, ulong_0);
		Struct15* ptr3 = <Module>.a(ptr, ref num2);
		Struct15* ptr4 = ptr3 + num * 24L;
		Struct18._Reallocation_guard reallocation_guard = ptr;
		*(ref reallocation_guard + 8) = ptr3;
		*(ref reallocation_guard + 16) = (long)num2;
		*(ref reallocation_guard + 24) = ptr4;
		*(ref reallocation_guard + 32) = ptr4;
		try
		{
			Struct15** ptr5 = ref reallocation_guard + 32;
			*ptr5 = <Module>.a(ptr4, ulong_0 - num, ptr);
			<Module>.a(*pStruct18_0, *ptr2, ptr3, ptr);
			*(ref reallocation_guard + 8) = 0L;
			<Module>.a(pStruct18_0, ptr3, ulong_0, num2);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&reallocation_guard));
			throw;
		}
		<Module>.a(ref reallocation_guard);
	}

	// Token: 0x06000193 RID: 403 RVA: 0x00011FF0 File Offset: 0x000113F0
	internal unsafe static Struct15* a(Struct15* pStruct15_0, ulong ulong_0, Struct30* pStruct30_0)
	{
		Struct36 @struct;
		<Module>.a(ref @struct, pStruct15_0, pStruct30_0);
		Struct15* result;
		try
		{
			while (0UL < ulong_0)
			{
				<Module>.c(ref @struct);
				ulong_0 -= 1UL;
			}
			result = <Module>.b(ref @struct);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&@struct));
			throw;
		}
		<Module>.a(ref @struct);
		return result;
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00011110 File Offset: 0x00010510
	internal unsafe static void a(Struct20* pStruct20_0, Struct20* pStruct20_1, Struct25* pStruct25_0)
	{
		while (pStruct20_0 != pStruct20_1)
		{
			<Module>.b(pStruct25_0, <Module>.a(pStruct20_0));
			pStruct20_0 += 24L / (long)sizeof(Struct20);
		}
	}

	// Token: 0x06000195 RID: 405 RVA: 0x00077168 File Offset: 0x0006FD68
	internal unsafe static void a(Struct15* pStruct15_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		if (ulong_0 > <Module>.b(pStruct15_0))
		{
			<Module>.be();
		}
		Struct25* ptr = <Module>.b(pStruct15_0);
		Struct20** ptr2 = pStruct15_0 + 8L;
		ulong num = (*ptr2 - *pStruct15_0) / 24L;
		ulong num2 = <Module>.a(pStruct15_0, ulong_0);
		Struct20* ptr3 = <Module>.a(ptr, ref num2);
		Struct20* ptr4 = ptr3 + num * 24L;
		Struct15._Reallocation_guard reallocation_guard = ptr;
		*(ref reallocation_guard + 8) = ptr3;
		*(ref reallocation_guard + 16) = (long)num2;
		*(ref reallocation_guard + 24) = ptr4;
		*(ref reallocation_guard + 32) = ptr4;
		try
		{
			Struct20** ptr5 = ref reallocation_guard + 32;
			*ptr5 = <Module>.a(ptr4, ulong_0 - num, ptr);
			<Module>.a(*pStruct15_0, *ptr2, ptr3, ptr);
			*(ref reallocation_guard + 8) = 0L;
			<Module>.a(pStruct15_0, ptr3, ulong_0, num2);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&reallocation_guard));
			throw;
		}
		<Module>.a(ref reallocation_guard);
	}

	// Token: 0x06000196 RID: 406 RVA: 0x00011438 File Offset: 0x00010838
	internal unsafe static Struct20* a(Struct20* pStruct20_0, ulong ulong_0, Struct25* pStruct25_0)
	{
		Struct37 @struct;
		<Module>.a(ref @struct, pStruct20_0, pStruct25_0);
		Struct20* result;
		try
		{
			while (0UL < ulong_0)
			{
				<Module>.c(ref @struct);
				ulong_0 -= 1UL;
			}
			result = <Module>.b(ref @struct);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&@struct));
			throw;
		}
		<Module>.a(ref @struct);
		return result;
	}

	// Token: 0x06000197 RID: 407 RVA: 0x0000705C File Offset: 0x0000645C
	internal unsafe static Struct20** b(Struct20** ppStruct20_0)
	{
		return ppStruct20_0;
	}

	// Token: 0x06000198 RID: 408 RVA: 0x00011C00 File Offset: 0x00011000
	internal unsafe static Struct20* a(Struct20* pStruct20_0, ulong ulong_0, Struct20* pStruct20_1, Struct25* pStruct25_0)
	{
		Struct20* ptr = <Module>.a(<Module>.b(ref pStruct20_0));
		Struct37 @struct;
		<Module>.a(ref @struct, pStruct20_1, pStruct25_0);
		Struct20* result;
		try
		{
			while (ulong_0 != 0UL)
			{
				<Module>.a(ref @struct, ptr);
				ptr += 24L / (long)sizeof(Struct20);
				ulong_0 -= 1UL;
			}
			result = <Module>.b(ref @struct);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&@struct));
			throw;
		}
		<Module>.a(ref @struct);
		return result;
	}

	// Token: 0x06000199 RID: 409 RVA: 0x0000706C File Offset: 0x0000646C
	internal unsafe static Struct20* a(Struct20** ppStruct20_0)
	{
		return *ppStruct20_0;
	}

	// Token: 0x0600019A RID: 410 RVA: 0x00077254 File Offset: 0x0006FE54
	internal unsafe static Struct20* a(Struct20* pStruct20_0, ulong ulong_0, Struct20* pStruct20_1)
	{
		while (ulong_0 != 0UL)
		{
			<Module>.b(pStruct20_1, pStruct20_0);
			pStruct20_1 += 24L / (long)sizeof(Struct20);
			pStruct20_0 += 24L / (long)sizeof(Struct20);
			ulong_0 -= 1UL;
		}
		return pStruct20_1;
	}

	// Token: 0x0600019B RID: 411 RVA: 0x0000F758 File Offset: 0x0000EB58
	internal unsafe static void a(Struct1* pStruct1_0, Struct1* pStruct1_1, Struct31* pStruct31_0)
	{
		while (pStruct1_0 != pStruct1_1)
		{
			<Module>.b(pStruct31_0, <Module>.a(pStruct1_0));
			pStruct1_0 += 24L / (long)sizeof(Struct1);
		}
	}

	// Token: 0x0600019C RID: 412 RVA: 0x0007729C File Offset: 0x0006FE9C
	internal unsafe static void a(Struct20* pStruct20_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		if (ulong_0 > <Module>.b(pStruct20_0))
		{
			<Module>.bd();
		}
		Struct31* ptr = <Module>.d(pStruct20_0);
		Struct1** ptr2 = pStruct20_0 + 8L;
		ulong num = (*ptr2 - *pStruct20_0) / 24L;
		ulong num2 = <Module>.a(pStruct20_0, ulong_0);
		Struct1* ptr3 = <Module>.a(ptr, ref num2);
		Struct1* ptr4 = ptr3 + num * 24L;
		Struct20._Reallocation_guard reallocation_guard = ptr;
		*(ref reallocation_guard + 8) = ptr3;
		*(ref reallocation_guard + 16) = (long)num2;
		*(ref reallocation_guard + 24) = ptr4;
		*(ref reallocation_guard + 32) = ptr4;
		try
		{
			Struct1** ptr5 = ref reallocation_guard + 32;
			*ptr5 = <Module>.a(ptr4, ulong_0 - num, ptr);
			<Module>.a(*pStruct20_0, *ptr2, ptr3, ptr);
			*(ref reallocation_guard + 8) = 0L;
			<Module>.a(pStruct20_0, ptr3, ulong_0, num2);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&reallocation_guard));
			throw;
		}
		<Module>.a(ref reallocation_guard);
	}

	// Token: 0x0600019D RID: 413 RVA: 0x0000FE3C File Offset: 0x0000F23C
	internal unsafe static Struct1* a(Struct1* pStruct1_0, ulong ulong_0, Struct31* pStruct31_0)
	{
		Struct38 @struct;
		<Module>.a(ref @struct, pStruct1_0, pStruct31_0);
		Struct1* result;
		try
		{
			while (0UL < ulong_0)
			{
				<Module>.c(ref @struct);
				ulong_0 -= 1UL;
			}
			result = <Module>.b(ref @struct);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&@struct));
			throw;
		}
		<Module>.a(ref @struct);
		return result;
	}

	// Token: 0x0600019E RID: 414 RVA: 0x00007080 File Offset: 0x00006480
	internal unsafe static Struct21* b(Struct21* pStruct21_0)
	{
		return pStruct21_0;
	}

	// Token: 0x0600019F RID: 415 RVA: 0x0000E2F8 File Offset: 0x0000D6F8
	internal unsafe static complex<double>* a(complex<double>* pComplex<double>_0, ulong ulong_0, Struct21* pStruct21_0)
	{
		Struct39 @struct;
		<Module>.a(ref @struct, pComplex<double>_0, pStruct21_0);
		complex<double>* result;
		try
		{
			while (0UL < ulong_0)
			{
				<Module>.c(ref @struct);
				ulong_0 -= 1UL;
			}
			result = <Module>.b(ref @struct);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&@struct));
			throw;
		}
		<Module>.a(ref @struct);
		return result;
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x00077388 File Offset: 0x0006FF88
	internal unsafe static void a(Struct0* pStruct0_0, ulong ulong_0, double* pDouble_0)
	{
		if (ulong_0 > <Module>.e(pStruct0_0))
		{
			<Module>.by();
		}
		allocator<double>* ptr = <Module>.c(pStruct0_0);
		double** ptr2 = pStruct0_0 + 8L;
		ulong num = *ptr2 - *pStruct0_0 >> 3;
		ulong num2 = <Module>.a(pStruct0_0, ulong_0);
		double* ptr3 = <Module>.a(ptr, ref num2);
		double* ptr4 = ptr3 + num * 8L;
		Struct0._Reallocation_guard reallocation_guard = ptr;
		*(ref reallocation_guard + 8) = ptr3;
		*(ref reallocation_guard + 16) = (long)num2;
		*(ref reallocation_guard + 24) = ptr4;
		*(ref reallocation_guard + 32) = ptr4;
		try
		{
			double** ptr5 = ref reallocation_guard + 32;
			*ptr5 = <Module>.a(ptr4, ulong_0 - num, pDouble_0, ptr);
			<Module>.a(*pStruct0_0, *ptr2, ptr3, ptr);
			*(ref reallocation_guard + 8) = 0L;
			<Module>.a(pStruct0_0, ptr3, ulong_0, num2);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&reallocation_guard));
			throw;
		}
		<Module>.a(ref reallocation_guard);
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0007746C File Offset: 0x0007006C
	internal unsafe static void a(Struct0* pStruct0_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		if (ulong_0 > <Module>.e(pStruct0_0))
		{
			<Module>.by();
		}
		allocator<double>* ptr = <Module>.c(pStruct0_0);
		double** ptr2 = pStruct0_0 + 8L;
		ulong num = *ptr2 - *pStruct0_0 >> 3;
		ulong num2 = <Module>.a(pStruct0_0, ulong_0);
		double* ptr3 = <Module>.a(ptr, ref num2);
		double* ptr4 = ptr3 + num * 8L;
		Struct0._Reallocation_guard reallocation_guard = ptr;
		*(ref reallocation_guard + 8) = ptr3;
		*(ref reallocation_guard + 16) = (long)num2;
		*(ref reallocation_guard + 24) = ptr4;
		*(ref reallocation_guard + 32) = ptr4;
		try
		{
			double** ptr5 = ref reallocation_guard + 32;
			*ptr5 = <Module>.a(ptr4, ulong_0 - num, ptr);
			<Module>.a(*pStruct0_0, *ptr2, ptr3, ptr);
			*(ref reallocation_guard + 8) = 0L;
			<Module>.a(pStruct0_0, ptr3, ulong_0, num2);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&reallocation_guard));
			throw;
		}
		<Module>.a(ref reallocation_guard);
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x00077550 File Offset: 0x00070150
	internal unsafe static void a(Struct8* pStruct8_0, double* pDouble_0)
	{
		<Module>.a(*(pStruct8_0 + 16L), <Module>.c(*(pStruct8_0 + 8L)), <Module>.a(pDouble_0));
		*(pStruct8_0 + 8L) = *(pStruct8_0 + 8L) + 8L;
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(double** ppDouble_0, double** ppDouble_1)
	{
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x00006E98 File Offset: 0x00006298
	internal unsafe static allocator<double>* a(allocator<double>* pAllocator<double>_0)
	{
		return pAllocator<double>_0;
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x00007090 File Offset: 0x00006490
	internal unsafe static double** a(double** ppDouble_0)
	{
		return ppDouble_0;
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x000775A8 File Offset: 0x000701A8
	internal unsafe static void a(Struct1* pStruct1_0, ulong ulong_0, a3* pA3_0)
	{
		if (ulong_0 > <Module>.e(pStruct1_0))
		{
			<Module>.bx();
		}
		allocator<_MKL_Complex16>* ptr = <Module>.b(pStruct1_0);
		a3** ptr2 = pStruct1_0 + 8L;
		ulong num = *ptr2 - *pStruct1_0 >> 4;
		ulong num2 = <Module>.a(pStruct1_0, ulong_0);
		a3* ptr3 = <Module>.a(ptr, ref num2);
		a3* ptr4 = ptr3 + num * 16L;
		Struct1._Reallocation_guard reallocation_guard = ptr;
		*(ref reallocation_guard + 8) = ptr3;
		*(ref reallocation_guard + 16) = (long)num2;
		*(ref reallocation_guard + 24) = ptr4;
		*(ref reallocation_guard + 32) = ptr4;
		try
		{
			a3** ptr5 = ref reallocation_guard + 32;
			*ptr5 = <Module>.a(ptr4, ulong_0 - num, pA3_0, ptr);
			<Module>.a(*pStruct1_0, *ptr2, ptr3, ptr);
			*(ref reallocation_guard + 8) = 0L;
			<Module>.a(pStruct1_0, ptr3, ulong_0, num2);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&reallocation_guard));
			throw;
		}
		<Module>.a(ref reallocation_guard);
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x0007768C File Offset: 0x0007028C
	internal unsafe static a3* a(a3* pA3_0, ulong ulong_0, a3* pA3_1, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		Struct9 @struct;
		<Module>.a(ref @struct, pA3_0, pAllocator<_MKL_Complex16>_0);
		a3* result;
		try
		{
			while (0UL < ulong_0)
			{
				<Module>.a(ref @struct, pA3_1);
				ulong_0 -= 1UL;
			}
			result = <Module>.b(ref @struct);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&@struct));
			throw;
		}
		<Module>.a(ref @struct);
		return result;
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x000776FC File Offset: 0x000702FC
	internal unsafe static void a(Struct1* pStruct1_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		if (ulong_0 > <Module>.e(pStruct1_0))
		{
			<Module>.bx();
		}
		allocator<_MKL_Complex16>* ptr = <Module>.b(pStruct1_0);
		a3** ptr2 = pStruct1_0 + 8L;
		ulong num = *ptr2 - *pStruct1_0 >> 4;
		ulong num2 = <Module>.a(pStruct1_0, ulong_0);
		a3* ptr3 = <Module>.a(ptr, ref num2);
		a3* ptr4 = ptr3 + num * 16L;
		Struct1._Reallocation_guard reallocation_guard = ptr;
		*(ref reallocation_guard + 8) = ptr3;
		*(ref reallocation_guard + 16) = (long)num2;
		*(ref reallocation_guard + 24) = ptr4;
		*(ref reallocation_guard + 32) = ptr4;
		try
		{
			a3** ptr5 = ref reallocation_guard + 32;
			*ptr5 = <Module>.a(ptr4, ulong_0 - num, ptr);
			<Module>.a(*pStruct1_0, *ptr2, ptr3, ptr);
			*(ref reallocation_guard + 8) = 0L;
			<Module>.a(pStruct1_0, ptr3, ulong_0, num2);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&reallocation_guard));
			throw;
		}
		<Module>.a(ref reallocation_guard);
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x000070A0 File Offset: 0x000064A0
	internal unsafe static a3** b(a3** ppA3_0)
	{
		return ppA3_0;
	}

	// Token: 0x060001AA RID: 426 RVA: 0x0000D898 File Offset: 0x0000CC98
	internal unsafe static a3* a(a3* pA3_0, ulong ulong_0, a3* pA3_1, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		a3* pA3_2 = <Module>.a(<Module>.b(ref pA3_0));
		<Module>.a(pA3_2, ulong_0, <Module>.a(pA3_1));
		pA3_1 += ulong_0 * 16UL / (ulong)sizeof(a3);
		return pA3_1;
	}

	// Token: 0x060001AB RID: 427 RVA: 0x000070B0 File Offset: 0x000064B0
	internal unsafe static a3* a(a3** ppA3_0)
	{
		return *ppA3_0;
	}

	// Token: 0x060001AC RID: 428 RVA: 0x000777E0 File Offset: 0x000703E0
	internal unsafe static a3* a(a3* pA3_0, ulong ulong_0, a3* pA3_1)
	{
		a3* ptr = <Module>.c(ref pA3_0);
		sbyte* pSbyte_ = ptr;
		ulong ulong_ = ulong_0 * 16L;
		return <Module>.a(pSbyte_, *<Module>.b(ref pA3_1), ulong_, ulong_0);
	}

	// Token: 0x060001AD RID: 429 RVA: 0x000070B0 File Offset: 0x000064B0
	internal unsafe static a3* c(a3** ppA3_0)
	{
		return *ppA3_0;
	}

	// Token: 0x060001AE RID: 430 RVA: 0x0000821C File Offset: 0x0000761C
	internal unsafe static a3* a(a3* pA3_0, ulong ulong_0, a3* pA3_1)
	{
		return <Module>.a(pA3_0, ulong_0, pA3_1);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x00006EF0 File Offset: 0x000062F0
	internal unsafe static allocator<_MKL_Complex16>* a(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		return pAllocator<_MKL_Complex16>_0;
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x000070A0 File Offset: 0x000064A0
	internal unsafe static a3** a(a3** ppA3_0)
	{
		return ppA3_0;
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x000070C4 File Offset: 0x000064C4
	internal unsafe static a3** b(a3** ppA3_0)
	{
		return ppA3_0;
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0000D8FC File Offset: 0x0000CCFC
	internal unsafe static a3* a(a3* pA3_0, a3* pA3_1, a3* pA3_2, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		a3* ptr = <Module>.a(<Module>.b(ref pA3_0));
		a3* ptr2 = <Module>.a(<Module>.b(ref pA3_1));
		<Module>.a(<Module>.c(ref ptr), <Module>.c(ref ptr2), <Module>.a(pA3_2));
		pA3_2 += (ptr2 - ptr >> 4) * 16 / (IntPtr)sizeof(a3);
		return pA3_2;
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x000070D4 File Offset: 0x000064D4
	internal unsafe static ulong a(sbyte* pSbyte_0, ulong ulong_0, sbyte* pSbyte_1, ulong ulong_1)
	{
		return <Module>.a(pSbyte_0, ulong_0, pSbyte_1, ulong_1);
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x000070EC File Offset: 0x000064EC
	internal unsafe static sbyte* a(sbyte* pSbyte_0, sbyte* pSbyte_1, sbyte* pSbyte_2, ulong ulong_0)
	{
		return <Module>.a(pSbyte_0, pSbyte_1, pSbyte_2, ulong_0);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x00007104 File Offset: 0x00006504
	internal unsafe static allocator<char>* a(allocator<char>* pAllocator<char>_0)
	{
		return pAllocator<char>_0;
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x00077818 File Offset: 0x00070418
	internal unsafe static sbyte* b(allocator<char>* pAllocator<char>_0, ulong* pUlong_0)
	{
		*pUlong_0 += 1L;
		sbyte* result = <Module>.a(pAllocator<char>_0, pUlong_0);
		*pUlong_0 -= 1L;
		return result;
	}

	// Token: 0x060001B7 RID: 439 RVA: 0x00008258 File Offset: 0x00007658
	internal unsafe static void a(sbyte** ppSbyte_0, sbyte** ppSbyte_1)
	{
		*<Module>.a(8UL, <Module>.b(ppSbyte_0)) = *<Module>.a(ppSbyte_1);
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x00007114 File Offset: 0x00006514
	internal unsafe static sbyte* a(sbyte* pSbyte_0)
	{
		return pSbyte_0;
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x00007124 File Offset: 0x00006524
	internal unsafe static void a(complex<double>* pComplex<double>_0, complex<double>* pComplex<double>_1, Struct21* pStruct21_0)
	{
	}

	// Token: 0x060001BA RID: 442 RVA: 0x00007134 File Offset: 0x00006534
	internal unsafe static Struct0* a(Struct0* pStruct0_0)
	{
		return pStruct0_0;
	}

	// Token: 0x060001BB RID: 443 RVA: 0x00007144 File Offset: 0x00006544
	internal unsafe static void a(allocator<double>* pAllocator<double>_0, allocator<double>* pAllocator<double>_1)
	{
		<Module>.b(pAllocator<double>_1);
	}

	// Token: 0x060001BC RID: 444 RVA: 0x00006E44 File Offset: 0x00006244
	internal unsafe static Struct1* d(Struct1* pStruct1_0)
	{
		return pStruct1_0;
	}

	// Token: 0x060001BD RID: 445 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_1)
	{
	}

	// Token: 0x060001BE RID: 446 RVA: 0x00007158 File Offset: 0x00006558
	internal unsafe static Struct23* a(Struct23* pStruct23_0)
	{
		return pStruct23_0;
	}

	// Token: 0x060001BF RID: 447 RVA: 0x00007168 File Offset: 0x00006568
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool a(Struct28* pStruct28_0, sbyte sbyte_0)
	{
		return *(pStruct28_0 + (ulong)sbyte_0);
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x00077858 File Offset: 0x00070458
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool a(Struct28* pStruct28_0, sbyte* pSbyte_0, sbyte* pSbyte_1)
	{
		while (pSbyte_0 != pSbyte_1)
		{
			*(pStruct28_0 + (ulong)((byte)(*(sbyte*)pSbyte_0))) = 1;
			pSbyte_0 += 1L / (long)sizeof(sbyte);
		}
		return 1;
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x000071A8 File Offset: 0x000065A8
	internal unsafe static tuple<>* a(tuple<int>* pTuple<int>_0)
	{
		return pTuple<int>_0;
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x000071B8 File Offset: 0x000065B8
	internal unsafe static Struct21* a(Struct27* pStruct27_0)
	{
		return pStruct27_0;
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x000620DB File Offset: 0x0005ACDB
	internal unsafe static Struct32* a(Struct32* pStruct32_0)
	{
		*pStruct32_0 = 0L;
		*(pStruct32_0 + 8L) = 0L;
		*(pStruct32_0 + 16L) = 0L;
		return pStruct32_0;
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x0000D978 File Offset: 0x0000CD78
	internal unsafe static void a(Struct33* pStruct33_0)
	{
		if (*pStruct33_0 != 0L)
		{
			<Module>.a(*pStruct33_0);
		}
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x000620DB File Offset: 0x0005ACDB
	internal unsafe static Struct34* a(Struct34* pStruct34_0)
	{
		*pStruct34_0 = 0L;
		*(pStruct34_0 + 8L) = 0L;
		*(pStruct34_0 + 16L) = 0L;
		return pStruct34_0;
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x000071EC File Offset: 0x000065EC
	internal unsafe static Struct25* a(Struct26* pStruct26_0)
	{
		return pStruct26_0;
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x000071FC File Offset: 0x000065FC
	internal unsafe static Struct25* a(Struct26* pStruct26_0)
	{
		return pStruct26_0;
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x000620DB File Offset: 0x0005ACDB
	internal unsafe static Struct35* a(Struct35* pStruct35_0)
	{
		*pStruct35_0 = 0L;
		*(pStruct35_0 + 8L) = 0L;
		*(pStruct35_0 + 16L) = 0L;
		return pStruct35_0;
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x00077884 File Offset: 0x00070484
	internal unsafe static void a(Struct6* pStruct6_0, Struct6* pStruct6_1)
	{
		<Module>.a(pStruct6_0, pStruct6_1);
		<Module>.a(pStruct6_0, pStruct6_1);
		<Module>.a(pStruct6_0 + 8L, pStruct6_1 + 8L);
		<Module>.a(pStruct6_0 + 16L, pStruct6_1 + 16L);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00062192 File Offset: 0x0005AD92
	internal unsafe static Struct6* a(Struct6* pStruct6_0, a3* pA3_0, a3* pA3_1, a3* pA3_2)
	{
		*pStruct6_0 = pA3_0;
		*(pStruct6_0 + 8L) = pA3_1;
		*(pStruct6_0 + 16L) = pA3_2;
		return pStruct6_0;
	}

	// Token: 0x060001CB RID: 459 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(Struct29* pStruct29_0, Struct29* pStruct29_1)
	{
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000D990 File Offset: 0x0000CD90
	internal unsafe static Struct29* b(Struct29* pStruct29_0, long long_0)
	{
		return <Module>.a(pStruct29_0, -long_0);
	}

	// Token: 0x060001CD RID: 461 RVA: 0x000778D8 File Offset: 0x000704D8
	internal unsafe static Struct29* a(Struct29* pStruct29_0, long long_0)
	{
		<Module>.a(pStruct29_0, long_0);
		*pStruct29_0 += long_0 * 8L;
		return pStruct29_0;
	}

	// Token: 0x060001CE RID: 462 RVA: 0x00077900 File Offset: 0x00070500
	internal unsafe static void a(Struct4* pStruct4_0, Struct4* pStruct4_1)
	{
		<Module>.a(pStruct4_0, pStruct4_1);
		*pStruct4_0 = *pStruct4_1;
		*(pStruct4_0 + 8L) = *(pStruct4_1 + 8L);
		*(pStruct4_0 + 16L) = *(pStruct4_1 + 16L);
		*pStruct4_1 = 0L;
		*(pStruct4_1 + 8L) = 0L;
		*(pStruct4_1 + 16L) = 0L;
	}

	// Token: 0x060001CF RID: 463 RVA: 0x00062192 File Offset: 0x0005AD92
	internal unsafe static Struct4* a(Struct4* pStruct4_0, double* pDouble_0, double* pDouble_1, double* pDouble_2)
	{
		*pStruct4_0 = pDouble_0;
		*(pStruct4_0 + 8L) = pDouble_1;
		*(pStruct4_0 + 16L) = pDouble_2;
		return pStruct4_0;
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x000082D4 File Offset: 0x000076D4
	internal unsafe static Struct30* a(Struct18* pStruct18_0)
	{
		return <Module>.a(pStruct18_0);
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x00007124 File Offset: 0x00006524
	internal unsafe static void a(Struct18* pStruct18_0, Struct15* pStruct15_0, Struct15* pStruct15_1)
	{
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x00007898 File Offset: 0x00006C98
	internal unsafe static void a(Struct30* pStruct30_0, Struct15* pStruct15_0, ulong ulong_0)
	{
		<Module>.c(pStruct15_0, ulong_0 * 24L);
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x00007270 File Offset: 0x00006670
	internal unsafe static ulong* a(ulong* pUlong_0, ulong* pUlong_1)
	{
		return (*pUlong_0 >= *pUlong_1) ? pUlong_0 : pUlong_1;
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x00006BFC File Offset: 0x00005FFC
	internal unsafe static Struct30* a(Struct30* pStruct30_0)
	{
		return pStruct30_0;
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x00007124 File Offset: 0x00006524
	internal unsafe static void a(Struct15* pStruct15_0, Struct20* pStruct20_0, Struct20* pStruct20_1)
	{
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00077980 File Offset: 0x00070580
	internal unsafe static void a(Struct15* pStruct15_0, ulong ulong_0)
	{
		Struct25* pStruct25_ = <Module>.b(pStruct15_0);
		Struct20** ptr = pStruct15_0 + 8L;
		Struct20** ptr2 = pStruct15_0 + 16L;
		if (ulong_0 > <Module>.b(pStruct15_0))
		{
			<Module>.be();
		}
		ulong ulong_ = <Module>.a(pStruct15_0, ulong_0);
		if (*pStruct15_0 != 0L)
		{
			<Module>.a(*pStruct15_0, *ptr, pStruct25_);
			<Module>.a(pStruct25_, *pStruct15_0, (*ptr2 - *pStruct15_0) / 24L);
			*pStruct15_0 = 0L;
			*ptr = 0L;
			*ptr2 = 0L;
		}
		<Module>.a(pStruct15_0, ulong_);
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x00007898 File Offset: 0x00006C98
	internal unsafe static void a(Struct25* pStruct25_0, Struct20* pStruct20_0, ulong ulong_0)
	{
		<Module>.c(pStruct20_0, ulong_0 * 24L);
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x00006BFC File Offset: 0x00005FFC
	internal unsafe static Struct25* a(Struct25* pStruct25_0)
	{
		return pStruct25_0;
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x000082EC File Offset: 0x000076EC
	internal unsafe static Struct31* d(Struct20* pStruct20_0)
	{
		return <Module>.a(pStruct20_0);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x00007124 File Offset: 0x00006524
	internal unsafe static void a(Struct20* pStruct20_0, Struct1* pStruct1_0, Struct1* pStruct1_1)
	{
	}

	// Token: 0x060001DB RID: 475 RVA: 0x00077A18 File Offset: 0x00070618
	internal unsafe static Struct20* b(Struct20* pStruct20_0, Struct20* pStruct20_1)
	{
		Struct20* result;
		if (pStruct20_0 == <Module>.a(pStruct20_1))
		{
			result = pStruct20_0;
		}
		else
		{
			Struct31* pStruct31_ = <Module>.d(pStruct20_0);
			Struct31* pStruct31_2 = <Module>.c(pStruct20_1);
			<Module>.a(pStruct31_, pStruct31_2);
			<Module>.a(pStruct20_0, *pStruct20_1, (*(pStruct20_1 + 8L) - *pStruct20_1) / 24L);
			result = pStruct20_0;
		}
		return result;
	}

	// Token: 0x060001DC RID: 476 RVA: 0x0000EE40 File Offset: 0x0000E240
	internal unsafe static void a(Struct14* pStruct14_0, ulong ulong_0)
	{
		if (ulong_0 > <Module>.b(pStruct14_0))
		{
			<Module>.bc();
		}
		<Module>.a(pStruct14_0, ulong_0);
	}

	// Token: 0x060001DD RID: 477 RVA: 0x00008304 File Offset: 0x00007704
	internal unsafe static void a(Struct21* pStruct21_0, complex<double>* pComplex<double>_0, ulong ulong_0)
	{
		<Module>.c(pComplex<double>_0, ulong_0 * 16L);
	}

	// Token: 0x060001DE RID: 478 RVA: 0x00007124 File Offset: 0x00006524
	internal unsafe static void a(Struct0* pStruct0_0, double* pDouble_0, double* pDouble_1)
	{
	}

	// Token: 0x060001DF RID: 479 RVA: 0x00077A70 File Offset: 0x00070670
	internal unsafe static ulong a(Struct0* pStruct0_0, ulong ulong_0)
	{
		ulong num = <Module>.a(pStruct0_0);
		ulong num2 = <Module>.e(pStruct0_0);
		ulong result;
		if (num > num2 - num / 2L)
		{
			result = num2;
		}
		else
		{
			ulong num3 = num;
			ulong num4 = num3 + num3 / 2L;
			if (num4 < ulong_0)
			{
				result = ulong_0;
			}
			else
			{
				result = num4;
			}
		}
		return result;
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x00007124 File Offset: 0x00006524
	internal unsafe static void a(Struct1* pStruct1_0, a3* pA3_0, a3* pA3_1)
	{
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x00077AB8 File Offset: 0x000706B8
	internal unsafe static void a(Struct1* pStruct1_0, ulong ulong_0)
	{
		allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_ = <Module>.b(pStruct1_0);
		a3** ptr = pStruct1_0 + 8L;
		a3** ptr2 = pStruct1_0 + 16L;
		if (ulong_0 > <Module>.e(pStruct1_0))
		{
			<Module>.bx();
		}
		ulong ulong_ = <Module>.a(pStruct1_0, ulong_0);
		if (*pStruct1_0 != 0L)
		{
			<Module>.a(*pStruct1_0, *ptr, pAllocator<_MKL_Complex16>_);
			<Module>.a(pAllocator<_MKL_Complex16>_, *pStruct1_0, *ptr2 - *pStruct1_0 >> 4);
			*pStruct1_0 = 0L;
			*ptr = 0L;
			*ptr2 = 0L;
		}
		<Module>.a(pStruct1_0, ulong_);
	}

	// Token: 0x060001E2 RID: 482 RVA: 0x0000728C File Offset: 0x0000668C
	internal unsafe static allocator<char>* a(Struct22* pStruct22_0)
	{
		return pStruct22_0;
	}

	// Token: 0x060001E3 RID: 483 RVA: 0x0000729C File Offset: 0x0000669C
	internal unsafe static allocator<char>* a(Struct22* pStruct22_0)
	{
		return pStruct22_0;
	}

	// Token: 0x060001E4 RID: 484 RVA: 0x0000831C File Offset: 0x0000771C
	internal unsafe static void b(Struct23._Bxty* p_Bxty_0)
	{
		<Module>.a(p_Bxty_0);
	}

	// Token: 0x060001E5 RID: 485 RVA: 0x00077B48 File Offset: 0x00070748
	internal unsafe static ulong a(Struct23* pStruct23_0, ulong ulong_0, ulong ulong_1)
	{
		ulong num = *(pStruct23_0 + 16L) - ulong_0;
		return *<Module>.b(ref ulong_1, ref num);
	}

	// Token: 0x060001E6 RID: 486 RVA: 0x00008330 File Offset: 0x00007730
	internal unsafe static void a(Struct23* pStruct23_0, ulong ulong_0)
	{
		if (*(pStruct23_0 + 16L) < ulong_0)
		{
			<Module>.bb();
		}
	}

	// Token: 0x060001E7 RID: 487 RVA: 0x000072D0 File Offset: 0x000066D0
	internal unsafe static void b(Struct23* pStruct23_0)
	{
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x00077B70 File Offset: 0x00070770
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool a(Struct23* pStruct23_0)
	{
		return (*(pStruct23_0 + 24L) <= 15L) ? 0 : 1;
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00077B98 File Offset: 0x00070798
	internal unsafe static Struct23* a(Struct23* pStruct23_0)
	{
		<Module>.a(pStruct23_0);
		try
		{
			*(pStruct23_0 + 16L) = 0L;
			*(pStruct23_0 + 24L) = 0L;
		}
		catch
		{
			<Module>.a(ldftn(c), pStruct23_0);
			throw;
		}
		return pStruct23_0;
	}

	// Token: 0x060001EA RID: 490 RVA: 0x00077BF8 File Offset: 0x000707F8
	internal unsafe static ulong a(ulong ulong_0, ulong ulong_1, ulong ulong_2)
	{
		ulong num = ulong_0 | 15L;
		ulong result;
		if (num > ulong_2)
		{
			result = ulong_2;
		}
		else if (ulong_1 > ulong_2 - ulong_1 / 2L)
		{
			result = ulong_2;
		}
		else
		{
			ulong num2 = ulong_1 + ulong_1 / 2L;
			result = (ulong)(*<Module>.a(ref num, ref num2));
		}
		return result;
	}

	// Token: 0x060001EB RID: 491 RVA: 0x00077C48 File Offset: 0x00070848
	internal unsafe static ulong a(Struct13* pStruct13_0)
	{
		ulong num = <Module>.a(<Module>.b(pStruct13_0));
		ulong num2 = 16L;
		ulong num3 = *<Module>.a(ref num, ref num2);
		ulong num4 = num3 - 1L;
		ulong num5 = <Module>.bw();
		return *<Module>.b(ref num5, ref num4);
	}

	// Token: 0x060001EC RID: 492 RVA: 0x000083E0 File Offset: 0x000077E0
	internal unsafe static void a(allocator<char>* pAllocator<char>_0, sbyte* pSbyte_0, ulong ulong_0)
	{
		<Module>.a(pAllocator<char>_0, pSbyte_0, ulong_0 + 1L);
	}

	// Token: 0x060001ED RID: 493 RVA: 0x0000733C File Offset: 0x0000673C
	internal unsafe static void a(sbyte* pSbyte_0, sbyte* pSbyte_1)
	{
		*pSbyte_0 = (byte)(*pSbyte_1);
	}

	// Token: 0x060001EE RID: 494 RVA: 0x00007350 File Offset: 0x00006750
	internal unsafe static sbyte* a(sbyte* pSbyte_0, ulong ulong_0, sbyte* pSbyte_1)
	{
		return <Module>.a(pSbyte_0, (int)(*pSbyte_1), ulong_0);
	}

	// Token: 0x060001EF RID: 495 RVA: 0x00007368 File Offset: 0x00006768
	internal unsafe static int a(sbyte* pSbyte_0, sbyte* pSbyte_1, ulong ulong_0)
	{
		return <Module>.a(pSbyte_0, pSbyte_1, ulong_0);
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x00007380 File Offset: 0x00006780
	internal unsafe static allocator<char>* b(allocator<char>* pAllocator<char>_0)
	{
		return pAllocator<char>_0;
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x00077C98 File Offset: 0x00070898
	internal unsafe static void a(Struct8* pStruct8_0, double* pDouble_0)
	{
		<Module>.a(*(pStruct8_0 + 16L), <Module>.c(*(pStruct8_0 + 8L)), <Module>.c(pDouble_0));
		*(pStruct8_0 + 8L) = *(pStruct8_0 + 8L) + 8L;
	}

	// Token: 0x060001F2 RID: 498 RVA: 0x00007390 File Offset: 0x00006790
	internal unsafe static double* a(sbyte* pSbyte_0, double* pDouble_0, ulong ulong_0, ulong ulong_1)
	{
		double* ptr = <Module>.c(ref pDouble_0);
		sbyte* ptr2 = ptr;
		<Module>.b(ptr2, pSbyte_0, ulong_0);
		return ptr2 + ulong_0;
	}

	// Token: 0x060001F3 RID: 499 RVA: 0x00008430 File Offset: 0x00007830
	internal unsafe static a3* a(a3* pA3_0, a3* pA3_1, a3* pA3_2)
	{
		a3* ptr = <Module>.a(ref pA3_0);
		a3* ptr2 = <Module>.a(ref pA3_1);
		ulong ulong_ = ptr2 - ptr >> 4;
		sbyte* ptr3 = ptr;
		sbyte* ptr4 = ptr2;
		ulong ulong_2 = ptr4 - ptr3;
		return <Module>.a(ptr3, *<Module>.b(ref pA3_2), ulong_2, ulong_);
	}

	// Token: 0x060001F4 RID: 500 RVA: 0x00077CF0 File Offset: 0x000708F0
	internal unsafe static void a(Struct9* pStruct9_0, a3* pA3_0)
	{
		<Module>.a(*(pStruct9_0 + 16L), <Module>.a(*(pStruct9_0 + 8L)), <Module>.a(pA3_0));
		*(pStruct9_0 + 8L) = *(pStruct9_0 + 8L) + 16L;
	}

	// Token: 0x060001F5 RID: 501 RVA: 0x000073B8 File Offset: 0x000067B8
	internal unsafe static double* a(double* pDouble_0, double* pDouble_1, double* pDouble_2)
	{
		double* ptr = <Module>.c(ref pDouble_0);
		double* ptr2 = <Module>.c(ref pDouble_1);
		ulong ulong_ = ptr2 - ptr >> 3;
		sbyte* ptr3 = ptr;
		sbyte* ptr4 = ptr2;
		ulong ulong_2 = ptr4 - ptr3;
		return <Module>.a(ptr3, *<Module>.b(ref pDouble_2), ulong_2, ulong_);
	}

	// Token: 0x060001F6 RID: 502 RVA: 0x000084AC File Offset: 0x000078AC
	internal unsafe static tuple<int>* a(tuple<int>* pTuple<int>_0, _Exact_args_t _Exact_args_t_0, int* pInt_0)
	{
		_Exact_args_t exact_args_t_;
		<Module>.a(pTuple<int>_0, exact_args_t_);
		<Module>.a(pTuple<int>_0, <Module>.b(pInt_0));
		return pTuple<int>_0;
	}

	// Token: 0x060001F7 RID: 503 RVA: 0x000109C0 File Offset: 0x0000FDC0
	internal unsafe static Struct17* a(Struct17* pStruct17_0, Struct0* pStruct0_0)
	{
		<Module>.a(pStruct17_0, <Module>.c(pStruct0_0));
		return pStruct17_0;
	}

	// Token: 0x060001F8 RID: 504 RVA: 0x000073FC File Offset: 0x000067FC
	internal unsafe static double* a(double* pDouble_0, double* pDouble_1)
	{
		return <Module>.a(pDouble_0, pDouble_1, false);
	}

	// Token: 0x060001F9 RID: 505 RVA: 0x00007418 File Offset: 0x00006818
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool a(less<void>* pLess<void>_0, double* pDouble_0, double* pDouble_1)
	{
		return (*pDouble_0 >= *pDouble_1) ? 0 : 1;
	}

	// Token: 0x060001FA RID: 506 RVA: 0x00006E14 File Offset: 0x00006214
	internal unsafe static Struct15* a(Struct15* pStruct15_0)
	{
		return pStruct15_0;
	}

	// Token: 0x060001FB RID: 507 RVA: 0x00011C80 File Offset: 0x00011080
	internal unsafe static void b(Struct30* pStruct30_0, Struct15* pStruct15_0)
	{
		<Module>.a(pStruct15_0, 0U);
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0000E364 File Offset: 0x0000D764
	internal unsafe static Struct15* a(Struct30* pStruct30_0, ulong* pUlong_0)
	{
		return <Module>.a(pStruct30_0, *pUlong_0);
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0001205C File Offset: 0x0001145C
	internal unsafe static Struct15* a(Struct15* pStruct15_0, Struct15* pStruct15_1, Struct15* pStruct15_2, Struct30* pStruct30_0)
	{
		Struct15* ptr = <Module>.a(ref pStruct15_0);
		Struct15* ptr2 = <Module>.a(ref pStruct15_1);
		Struct36 @struct;
		<Module>.a(ref @struct, pStruct15_2, pStruct30_0);
		Struct15* result;
		try
		{
			while (ptr != ptr2)
			{
				<Module>.a(ref @struct, <Module>.b(ptr));
				ptr += 24L / (long)sizeof(Struct15);
			}
			result = <Module>.b(ref @struct);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&@struct));
			throw;
		}
		<Module>.a(ref @struct);
		return result;
	}

	// Token: 0x060001FE RID: 510 RVA: 0x00007434 File Offset: 0x00006834
	internal unsafe static Struct15* a(Struct15** ppStruct15_0)
	{
		return *ppStruct15_0;
	}

	// Token: 0x060001FF RID: 511 RVA: 0x00077D48 File Offset: 0x00070948
	internal unsafe static void c(Struct36* pStruct36_0)
	{
		<Module>.a(*(pStruct36_0 + 16L), <Module>.a(*(pStruct36_0 + 8L)));
		*(pStruct36_0 + 8L) = *(pStruct36_0 + 8L) + 24L;
	}

	// Token: 0x06000200 RID: 512 RVA: 0x00006E24 File Offset: 0x00006224
	internal unsafe static Struct20* a(Struct20* pStruct20_0)
	{
		return pStruct20_0;
	}

	// Token: 0x06000201 RID: 513 RVA: 0x00010FA4 File Offset: 0x000103A4
	internal unsafe static void b(Struct25* pStruct25_0, Struct20* pStruct20_0)
	{
		<Module>.a(pStruct20_0, 0U);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0000E3AC File Offset: 0x0000D7AC
	internal unsafe static Struct20* a(Struct25* pStruct25_0, ulong* pUlong_0)
	{
		return <Module>.a(pStruct25_0, *pUlong_0);
	}

	// Token: 0x06000203 RID: 515 RVA: 0x000114EC File Offset: 0x000108EC
	internal unsafe static Struct20* a(Struct20* pStruct20_0, Struct20* pStruct20_1, Struct20* pStruct20_2, Struct25* pStruct25_0)
	{
		Struct20* ptr = <Module>.a(ref pStruct20_0);
		Struct20* ptr2 = <Module>.a(ref pStruct20_1);
		Struct37 @struct;
		<Module>.a(ref @struct, pStruct20_2, pStruct25_0);
		Struct20* result;
		try
		{
			while (ptr != ptr2)
			{
				<Module>.a(ref @struct, <Module>.c(ptr));
				ptr += 24L / (long)sizeof(Struct20);
			}
			result = <Module>.b(ref @struct);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&@struct));
			throw;
		}
		<Module>.a(ref @struct);
		return result;
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0000706C File Offset: 0x0000646C
	internal unsafe static Struct20* a(Struct20** ppStruct20_0)
	{
		return *ppStruct20_0;
	}

	// Token: 0x06000205 RID: 517 RVA: 0x00077D9C File Offset: 0x0007099C
	internal unsafe static void c(Struct37* pStruct37_0)
	{
		<Module>.a(*(pStruct37_0 + 16L), <Module>.a(*(pStruct37_0 + 8L)));
		*(pStruct37_0 + 8L) = *(pStruct37_0 + 8L) + 24L;
	}

	// Token: 0x06000206 RID: 518 RVA: 0x00077DF0 File Offset: 0x000709F0
	internal unsafe static void a(Struct37* pStruct37_0, Struct20* pStruct20_0)
	{
		<Module>.a(*(pStruct37_0 + 16L), <Module>.a(*(pStruct37_0 + 8L)), <Module>.b(pStruct20_0));
		*(pStruct37_0 + 8L) = *(pStruct37_0 + 8L) + 24L;
	}

	// Token: 0x06000207 RID: 519 RVA: 0x00006E44 File Offset: 0x00006244
	internal unsafe static Struct1* a(Struct1* pStruct1_0)
	{
		return pStruct1_0;
	}

	// Token: 0x06000208 RID: 520 RVA: 0x0000EF04 File Offset: 0x0000E304
	internal unsafe static void b(Struct31* pStruct31_0, Struct1* pStruct1_0)
	{
		<Module>.a(pStruct1_0, 0U);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x0000E3C4 File Offset: 0x0000D7C4
	internal unsafe static Struct1* a(Struct31* pStruct31_0, ulong* pUlong_0)
	{
		return <Module>.a(pStruct31_0, *pUlong_0);
	}

	// Token: 0x0600020A RID: 522 RVA: 0x0000FEA8 File Offset: 0x0000F2A8
	internal unsafe static Struct1* a(Struct1* pStruct1_0, Struct1* pStruct1_1, Struct1* pStruct1_2, Struct31* pStruct31_0)
	{
		Struct1* ptr = <Module>.b(ref pStruct1_0);
		Struct1* ptr2 = <Module>.b(ref pStruct1_1);
		Struct38 @struct;
		<Module>.a(ref @struct, pStruct1_2, pStruct31_0);
		Struct1* result;
		try
		{
			while (ptr != ptr2)
			{
				<Module>.a(ref @struct, <Module>.c(ptr));
				ptr += 24L / (long)sizeof(Struct1);
			}
			result = <Module>.b(ref @struct);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&@struct));
			throw;
		}
		<Module>.a(ref @struct);
		return result;
	}

	// Token: 0x0600020B RID: 523 RVA: 0x00007448 File Offset: 0x00006848
	internal unsafe static Struct1* b(Struct1** ppStruct1_0)
	{
		return *ppStruct1_0;
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00077E48 File Offset: 0x00070A48
	internal unsafe static void c(Struct38* pStruct38_0)
	{
		<Module>.a(*(pStruct38_0 + 16L), <Module>.a(*(pStruct38_0 + 8L)));
		*(pStruct38_0 + 8L) = *(pStruct38_0 + 8L) + 24L;
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00077E9C File Offset: 0x00070A9C
	internal unsafe static void c(Struct39* pStruct39_0)
	{
		<Module>.a(*(pStruct39_0 + 16L), <Module>.a(*(pStruct39_0 + 8L)));
		*(pStruct39_0 + 8L) = *(pStruct39_0 + 8L) + 16L;
	}

	// Token: 0x0600020E RID: 526 RVA: 0x0000DA14 File Offset: 0x0000CE14
	internal unsafe static double* a(double* pDouble_0, double* pDouble_1, double* pDouble_2, allocator<double>* pAllocator<double>_0)
	{
		double* ptr = <Module>.b(ref pDouble_0);
		double* ptr2 = <Module>.b(ref pDouble_1);
		<Module>.a(ptr, ptr2, <Module>.c(pDouble_2));
		return pDouble_2 + (ptr2 - ptr >> 3) * 8L / 8;
	}

	// Token: 0x0600020F RID: 527 RVA: 0x0000745C File Offset: 0x0000685C
	internal unsafe static double* a(double* pDouble_0)
	{
		return pDouble_0;
	}

	// Token: 0x06000210 RID: 528 RVA: 0x0000746C File Offset: 0x0000686C
	internal unsafe static void a(allocator<double>* pAllocator<double>_0, double* pDouble_0, double* pDouble_1)
	{
		*<Module>.a(8UL, pDouble_0) = *<Module>.a(pDouble_1);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x0000DA78 File Offset: 0x0000CE78
	internal unsafe static a3* a(a3* pA3_0, a3* pA3_1, a3* pA3_2, allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0)
	{
		a3* ptr = <Module>.a(ref pA3_0);
		a3* ptr2 = <Module>.a(ref pA3_1);
		<Module>.a(ptr, ptr2, <Module>.a(pA3_2));
		return pA3_2 + (ptr2 - ptr >> 4) * 16L / sizeof(a3);
	}

	// Token: 0x06000212 RID: 530 RVA: 0x000070B0 File Offset: 0x000064B0
	internal unsafe static a3* a(a3** ppA3_0)
	{
		return *ppA3_0;
	}

	// Token: 0x06000213 RID: 531 RVA: 0x00077EF0 File Offset: 0x00070AF0
	internal unsafe static void a(Struct9* pStruct9_0, a3* pA3_0)
	{
		<Module>.a(*(pStruct9_0 + 16L), <Module>.a(*(pStruct9_0 + 8L)), <Module>.b(pA3_0));
		*(pStruct9_0 + 8L) = *(pStruct9_0 + 8L) + 16L;
	}

	// Token: 0x06000214 RID: 532 RVA: 0x0000748C File Offset: 0x0000688C
	internal unsafe static a3* a(sbyte* pSbyte_0, a3* pA3_0, ulong ulong_0, ulong ulong_1)
	{
		a3* ptr = <Module>.c(ref pA3_0);
		sbyte* ptr2 = ptr;
		<Module>.b(ptr2, pSbyte_0, ulong_0);
		return ptr2 + ulong_0;
	}

	// Token: 0x06000215 RID: 533 RVA: 0x000074B4 File Offset: 0x000068B4
	internal unsafe static a3* a(a3* pA3_0, a3* pA3_1, a3* pA3_2)
	{
		a3* ptr = <Module>.c(ref pA3_0);
		a3* ptr2 = <Module>.c(ref pA3_1);
		ulong ulong_ = ptr2 - ptr >> 4;
		sbyte* ptr3 = ptr;
		sbyte* ptr4 = ptr2;
		ulong ulong_2 = ptr4 - ptr3;
		return <Module>.a(ptr3, *<Module>.b(ref pA3_2), ulong_2, ulong_);
	}

	// Token: 0x06000216 RID: 534 RVA: 0x0000E40C File Offset: 0x0000D80C
	internal unsafe static sbyte* a(allocator<char>* pAllocator<char>_0, ulong* pUlong_0)
	{
		return <Module>.a(pAllocator<char>_0, *pUlong_0);
	}

	// Token: 0x06000217 RID: 535 RVA: 0x000074F8 File Offset: 0x000068F8
	internal unsafe static sbyte** b(sbyte** ppSbyte_0)
	{
		return ppSbyte_0;
	}

	// Token: 0x06000218 RID: 536 RVA: 0x00007508 File Offset: 0x00006908
	internal unsafe static sbyte** a(sbyte** ppSbyte_0)
	{
		return ppSbyte_0;
	}

	// Token: 0x06000219 RID: 537 RVA: 0x00007518 File Offset: 0x00006918
	internal unsafe static void a(a3** ppA3_0, a3** ppA3_1)
	{
		a3* ptr = *<Module>.b(ppA3_0);
		*ppA3_0 = *<Module>.b(ppA3_1);
		*ppA3_1 = *<Module>.b(ref ptr);
	}

	// Token: 0x0600021A RID: 538 RVA: 0x00007540 File Offset: 0x00006940
	internal unsafe static Struct20* a(Struct20* pStruct20_0)
	{
		return pStruct20_0;
	}

	// Token: 0x0600021B RID: 539 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(Struct31* pStruct31_0, Struct31* pStruct31_1)
	{
	}

	// Token: 0x0600021C RID: 540 RVA: 0x00077F48 File Offset: 0x00070B48
	internal unsafe static void a(Struct20* pStruct20_0, Struct1* pStruct1_0, ulong ulong_0)
	{
		Struct31* pStruct31_ = <Module>.d(pStruct20_0);
		Struct1** ptr = pStruct20_0 + 8L;
		Struct1** ptr2 = pStruct20_0 + 16L;
		<Module>.a(pStruct20_0);
		ulong num = (*ptr2 - *pStruct20_0) / 24L;
		if (ulong_0 > num)
		{
			<Module>.b(pStruct20_0, ulong_0);
			*ptr = <Module>.a(*<Module>.b(ref pStruct1_0), ulong_0, *pStruct20_0, pStruct31_);
		}
		else
		{
			ulong num2 = (*ptr - *pStruct20_0) / 24L;
			if (ulong_0 > num2)
			{
				Struct1* ptr3 = *pStruct20_0;
				while (ptr3 != *ptr)
				{
					<Module>.b(ptr3, pStruct1_0);
					ptr3 += 24L / (long)sizeof(Struct1);
					pStruct1_0 += 24L / (long)sizeof(Struct1);
				}
				*ptr = <Module>.a(*<Module>.b(ref pStruct1_0), ulong_0 - num2, *ptr, pStruct31_);
			}
			else
			{
				Struct1* ptr4 = *pStruct20_0 + ulong_0 * 24L;
				<Module>.a(*<Module>.b(ref pStruct1_0), ulong_0, *pStruct20_0);
				<Module>.a(ptr4, *ptr, pStruct31_);
				*ptr = ptr4;
			}
		}
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00007550 File Offset: 0x00006950
	internal unsafe static void a(sbyte** ppSbyte_0)
	{
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00078044 File Offset: 0x00070C44
	internal unsafe static complex<double>* b(Struct39* pStruct39_0)
	{
		*pStruct39_0 = *(pStruct39_0 + 8L);
		return *(pStruct39_0 + 8L);
	}

	// Token: 0x0600021F RID: 543 RVA: 0x000621B2 File Offset: 0x0005ADB2
	internal unsafe static void a(Struct39* pStruct39_0)
	{
		<Module>.a(*pStruct39_0, *(pStruct39_0 + 8L), *(pStruct39_0 + 16L));
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00062134 File Offset: 0x0005AD34
	internal unsafe static Struct39* a(Struct39* pStruct39_0, complex<double>* pComplex<double>_0, Struct21* pStruct21_0)
	{
		*pStruct39_0 = pComplex<double>_0;
		*(pStruct39_0 + 8L) = pComplex<double>_0;
		*(pStruct39_0 + 16L) = pStruct21_0;
		return pStruct39_0;
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00078070 File Offset: 0x00070C70
	internal unsafe static Struct1* b(Struct38* pStruct38_0)
	{
		*pStruct38_0 = *(pStruct38_0 + 8L);
		return *(pStruct38_0 + 8L);
	}

	// Token: 0x06000222 RID: 546 RVA: 0x000621D3 File Offset: 0x0005ADD3
	internal unsafe static void a(Struct38* pStruct38_0)
	{
		<Module>.a(*pStruct38_0, *(pStruct38_0 + 8L), *(pStruct38_0 + 16L));
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00062134 File Offset: 0x0005AD34
	internal unsafe static Struct38* a(Struct38* pStruct38_0, Struct1* pStruct1_0, Struct31* pStruct31_0)
	{
		*pStruct38_0 = pStruct1_0;
		*(pStruct38_0 + 8L) = pStruct1_0;
		*(pStruct38_0 + 16L) = pStruct31_0;
		return pStruct38_0;
	}

	// Token: 0x06000224 RID: 548 RVA: 0x0007809C File Offset: 0x00070C9C
	internal unsafe static Struct20* b(Struct37* pStruct37_0)
	{
		*pStruct37_0 = *(pStruct37_0 + 8L);
		return *(pStruct37_0 + 8L);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x000621F4 File Offset: 0x0005ADF4
	internal unsafe static void a(Struct37* pStruct37_0)
	{
		<Module>.a(*pStruct37_0, *(pStruct37_0 + 8L), *(pStruct37_0 + 16L));
	}

	// Token: 0x06000226 RID: 550 RVA: 0x00062134 File Offset: 0x0005AD34
	internal unsafe static Struct37* a(Struct37* pStruct37_0, Struct20* pStruct20_0, Struct25* pStruct25_0)
	{
		*pStruct37_0 = pStruct20_0;
		*(pStruct37_0 + 8L) = pStruct20_0;
		*(pStruct37_0 + 16L) = pStruct25_0;
		return pStruct37_0;
	}

	// Token: 0x06000227 RID: 551 RVA: 0x000780C8 File Offset: 0x00070CC8
	internal unsafe static Struct15* b(Struct36* pStruct36_0)
	{
		*pStruct36_0 = *(pStruct36_0 + 8L);
		return *(pStruct36_0 + 8L);
	}

	// Token: 0x06000228 RID: 552 RVA: 0x00062215 File Offset: 0x0005AE15
	internal unsafe static void a(Struct36* pStruct36_0)
	{
		<Module>.a(*pStruct36_0, *(pStruct36_0 + 8L), *(pStruct36_0 + 16L));
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00062134 File Offset: 0x0005AD34
	internal unsafe static Struct36* a(Struct36* pStruct36_0, Struct15* pStruct15_0, Struct30* pStruct30_0)
	{
		*pStruct36_0 = pStruct15_0;
		*(pStruct36_0 + 8L) = pStruct15_0;
		*(pStruct36_0 + 16L) = pStruct30_0;
		return pStruct36_0;
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00007610 File Offset: 0x00006A10
	internal unsafe static Struct31* a(Struct40* pStruct40_0)
	{
		return pStruct40_0;
	}

	// Token: 0x0600022B RID: 555 RVA: 0x000780F4 File Offset: 0x00070CF4
	internal unsafe static void a(Struct20._Reallocation_guard* p_Reallocation_guard_0)
	{
		if (*(p_Reallocation_guard_0 + 8L) != 0L)
		{
			<Module>.a(*(p_Reallocation_guard_0 + 24L), *(p_Reallocation_guard_0 + 32L), *p_Reallocation_guard_0);
			<Module>.a(*p_Reallocation_guard_0, *(p_Reallocation_guard_0 + 8L), *(p_Reallocation_guard_0 + 16L));
		}
	}

	// Token: 0x0600022C RID: 556 RVA: 0x00007620 File Offset: 0x00006A20
	internal unsafe static Struct30* a(Struct24* pStruct24_0)
	{
		return pStruct24_0;
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00078150 File Offset: 0x00070D50
	internal unsafe static void a(Struct18._Reallocation_guard* p_Reallocation_guard_0)
	{
		if (*(p_Reallocation_guard_0 + 8L) != 0L)
		{
			<Module>.a(*(p_Reallocation_guard_0 + 24L), *(p_Reallocation_guard_0 + 32L), *p_Reallocation_guard_0);
			<Module>.a(*p_Reallocation_guard_0, *(p_Reallocation_guard_0 + 8L), *(p_Reallocation_guard_0 + 16L));
		}
	}

	// Token: 0x0600022E RID: 558 RVA: 0x000781AC File Offset: 0x00070DAC
	internal unsafe static void a(Struct15._Reallocation_guard* p_Reallocation_guard_0)
	{
		if (*(p_Reallocation_guard_0 + 8L) != 0L)
		{
			<Module>.a(*(p_Reallocation_guard_0 + 24L), *(p_Reallocation_guard_0 + 32L), *p_Reallocation_guard_0);
			<Module>.a(*p_Reallocation_guard_0, *(p_Reallocation_guard_0 + 8L), *(p_Reallocation_guard_0 + 16L));
		}
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00078208 File Offset: 0x00070E08
	internal unsafe static void a(Struct1._Reallocation_guard* p_Reallocation_guard_0)
	{
		if (*(p_Reallocation_guard_0 + 8L) != 0L)
		{
			<Module>.a(*(p_Reallocation_guard_0 + 24L), *(p_Reallocation_guard_0 + 32L), *p_Reallocation_guard_0);
			<Module>.a(*p_Reallocation_guard_0, *(p_Reallocation_guard_0 + 8L), *(p_Reallocation_guard_0 + 16L));
		}
	}

	// Token: 0x06000230 RID: 560 RVA: 0x00008544 File Offset: 0x00007944
	internal unsafe static void a(Struct29* pStruct29_0, double* pDouble_0)
	{
		*pStruct29_0 = <Module>.b((double*)pDouble_0);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x000018EC File Offset: 0x00000CEC
	internal unsafe static void a(Struct29* pStruct29_0, long long_0)
	{
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00078264 File Offset: 0x00070E64
	internal unsafe static void a(Struct0._Reallocation_guard* p_Reallocation_guard_0)
	{
		if (*(p_Reallocation_guard_0 + 8L) != 0L)
		{
			<Module>.a(*(p_Reallocation_guard_0 + 24L), *(p_Reallocation_guard_0 + 32L), *p_Reallocation_guard_0);
			<Module>.a(*p_Reallocation_guard_0, *(p_Reallocation_guard_0 + 8L), *(p_Reallocation_guard_0 + 16L));
		}
	}

	// Token: 0x06000233 RID: 563 RVA: 0x00007630 File Offset: 0x00006A30
	internal unsafe static void bf()
	{
		<Module>.c((sbyte*)(&<Module>.cr));
	}

	// Token: 0x06000234 RID: 564 RVA: 0x000782C0 File Offset: 0x00070EC0
	internal unsafe static void a(Struct18* pStruct18_0, Struct15* pStruct15_0, ulong ulong_0, ulong ulong_1)
	{
		Struct30* pStruct30_ = <Module>.a(pStruct18_0);
		Struct15** ptr = pStruct18_0 + 8L;
		Struct15** ptr2 = pStruct18_0 + 16L;
		<Module>.a(pStruct18_0);
		if (*pStruct18_0 != 0L)
		{
			<Module>.a(*pStruct18_0, *ptr, pStruct30_);
			<Module>.a(pStruct30_, *pStruct18_0, (*ptr2 - *pStruct18_0) / 24L);
		}
		*pStruct18_0 = pStruct15_0;
		*ptr = pStruct15_0 + ulong_0 * 24L;
		*ptr2 = pStruct15_0 + ulong_1 * 24L;
	}

	// Token: 0x06000235 RID: 565 RVA: 0x00078340 File Offset: 0x00070F40
	internal unsafe static ulong a(Struct18* pStruct18_0, ulong ulong_0)
	{
		ulong num = <Module>.a(pStruct18_0);
		ulong num2 = <Module>.c(pStruct18_0);
		ulong result;
		if (num > num2 - num / 2L)
		{
			result = num2;
		}
		else
		{
			ulong num3 = num;
			ulong num4 = num3 + num3 / 2L;
			if (num4 < ulong_0)
			{
				result = ulong_0;
			}
			else
			{
				result = num4;
			}
		}
		return result;
	}

	// Token: 0x06000236 RID: 566 RVA: 0x0000DADC File Offset: 0x0000CEDC
	internal unsafe static ulong c(Struct18* pStruct18_0)
	{
		ulong num = <Module>.a(<Module>.b(pStruct18_0));
		ulong num2 = <Module>.bw();
		return *<Module>.b(ref num2, ref num);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x00007630 File Offset: 0x00006A30
	internal unsafe static void be()
	{
		<Module>.c((sbyte*)(&<Module>.cr));
	}

	// Token: 0x06000238 RID: 568 RVA: 0x00078388 File Offset: 0x00070F88
	internal unsafe static void a(Struct15* pStruct15_0, Struct20* pStruct20_0, ulong ulong_0, ulong ulong_1)
	{
		Struct25* pStruct25_ = <Module>.b(pStruct15_0);
		Struct20** ptr = pStruct15_0 + 8L;
		Struct20** ptr2 = pStruct15_0 + 16L;
		<Module>.a(pStruct15_0);
		if (*pStruct15_0 != 0L)
		{
			<Module>.a(*pStruct15_0, *ptr, pStruct25_);
			<Module>.a(pStruct25_, *pStruct15_0, (*ptr2 - *pStruct15_0) / 24L);
		}
		*pStruct15_0 = pStruct20_0;
		*ptr = pStruct20_0 + ulong_0 * 24L;
		*ptr2 = pStruct20_0 + ulong_1 * 24L;
	}

	// Token: 0x06000239 RID: 569 RVA: 0x00078408 File Offset: 0x00071008
	internal unsafe static void a(Struct15* pStruct15_0, ulong ulong_0)
	{
		Struct20** ptr = pStruct15_0 + 8L;
		Struct20** ptr2 = pStruct15_0 + 16L;
		Struct20* ptr3 = <Module>.a(<Module>.b(pStruct15_0), ref ulong_0);
		*pStruct15_0 = ptr3;
		*ptr = ptr3;
		*ptr2 = ptr3 + ulong_0 * 24UL;
	}

	// Token: 0x0600023A RID: 570 RVA: 0x00078458 File Offset: 0x00071058
	internal unsafe static ulong a(Struct15* pStruct15_0, ulong ulong_0)
	{
		ulong num = <Module>.a(pStruct15_0);
		ulong num2 = <Module>.b(pStruct15_0);
		ulong result;
		if (num > num2 - num / 2L)
		{
			result = num2;
		}
		else
		{
			ulong num3 = num;
			ulong num4 = num3 + num3 / 2L;
			if (num4 < ulong_0)
			{
				result = ulong_0;
			}
			else
			{
				result = num4;
			}
		}
		return result;
	}

	// Token: 0x0600023B RID: 571 RVA: 0x00008598 File Offset: 0x00007998
	internal unsafe static ulong b(Struct15* pStruct15_0)
	{
		ulong num = <Module>.a(<Module>.c(pStruct15_0));
		ulong num2 = <Module>.bw();
		return *<Module>.b(ref num2, ref num);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x000085C4 File Offset: 0x000079C4
	internal unsafe static Struct31* c(Struct20* pStruct20_0)
	{
		return <Module>.a(pStruct20_0);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x00007630 File Offset: 0x00006A30
	internal unsafe static void bd()
	{
		<Module>.c((sbyte*)(&<Module>.cr));
	}

	// Token: 0x0600023E RID: 574 RVA: 0x000784A0 File Offset: 0x000710A0
	internal unsafe static void a(Struct20* pStruct20_0, Struct1* pStruct1_0, ulong ulong_0, ulong ulong_1)
	{
		Struct31* pStruct31_ = <Module>.d(pStruct20_0);
		Struct1** ptr = pStruct20_0 + 8L;
		Struct1** ptr2 = pStruct20_0 + 16L;
		<Module>.a(pStruct20_0);
		if (*pStruct20_0 != 0L)
		{
			<Module>.a(*pStruct20_0, *ptr, pStruct31_);
			<Module>.a(pStruct31_, *pStruct20_0, (*ptr2 - *pStruct20_0) / 24L);
		}
		*pStruct20_0 = pStruct1_0;
		*ptr = pStruct1_0 + ulong_0 * 24L;
		*ptr2 = pStruct1_0 + ulong_1 * 24L;
	}

	// Token: 0x0600023F RID: 575 RVA: 0x00078520 File Offset: 0x00071120
	internal unsafe static ulong a(Struct20* pStruct20_0, ulong ulong_0)
	{
		ulong num = <Module>.a(pStruct20_0);
		ulong num2 = <Module>.b(pStruct20_0);
		ulong result;
		if (num > num2 - num / 2L)
		{
			result = num2;
		}
		else
		{
			ulong num3 = num;
			ulong num4 = num3 + num3 / 2L;
			if (num4 < ulong_0)
			{
				result = ulong_0;
			}
			else
			{
				result = num4;
			}
		}
		return result;
	}

	// Token: 0x06000240 RID: 576 RVA: 0x000085DC File Offset: 0x000079DC
	internal unsafe static ulong b(Struct20* pStruct20_0)
	{
		ulong num = <Module>.a(<Module>.c(pStruct20_0));
		ulong num2 = <Module>.bw();
		return *<Module>.b(ref num2, ref num);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x00007630 File Offset: 0x00006A30
	internal unsafe static void bc()
	{
		<Module>.c((sbyte*)(&<Module>.cr));
	}

	// Token: 0x06000242 RID: 578 RVA: 0x00078568 File Offset: 0x00071168
	internal unsafe static void a(Struct14* pStruct14_0, ulong ulong_0)
	{
		complex<double>** ptr = pStruct14_0 + 8L;
		complex<double>** ptr2 = pStruct14_0 + 16L;
		complex<double>* ptr3 = <Module>.a(<Module>.b(pStruct14_0), ref ulong_0);
		*pStruct14_0 = ptr3;
		*ptr = ptr3;
		*ptr2 = ptr3 + ulong_0 * 16UL;
	}

	// Token: 0x06000243 RID: 579 RVA: 0x0000DB80 File Offset: 0x0000CF80
	internal unsafe static ulong b(Struct14* pStruct14_0)
	{
		ulong num = <Module>.a(<Module>.a(pStruct14_0));
		ulong num2 = <Module>.bw();
		return *<Module>.b(ref num2, ref num);
	}

	// Token: 0x06000244 RID: 580 RVA: 0x000785B8 File Offset: 0x000711B8
	internal unsafe static void a(Struct0* pStruct0_0, double* pDouble_0, ulong ulong_0, ulong ulong_1)
	{
		allocator<double>* pAllocator<double>_ = <Module>.c(pStruct0_0);
		double** ptr = pStruct0_0 + 8L;
		double** ptr2 = pStruct0_0 + 16L;
		<Module>.a(pStruct0_0);
		if (*pStruct0_0 != 0L)
		{
			<Module>.a(*pStruct0_0, *ptr, pAllocator<double>_);
			<Module>.a(pAllocator<double>_, *pStruct0_0, *ptr2 - *pStruct0_0 >> 3);
		}
		*pStruct0_0 = pDouble_0;
		*ptr = pDouble_0 + ulong_0 * 8L;
		*ptr2 = pDouble_0 + ulong_1 * 8L;
	}

	// Token: 0x06000245 RID: 581 RVA: 0x00078630 File Offset: 0x00071230
	internal unsafe static ulong a(Struct0* pStruct0_0)
	{
		return *(pStruct0_0 + 16L) - *pStruct0_0 >> 3;
	}

	// Token: 0x06000246 RID: 582 RVA: 0x00078654 File Offset: 0x00071254
	internal unsafe static void a(Struct1* pStruct1_0, a3* pA3_0, ulong ulong_0, ulong ulong_1)
	{
		allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_ = <Module>.b(pStruct1_0);
		a3** ptr = pStruct1_0 + 8L;
		a3** ptr2 = pStruct1_0 + 16L;
		<Module>.a(pStruct1_0);
		if (*pStruct1_0 != 0L)
		{
			<Module>.a(*pStruct1_0, *ptr, pAllocator<_MKL_Complex16>_);
			<Module>.a(pAllocator<_MKL_Complex16>_, *pStruct1_0, *ptr2 - *pStruct1_0 >> 4);
		}
		*pStruct1_0 = pA3_0;
		*ptr = pA3_0 + ulong_0 * 16L;
		*ptr2 = pA3_0 + ulong_1 * 16L;
	}

	// Token: 0x06000247 RID: 583 RVA: 0x000786CC File Offset: 0x000712CC
	internal unsafe static ulong a(Struct1* pStruct1_0, ulong ulong_0)
	{
		ulong num = <Module>.a(pStruct1_0);
		ulong num2 = <Module>.e(pStruct1_0);
		ulong result;
		if (num > num2 - num / 2L)
		{
			result = num2;
		}
		else
		{
			ulong num3 = num;
			ulong num4 = num3 + num3 / 2L;
			if (num4 < ulong_0)
			{
				result = ulong_0;
			}
			else
			{
				result = num4;
			}
		}
		return result;
	}

	// Token: 0x06000248 RID: 584 RVA: 0x00007664 File Offset: 0x00006A64
	internal unsafe static Struct23._Bxty* a(Struct23._Bxty* p_Bxty_0)
	{
		initblk(p_Bxty_0, 0, 16L);
		return p_Bxty_0;
	}

	// Token: 0x06000249 RID: 585 RVA: 0x0000767C File Offset: 0x00006A7C
	internal unsafe static void bb()
	{
		<Module>.b((sbyte*)(&<Module>.e2));
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00007694 File Offset: 0x00006A94
	internal unsafe static ulong a(allocator<char>* pAllocator<char>_0)
	{
		return -1L;
	}

	// Token: 0x0600024B RID: 587 RVA: 0x000076AC File Offset: 0x00006AAC
	internal unsafe static void a(allocator<char>* pAllocator<char>_0, sbyte* pSbyte_0, ulong ulong_0)
	{
		<Module>.c(pSbyte_0, ulong_0);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x00078714 File Offset: 0x00071314
	internal unsafe static void* a(Struct15* pStruct15_0, uint uint_0)
	{
		<Module>.d(pStruct15_0);
		if ((uint_0 & 1U) != 0U)
		{
			<Module>.a(pStruct15_0, 24UL);
		}
		return pStruct15_0;
	}

	// Token: 0x0600024D RID: 589 RVA: 0x00078740 File Offset: 0x00071340
	internal unsafe static void* a(Struct20* pStruct20_0, uint uint_0)
	{
		<Module>.c(pStruct20_0);
		if ((uint_0 & 1U) != 0U)
		{
			<Module>.a(pStruct20_0, 24UL);
		}
		return pStruct20_0;
	}

	// Token: 0x0600024E RID: 590 RVA: 0x0007876C File Offset: 0x0007136C
	internal unsafe static void* a(Struct1* pStruct1_0, uint uint_0)
	{
		<Module>.d(pStruct1_0);
		if ((uint_0 & 1U) != 0U)
		{
			<Module>.a(pStruct1_0, 24UL);
		}
		return pStruct1_0;
	}

	// Token: 0x0600024F RID: 591 RVA: 0x000076C0 File Offset: 0x00006AC0
	internal unsafe static double* c(double* pDouble_0)
	{
		return pDouble_0;
	}

	// Token: 0x06000250 RID: 592 RVA: 0x000076D0 File Offset: 0x00006AD0
	internal unsafe static void a(allocator<double>* pAllocator<double>_0, double* pDouble_0, double* pDouble_1)
	{
		*<Module>.a(8UL, pDouble_0) = *<Module>.c(pDouble_1);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x000076F0 File Offset: 0x00006AF0
	internal unsafe static a3* a(a3* pA3_0)
	{
		return pA3_0;
	}

	// Token: 0x06000252 RID: 594 RVA: 0x00007700 File Offset: 0x00006B00
	internal unsafe static void a(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0, a3* pA3_0, a3* pA3_1)
	{
		cpblk(<Module>.a(16UL, pA3_0), <Module>.a(pA3_1), 16);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x00007720 File Offset: 0x00006B20
	internal unsafe static tuple<>* a(tuple<>* pTuple<>_0, _Exact_args_t _Exact_args_t_0)
	{
		return pTuple<>_0;
	}

	// Token: 0x06000254 RID: 596 RVA: 0x00007730 File Offset: 0x00006B30
	internal unsafe static _Tuple_val<int>* a(_Tuple_val<int>* p_Tuple_val<int>_0, int* pInt_0)
	{
		*p_Tuple_val<int>_0 = *<Module>.b(pInt_0);
		return p_Tuple_val<int>_0;
	}

	// Token: 0x06000255 RID: 597 RVA: 0x00007748 File Offset: 0x00006B48
	internal unsafe static Struct15* b(Struct15* pStruct15_0)
	{
		return pStruct15_0;
	}

	// Token: 0x06000256 RID: 598 RVA: 0x00078798 File Offset: 0x00071398
	internal unsafe static void a(Struct36* pStruct36_0, Struct15* pStruct15_0)
	{
		<Module>.a(*(pStruct36_0 + 16L), <Module>.a(*(pStruct36_0 + 8L)), <Module>.a(pStruct15_0));
		*(pStruct36_0 + 8L) = *(pStruct36_0 + 8L) + 24L;
	}

	// Token: 0x06000257 RID: 599 RVA: 0x0000DBE8 File Offset: 0x0000CFE8
	internal unsafe static void a(Struct30* pStruct30_0, Struct15* pStruct15_0)
	{
		<Module>.c(<Module>.a(24UL, pStruct15_0));
	}

	// Token: 0x06000258 RID: 600 RVA: 0x00007758 File Offset: 0x00006B58
	internal unsafe static Struct20* c(Struct20* pStruct20_0)
	{
		return pStruct20_0;
	}

	// Token: 0x06000259 RID: 601 RVA: 0x000787F0 File Offset: 0x000713F0
	internal unsafe static void a(Struct37* pStruct37_0, Struct20* pStruct20_0)
	{
		<Module>.a(*(pStruct37_0 + 16L), <Module>.a(*(pStruct37_0 + 8L)), <Module>.a(pStruct20_0));
		*(pStruct37_0 + 8L) = *(pStruct37_0 + 8L) + 24L;
	}

	// Token: 0x0600025A RID: 602 RVA: 0x0000E4FC File Offset: 0x0000D8FC
	internal unsafe static void a(Struct25* pStruct25_0, Struct20* pStruct20_0)
	{
		<Module>.a(<Module>.a(24UL, pStruct20_0));
	}

	// Token: 0x0600025B RID: 603 RVA: 0x00007768 File Offset: 0x00006B68
	internal unsafe static Struct20* b(Struct20* pStruct20_0)
	{
		return pStruct20_0;
	}

	// Token: 0x0600025C RID: 604 RVA: 0x0001156C File Offset: 0x0001096C
	internal unsafe static void a(Struct25* pStruct25_0, Struct20* pStruct20_0, Struct20* pStruct20_1)
	{
		<Module>.a(<Module>.a(24UL, pStruct20_0), <Module>.b(pStruct20_1));
	}

	// Token: 0x0600025D RID: 605 RVA: 0x00007778 File Offset: 0x00006B78
	internal unsafe static Struct1* c(Struct1* pStruct1_0)
	{
		return pStruct1_0;
	}

	// Token: 0x0600025E RID: 606 RVA: 0x00078848 File Offset: 0x00071448
	internal unsafe static void a(Struct38* pStruct38_0, Struct1* pStruct1_0)
	{
		<Module>.a(*(pStruct38_0 + 16L), <Module>.a(*(pStruct38_0 + 8L)), <Module>.b(pStruct1_0));
		*(pStruct38_0 + 8L) = *(pStruct38_0 + 8L) + 24L;
	}

	// Token: 0x0600025F RID: 607 RVA: 0x0000DC04 File Offset: 0x0000D004
	internal unsafe static void a(Struct31* pStruct31_0, Struct1* pStruct1_0)
	{
		<Module>.a(<Module>.a(24UL, pStruct1_0));
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00006E54 File Offset: 0x00006254
	internal unsafe static complex<double>* a(complex<double>* pComplex<double>_0)
	{
		return pComplex<double>_0;
	}

	// Token: 0x06000261 RID: 609 RVA: 0x000788A0 File Offset: 0x000714A0
	internal unsafe static void a(Struct21* pStruct21_0, complex<double>* pComplex<double>_0)
	{
		complex<double>* pComplex<double>_ = <Module>.a(16UL, pComplex<double>_0);
		double num = 0.0;
		double num2 = 0.0;
		<Module>.a(pComplex<double>_, ref num2, ref num);
	}

	// Token: 0x06000262 RID: 610 RVA: 0x00007788 File Offset: 0x00006B88
	internal unsafe static double* b(double* pDouble_0)
	{
		return pDouble_0;
	}

	// Token: 0x06000263 RID: 611 RVA: 0x000788DC File Offset: 0x000714DC
	internal unsafe static void a(Struct8* pStruct8_0, double* pDouble_0)
	{
		<Module>.a(*(pStruct8_0 + 16L), <Module>.c(*(pStruct8_0 + 8L)), <Module>.a(pDouble_0));
		*(pStruct8_0 + 8L) = *(pStruct8_0 + 8L) + 8L;
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00007798 File Offset: 0x00006B98
	internal unsafe static a3* c(a3* pA3_0)
	{
		return pA3_0;
	}

	// Token: 0x06000265 RID: 613 RVA: 0x00078934 File Offset: 0x00071534
	internal unsafe static void a(Struct9* pStruct9_0, a3* pA3_0)
	{
		<Module>.a(*(pStruct9_0 + 16L), <Module>.a(*(pStruct9_0 + 8L)), <Module>.a(pA3_0));
		*(pStruct9_0 + 8L) = *(pStruct9_0 + 8L) + 16L;
	}

	// Token: 0x06000266 RID: 614 RVA: 0x000077A8 File Offset: 0x00006BA8
	internal unsafe static a3* b(a3* pA3_0)
	{
		return pA3_0;
	}

	// Token: 0x06000267 RID: 615 RVA: 0x000077B8 File Offset: 0x00006BB8
	internal unsafe static void a(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0, a3* pA3_0, a3* pA3_1)
	{
		cpblk(<Module>.a(16UL, pA3_0), <Module>.b(pA3_1), 16);
	}

	// Token: 0x06000268 RID: 616 RVA: 0x000077D8 File Offset: 0x00006BD8
	internal unsafe static Struct1** b(Struct1** ppStruct1_0)
	{
		return ppStruct1_0;
	}

	// Token: 0x06000269 RID: 617 RVA: 0x00010FBC File Offset: 0x000103BC
	internal unsafe static Struct1* a(Struct1* pStruct1_0, ulong ulong_0, Struct1* pStruct1_1, Struct31* pStruct31_0)
	{
		Struct1* ptr = <Module>.a(<Module>.b(ref pStruct1_0));
		Struct38 @struct;
		<Module>.a(ref @struct, pStruct1_1, pStruct31_0);
		Struct1* result;
		try
		{
			while (ulong_0 != 0UL)
			{
				<Module>.a(ref @struct, ptr);
				ptr += 24L / (long)sizeof(Struct1);
				ulong_0 -= 1UL;
			}
			result = <Module>.b(ref @struct);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&@struct));
			throw;
		}
		<Module>.a(ref @struct);
		return result;
	}

	// Token: 0x0600026A RID: 618 RVA: 0x00007448 File Offset: 0x00006848
	internal unsafe static Struct1* a(Struct1** ppStruct1_0)
	{
		return *ppStruct1_0;
	}

	// Token: 0x0600026B RID: 619 RVA: 0x0007898C File Offset: 0x0007158C
	internal unsafe static Struct1* a(Struct1* pStruct1_0, ulong ulong_0, Struct1* pStruct1_1)
	{
		while (ulong_0 != 0UL)
		{
			<Module>.b(pStruct1_1, pStruct1_0);
			pStruct1_1 += 24L / (long)sizeof(Struct1);
			pStruct1_0 += 24L / (long)sizeof(Struct1);
			ulong_0 -= 1UL;
		}
		return pStruct1_1;
	}

	// Token: 0x0600026C RID: 620 RVA: 0x000077E8 File Offset: 0x00006BE8
	internal unsafe static double* b(double* pDouble_0)
	{
		return pDouble_0;
	}

	// Token: 0x0600026D RID: 621 RVA: 0x0000DC20 File Offset: 0x0000D020
	internal unsafe static complex<double>* a(Struct21* pStruct21_0, ulong* pUlong_0)
	{
		return <Module>.a(pStruct21_0, *pUlong_0);
	}

	// Token: 0x0600026E RID: 622 RVA: 0x000077F8 File Offset: 0x00006BF8
	internal unsafe static ulong a(Struct21* pStruct21_0)
	{
		return 1152921504606846975L;
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00007810 File Offset: 0x00006C10
	internal unsafe static Struct31* a(Struct40* pStruct40_0)
	{
		return pStruct40_0;
	}

	// Token: 0x06000270 RID: 624 RVA: 0x00007820 File Offset: 0x00006C20
	internal unsafe static ulong a(Struct31* pStruct31_0)
	{
		return 768614336404564650L;
	}

	// Token: 0x06000271 RID: 625 RVA: 0x00007820 File Offset: 0x00006C20
	internal unsafe static ulong a(Struct30* pStruct30_0)
	{
		return 768614336404564650L;
	}

	// Token: 0x06000272 RID: 626 RVA: 0x00007820 File Offset: 0x00006C20
	internal unsafe static ulong a(Struct25* pStruct25_0)
	{
		return 768614336404564650L;
	}

	// Token: 0x06000273 RID: 627 RVA: 0x00008768 File Offset: 0x00007B68
	internal unsafe static Struct30* b(Struct18* pStruct18_0)
	{
		return <Module>.a(pStruct18_0);
	}

	// Token: 0x06000274 RID: 628 RVA: 0x000789D4 File Offset: 0x000715D4
	internal unsafe static ulong a(Struct18* pStruct18_0)
	{
		return (*(pStruct18_0 + 16L) - *pStruct18_0) / 24L;
	}

	// Token: 0x06000275 RID: 629 RVA: 0x0000DC38 File Offset: 0x0000D038
	internal unsafe static Struct15* a(Struct30* pStruct30_0, ulong ulong_0)
	{
		return <Module>.h(<Module>.c(ulong_0));
	}

	// Token: 0x06000276 RID: 630 RVA: 0x00078A00 File Offset: 0x00071600
	internal unsafe static ulong a(Struct15* pStruct15_0)
	{
		return (*(pStruct15_0 + 16L) - *pStruct15_0) / 24L;
	}

	// Token: 0x06000277 RID: 631 RVA: 0x0000DC54 File Offset: 0x0000D054
	internal unsafe static Struct20* a(Struct25* pStruct25_0, ulong ulong_0)
	{
		return <Module>.h(<Module>.c(ulong_0));
	}

	// Token: 0x06000278 RID: 632 RVA: 0x00078A2C File Offset: 0x0007162C
	internal unsafe static ulong a(Struct20* pStruct20_0)
	{
		return (*(pStruct20_0 + 16L) - *pStruct20_0) / 24L;
	}

	// Token: 0x06000279 RID: 633 RVA: 0x00078A58 File Offset: 0x00071658
	internal unsafe static void b(Struct20* pStruct20_0, ulong ulong_0)
	{
		Struct31* pStruct31_ = <Module>.d(pStruct20_0);
		Struct1** ptr = pStruct20_0 + 8L;
		Struct1** ptr2 = pStruct20_0 + 16L;
		if (ulong_0 > <Module>.b(pStruct20_0))
		{
			<Module>.bd();
		}
		ulong ulong_ = <Module>.a(pStruct20_0, ulong_0);
		if (*pStruct20_0 != 0L)
		{
			<Module>.a(*pStruct20_0, *ptr, pStruct31_);
			<Module>.a(pStruct31_, *pStruct20_0, (*ptr2 - *pStruct20_0) / 24L);
			*pStruct20_0 = 0L;
			*ptr = 0L;
			*ptr2 = 0L;
		}
		<Module>.a(pStruct20_0, ulong_);
	}

	// Token: 0x0600027A RID: 634 RVA: 0x0000FF5C File Offset: 0x0000F35C
	internal unsafe static void c(Struct20* pStruct20_0)
	{
		<Module>.b(pStruct20_0);
	}

	// Token: 0x0600027B RID: 635 RVA: 0x0000DC70 File Offset: 0x0000D070
	internal unsafe static Struct1* a(Struct31* pStruct31_0, ulong ulong_0)
	{
		return <Module>.h(<Module>.c(ulong_0));
	}

	// Token: 0x0600027C RID: 636 RVA: 0x00007898 File Offset: 0x00006C98
	internal unsafe static void a(Struct31* pStruct31_0, Struct1* pStruct1_0, ulong ulong_0)
	{
		<Module>.c(pStruct1_0, ulong_0 * 24L);
	}

	// Token: 0x0600027D RID: 637 RVA: 0x00008780 File Offset: 0x00007B80
	internal unsafe static Struct21* a(Struct14* pStruct14_0)
	{
		return <Module>.a(pStruct14_0);
	}

	// Token: 0x0600027E RID: 638 RVA: 0x00078AF0 File Offset: 0x000716F0
	internal unsafe static ulong a(Struct1* pStruct1_0)
	{
		return *(pStruct1_0 + 16L) - *pStruct1_0 >> 4;
	}

	// Token: 0x0600027F RID: 639 RVA: 0x0000DC8C File Offset: 0x0000D08C
	internal unsafe static sbyte* a(allocator<char>* pAllocator<char>_0, ulong ulong_0)
	{
		return <Module>.h(<Module>.b(ulong_0));
	}

	// Token: 0x06000280 RID: 640 RVA: 0x00007748 File Offset: 0x00006B48
	internal unsafe static Struct15* a(Struct15* pStruct15_0)
	{
		return pStruct15_0;
	}

	// Token: 0x06000281 RID: 641 RVA: 0x0000E550 File Offset: 0x0000D950
	internal unsafe static void a(Struct30* pStruct30_0, Struct15* pStruct15_0, Struct15* pStruct15_1)
	{
		<Module>.a(<Module>.a(24UL, pStruct15_0), <Module>.a(pStruct15_1));
	}

	// Token: 0x06000282 RID: 642 RVA: 0x00007758 File Offset: 0x00006B58
	internal unsafe static Struct20* a(Struct20* pStruct20_0)
	{
		return pStruct20_0;
	}

	// Token: 0x06000283 RID: 643 RVA: 0x0000E574 File Offset: 0x0000D974
	internal unsafe static void a(Struct25* pStruct25_0, Struct20* pStruct20_0, Struct20* pStruct20_1)
	{
		<Module>.a(<Module>.a(24UL, pStruct20_0), <Module>.a(pStruct20_1));
	}

	// Token: 0x06000284 RID: 644 RVA: 0x00007778 File Offset: 0x00006B78
	internal unsafe static Struct1* b(Struct1* pStruct1_0)
	{
		return pStruct1_0;
	}

	// Token: 0x06000285 RID: 645 RVA: 0x0000DCA8 File Offset: 0x0000D0A8
	internal unsafe static void a(Struct31* pStruct31_0, Struct1* pStruct1_0, Struct1* pStruct1_1)
	{
		<Module>.a(<Module>.a(24UL, pStruct1_0), <Module>.b(pStruct1_1));
	}

	// Token: 0x06000286 RID: 646 RVA: 0x00007788 File Offset: 0x00006B88
	internal unsafe static double* a(double* pDouble_0)
	{
		return pDouble_0;
	}

	// Token: 0x06000287 RID: 647 RVA: 0x000078CC File Offset: 0x00006CCC
	internal unsafe static void a(allocator<double>* pAllocator<double>_0, double* pDouble_0, double* pDouble_1)
	{
		*<Module>.a(8UL, pDouble_0) = *<Module>.a(pDouble_1);
	}

	// Token: 0x06000288 RID: 648 RVA: 0x00007798 File Offset: 0x00006B98
	internal unsafe static a3* a(a3* pA3_0)
	{
		return pA3_0;
	}

	// Token: 0x06000289 RID: 649 RVA: 0x000078EC File Offset: 0x00006CEC
	internal unsafe static void a(allocator<_MKL_Complex16>* pAllocator<_MKL_Complex16>_0, a3* pA3_0, a3* pA3_1)
	{
		cpblk(<Module>.a(16UL, pA3_0), <Module>.a(pA3_1), 16);
	}

	// Token: 0x0600028A RID: 650 RVA: 0x00078B14 File Offset: 0x00071714
	internal unsafe static void a(Struct38* pStruct38_0, Struct1* pStruct1_0)
	{
		<Module>.a(*(pStruct38_0 + 16L), <Module>.a(*(pStruct38_0 + 8L)), <Module>.a(pStruct1_0));
		*(pStruct38_0 + 8L) = *(pStruct38_0 + 8L) + 24L;
	}

	// Token: 0x0600028B RID: 651 RVA: 0x0000790C File Offset: 0x00006D0C
	internal static ulong c(ulong ulong_0)
	{
		if (ulong_0 > 768614336404564650L)
		{
			<Module>.bz();
		}
		return ulong_0 * 24L;
	}

	// Token: 0x0600028C RID: 652 RVA: 0x00007940 File Offset: 0x00006D40
	internal static ulong b(ulong ulong_0)
	{
		return ulong_0;
	}

	// Token: 0x0600028D RID: 653 RVA: 0x00007080 File Offset: 0x00006480
	internal unsafe static Struct21* a(Struct27* pStruct27_0)
	{
		return pStruct27_0;
	}

	// Token: 0x0600028E RID: 654 RVA: 0x00007954 File Offset: 0x00006D54
	internal unsafe static Struct30* a(Struct24* pStruct24_0)
	{
		return pStruct24_0;
	}

	// Token: 0x0600028F RID: 655 RVA: 0x00078B6C File Offset: 0x0007176C
	internal unsafe static void b(Struct20* pStruct20_0)
	{
		Struct31* pStruct31_ = <Module>.d(pStruct20_0);
		Struct1** ptr = pStruct20_0 + 8L;
		Struct1** ptr2 = pStruct20_0 + 16L;
		<Module>.a(pStruct20_0);
		if (*pStruct20_0 != 0L)
		{
			<Module>.a(*pStruct20_0, *ptr, pStruct31_);
			<Module>.a(pStruct31_, *pStruct20_0, (*ptr2 - *pStruct20_0) / 24L);
			*pStruct20_0 = 0L;
			*ptr = 0L;
			*ptr2 = 0L;
		}
	}

	// Token: 0x06000290 RID: 656 RVA: 0x00078BEC File Offset: 0x000717EC
	internal unsafe static void a(Struct20* pStruct20_0, ulong ulong_0)
	{
		Struct1** ptr = pStruct20_0 + 8L;
		Struct1** ptr2 = pStruct20_0 + 16L;
		Struct1* ptr3 = <Module>.a(<Module>.d(pStruct20_0), ref ulong_0);
		*pStruct20_0 = ptr3;
		*ptr = ptr3;
		*ptr2 = ptr3 + ulong_0 * 24UL;
	}

	// Token: 0x06000291 RID: 657 RVA: 0x00078C3C File Offset: 0x0007183C
	internal unsafe static Struct20* a(Struct20* pStruct20_0, Struct20* pStruct20_1)
	{
		_One_then_variadic_args_t one_then_variadic_args_t_;
		Struct31 @struct;
		<Module>.a(pStruct20_0, one_then_variadic_args_t_, <Module>.a(&@struct, <Module>.c(pStruct20_1)));
		ulong ulong_ = (*(pStruct20_1 + 8L) - *pStruct20_1) / 24L;
		<Module>.a(pStruct20_0, ulong_, pStruct20_1, pStruct20_1 + 8L);
		return pStruct20_0;
	}

	// Token: 0x06000292 RID: 658 RVA: 0x00078C90 File Offset: 0x00071890
	internal unsafe static Struct20* a(Struct20* pStruct20_0)
	{
		_Zero_then_variadic_args_t zero_then_variadic_args_t_;
		<Module>.a(pStruct20_0, zero_then_variadic_args_t_);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		<Module>.a(pStruct20_0, ref fake_allocator);
		return pStruct20_0;
	}

	// Token: 0x06000293 RID: 659 RVA: 0x00008798 File Offset: 0x00007B98
	internal unsafe static complex<double>* a(Struct21* pStruct21_0, ulong ulong_0)
	{
		return <Module>.h(<Module>.g(ulong_0));
	}

	// Token: 0x06000294 RID: 660 RVA: 0x00007964 File Offset: 0x00006D64
	internal unsafe static Struct1* a(Struct1* pStruct1_0)
	{
		return pStruct1_0;
	}

	// Token: 0x06000295 RID: 661 RVA: 0x0000FF70 File Offset: 0x0000F370
	internal unsafe static void a(Struct31* pStruct31_0, Struct1* pStruct1_0, Struct1* pStruct1_1)
	{
		<Module>.a(<Module>.a(24UL, pStruct1_0), <Module>.a(pStruct1_1));
	}

	// Token: 0x06000296 RID: 662 RVA: 0x000087B4 File Offset: 0x00007BB4
	internal unsafe static Struct40* a(Struct40* pStruct40_0, _One_then_variadic_args_t _One_then_variadic_args_t_0, Struct31* pStruct31_0)
	{
		<Module>.b(pStruct31_0);
		<Module>.a(pStruct40_0);
		return pStruct40_0;
	}

	// Token: 0x06000297 RID: 663 RVA: 0x00078CC0 File Offset: 0x000718C0
	internal unsafe static void a(Struct20* pStruct20_0, ulong ulong_0, Struct1** ppStruct1_0, Struct1** ppStruct1_1)
	{
		Struct31* pStruct31_ = <Module>.d(pStruct20_0);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		_Fake_proxy_ptr_impl fake_proxy_ptr_impl;
		_Fake_allocator fake_allocator2;
		<Module>.a(ref fake_proxy_ptr_impl, ref fake_allocator2, pStruct20_0);
		if (ulong_0 != null)
		{
			<Module>.a(pStruct20_0, ulong_0);
			Struct42 @struct = pStruct20_0;
			try
			{
				*(pStruct20_0 + 8L) = <Module>.a(*<Module>.a(ppStruct1_0), *<Module>.a(ppStruct1_1), *pStruct20_0, pStruct31_);
				@struct = 0L;
			}
			catch
			{
				<Module>.a(ldftn(a), (void*)(&@struct));
				throw;
			}
			<Module>.a(ref @struct);
		}
		<Module>.a(ref fake_proxy_ptr_impl);
	}

	// Token: 0x06000298 RID: 664 RVA: 0x000087D0 File Offset: 0x00007BD0
	internal unsafe static Struct40* a(Struct40* pStruct40_0, _Zero_then_variadic_args_t _Zero_then_variadic_args_t_0)
	{
		<Module>.a(pStruct40_0);
		<Module>.a(pStruct40_0);
		return pStruct40_0;
	}

	// Token: 0x06000299 RID: 665 RVA: 0x00007974 File Offset: 0x00006D74
	internal unsafe static Struct31* a(Struct31* pStruct31_0, Struct31* pStruct31_1)
	{
		return pStruct31_0;
	}

	// Token: 0x0600029A RID: 666 RVA: 0x00078D60 File Offset: 0x00071960
	internal unsafe static Struct15* a(Struct15* pStruct15_0, Struct15* pStruct15_1)
	{
		void* ptr = null;
		Struct20* ptr2 = <Module>.a(pStruct15_1 + 16L, ref ptr);
		void* ptr3 = null;
		Struct20* ptr4 = <Module>.a(pStruct15_1 + 8L, ref ptr3);
		void* ptr5 = null;
		Struct20* ptr6 = <Module>.a(pStruct15_1, ref ptr5);
		_One_then_variadic_args_t one_then_variadic_args_t_;
		<Module>.a(pStruct15_0, one_then_variadic_args_t_, <Module>.b(<Module>.b(pStruct15_1)), ref ptr6, ref ptr4, ref ptr2);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		<Module>.a(pStruct15_0, ref fake_allocator);
		<Module>.a(pStruct15_0, pStruct15_1);
		return pStruct15_0;
	}

	// Token: 0x0600029B RID: 667 RVA: 0x00078DF8 File Offset: 0x000719F8
	internal unsafe static Struct20* a(Struct20* pStruct20_0, Struct20* pStruct20_1)
	{
		void* ptr = null;
		Struct1* ptr2 = <Module>.a(pStruct20_1 + 16L, ref ptr);
		void* ptr3 = null;
		Struct1* ptr4 = <Module>.a(pStruct20_1 + 8L, ref ptr3);
		void* ptr5 = null;
		Struct1* ptr6 = <Module>.a(pStruct20_1, ref ptr5);
		_One_then_variadic_args_t one_then_variadic_args_t_;
		<Module>.a(pStruct20_0, one_then_variadic_args_t_, <Module>.a(<Module>.d(pStruct20_1)), ref ptr6, ref ptr4, ref ptr2);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		<Module>.a(pStruct20_0, ref fake_allocator);
		<Module>.a(pStruct20_0, pStruct20_1);
		return pStruct20_0;
	}

	// Token: 0x0600029C RID: 668 RVA: 0x00007984 File Offset: 0x00006D84
	internal unsafe static Struct31* b(Struct31* pStruct31_0)
	{
		return pStruct31_0;
	}

	// Token: 0x0600029D RID: 669 RVA: 0x00007994 File Offset: 0x00006D94
	internal unsafe static Struct1** a(Struct1** ppStruct1_0)
	{
		return ppStruct1_0;
	}

	// Token: 0x0600029E RID: 670 RVA: 0x00010A38 File Offset: 0x0000FE38
	internal unsafe static Struct1* a(Struct1* pStruct1_0, Struct1* pStruct1_1, Struct1* pStruct1_2, Struct31* pStruct31_0)
	{
		Struct1* ptr = <Module>.a(<Module>.b(ref pStruct1_0));
		Struct1* ptr2 = <Module>.a(<Module>.b(ref pStruct1_1));
		Struct38 @struct;
		<Module>.a(ref @struct, pStruct1_2, pStruct31_0);
		Struct1* result;
		try
		{
			while (ptr != ptr2)
			{
				<Module>.a(ref @struct, ptr);
				ptr += 24L / (long)sizeof(Struct1);
			}
			result = <Module>.b(ref @struct);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&@struct));
			throw;
		}
		<Module>.a(ref @struct);
		return result;
	}

	// Token: 0x0600029F RID: 671 RVA: 0x000079A4 File Offset: 0x00006DA4
	internal unsafe static Struct25* b(Struct25* pStruct25_0)
	{
		return pStruct25_0;
	}

	// Token: 0x060002A0 RID: 672 RVA: 0x000079B4 File Offset: 0x00006DB4
	internal unsafe static Struct20* a(Struct20** ppStruct20_0, void** ppVoid_0)
	{
		Struct20* result = *ppStruct20_0;
		*ppStruct20_0 = *ppVoid_0;
		return result;
	}

	// Token: 0x060002A1 RID: 673 RVA: 0x000087EC File Offset: 0x00007BEC
	internal unsafe static Struct26* a(Struct26* pStruct26_0, _One_then_variadic_args_t _One_then_variadic_args_t_0, Struct25* pStruct25_0, Struct20** ppStruct20_0, Struct20** ppStruct20_1, Struct20** ppStruct20_2)
	{
		<Module>.a(pStruct25_0);
		<Module>.a(pStruct26_0, *<Module>.a(ppStruct20_0), *<Module>.a(ppStruct20_1), *<Module>.a(ppStruct20_2));
		return pStruct26_0;
	}

	// Token: 0x060002A2 RID: 674 RVA: 0x00007984 File Offset: 0x00006D84
	internal unsafe static Struct31* a(Struct31* pStruct31_0)
	{
		return pStruct31_0;
	}

	// Token: 0x060002A3 RID: 675 RVA: 0x000079CC File Offset: 0x00006DCC
	internal unsafe static Struct1* a(Struct1** ppStruct1_0, void** ppVoid_0)
	{
		Struct1* result = *ppStruct1_0;
		*ppStruct1_0 = *ppVoid_0;
		return result;
	}

	// Token: 0x060002A4 RID: 676 RVA: 0x00008820 File Offset: 0x00007C20
	internal unsafe static Struct40* a(Struct40* pStruct40_0, _One_then_variadic_args_t _One_then_variadic_args_t_0, Struct31* pStruct31_0, Struct1** ppStruct1_0, Struct1** ppStruct1_1, Struct1** ppStruct1_2)
	{
		<Module>.b(pStruct31_0);
		<Module>.a(pStruct40_0, *<Module>.a(ppStruct1_0), *<Module>.a(ppStruct1_1), *<Module>.a(ppStruct1_2));
		return pStruct40_0;
	}

	// Token: 0x060002A5 RID: 677 RVA: 0x000620DB File Offset: 0x0005ACDB
	internal unsafe static Struct41* a(Struct41* pStruct41_0)
	{
		*pStruct41_0 = 0L;
		*(pStruct41_0 + 8L) = 0L;
		*(pStruct41_0 + 16L) = 0L;
		return pStruct41_0;
	}

	// Token: 0x060002A6 RID: 678 RVA: 0x0000F904 File Offset: 0x0000ED04
	internal unsafe static void a(Struct42* pStruct42_0)
	{
		if (*pStruct42_0 != 0L)
		{
			<Module>.b(*pStruct42_0);
		}
	}

	// Token: 0x060002A7 RID: 679 RVA: 0x0000E5D4 File Offset: 0x0000D9D4
	internal unsafe static void a(Struct20* pStruct20_0, ulong ulong_0)
	{
		if (ulong_0 > <Module>.b(pStruct20_0))
		{
			<Module>.bd();
		}
		<Module>.a(pStruct20_0, ulong_0);
	}

	// Token: 0x060002A8 RID: 680 RVA: 0x00006BFC File Offset: 0x00005FFC
	internal unsafe static Struct31* a(Struct31* pStruct31_0)
	{
		return pStruct31_0;
	}

	// Token: 0x060002A9 RID: 681 RVA: 0x000079A4 File Offset: 0x00006DA4
	internal unsafe static Struct25* a(Struct25* pStruct25_0)
	{
		return pStruct25_0;
	}

	// Token: 0x060002AA RID: 682 RVA: 0x0000705C File Offset: 0x0000645C
	internal unsafe static Struct20** a(Struct20** ppStruct20_0)
	{
		return ppStruct20_0;
	}

	// Token: 0x060002AB RID: 683 RVA: 0x000077D8 File Offset: 0x00006BD8
	internal unsafe static Struct1** a(Struct1** ppStruct1_0)
	{
		return ppStruct1_0;
	}

	// Token: 0x060002AC RID: 684 RVA: 0x00062192 File Offset: 0x0005AD92
	internal unsafe static Struct41* a(Struct41* pStruct41_0, Struct1* pStruct1_0, Struct1* pStruct1_1, Struct1* pStruct1_2)
	{
		*pStruct41_0 = pStruct1_0;
		*(pStruct41_0 + 8L) = pStruct1_1;
		*(pStruct41_0 + 16L) = pStruct1_2;
		return pStruct41_0;
	}

	// Token: 0x060002AD RID: 685 RVA: 0x00062192 File Offset: 0x0005AD92
	internal unsafe static Struct35* a(Struct35* pStruct35_0, Struct20* pStruct20_0, Struct20* pStruct20_1, Struct20* pStruct20_2)
	{
		*pStruct35_0 = pStruct20_0;
		*(pStruct35_0 + 8L) = pStruct20_1;
		*(pStruct35_0 + 16L) = pStruct20_2;
		return pStruct35_0;
	}

	// Token: 0x060002AE RID: 686 RVA: 0x00006810 File Offset: 0x00005C10
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool ba()
	{
		return 0;
	}

	// Token: 0x060002AF RID: 687 RVA: 0x00006A40 File Offset: 0x00005E40
	internal unsafe static int f(double double_0)
	{
		return <Module>.a(&double_0);
	}

	// Token: 0x060002B0 RID: 688 RVA: 0x000067C8 File Offset: 0x00005BC8
	internal unsafe static void* a(ulong ulong_0, void* pVoid_0, bg bg_0)
	{
		return pVoid_0;
	}

	// Token: 0x060002B1 RID: 689 RVA: 0x00078E90 File Offset: 0x00071A90
	internal unsafe static int* d(double* pDouble_0, double* pDouble_1, int* pInt_0)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		int* result;
		try
		{
			int num = *pInt_0;
			if (num > 1073741824)
			{
				<Module>.a(1);
			}
			if (pDouble_0 != null)
			{
				goto IL_58;
			}
			result = null;
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
		return result;
		IL_58:
		try
		{
			int num;
			int num2;
			int num3;
			if ((double)(num % 2) == 0.0)
			{
				num2 = 2;
				num3 = num / 2 - 1;
			}
			else
			{
				num2 = 1;
				num3 = (num - 1) / 2;
			}
			ulong num4 = (ulong)((long)num);
			double* ptr = <Module>.b((num4 > 2305843009213693951UL) ? ulong.MaxValue : (num4 * 8UL));
			for (int i = 0; i < num; i++)
			{
				ptr[(long)i * 8L / 8L] = pDouble_0[0L / 8L];
				int j;
				for (j = 1; j <= num3; j++)
				{
					double double_ = 6.283185307179586 * (double)i * (double)j / (double)num;
					bs bs = <Module>.d(double_);
					*(ref bs + 8) = <Module>.e(double_);
					ptr[(long)i * 8L / 8L] = ptr[(long)i * 8L / 8L] + (pDouble_0[(long)j * 16L / 8L] * bs - (pDouble_0 + (long)j * 16L / 8L)[8L / 8L] * *(ref bs + 8));
					double_ = 6.283185307179586 * (double)i * (double)(num - j) / (double)num;
					bs = <Module>.d(double_);
					*(ref bs + 8) = <Module>.e(double_);
					ptr[(long)i * 8L / 8L] = ptr[(long)i * 8L / 8L] + (pDouble_0[(long)j * 16L / 8L] * bs + (pDouble_0 + (long)j * 16L / 8L)[8L / 8L] * *(ref bs + 8));
				}
				if (num2 == 2)
				{
					double double_ = 3.141592653589793 * (double)i;
					bs bs = <Module>.d(double_);
					*(ref bs + 8) = <Module>.e(double_);
					ptr[(long)i * 8L / 8L] = ptr[(long)i * 8L / 8L] + (pDouble_0[(long)j * 16L / 8L] * bs - (pDouble_0 + (long)j * 16L / 8L)[8L / 8L] * *(ref bs + 8));
				}
			}
			for (int i = 0; i < num; i++)
			{
				pDouble_1[(long)i * 8L / 8L] = ptr[(long)i * 8L / 8L];
			}
			<Module>.b((void*)ptr);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
		return pInt_0;
	}

	// Token: 0x060002B2 RID: 690 RVA: 0x00016958 File Offset: 0x00015D58
	internal unsafe static int* c(double* pDouble_0, double* pDouble_1, int* pInt_0)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		try
		{
			int num = 0;
			int num2 = 1;
			for (int i = 1; i <= 30; i++)
			{
				num2 *= 2;
				if (num2 == *pInt_0)
				{
					num = 3;
					break;
				}
			}
			if (num == 3)
			{
				<Module>.b(pDouble_0, pDouble_1, pInt_0);
			}
			else
			{
				<Module>.d(pDouble_0, pDouble_1, pInt_0);
			}
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
		return pInt_0;
	}

	// Token: 0x060002B3 RID: 691 RVA: 0x0007918C File Offset: 0x00071D8C
	internal unsafe static int* b(double* pDouble_0, double* pDouble_1, int* pInt_0)
	{
		<Module>.bv();
		a5 a;
		<Module>.a(ref a, <Module>.p());
		int* result;
		try
		{
			int num = *pInt_0;
			if (num > 1073741824)
			{
				<Module>.a(1);
			}
			if (pDouble_0 != null)
			{
				goto IL_57;
			}
			result = null;
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
		return result;
		IL_57:
		int* result2;
		try
		{
			if (pDouble_1 != null)
			{
				goto IL_89;
			}
			result2 = null;
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
		return result2;
		IL_89:
		try
		{
			int num;
			int num2;
			int num3;
			int num4;
			if ((double)(num % 2) == 0.0)
			{
				num2 = 2;
				num3 = num / 2 - 1;
				num4 = num / 2 + 1;
			}
			else
			{
				num2 = 1;
				num3 = (num - 1) / 2;
				num4 = (num + 1) / 2;
			}
			ulong num5 = (ulong)((long)num4);
			bs* ptr = <Module>.b((num5 > 1152921504606846975UL) ? ulong.MaxValue : (num5 * 16UL));
			int i;
			for (i = 0; i <= num3; i++)
			{
				*(double*)(ptr + (long)i * 16L / (long)sizeof(bs)) = 0.0;
				*(double*)(ptr + (long)i * 16L / (long)sizeof(bs) + 8L / (long)sizeof(bs)) = 0.0;
				for (int j = 0; j < num; j++)
				{
					double double_ = 6.283185307179586 * (double)j * (double)i / (double)num;
					bs bs = <Module>.d(double_);
					*(ref bs + 8) = -<Module>.e(double_);
					*(double*)(ptr + (long)i * 16L / (long)sizeof(bs)) = *(double*)(ptr + (long)i * 16L / (long)sizeof(bs)) + pDouble_0[(long)j * 8L / 8L] * bs;
					*(double*)(ptr + (long)i * 16L / (long)sizeof(bs) + 8L / (long)sizeof(bs)) = *(double*)(ptr + (long)i * 16L / (long)sizeof(bs) + 8L / (long)sizeof(bs)) + pDouble_0[(long)j * 8L / 8L] * *(ref bs + 8);
				}
			}
			if (num2 == 2)
			{
				*(double*)(ptr + (long)i * 16L / (long)sizeof(bs)) = 0.0;
				*(double*)(ptr + (long)i * 16L / (long)sizeof(bs) + 8L / (long)sizeof(bs)) = 0.0;
				for (int j = 0; j < num; j++)
				{
					double double_ = 6.283185307179586 * (double)j * (double)i / (double)num;
					bs bs = <Module>.d(double_);
					*(ref bs + 8) = -<Module>.e(double_);
					*(double*)(ptr + (long)i * 16L / (long)sizeof(bs)) = *(double*)(ptr + (long)i * 16L / (long)sizeof(bs)) + pDouble_0[(long)j * 8L / 8L] * bs;
					*(double*)(ptr + (long)i * 16L / (long)sizeof(bs) + 8L / (long)sizeof(bs)) = *(double*)(ptr + (long)i * 16L / (long)sizeof(bs) + 8L / (long)sizeof(bs)) + pDouble_0[(long)j * 8L / 8L] * *(ref bs + 8);
				}
			}
			for (int j = 0; j < num4; j++)
			{
				pDouble_1[(long)j * 16L / 8L] = *(double*)(ptr + (long)j * 16L / (long)sizeof(bs)) / (double)num;
				(pDouble_1 + (long)j * 16L / 8L)[8L / 8L] = *(double*)(ptr + (long)j * 16L / (long)sizeof(bs) + 8L / (long)sizeof(bs)) / (double)num;
			}
			<Module>.b((void*)ptr);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&a));
			throw;
		}
		<Module>.a(ref a);
		return pInt_0;
	}

	// Token: 0x060002B4 RID: 692 RVA: 0x00016CF0 File Offset: 0x000160F0
	internal unsafe static int* a(double* pDouble_0, double* pDouble_1, int* pInt_0)
	{
		int num = 0;
		int num2 = 1;
		for (int i = 1; i <= 30; i++)
		{
			num2 *= 2;
			if (num2 == *pInt_0)
			{
				num = 3;
				break;
			}
		}
		if (num == 3)
		{
			<Module>.a(pDouble_0, pDouble_1, pInt_0);
		}
		else
		{
			<Module>.b(pDouble_0, pDouble_1, pInt_0);
		}
		return pInt_0;
	}

	// Token: 0x060002B5 RID: 693 RVA: 0x00016ED0 File Offset: 0x000162D0
	internal static float b(float float_0, float float_1)
	{
		return <Module>.a(float_0, float_1);
	}

	// Token: 0x060002B6 RID: 694 RVA: 0x00016EE8 File Offset: 0x000162E8
	internal static float f(float float_0)
	{
		return <Module>.a(float_0);
	}

	// Token: 0x060002B7 RID: 695 RVA: 0x00017534 File Offset: 0x00016934
	internal static float e(float float_0)
	{
		return <Module>.c(float_0);
	}

	// Token: 0x060002B8 RID: 696 RVA: 0x00016F00 File Offset: 0x00016300
	internal static float d(float float_0)
	{
		return <Module>.b(float_0);
	}

	// Token: 0x060002B9 RID: 697 RVA: 0x00016F18 File Offset: 0x00016318
	internal unsafe static bu* a(bu* pBu_0)
	{
		*pBu_0 = 0f;
		*(pBu_0 + 4L) = 0f;
		return pBu_0;
	}

	// Token: 0x060002BA RID: 698 RVA: 0x00016F38 File Offset: 0x00016338
	internal unsafe static bu* a(bu* pBu_0, double double_0)
	{
		*pBu_0 = (float)double_0;
		*(pBu_0 + 4L) = 0f;
		return pBu_0;
	}

	// Token: 0x060002BB RID: 699 RVA: 0x00016F54 File Offset: 0x00016354
	internal unsafe static bu* a(bu* pBu_0, double double_0, double double_1)
	{
		*pBu_0 = (float)double_0;
		*(pBu_0 + 4L) = (float)double_1;
		return pBu_0;
	}

	// Token: 0x060002BC RID: 700 RVA: 0x0001754C File Offset: 0x0001694C
	internal static double a(bu bu_0)
	{
		return <Module>.a(ref bu_0);
	}

	// Token: 0x060002BD RID: 701 RVA: 0x0007955C File Offset: 0x0007215C
	internal unsafe static bu* a(bu* pBu_0, bu* pBu_1)
	{
		double num = (double)(*pBu_0) * (double)(*pBu_1) - (double)(*(pBu_0 + 4L)) * (double)(*(pBu_1 + 4L));
		*(pBu_0 + 4L) = (float)((double)(*pBu_0) * (double)(*(pBu_1 + 4L)) + (double)(*(pBu_0 + 4L)) * (double)(*pBu_1));
		*pBu_0 = (float)num;
		return pBu_0;
	}

	// Token: 0x060002BE RID: 702 RVA: 0x000795C4 File Offset: 0x000721C4
	internal unsafe static double a(bu* pBu_0)
	{
		double double_ = (double)(*pBu_0) * (double)(*pBu_0) + (double)(*(pBu_0 + 4L)) * (double)(*(pBu_0 + 4L));
		return <Module>.b(double_);
	}

	// Token: 0x060002BF RID: 703 RVA: 0x00062236 File Offset: 0x0005AE36
	internal unsafe static bw* e(bw* pBw_0)
	{
		*pBw_0 = ref <Module>.hw;
		*(pBw_0 + 8L) = 1;
		*(pBw_0 + 12L) = 1;
		return pBw_0;
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x00017008 File Offset: 0x00016408
	internal unsafe static void d(bw* pBw_0)
	{
		*pBw_0 = ref <Module>.hw;
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x000195D4 File Offset: 0x000189D4
	internal unsafe static void c(bw* pBw_0)
	{
		if (pBw_0 != null)
		{
			object obj = calli(System.Void* modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,System.UInt32), pBw_0, 1, *(*pBw_0));
		}
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x0006225A File Offset: 0x0005AE5A
	internal unsafe static void b(bw* pBw_0)
	{
		if (Interlocked.Decrement(pBw_0 + 8L) == 0)
		{
			calli(System.Void modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr), pBw_0, *(*pBw_0 + 8L));
			<Module>.a(pBw_0);
		}
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x00062287 File Offset: 0x0005AE87
	internal unsafe static void a(bw* pBw_0)
	{
		if (Interlocked.Decrement(pBw_0 + 12L) == 0)
		{
			calli(System.Void modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr), pBw_0, *(*pBw_0 + 16L));
		}
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x00079600 File Offset: 0x00072200
	internal unsafe static void* a(bw* pBw_0, uint uint_0)
	{
		void* result;
		if ((uint_0 & 2U) != 0U)
		{
			<Module>.b(pBw_0, 16UL, (ulong)(*(pBw_0 - 8L)), ldftn(d));
			if ((uint_0 & 1U) != 0U)
			{
				<Module>.b(pBw_0 - 8L, (ulong)(*(pBw_0 - 8L) * 16L + 8L));
			}
			result = pBw_0 - 8L;
		}
		else
		{
			<Module>.d(pBw_0);
			if ((uint_0 & 1U) != 0U)
			{
				<Module>.a(pBw_0, 16UL);
			}
			result = pBw_0;
		}
		return result;
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x00017044 File Offset: 0x00016444
	internal unsafe static bx* b(bx* pBx_0)
	{
		*pBx_0 = 0L;
		return pBx_0;
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x00017590 File Offset: 0x00016990
	internal unsafe static void a(bx* pBx_0)
	{
		if (*pBx_0 != 0L)
		{
			<Module>.b(*pBx_0);
		}
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x00017058 File Offset: 0x00016458
	internal unsafe static void a(bx* pBx_0, bx* pBx_1)
	{
		bw* ptr = *pBx_1;
		*pBx_1 = *pBx_0;
		*pBx_0 = ptr;
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x00007124 File Offset: 0x00006524
	internal static void a(bv bv_0, bv bv_1, bv bv_2)
	{
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x00017CB4 File Offset: 0x000170B4
	internal unsafe static by* b(by* pBy_0)
	{
		<Module>.a(pBy_0);
		try
		{
			*(pBy_0 + 16L) = -1;
		}
		catch
		{
			<Module>.a(ldftn(b), pBy_0);
			throw;
		}
		return pBy_0;
	}

	// Token: 0x060002CA RID: 714 RVA: 0x00017CFC File Offset: 0x000170FC
	internal unsafe static void a(by* pBy_0)
	{
		try
		{
			<Module>.n();
		}
		catch
		{
			<Module>.a(ldftn(b), pBy_0);
			throw;
		}
		<Module>.b(pBy_0);
	}

	// Token: 0x060002CB RID: 715 RVA: 0x00079694 File Offset: 0x00072294
	internal unsafe static void a(by* pBy_0, int int_0)
	{
		if (<Module>.b(pBy_0) != null)
		{
			aa* ptr = <Module>.a(48UL);
			aa* pAa_;
			try
			{
				pAa_ = ((ptr == null) ? null : <Module>.b(ptr));
			}
			catch
			{
				<Module>.a((void*)ptr, 48UL);
				throw;
			}
			<Module>.b(pBy_0, pAa_);
		}
		if (*(pBy_0 + 16L) != int_0)
		{
			*(pBy_0 + 16L) = int_0;
			<Module>.a(<Module>.a(pBy_0), int_0, true, true, 1, 0f, 0f);
		}
	}

	// Token: 0x060002CC RID: 716 RVA: 0x000175A8 File Offset: 0x000169A8
	internal unsafe static void b(bz* pBz_0)
	{
		<Module>.a(pBz_0 + 8L);
	}

	// Token: 0x060002CD RID: 717 RVA: 0x0007972C File Offset: 0x0007232C
	internal unsafe static void a(bu* pBu_0, float* pFloat_0, int int_0)
	{
		for (int i = 0; i < int_0; i++)
		{
			pFloat_0[(long)i * 4L / 4L] = <Module>.a(*(bu*)(pBu_0 + (long)i * 8L / (long)sizeof(bu)));
		}
	}

	// Token: 0x060002CE RID: 718 RVA: 0x00001120 File Offset: 0x00000520
	internal static void a9()
	{
		<Module>.b(ref <Module>.hu);
		<Module>.a(ldftn(a8));
	}

	// Token: 0x060002CF RID: 719 RVA: 0x0001E28C File Offset: 0x0001D68C
	internal static void a8()
	{
		<Module>.a(ref <Module>.hu);
	}

	// Token: 0x060002D0 RID: 720 RVA: 0x00079770 File Offset: 0x00072370
	internal unsafe static double a(bu* pBu_0, bu* pBu_1, bu* pBu_2)
	{
		float float_ = 0f;
		float num = *(float*)pBu_0;
		float num2 = *(float*)(pBu_0 + 4L / (long)sizeof(bu));
		float num3 = *(float*)pBu_1;
		float num4 = *(float*)(pBu_1 + 4L / (long)sizeof(bu));
		float num5 = *(float*)pBu_2;
		float num6 = *(float*)(pBu_2 + 4L / (long)sizeof(bu));
		float num7 = <Module>.e((float)((double)num - (double)num3));
		float num8 = <Module>.e((float)((double)num3 - (double)num5));
		float num9 = <Module>.e((float)((double)num5 - (double)num));
		int num10 = 0;
		if ((double)num7 < 0.002)
		{
			num10++;
		}
		if ((double)num8 < 0.002)
		{
			num10++;
		}
		if ((double)num9 < 0.002)
		{
			num10++;
		}
		float num11;
		float num12;
		float num14;
		if (num10 > 1)
		{
			num11 = 0f;
		}
		else
		{
			num12 = num;
			float num13 = num2;
			num14 = num3;
			float num15 = num4;
			float num16 = num5;
			float num17 = num6;
			if ((double)num7 < 0.002)
			{
				num14 = num5;
				num15 = num6;
				num16 = num3;
				num17 = num4;
			}
			if ((double)num8 < 0.002)
			{
				num12 = num3;
				num13 = num4;
				num14 = num;
				num15 = num2;
			}
			float num18 = (float)(((double)num15 - (double)num13) / ((double)num14 - (double)num12));
			float num19 = (float)(((double)num17 - (double)num15) / ((double)num16 - (double)num14));
			if ((double)num18 - (double)num19 == 0.0)
			{
				num11 = 0f;
			}
			else
			{
				num11 = (float)((double)(-(double)num19) * ((double)num14 + (double)num12) + (double)num18 * ((double)num14 + (double)num16) + (double)num18 * (double)num19 * ((double)num17 - (double)num13));
				num11 = (float)((double)num11 / (2.0 * ((double)num18 - (double)num19)));
				float_ = (float)(-(float)(2.0 * (double)num11 - (double)num14 - (double)num16) / (2.0 * (double)num19) + ((double)num15 + (double)num17) / 2.0);
			}
			if (<Module>.e(num11) >= 1.0 || <Module>.e(float_) > 1.0)
			{
				num11 = 0f;
			}
		}
		num12 = (float)((double)num - (double)num11);
		num14 = (float)((double)num3 - (double)num11);
		float num20 = <Module>.d((float)((double)num12 * (double)num12 + (double)num2 * (double)num2));
		float num21 = <Module>.b(num2, num12);
		float num22 = <Module>.b(num4, num14);
		float float_2 = (float)(2.0 * (double)num21 - (double)num22);
		float num23;
		if (<Module>.f(float_2) >= 0.0)
		{
			num23 = (float)((double)num11 + (double)num20);
		}
		else
		{
			num23 = (float)((double)num11 - (double)num20);
		}
		return (double)num23;
	}

	// Token: 0x060002D1 RID: 721 RVA: 0x00018508 File Offset: 0x00017908
	internal unsafe static void b(bz* pBz_0, aa* pAa_0)
	{
		bz bz;
		bz* pBz_ = <Module>.a(ref bz, pAa_0);
		try
		{
			<Module>.a(pBz_, pBz_0);
		}
		catch
		{
			<Module>.a(ldftn(b), (void*)(&bz));
			throw;
		}
		<Module>.b(ref bz);
	}

	// Token: 0x060002D2 RID: 722 RVA: 0x000799E0 File Offset: 0x000725E0
	internal unsafe static void a(bu* pBu_0, bu* pBu_1, int int_0)
	{
		for (int i = 0; i < int_0; i++)
		{
			cpblk(pBu_1 + (long)i * 8L / (long)sizeof(bu), pBu_0, 8);
		}
	}

	// Token: 0x060002D3 RID: 723 RVA: 0x00079A10 File Offset: 0x00072610
	internal unsafe static void a(float* pFloat_0, float* pFloat_1, int int_0)
	{
		for (int i = 0; i < int_0; i++)
		{
			pFloat_1[(long)i * 4L / 4L] = *pFloat_0;
		}
	}

	// Token: 0x060002D4 RID: 724 RVA: 0x00079A3C File Offset: 0x0007263C
	internal unsafe static void a(bu* pBu_0, bu* pBu_1, int int_0)
	{
		for (int i = 0; i < int_0; i++)
		{
			<Module>.a(pBu_1 + (long)i * 8L / (long)sizeof(bu), pBu_0 + (long)i * 8L / (long)sizeof(bu));
		}
	}

	// Token: 0x060002D5 RID: 725 RVA: 0x00079A78 File Offset: 0x00072678
	internal unsafe static bu* c(b0* pB0_0, uint uint_0)
	{
		return *pB0_0 + (long)((ulong)uint_0 * 8UL);
	}

	// Token: 0x060002D6 RID: 726 RVA: 0x0001712C File Offset: 0x0001652C
	internal unsafe static void a(b0* pB0_0)
	{
		<Module>.b(*pB0_0);
	}

	// Token: 0x060002D7 RID: 727 RVA: 0x000622AE File Offset: 0x0005AEAE
	internal unsafe static b0* b(b0* pB0_0, uint uint_0)
	{
		*pB0_0 = 0L;
		*(pB0_0 + 8L) = 0;
		*(pB0_0 + 12L) = 0;
		<Module>.a(pB0_0, uint_0);
		return pB0_0;
	}

	// Token: 0x060002D8 RID: 728 RVA: 0x00079A98 File Offset: 0x00072698
	internal unsafe static float* b(Struct43* pStruct43_0, ulong ulong_0)
	{
		return *pStruct43_0 + ulong_0 * 4L;
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x000186F8 File Offset: 0x00017AF8
	internal unsafe static void a(Struct43* pStruct43_0, ulong ulong_0)
	{
		_Value_init_tag value_init_tag;
		<Module>.b(pStruct43_0, ulong_0, ref value_init_tag);
	}

	// Token: 0x060002DA RID: 730 RVA: 0x000181AC File Offset: 0x000175AC
	internal unsafe static void d(Struct43* pStruct43_0)
	{
		<Module>.b(pStruct43_0);
	}

	// Token: 0x060002DB RID: 731 RVA: 0x00079AB8 File Offset: 0x000726B8
	internal unsafe static Struct43* c(Struct43* pStruct43_0)
	{
		_Zero_then_variadic_args_t zero_then_variadic_args_t_;
		<Module>.a(pStruct43_0, zero_then_variadic_args_t_);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		<Module>.a(pStruct43_0, ref fake_allocator);
		return pStruct43_0;
	}

	// Token: 0x060002DC RID: 732 RVA: 0x00017158 File Offset: 0x00016558
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool b(bz* pBz_0)
	{
		return (*pBz_0 != 0L) ? 0 : 1;
	}

	// Token: 0x060002DD RID: 733 RVA: 0x00017170 File Offset: 0x00016570
	internal unsafe static aa* a(bz* pBz_0)
	{
		return *pBz_0;
	}

	// Token: 0x060002DE RID: 734 RVA: 0x000622DD File Offset: 0x0005AEDD
	internal unsafe static bz* a(bz* pBz_0)
	{
		*pBz_0 = 0L;
		<Module>.b(pBz_0 + 8L);
		return pBz_0;
	}

	// Token: 0x060002DF RID: 735 RVA: 0x00079AE8 File Offset: 0x000726E8
	internal unsafe static bu* b(Struct44* pStruct44_0, ulong ulong_0)
	{
		return *pStruct44_0 + ulong_0 * 8L;
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x00018710 File Offset: 0x00017B10
	internal unsafe static void a(Struct44* pStruct44_0, ulong ulong_0)
	{
		_Value_init_tag value_init_tag;
		<Module>.b(pStruct44_0, ulong_0, ref value_init_tag);
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x000181C0 File Offset: 0x000175C0
	internal unsafe static void d(Struct44* pStruct44_0)
	{
		<Module>.b(pStruct44_0);
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x00079B08 File Offset: 0x00072708
	internal unsafe static Struct44* c(Struct44* pStruct44_0)
	{
		_Zero_then_variadic_args_t zero_then_variadic_args_t_;
		<Module>.a(pStruct44_0, zero_then_variadic_args_t_);
		_Fake_allocator fake_allocator;
		initblk(ref fake_allocator, 0, 1L);
		<Module>.a(pStruct44_0, ref fake_allocator);
		return pStruct44_0;
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x00079B38 File Offset: 0x00072738
	internal unsafe static bz* a(bz* pBz_0, aa* pAa_0)
	{
		*pBz_0 = pAa_0;
		<Module>.b(pBz_0 + 8L);
		try
		{
			<Module>.a(pBz_0, pAa_0, pBz_0 + 8L);
		}
		catch
		{
			<Module>.a(ldftn(a), pBz_0 + 8L);
			throw;
		}
		return pBz_0;
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x00079B98 File Offset: 0x00072798
	internal unsafe static void b(Struct43* pStruct43_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		allocator<float>* pAllocator<float>_ = <Module>.a(pStruct43_0);
		float** ptr = pStruct43_0 + 8L;
		ulong num = *ptr - *pStruct43_0 >> 2;
		if (ulong_0 < num)
		{
			float* ptr2 = *pStruct43_0 + ulong_0 * 4L;
			<Module>.a(pStruct43_0, ptr2, *ptr);
			<Module>.a(ptr2, *ptr, pAllocator<float>_);
			*ptr = ptr2;
		}
		else if (ulong_0 > num)
		{
			ulong num2 = *(pStruct43_0 + 16L) - *pStruct43_0 >> 2;
			if (ulong_0 > num2)
			{
				<Module>.a(pStruct43_0, ulong_0, p_Value_init_tag_0);
			}
			else
			{
				float* ptr3 = *ptr;
				*ptr = <Module>.a(ptr3, ulong_0 - num, pAllocator<float>_);
				float* ptr4 = ptr3;
				<Module>.a(pStruct43_0, ptr4, ptr4);
			}
		}
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x00017870 File Offset: 0x00016C70
	internal unsafe static Struct45* a(Struct45* pStruct45_0, _Zero_then_variadic_args_t _Zero_then_variadic_args_t_0)
	{
		<Module>.a(pStruct45_0);
		<Module>.a(pStruct45_0);
		return pStruct45_0;
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x00079C38 File Offset: 0x00072838
	internal unsafe static void b(Struct44* pStruct44_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		Struct47* pStruct47_ = <Module>.a(pStruct44_0);
		bu** ptr = pStruct44_0 + 8L;
		ulong num = *ptr - *pStruct44_0 >> 3;
		if (ulong_0 < num)
		{
			bu* ptr2 = *pStruct44_0 + ulong_0 * 8L;
			<Module>.a(pStruct44_0, ptr2, *ptr);
			<Module>.a(ptr2, *ptr, pStruct47_);
			*ptr = ptr2;
		}
		else if (ulong_0 > num)
		{
			ulong num2 = *(pStruct44_0 + 16L) - *pStruct44_0 >> 3;
			if (ulong_0 > num2)
			{
				<Module>.a(pStruct44_0, ulong_0, p_Value_init_tag_0);
			}
			else
			{
				bu* ptr3 = *ptr;
				*ptr = <Module>.a(ptr3, ulong_0 - num, pStruct47_);
				bu* ptr4 = ptr3;
				<Module>.a(pStruct44_0, ptr4, ptr4);
			}
		}
	}

	// Token: 0x060002E7 RID: 743 RVA: 0x0001788C File Offset: 0x00016C8C
	internal unsafe static Struct46* a(Struct46* pStruct46_0, _Zero_then_variadic_args_t _Zero_then_variadic_args_t_0)
	{
		<Module>.a(pStruct46_0);
		<Module>.a(pStruct46_0);
		return pStruct46_0;
	}

	// Token: 0x060002E8 RID: 744 RVA: 0x00079CD8 File Offset: 0x000728D8
	internal unsafe static void a(b0* pB0_0, uint uint_0)
	{
		*(pB0_0 + 8L) = (int)uint_0;
		if (uint_0 > 0U)
		{
			ulong num = (ulong)uint_0;
			ulong num2 = num;
			bu* ptr = <Module>.b((num2 > 2305843009213693951UL) ? ulong.MaxValue : (num2 * 8UL));
			bu* ptr3;
			try
			{
				bu* ptr2;
				if (ptr != null)
				{
					<Module>.a((void*)ptr, 8UL, num, ldftn(a));
					ptr2 = ptr;
				}
				else
				{
					ptr2 = null;
				}
				ptr3 = ptr2;
			}
			catch
			{
				ulong num3 = num;
				ulong ulong_;
				if (num3 <= 2305843009213693951UL)
				{
					ulong_ = num3 * 8UL;
				}
				else
				{
					ulong_ = ulong.MaxValue;
				}
				<Module>.b((void*)ptr, ulong_);
				throw;
			}
			*pB0_0 = ptr3;
			*(pB0_0 + 12L) = (int)uint_0;
		}
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x00079DA4 File Offset: 0x000729A4
	internal unsafe static void b(Struct43* pStruct43_0)
	{
		allocator<float>* pAllocator<float>_ = <Module>.a(pStruct43_0);
		float** ptr = pStruct43_0 + 8L;
		float** ptr2 = pStruct43_0 + 16L;
		<Module>.a(pStruct43_0);
		if (*pStruct43_0 != 0L)
		{
			<Module>.a(*pStruct43_0, *ptr, pAllocator<float>_);
			<Module>.a(pAllocator<float>_, *pStruct43_0, *ptr2 - *pStruct43_0 >> 2);
			*pStruct43_0 = 0L;
			*ptr = 0L;
			*ptr2 = 0L;
		}
	}

	// Token: 0x060002EA RID: 746 RVA: 0x000622FC File Offset: 0x0005AEFC
	internal unsafe static void a(bz* pBz_0, bz* pBz_1)
	{
		<Module>.a(pBz_0, pBz_1);
		<Module>.a(pBz_0 + 8L, pBz_1 + 8L);
	}

	// Token: 0x060002EB RID: 747 RVA: 0x00079E1C File Offset: 0x00072A1C
	internal unsafe static void b(Struct44* pStruct44_0)
	{
		Struct47* pStruct47_ = <Module>.a(pStruct44_0);
		bu** ptr = pStruct44_0 + 8L;
		bu** ptr2 = pStruct44_0 + 16L;
		<Module>.a(pStruct44_0);
		if (*pStruct44_0 != 0L)
		{
			<Module>.a(*pStruct44_0, *ptr, pStruct47_);
			<Module>.a(pStruct47_, *pStruct44_0, *ptr2 - *pStruct44_0 >> 3);
			*pStruct44_0 = 0L;
			*ptr = 0L;
			*ptr2 = 0L;
		}
	}

	// Token: 0x060002EC RID: 748 RVA: 0x000181D4 File Offset: 0x000175D4
	internal unsafe static void a(bz* pBz_0, aa* pAa_0, bx* pBx_0)
	{
		bx bx;
		bx* pBx_ = <Module>.a(ref bx, pAa_0);
		try
		{
			<Module>.a(pBx_, pBx_0);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&bx));
			throw;
		}
		<Module>.a(ref bx);
		bv bv;
		bv bv2;
		bv bv3;
		<Module>.a(*<Module>.a(ref bv, pBz_0), *<Module>.a(ref bv2, pAa_0), *<Module>.a(ref bv3, pAa_0));
	}

	// Token: 0x060002ED RID: 749 RVA: 0x00007124 File Offset: 0x00006524
	internal unsafe static void a(float* pFloat_0, float* pFloat_1, allocator<float>* pAllocator<float>_0)
	{
	}

	// Token: 0x060002EE RID: 750 RVA: 0x00079E94 File Offset: 0x00072A94
	internal unsafe static void a(Struct43* pStruct43_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		if (ulong_0 > <Module>.c(pStruct43_0))
		{
			<Module>.a7();
		}
		allocator<float>* ptr = <Module>.a(pStruct43_0);
		float** ptr2 = pStruct43_0 + 8L;
		ulong num = *ptr2 - *pStruct43_0 >> 2;
		ulong num2 = <Module>.a(pStruct43_0, ulong_0);
		float* ptr3 = <Module>.a(ptr, ref num2);
		float* ptr4 = ptr3 + num * 4L;
		Struct43._Reallocation_guard reallocation_guard = ptr;
		*(ref reallocation_guard + 8) = ptr3;
		*(ref reallocation_guard + 16) = (long)num2;
		*(ref reallocation_guard + 24) = ptr4;
		*(ref reallocation_guard + 32) = ptr4;
		try
		{
			float** ptr5 = ref reallocation_guard + 32;
			*ptr5 = <Module>.a(ptr4, ulong_0 - num, ptr);
			<Module>.a(*pStruct43_0, *ptr2, ptr3, ptr);
			*(ref reallocation_guard + 8) = 0L;
			<Module>.a(pStruct43_0, ptr3, ulong_0, num2);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&reallocation_guard));
			throw;
		}
		<Module>.a(ref reallocation_guard);
	}

	// Token: 0x060002EF RID: 751 RVA: 0x00017E8C File Offset: 0x0001728C
	internal unsafe static float* a(float* pFloat_0, ulong ulong_0, allocator<float>* pAllocator<float>_0)
	{
		float* ptr = <Module>.a(pFloat_0);
		float* ptr2 = ptr;
		<Module>.a(ptr2, ptr2 + ulong_0 * 4UL / 4UL);
		return pFloat_0 + ulong_0 * 4UL / 4UL;
	}

	// Token: 0x060002F0 RID: 752 RVA: 0x00007124 File Offset: 0x00006524
	internal unsafe static void a(bu* pBu_0, bu* pBu_1, Struct47* pStruct47_0)
	{
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x00079F78 File Offset: 0x00072B78
	internal unsafe static void a(Struct44* pStruct44_0, ulong ulong_0, _Value_init_tag* p_Value_init_tag_0)
	{
		if (ulong_0 > <Module>.c(pStruct44_0))
		{
			<Module>.a6();
		}
		Struct47* ptr = <Module>.a(pStruct44_0);
		bu** ptr2 = pStruct44_0 + 8L;
		ulong num = *ptr2 - *pStruct44_0 >> 3;
		ulong num2 = <Module>.a(pStruct44_0, ulong_0);
		bu* ptr3 = <Module>.a(ptr, ref num2);
		bu* ptr4 = ptr3 + num * 8L;
		Struct44._Reallocation_guard reallocation_guard = ptr;
		*(ref reallocation_guard + 8) = ptr3;
		*(ref reallocation_guard + 16) = (long)num2;
		*(ref reallocation_guard + 24) = ptr4;
		*(ref reallocation_guard + 32) = ptr4;
		try
		{
			bu** ptr5 = ref reallocation_guard + 32;
			*ptr5 = <Module>.a(ptr4, ulong_0 - num, ptr);
			<Module>.a(*pStruct44_0, *ptr2, ptr3, ptr);
			*(ref reallocation_guard + 8) = 0L;
			<Module>.a(pStruct44_0, ptr3, ulong_0, num2);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&reallocation_guard));
			throw;
		}
		<Module>.a(ref reallocation_guard);
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x00017EDC File Offset: 0x000172DC
	internal unsafe static bu* a(bu* pBu_0, ulong ulong_0, Struct47* pStruct47_0)
	{
		Struct51 @struct;
		<Module>.a(ref @struct, pBu_0, pStruct47_0);
		bu* result;
		try
		{
			while (0UL < ulong_0)
			{
				<Module>.c(ref @struct);
				ulong_0 -= 1UL;
			}
			result = <Module>.b(ref @struct);
		}
		catch
		{
			<Module>.a(ldftn(a), (void*)(&@struct));
			throw;
		}
		<Module>.a(ref @struct);
		return result;
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x00017954 File Offset: 0x00016D54
	internal unsafe static void a(aa** ppAa_0, aa** ppAa_1)
	{
		aa* ptr = *<Module>.a(ppAa_0);
		*ppAa_0 = *<Module>.a(ppAa_1);
		*ppAa_1 = *<Module>.a(ref ptr);
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x000620DB File Offset: 0x0005ACDB
	internal unsafe static Struct48* a(Struct48* pStruct48_0)
	{
		*pStruct48_0 = 0L;
		*(pStruct48_0 + 8L) = 0L;
		*(pStruct48_0 + 16L) = 0L;
		return pStruct48_0;
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x0001797C File Offset: 0x00016D7C
	internal unsafe static allocator<float>* a(Struct43* pStruct43_0)
	{
		return <Module>.a(pStruct43_0);
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x00007124 File Offset: 0x00006524
	internal unsafe static void a(Struct43* pStruct43_0, float* pFloat_0, float* pFloat_1)
	{
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x00017994 File Offset: 0x00016D94
	internal unsafe static void a(allocator<float>* pAllocator<float>_0, float* pFloat_0, ulong ulong_0)
	{
		<Module>.c(pFloat_0, ulong_0 * 4L);
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x00006BFC File Offset: 0x00005FFC
	internal unsafe static allocator<float>* a(allocator<float>* pAllocator<float>_0)
	{
		return pAllocator<float>_0;
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x000620DB File Offset: 0x0005ACDB
	internal unsafe static Struct49* a(Struct49* pStruct49_0)
	{
		*pStruct49_0 = 0L;
		*(pStruct49_0 + 8L) = 0L;
		*(pStruct49_0 + 16L) = 0L;
		return pStruct49_0;
	}

	// Token: 0x060002FA RID: 762 RVA: 0x000179AC File Offset: 0x00016DAC
	internal unsafe static Struct47* a(Struct44* pStruct44_0)
	{
		return <Module>.a(pStruct44_0);
	}

	// Token: 0x060002FB RID: 763 RVA: 0x00007124 File Offset: 0x00006524
	internal unsafe static void a(Struct44* pStruct44_0, bu* pBu_0, bu* pBu_1)
	{
	}

	// Token: 0x060002FC RID: 764 RVA: 0x000179C4 File Offset: 0x00016DC4
	internal unsafe static void a(Struct47* pStruct47_0, bu* pBu_0, ulong ulong_0)
	{
		<Module>.c(pBu_0, ulong_0 * 8L);
	}

	// Token: 0x060002FD RID: 765 RVA: 0x00006BFC File Offset: 0x00005FFC
	internal unsafe static Struct47* a(Struct47* pStruct47_0)
	{
		return pStruct47_0;
	}

	// Token: 0x060002FE RID: 766 RVA: 0x00017F48 File Offset: 0x00017348
	internal unsafe static bx* a(bx* pBx_0, aa* pAa_0)
	{
		long num = (long)stackalloc byte[<Module>.o() * 1L];
		*pBx_0 = 0L;
		try
		{
			b1* ptr = <Module>.a(24UL);
			b1* ptr2;
			try
			{
				ptr2 = ((ptr == null) ? null : <Module>.a(ptr, pAa_0));
			}
			catch
			{
				<Module>.a((void*)ptr, 24UL);
				throw;
			}
			*pBx_0 = ptr2;
		}
		catch when (delegate
		{
			// Failed to create a 'catch-when' expression
			Marshal.GetExceptionCode();
			endfilter(<Module>.a(Marshal.GetExceptionPointers(), null, 0, null) != null);
		})
		{
			uint num2 = 0U;
			<Module>.a(Marshal.GetExceptionPointers(), num);
			try
			{
				try
				{
					<Module>.a(pAa_0);
					<Module>.a(null, null);
				}
				catch when (delegate
				{
					// Failed to create a 'catch-when' expression
					num2 = <Module>.a(Marshal.GetExceptionPointers());
					endfilter(num2 != 0U);
				})
				{
				}
				if (num2 != 0U)
				{
					throw;
				}
			}
			finally
			{
				<Module>.a(num, (int)num2);
			}
		}
		return pBx_0;
	}

	// Token: 0x060002FF RID: 767 RVA: 0x00007720 File Offset: 0x00006B20
	internal unsafe static bv* a(bv* pBv_0, bz* pBz_0)
	{
		return pBv_0;
	}

	// Token: 0x06000300 RID: 768 RVA: 0x00007720 File Offset: 0x00006B20
	internal unsafe static bv* a(bv* pBv_0, aa* pAa_0)
	{
		return pBv_0;
	}

	// Token: 0x06000301 RID: 769 RVA: 0x00018254 File Offset: 0x00017654
	internal unsafe static float* a(allocator<float>* pAllocator<float>_0, ulong* pUlong_0)
	{
		return <Module>.a(pAllocator<float>_0, *pUlong_0);
	}

	// Token: 0x06000302 RID: 770 RVA: 0x00018054 File Offset: 0x00017454
	internal unsafe static float* a(float* pFloat_0, float* pFloat_1, float* pFloat_2, allocator<float>* pAllocator<float>_0)
	{
		float* ptr = <Module>.b(ref pFloat_0);
		float* ptr2 = <Module>.b(ref pFloat_1);
		<Module>.a(ptr, ptr2, <Module>.a(pFloat_2));
		return pFloat_2 + (ptr2 - ptr >> 2) * 4L / 4;
	}

	// Token: 0x06000303 RID: 771 RVA: 0x000171B4 File Offset: 0x000165B4
	internal unsafe static float* b(float** ppFloat_0)
	{
		return *ppFloat_0;
	}

	// Token: 0x06000304 RID: 772 RVA: 0x000171C8 File Offset: 0x000165C8
	internal unsafe static float* a(float* pFloat_0)
	{
		return pFloat_0;
	}

	// Token: 0x06000305 RID: 773 RVA: 0x000171D8 File Offset: 0x000165D8
	internal unsafe static float* a(float* pFloat_0, float* pFloat_1)
	{
		sbyte* ptr = <Module>.a(ref pFloat_0);
		sbyte* ptr2 = <Module>.a(ref pFloat_1);
		<Module>.a(ptr, 0, ptr2 - ptr);
		return pFloat_1;
	}

	// Token: 0x06000306 RID: 774 RVA: 0x000171B4 File Offset: 0x000165B4
	internal unsafe static float* a(float** ppFloat_0)
	{
		return *ppFloat_0;
	}

	// Token: 0x06000307 RID: 775 RVA: 0x0007A05C File Offset: 0x00072C5C
	internal unsafe static void c(Struct50* pStruct50_0)
	{
		<Module>.a(*(pStruct50_0 + 16L), <Module>.a(*(pStruct50_0 + 8L)));
		*(pStruct50_0 + 8L) = *(pStruct50_0 + 8L) + 4L;
	}

	// Token: 0x06000308 RID: 776 RVA: 0x0001826C File Offset: 0x0001766C
	internal unsafe static bu* a(Struct47* pStruct47_0, ulong* pUlong_0)
	{
		return <Module>.a(pStruct47_0, *pUlong_0);
	}

	// Token: 0x06000309 RID: 777 RVA: 0x000180B8 File Offset: 0x000174B8
	internal unsafe static bu* a(bu* pBu_0, bu* pBu_1, bu* pBu_2, Struct47* pStruct47_0)
	{
		bu* ptr = <Module>.b(ref pBu_0);
		bu* ptr2 = <Module>.b(ref pBu_1);
		<Module>.a(ptr, ptr2, <Module>.a(pBu_2));
		return pBu_2 + (ptr2 - ptr >> 3) * 8L / sizeof(bu);
	}

	// Token: 0x0600030A RID: 778 RVA: 0x00017204 File Offset: 0x00016604
	internal unsafe static bu* b(bu** ppBu_0)
	{
		return *ppBu_0;
	}

	// Token: 0x0600030B RID: 779 RVA: 0x0007A0B0 File Offset: 0x00072CB0
	internal unsafe static void c(Struct51* pStruct51_0)
	{
		<Module>.a(*(pStruct51_0 + 16L), <Module>.a(*(pStruct51_0 + 8L)));
		*(pStruct51_0 + 8L) = *(pStruct51_0 + 8L) + 8L;
	}

	// Token: 0x0600030C RID: 780 RVA: 0x00017218 File Offset: 0x00016618
	internal unsafe static aa** a(aa** ppAa_0)
	{
		return ppAa_0;
	}

	// Token: 0x0600030D RID: 781 RVA: 0x0007A104 File Offset: 0x00072D04
	internal unsafe static bu* b(Struct51* pStruct51_0)
	{
		*pStruct51_0 = *(pStruct51_0 + 8L);
		return *(pStruct51_0 + 8L);
	}

	// Token: 0x0600030E RID: 782 RVA: 0x00062320 File Offset: 0x0005AF20
	internal unsafe static void a(Struct51* pStruct51_0)
	{
		<Module>.a(*pStruct51_0, *(pStruct51_0 + 8L), *(pStruct51_0 + 16L));
	}

	// Token: 0x0600030F RID: 783 RVA: 0x00062134 File Offset: 0x0005AD34
	internal unsafe static Struct51* a(Struct51* pStruct51_0, bu* pBu_0, Struct47* pStruct47_0)
	{
		*pStruct51_0 = pBu_0;
		*(pStruct51_0 + 8L) = pBu_0;
		*(pStruct51_0 + 16L) = pStruct47_0;
		return pStruct51_0;
	}

	// Token: 0x06000310 RID: 784 RVA: 0x0007A130 File Offset: 0x00072D30
	internal unsafe static float* b(Struct50* pStruct50_0)
	{
		*pStruct50_0 = *(pStruct50_0 + 8L);
		return *(pStruct50_0 + 8L);
	}

	// Token: 0x06000311 RID: 785 RVA: 0x00062341 File Offset: 0x0005AF41
	internal unsafe static void a(Struct50* pStruct50_0)
	{
		<Module>.a(*pStruct50_0, *(pStruct50_0 + 8L), *(pStruct50_0 + 16L));
	}

	// Token: 0x06000312 RID: 786 RVA: 0x000172A0 File Offset: 0x000166A0
	internal unsafe static allocator<float>* a(Struct45* pStruct45_0)
	{
		return pStruct45_0;
	}

	// Token: 0x06000313 RID: 787 RVA: 0x0007A15C File Offset: 0x00072D5C
	internal unsafe static void a(Struct43._Reallocation_guard* p_Reallocation_guard_0)
	{
		if (*(p_Reallocation_guard_0 + 8L) != 0L)
		{
			<Module>.a(*(p_Reallocation_guard_0 + 24L), *(p_Reallocation_guard_0 + 32L), *p_Reallocation_guard_0);
			<Module>.a(*p_Reallocation_guard_0, *(p_Reallocation_guard_0 + 8L), *(p_Reallocation_guard_0 + 16L));
		}
	}

	// Token: 0x06000314 RID: 788 RVA: 0x00007630 File Offset: 0x00006A30
	internal unsafe static void a7()
	{
		<Module>.c((sbyte*)(&<Module>.cr));
	}

	// Token: 0x06000315 RID: 789 RVA: 0x0007A1B8 File Offset: 0x00072DB8
	internal unsafe static void a(Struct43* pStruct43_0, float* pFloat_0, ulong ulong_0, ulong ulong_1)
	{
		allocator<float>* pAllocator<float>_ = <Module>.a(pStruct43_0);
		float** ptr = pStruct43_0 + 8L;
		float** ptr2 = pStruct43_0 + 16L;
		<Module>.a(pStruct43_0);
		if (*pStruct43_0 != 0L)
		{
			<Module>.a(*pStruct43_0, *ptr, pAllocator<float>_);
			<Module>.a(pAllocator<float>_, *pStruct43_0, *ptr2 - *pStruct43_0 >> 2);
		}
		*pStruct43_0 = pFloat_0;
		*ptr = pFloat_0 + ulong_0 * 4L;
		*ptr2 = pFloat_0 + ulong_1 * 4L;
	}

	// Token: 0x06000316 RID: 790 RVA: 0x0007A230 File Offset: 0x00072E30
	internal unsafe static ulong a(Struct43* pStruct43_0, ulong ulong_0)
	{
		ulong num = <Module>.a(pStruct43_0);
		ulong num2 = <Module>.c(pStruct43_0);
		ulong result;
		if (num > num2 - num / 2L)
		{
			result = num2;
		}
		else
		{
			ulong num3 = num;
			ulong num4 = num3 + num3 / 2L;
			if (num4 < ulong_0)
			{
				result = ulong_0;
			}
			else
			{
				result = num4;
			}
		}
		return result;
	}

	// Token: 0x06000317 RID: 791 RVA: 0x0001811C File Offset: 0x0001751C
	internal unsafe static ulong c(Struct43* pStruct43_0)
	{
		ulong num = <Module>.a(<Module>.b(pStruct43_0));
		ulong num2 = <Module>.bw();
		return *<Module>.b(ref num2, ref num);
	}

	// Token: 0x06000318 RID: 792 RVA: 0x000172B0 File Offset: 0x000166B0
	internal unsafe static Struct47* a(Struct46* pStruct46_0)
	{
		return pStruct46_0;
	}

	// Token: 0x06000319 RID: 793 RVA: 0x0007A278 File Offset: 0x00072E78
	internal unsafe static void a(Struct44._Reallocation_guard* p_Reallocation_guard_0)
	{
		if (*(p_Reallocation_guard_0 + 8L) != 0L)
		{
			<Module>.a(*(p_Reallocation_guard_0 + 24L), *(p_Reallocation_guard_0 + 32L), *p_Reallocation_guard_0);
			<Module>.a(*p_Reallocation_guard_0, *(p_Reallocation_guard_0 + 8L), *(p_Reallocation_guard_0 + 16L));
		}
	}

	// Token: 0x0600031A RID: 794 RVA: 0x00007630 File Offset: 0x00006A30
	internal unsafe static void a6()
	{
		<Module>.c((sbyte*)(&<Module>.cr));
	}

	// Token: 0x0600031B RID: 795 RVA: 0x0007A2D4 File Offset: 0x00072ED4
	internal unsafe static void a(Struct44* pStruct44_0, bu* pBu_0, ulong ulong_0, ulong ulong_1)
	{
		Struct47* pStruct47_ = <Module>.a(pStruct44_0);
		bu** ptr = pStruct44_0 + 8L;
		bu** ptr2 = pStruct44_0 + 16L;
		<Module>.a(pStruct44_0);
		if (*pStruct44_0 != 0L)
		{
			<Module>.a(*pStruct44_0, *ptr, pStruct47_);
			<Module>.a(pStruct47_, *pStruct44_0, *ptr2 - *pStruct44_0 >> 3);
		}
		*pStruct44_0 = pBu_0;
		*ptr = pBu_0 + ulong_0 * 8L;
		*ptr2 = pBu_0 + ulong_1 * 8L;
	}

	// Token: 0x0600031C RID: 796 RVA: 0x0007A34C File Offset: 0x00072F4C
	internal unsafe static ulong a(Struct44* pStruct44_0, ulong ulong_0)
	{
		ulong num = <Module>.a(pStruct44_0);
		ulong num2 = <Module>.c(pStruct44_0);
		ulong result;
		if (num > num2 - num / 2L)
		{
			result = num2;
		}
		else
		{
			ulong num3 = num;
			ulong num4 = num3 + num3 / 2L;
			if (num4 < ulong_0)
			{
				result = ulong_0;
			}
			else
			{
				result = num4;
			}
		}
		return result;
	}

	// Token: 0x0600031D RID: 797 RVA: 0x00018148 File Offset: 0x00017548
	internal unsafe static ulong c(Struct44* pStruct44_0)
	{
		ulong num = <Module>.a(<Module>.b(pStruct44_0));
		ulong num2 = <Module>.bw();
		return *<Module>.b(ref num2, ref num);
	}

	// Token: 0x0600031E RID: 798 RVA: 0x00017B6C File Offset: 0x00016F6C
	internal unsafe static void a(aa* pAa_0)
	{
		if (pAa_0 != null)
		{
			<Module>.a(pAa_0, 1U);
		}
	}

	// Token: 0x0600031F RID: 799 RVA: 0x000172C0 File Offset: 0x000166C0
	internal unsafe static float* b(float* pFloat_0)
	{
		return pFloat_0;
	}

	// Token: 0x06000320 RID: 800 RVA: 0x00017B8C File Offset: 0x00016F8C
	internal unsafe static float* a(float* pFloat_0, float* pFloat_1, float* pFloat_2)
	{
		float* ptr = <Module>.a(ref pFloat_0);
		float* ptr2 = <Module>.a(ref pFloat_1);
		ulong ulong_ = ptr2 - ptr >> 2;
		sbyte* ptr3 = ptr;
		sbyte* ptr4 = ptr2;
		ulong ulong_2 = ptr4 - ptr3;
		return <Module>.a(ptr3, *<Module>.a(ref pFloat_2), ulong_2, ulong_);
	}

	// Token: 0x06000321 RID: 801 RVA: 0x0007A394 File Offset: 0x00072F94
	internal unsafe static void a(Struct50* pStruct50_0, float* pFloat_0)
	{
		<Module>.a(*(pStruct50_0 + 16L), <Module>.a(*(pStruct50_0 + 8L)), <Module>.a(pFloat_0));
		*(pStruct50_0 + 8L) = *(pStruct50_0 + 8L) + 4L;
	}

	// Token: 0x06000322 RID: 802 RVA: 0x0007A3EC File Offset: 0x00072FEC
	internal unsafe static void a(allocator<float>* pAllocator<float>_0, float* pFloat_0)
	{
		initblk(<Module>.a(4UL, pFloat_0), 0, 4L);
	}

	// Token: 0x06000323 RID: 803 RVA: 0x000172F0 File Offset: 0x000166F0
	internal unsafe static bu* b(bu* pBu_0)
	{
		return pBu_0;
	}

	// Token: 0x06000324 RID: 804 RVA: 0x00017300 File Offset: 0x00016700
	internal unsafe static bu* a(bu* pBu_0)
	{
		return pBu_0;
	}

	// Token: 0x06000325 RID: 805 RVA: 0x00017C08 File Offset: 0x00017008
	internal unsafe static bu* a(bu* pBu_0, bu* pBu_1, bu* pBu_2)
	{
		bu* ptr = <Module>.a(ref pBu_0);
		bu* ptr2 = <Module>.a(ref pBu_1);
		ulong ulong_ = ptr2 - ptr >> 3;
		sbyte* ptr3 = ptr;
		sbyte* ptr4 = ptr2;
		ulong ulong_2 = ptr4 - ptr3;
		return <Module>.a(ptr3, *<Module>.a(ref pBu_2), ulong_2, ulong_);
	}

	// Token: 0x06000326 RID: 806 RVA: 0x00017204 File Offset: 0x00016604
	internal unsafe static bu* a(bu** ppBu_0)
	{
		return *ppBu_0;
	}

	// Token: 0x06000327 RID: 807 RVA: 0x0007A418 File Offset: 0x00073018
	internal unsafe static void a(Struct51* pStruct51_0, bu* pBu_0)
	{
		<Module>.a(*(pStruct51_0 + 16L), <Module>.a(*(pStruct51_0 + 8L)), <Module>.a(pBu_0));
		*(pStruct51_0 + 8L) = *(pStruct51_0 + 8L) + 8L;
	}

	// Token: 0x06000328 RID: 808 RVA: 0x00017310 File Offset: 0x00016710
	internal unsafe static void a(Struct47* pStruct47_0, bu* pBu_0)
	{
		<Module>.a(<Module>.a(8UL, pBu_0));
	}

	// Token: 0x06000329 RID: 809 RVA: 0x000627B8 File Offset: 0x0005B3B8
	internal unsafe static void* c(b1* pB1_0)
	{
		return 0L;
	}

	// Token: 0x0600032A RID: 810 RVA: 0x000627B8 File Offset: 0x0005B3B8
	internal unsafe static void* b(b1* pB1_0, bm* pBm_0)
	{
		return 0L;
	}

	// Token: 0x0600032B RID: 811 RVA: 0x000627B8 File Offset: 0x0005B3B8
	internal unsafe static void* a(b1* pB1_0, bm* pBm_0)
	{
		return 0L;
	}

	// Token: 0x0600032C RID: 812 RVA: 0x0001966C File Offset: 0x00018A6C
	internal unsafe static void b(b1* pB1_0)
	{
		<Module>.a(*(pB1_0 + 16L));
	}

	// Token: 0x0600032D RID: 813 RVA: 0x0001732C File Offset: 0x0001672C
	internal unsafe static b1* a(b1* pB1_0, aa* pAa_0)
	{
		<Module>.e(pB1_0);
		try
		{
			*pB1_0 = ref <Module>.hr;
			*(pB1_0 + 16L) = pAa_0;
		}
		catch
		{
			<Module>.a(ldftn(d), pB1_0);
			throw;
		}
		return pB1_0;
	}

	// Token: 0x0600032E RID: 814 RVA: 0x0001737C File Offset: 0x0001677C
	internal unsafe static ulong a(allocator<float>* pAllocator<float>_0)
	{
		return 4611686018427387903L;
	}

	// Token: 0x0600032F RID: 815 RVA: 0x00017C84 File Offset: 0x00017084
	internal unsafe static allocator<float>* b(Struct43* pStruct43_0)
	{
		return <Module>.a(pStruct43_0);
	}

	// Token: 0x06000330 RID: 816 RVA: 0x0007A470 File Offset: 0x00073070
	internal unsafe static ulong a(Struct43* pStruct43_0)
	{
		return *(pStruct43_0 + 16L) - *pStruct43_0 >> 2;
	}

	// Token: 0x06000331 RID: 817 RVA: 0x00018174 File Offset: 0x00017574
	internal unsafe static float* a(allocator<float>* pAllocator<float>_0, ulong ulong_0)
	{
		return <Module>.h(<Module>.a(ulong_0));
	}

	// Token: 0x06000332 RID: 818 RVA: 0x000173B0 File Offset: 0x000167B0
	internal unsafe static ulong a(Struct47* pStruct47_0)
	{
		return 2305843009213693951L;
	}

	// Token: 0x06000333 RID: 819 RVA: 0x00017C9C File Offset: 0x0001709C
	internal unsafe static Struct47* b(Struct44* pStruct44_0)
	{
		return <Module>.a(pStruct44_0);
	}

	// Token: 0x06000334 RID: 820 RVA: 0x0007A494 File Offset: 0x00073094
	internal unsafe static ulong a(Struct44* pStruct44_0)
	{
		return *(pStruct44_0 + 16L) - *pStruct44_0 >> 3;
	}

	// Token: 0x06000335 RID: 821 RVA: 0x00018190 File Offset: 0x00017590
	internal unsafe static bu* a(Struct47* pStruct47_0, ulong ulong_0)
	{
		return <Module>.h(<Module>.i(ulong_0));
	}

	// Token: 0x06000336 RID: 822 RVA: 0x0007A4B8 File Offset: 0x000730B8
	internal unsafe static void* a(aa* pAa_0, uint uint_0)
	{
		<Module>.a(pAa_0);
		if ((uint_0 & 1U) != 0U)
		{
			<Module>.a(pAa_0, 48UL);
		}
		return pAa_0;
	}

	// Token: 0x06000337 RID: 823 RVA: 0x0007A4E4 File Offset: 0x000730E4
	internal unsafe static void* a(b1* pB1_0, uint uint_0)
	{
		void* result;
		if ((uint_0 & 2U) != 0U)
		{
			<Module>.b(pB1_0, 24UL, (ulong)(*(pB1_0 - 8L)), ldftn(a));
			if ((uint_0 & 1U) != 0U)
			{
				<Module>.b(pB1_0 - 8L, (ulong)(*(pB1_0 - 8L) * 24L + 8L));
			}
			result = pB1_0 - 8L;
		}
		else
		{
			<Module>.a(pB1_0);
			if ((uint_0 & 1U) != 0U)
			{
				<Module>.a(pB1_0, 24UL);
			}
			result = pB1_0;
		}
		return result;
	}

	// Token: 0x06000338 RID: 824 RVA: 0x00019658 File Offset: 0x00018A58
	internal unsafe static void a(b1* pB1_0)
	{
		<Module>.d(pB1_0);
	}

	// Token: 0x06000339 RID: 825 RVA: 0x00017408 File Offset: 0x00016808
	internal unsafe static float** a(float** ppFloat_0)
	{
		return ppFloat_0;
	}

	// Token: 0x0600033A RID: 826 RVA: 0x00017418 File Offset: 0x00016818
	internal unsafe static float* a(sbyte* pSbyte_0, float* pFloat_0, ulong ulong_0, ulong ulong_1)
	{
		float* ptr = <Module>.a(ref pFloat_0);
		sbyte* ptr2 = ptr;
		<Module>.b(ptr2, pSbyte_0, ulong_0);
		return ptr2 + ulong_0;
	}

	// Token: 0x0600033B RID: 827 RVA: 0x000172C0 File Offset: 0x000166C0
	internal unsafe static float* a(float* pFloat_0)
	{
		return pFloat_0;
	}

	// Token: 0x0600033C RID: 828 RVA: 0x00017440 File Offset: 0x00016840
	internal unsafe static void a(allocator<float>* pAllocator<float>_0, float* pFloat_0, float* pFloat_1)
	{
		*<Module>.a(4UL, pFloat_0) = *<Module>.a(pFloat_1);
	}

	// Token: 0x0600033D RID: 829 RVA: 0x00017460 File Offset: 0x00016860
	internal unsafe static bu** a(bu** ppBu_0)
	{
		return ppBu_0;
	}

	// Token: 0x0600033E RID: 830 RVA: 0x00017470 File Offset: 0x00016870
	internal unsafe static bu* a(sbyte* pSbyte_0, bu* pBu_0, ulong ulong_0, ulong ulong_1)
	{
		bu* ptr = <Module>.a(ref pBu_0);
		sbyte* ptr2 = ptr;
		<Module>.b(ptr2, pSbyte_0, ulong_0);
		return ptr2 + ulong_0;
	}

	// Token: 0x0600033F RID: 831 RVA: 0x000172F0 File Offset: 0x000166F0
	internal unsafe static bu* a(bu* pBu_0)
	{
		return pBu_0;
	}

	// Token: 0x06000340 RID: 832 RVA: 0x00017498 File Offset: 0x00016898
	internal unsafe static void a(Struct47* pStruct47_0, bu* pBu_0, bu* pBu_1)
	{
		cpblk(<Module>.a(8UL, pBu_0), <Module>.a(pBu_1), 8);
	}

	// Token: 0x06000341 RID: 833 RVA: 0x000174BC File Offset: 0x000168BC
	internal static ulong a(ulong ulong_0)
	{
		if (ulong_0 > 4611686018427387903L)
		{
			<Module>.bz();
		}
		return ulong_0 * 4L;
	}

	// Token: 0x06000342 RID: 834 RVA: 0x000174EC File Offset: 0x000168EC
	internal unsafe static allocator<float>* a(Struct45* pStruct45_0)
	{
		return pStruct45_0;
	}

	// Token: 0x06000343 RID: 835 RVA: 0x000174FC File Offset: 0x000168FC
	internal unsafe static Struct47* a(Struct46* pStruct46_0)
	{
		return pStruct46_0;
	}

	// Token: 0x06000344 RID: 836 RVA: 0x00062362 File Offset: 0x0005AF62
	internal unsafe static void a(void* pVoid_0, ulong ulong_0, ulong ulong_1, method fnptr_0)
	{
		for (;;)
		{
			long num = (long)ulong_1;
			ulong_1 -= 1UL;
			if (num == 0L)
			{
				break;
			}
			object obj = calli(System.Void*(System.Void*), pVoid_0, fnptr_0);
			pVoid_0 = (void*)((byte*)pVoid_0 + ulong_0);
		}
	}

	// Token: 0x06000345 RID: 837 RVA: 0x0001719C File Offset: 0x0001659C
	internal static float c(float float_0)
	{
		return <Module>.a((double)float_0);
	}

	// Token: 0x06000346 RID: 838 RVA: 0x00001144 File Offset: 0x00000544
	internal static void a5()
	{
		<Module>.c(ref <Module>.jg);
		<Module>.a(ldftn(a4));
	}

	// Token: 0x06000347 RID: 839 RVA: 0x0001E2A4 File Offset: 0x0001D6A4
	internal static void a4()
	{
		<Module>.b(ref <Module>.jg);
	}

	// Token: 0x06000348 RID: 840 RVA: 0x00006BFC File Offset: 0x00005FFC
	internal unsafe static b8* b(b8* pB8_0)
	{
		return pB8_0;
	}

	// Token: 0x06000349 RID: 841 RVA: 0x000196DC File Offset: 0x00018ADC
	internal unsafe static void a(b8* pB8_0)
	{
		<Module>.a(ref <Module>.jg);
	}

	// Token: 0x0600034A RID: 842 RVA: 0x00001168 File Offset: 0x00000568
	internal static void a3()
	{
		<Module>.b(ref <Module>.je);
		<Module>.a(ldftn(a2));
	}

	// Token: 0x0600034B RID: 843 RVA: 0x0001E2BC File Offset: 0x0001D6BC
	internal static void a2()
	{
		<Module>.a(ref <Module>.je);
	}

	// Token: 0x0600034C RID: 844 RVA: 0x0000118C File Offset: 0x0000058C
	internal static void a1()
	{
		<Module>.a(ref <Module>.kb, 7.071068036657024E-11, 7.071068036657024E-11);
	}

	// Token: 0x0600034D RID: 845 RVA: 0x0007A578 File Offset: 0x00073178
	internal unsafe static cb* b(cb* pCb_0)
	{
		*pCb_0 = 0;
		*pCb_0 = <Module>.m();
		aq* ptr = <Module>.l();
		*(pCb_0 + 8L) = ptr;
		if (*pCb_0 != 0)
		{
			<Module>.b(ptr, 1U, null);
		}
		return pCb_0;
	}

	// Token: 0x0600034E RID: 846 RVA: 0x0006238C File Offset: 0x0005AF8C
	internal unsafe static void a(cb* pCb_0)
	{
		if (*pCb_0 != 0)
		{
			<Module>.b(*(pCb_0 + 8L), 0U, null);
		}
	}

	// Token: 0x0600034F RID: 847 RVA: 0x00001220 File Offset: 0x00000620
	internal static void a0()
	{
		<Module>.b(ref <Module>.ke);
		<Module>.a(ldftn(az));
	}

	// Token: 0x06000350 RID: 848 RVA: 0x0001E2EC File Offset: 0x0001D6EC
	internal static void az()
	{
		<Module>.a(ref <Module>.ke);
	}

	// Token: 0x06000351 RID: 849 RVA: 0x000623AE File Offset: 0x0005AFAE
	internal unsafe static cc* a(cc* pCc_0)
	{
		<Module>.a(null, 1U, null);
		return pCc_0;
	}

	// Token: 0x06000352 RID: 850 RVA: 0x00001244 File Offset: 0x00000644
	internal static void ay()
	{
		<Module>.a(ref <Module>.kg);
		<Module>.a(ldftn(ax));
	}

	// Token: 0x06000353 RID: 851 RVA: 0x000623CA File Offset: 0x0005AFCA
	internal static void ax()
	{
		<Module>.a(null, 0U, null);
	}

	// Token: 0x06000354 RID: 852 RVA: 0x0001B730 File Offset: 0x0001AB30
	internal static void a(Exception exception_0, Exception exception_1)
	{
		throw new ModuleLoadExceptionHandlerException("A nested exception occurred after the primary exception that caused the C++ module to fail to load.\n", exception_0, exception_1);
	}

	// Token: 0x06000355 RID: 853 RVA: 0x0001B10C File Offset: 0x0001A50C
	internal static void a(string string_0)
	{
		throw new ModuleLoadException(string_0);
	}

	// Token: 0x06000356 RID: 854 RVA: 0x0001B120 File Offset: 0x0001A520
	internal static void a(string string_0, Exception exception_0)
	{
		throw new ModuleLoadException(string_0, exception_0);
	}

	// Token: 0x06000357 RID: 855 RVA: 0x0001B23C File Offset: 0x0001A63C
	internal static void a(EventHandler eventHandler_0)
	{
		global::cd.b.a(eventHandler_0);
	}

	// Token: 0x06000358 RID: 856 RVA: 0x0007A5B8 File Offset: 0x000731B8
	[SecuritySafeCritical]
	internal unsafe static Guid a(ar* pAr_0)
	{
		Guid result = new Guid((uint)(*pAr_0), *(pAr_0 + 4L), *(pAr_0 + 6L), *(pAr_0 + 8L), *(pAr_0 + 9L), *(pAr_0 + 10L), *(pAr_0 + 11L), *(pAr_0 + 12L), *(pAr_0 + 13L), *(pAr_0 + 14L), *(pAr_0 + 15L));
		return result;
	}

	// Token: 0x06000359 RID: 857 RVA: 0x0007A648 File Offset: 0x00073248
	[SecurityCritical]
	internal unsafe static int a(@as** ppAs_0)
	{
		ck* ptr = null;
		int num;
		try
		{
			Guid riid = <Module>.a(ref <Module>.kj);
			ptr = (ck*)RuntimeEnvironment.GetRuntimeInterfaceAsIntPtr(<Module>.a(ref <Module>.ki), riid).ToPointer();
			goto IL_3D;
		}
		catch (Exception ex)
		{
			num = Marshal.GetHRForException(ex);
		}
		if (num < 0)
		{
			return num;
		}
		IL_3D:
		long num2 = *(*(long*)ptr + 104L);
		num = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,as**), ptr, ppAs_0, num2);
		ck* ptr2 = ptr;
		object obj = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr), ptr2, *(*(long*)ptr2 + 16L));
		return num;
	}

	// Token: 0x0600035A RID: 858 RVA: 0x0001B324 File Offset: 0x0001A724
	internal unsafe static void a(@as* pAs_0)
	{
		object obj = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr), pAs_0, *(*(long*)pAs_0 + 16L));
	}

	// Token: 0x0600035B RID: 859 RVA: 0x0001B340 File Offset: 0x0001A740
	[SecurityCritical]
	internal unsafe static AppDomain aw()
	{
		@as* ptr = null;
		int num = <Module>.a(&ptr);
		if (num >= 0)
		{
			AppDomain result;
			try
			{
				IntPtr pUnk = new IntPtr((void*)ptr);
				result = (AppDomain)Marshal.GetObjectForIUnknown(pUnk);
			}
			finally
			{
				<Module>.a(ptr);
			}
			return result;
		}
		Marshal.ThrowExceptionForHR(num);
		return null;
	}

	// Token: 0x0600035C RID: 860 RVA: 0x0001B3A0 File Offset: 0x0001A7A0
	[SecurityCritical]
	internal unsafe static void a(method fnptr_0, void* pVoid_0)
	{
		Guid riid = <Module>.a(ref <Module>.ko);
		ch* ptr = (ch*)RuntimeEnvironment.GetRuntimeInterfaceAsIntPtr(<Module>.a(ref <Module>.kp), riid).ToPointer();
		try
		{
			AppDomain appDomain = <Module>.aw();
			long num = *(*(long*)ptr + 64L);
			uint num2 = (uint)appDomain.Id;
			int num3 = calli(System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr,System.UInt32 modopt(System.Runtime.CompilerServices.IsLong),System.Int32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl) (System.Void*),System.Void*), ptr, num2, fnptr_0, pVoid_0, num);
			if (num3 < 0)
			{
				Marshal.ThrowExceptionForHR(num3);
			}
		}
		finally
		{
			ch* ptr2 = ptr;
			object obj = calli(System.UInt32 modopt(System.Runtime.CompilerServices.IsLong) modopt(System.Runtime.CompilerServices.CallConvCdecl)(System.IntPtr), ptr2, *(*(long*)ptr2 + 16L));
		}
	}

	// Token: 0x0600035D RID: 861 RVA: 0x0001B42C File Offset: 0x0001A82C
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool av()
	{
		uint num = <Module>.lx;
		if (num != 0U && num != 1U)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x0600035E RID: 862 RVA: 0x0001B460 File Offset: 0x0001A860
	[SecuritySafeCritical]
	internal unsafe static int f(void* pVoid_0)
	{
		GC.KeepAlive(int.MaxValue);
		return 0;
	}

	// Token: 0x0600035F RID: 863 RVA: 0x0007A6D0 File Offset: 0x000732D0
	[SecuritySafeCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool au()
	{
		if (<Module>.k1 == (TriBool)2)
		{
			void** ptr = (void**)(&<Module>.la);
			if (ref <Module>.la < ref <Module>.k2)
			{
				while (*(long*)ptr == 0L)
				{
					ptr += 8L / (long)sizeof(void*);
					if (ptr >= (void**)(&<Module>.k2))
					{
						goto IL_3C;
					}
				}
				<Module>.k1 = (TriBool)(-1);
				return 1;
			}
			IL_3C:
			<Module>.k1 = (TriBool)0;
			return 0;
		}
		return (<Module>.k1 == (TriBool)(-1)) ? 1 : 0;
	}

	// Token: 0x06000360 RID: 864 RVA: 0x0007A72C File Offset: 0x0007332C
	[SecuritySafeCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal unsafe static bool at()
	{
		if (<Module>.ks == (TriBool)2)
		{
			void** ptr = (void**)(&<Module>.lw);
			if (ref <Module>.lw < ref <Module>.ls)
			{
				while (*(long*)ptr == 0L)
				{
					ptr += 8L / (long)sizeof(void*);
					if (ptr >= (void**)(&<Module>.ls))
					{
						goto IL_3C;
					}
				}
				<Module>.ks = (TriBool)(-1);
				return 1;
			}
			IL_3C:
			void** ptr2 = (void**)(&<Module>.lv);
			if (ref <Module>.lv < ref <Module>.ly)
			{
				while (*(long*)ptr2 == 0L)
				{
					ptr2 += 8L / (long)sizeof(void*);
					if (ptr2 >= (void**)(&<Module>.ly))
					{
						goto IL_70;
					}
				}
				<Module>.ks = (TriBool)(-1);
				return 1;
			}
			IL_70:
			<Module>.ks = (TriBool)0;
			return 0;
		}
		return (<Module>.ks == (TriBool)(-1)) ? 1 : 0;
	}

	// Token: 0x06000361 RID: 865 RVA: 0x0001B554 File Offset: 0x0001A954
	[SecuritySafeCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool @as()
	{
		int num;
		if ((<Module>.au() != null && !<Module>.kt) || (<Module>.at() != null && !<Module>.kz && <Module>.lt == (__scrt_native_startup_state)0))
		{
			num = 1;
		}
		else
		{
			num = 0;
		}
		return (byte)num;
	}

	// Token: 0x06000362 RID: 866 RVA: 0x0001B58C File Offset: 0x0001A98C
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool ar()
	{
		return <Module>.kr;
	}

	// Token: 0x06000363 RID: 867 RVA: 0x0001B5A0 File Offset: 0x0001A9A0
	[SecurityCritical]
	internal static void aq()
	{
		<Module>.a(<Module>.lf, null);
	}

	// Token: 0x06000364 RID: 868 RVA: 0x00001268 File Offset: 0x00000668
	internal static void ap()
	{
		<Module>.kv = 0;
	}

	// Token: 0x06000365 RID: 869 RVA: 0x0000127C File Offset: 0x0000067C
	internal static void ao()
	{
		<Module>.kk = 0;
	}

	// Token: 0x06000366 RID: 870 RVA: 0x00001290 File Offset: 0x00000690
	internal static void an()
	{
		<Module>.kx = false;
	}

	// Token: 0x06000367 RID: 871 RVA: 0x000012A4 File Offset: 0x000006A4
	internal static void am()
	{
		<Module>.ky = (Progress)0;
	}

	// Token: 0x06000368 RID: 872 RVA: 0x000012B8 File Offset: 0x000006B8
	internal static void al()
	{
		<Module>.km = (Progress)0;
	}

	// Token: 0x06000369 RID: 873 RVA: 0x000012CC File Offset: 0x000006CC
	internal static void ak()
	{
		<Module>.k0 = (Progress)0;
	}

	// Token: 0x0600036A RID: 874 RVA: 0x000012E0 File Offset: 0x000006E0
	internal static void aj()
	{
		<Module>.kq = (Progress)0;
	}

	// Token: 0x0600036B RID: 875 RVA: 0x0001B784 File Offset: 0x0001AB84
	[SecuritySafeCritical]
	[DebuggerStepThrough]
	internal unsafe static void j(ce* pCe_0)
	{
		<Module>.a(pCe_0, "The C++ module failed to load during vtable initialization.\n");
		<Module>.ky = (Progress)1;
		<Module>.a((method*)(&<Module>.k8), (method*)(&<Module>.k3));
		<Module>.ky = (Progress)2;
	}

	// Token: 0x0600036C RID: 876 RVA: 0x0001B7B8 File Offset: 0x0001ABB8
	[SecuritySafeCritical]
	internal unsafe static void i(ce* pCe_0)
	{
		<Module>.a(pCe_0, "The C++ module failed to load while attempting to initialize the default appdomain.\n");
		<Module>.aq();
	}

	// Token: 0x0600036D RID: 877 RVA: 0x0001B7D8 File Offset: 0x0001ABD8
	[DebuggerStepThrough]
	[SecuritySafeCritical]
	internal unsafe static void h(ce* pCe_0)
	{
		<Module>.a(pCe_0, "The C++ module failed to load during native initialization.\n");
		<Module>.h();
		<Module>.kz = true;
		if (<Module>.av() == null)
		{
			<Module>.i();
		}
		if (<Module>.lt == (__scrt_native_startup_state)1)
		{
			<Module>.i();
		}
		if (<Module>.lt == (__scrt_native_startup_state)0)
		{
			<Module>.km = (Progress)1;
			<Module>.lt = (__scrt_native_startup_state)1;
			if (<Module>.a((method*)(&<Module>.lw), (method*)(&<Module>.ls)) != 0)
			{
				<Module>.a(<Module>.a(pCe_0));
			}
			<Module>.a((method*)(&<Module>.lv), (method*)(&<Module>.ly));
			<Module>.lt = (__scrt_native_startup_state)2;
			<Module>.kw = true;
			<Module>.km = (Progress)2;
		}
	}

	// Token: 0x0600036E RID: 878 RVA: 0x0001B868 File Offset: 0x0001AC68
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void g(ce* pCe_0)
	{
		<Module>.a(pCe_0, "The C++ module failed to load during process initialization.\n");
		<Module>.k0 = (Progress)1;
		<Module>.t();
		<Module>.a((method*)(&<Module>.la), (method*)(&<Module>.k2));
		<Module>.k0 = (Progress)2;
		<Module>.kt = true;
	}

	// Token: 0x0600036F RID: 879 RVA: 0x0001B8A8 File Offset: 0x0001ACA8
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void f(ce* pCe_0)
	{
		<Module>.a(pCe_0, "The C++ module failed to load during appdomain initialization.\n");
		<Module>.kq = (Progress)1;
		<Module>.s();
		<Module>.a((method*)(&<Module>.k5), (method*)(&<Module>.k6));
		<Module>.kq = (Progress)2;
	}

	// Token: 0x06000370 RID: 880 RVA: 0x0001B8E4 File Offset: 0x0001ACE4
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void e(ce* pCe_0)
	{
		<Module>.a(pCe_0, "The C++ module failed to load during registration for the unload events.\n");
		<Module>.a(new EventHandler(<Module>.a));
	}

	// Token: 0x06000371 RID: 881 RVA: 0x0001B910 File Offset: 0x0001AD10
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void d(ce* pCe_0)
	{
		<Module>.kx = AppDomain.CurrentDomain.IsDefaultAppDomain();
		if (<Module>.kx)
		{
			<Module>.kr = true;
		}
		void* ptr = <Module>.k();
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			while (num2 == 0)
			{
				try
				{
				}
				finally
				{
					void* ptr2 = Interlocked.CompareExchange(ref <Module>.lu, ptr, 0L);
					if (ptr2 == null)
					{
						num2 = 1;
					}
					else if (ptr2 == ptr)
					{
						num = 1;
						num2 = 1;
					}
				}
				if (num2 == 0)
				{
					<Module>.a(1000);
				}
			}
			<Module>.j(pCe_0);
			if (<Module>.kx)
			{
				<Module>.h(pCe_0);
				<Module>.g(pCe_0);
			}
			else
			{
				num3 = ((<Module>.@as() != 0) ? 1 : num3);
			}
		}
		finally
		{
			if (num == 0)
			{
				Interlocked.Exchange(ref <Module>.lu, 0L);
			}
		}
		if (num3 != 0)
		{
			<Module>.i(pCe_0);
		}
		<Module>.f(pCe_0);
		<Module>.kv = 1;
		<Module>.e(pCe_0);
	}

	// Token: 0x06000372 RID: 882 RVA: 0x0001B5BC File Offset: 0x0001A9BC
	[SecurityCritical]
	internal static void ai()
	{
		<Module>.r();
	}

	// Token: 0x06000373 RID: 883 RVA: 0x0001B5D0 File Offset: 0x0001A9D0
	[SecurityCritical]
	internal unsafe static int e(void* pVoid_0)
	{
		<Module>.u();
		<Module>.kt = false;
		if (<Module>.kw)
		{
			<Module>.j();
			<Module>.lt = (__scrt_native_startup_state)0;
			<Module>.kw = false;
		}
		<Module>.kz = false;
		return 0;
	}

	// Token: 0x06000374 RID: 884 RVA: 0x000623E5 File Offset: 0x0005AFE5
	[SecurityCritical]
	internal static void ah()
	{
		if (<Module>.ar() != null)
		{
			if (AppDomain.CurrentDomain.IsDefaultAppDomain())
			{
				<Module>.e(null);
			}
			else
			{
				<Module>.a(<Module>.lg, null);
			}
		}
	}

	// Token: 0x06000375 RID: 885 RVA: 0x0001B640 File Offset: 0x0001AA40
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[PrePrepareMethod]
	internal static void a(object sender, EventArgs e)
	{
		if (<Module>.kv != 0 && Interlocked.Exchange(ref <Module>.kk, 1) == 0)
		{
			byte b = (Interlocked.Decrement(ref <Module>.ku) == 0) ? 1 : 0;
			<Module>.ai();
			if (b != 0)
			{
				<Module>.ah();
			}
		}
	}

	// Token: 0x06000376 RID: 886 RVA: 0x0001BA0C File Offset: 0x0001AE0C
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void a(ce* pCe_0, Exception exception_0)
	{
		try
		{
			bool flag = ((Interlocked.Decrement(ref <Module>.ku) == 0) ? 1 : 0) != 0;
			<Module>.ai();
			if (flag)
			{
				<Module>.ah();
			}
		}
		catch (Exception exception_)
		{
			<Module>.a(exception_0, exception_);
		}
		catch
		{
			<Module>.a(exception_0, null);
		}
	}

	// Token: 0x06000377 RID: 887 RVA: 0x0001BA80 File Offset: 0x0001AE80
	[SecurityCritical]
	internal unsafe static ce* c(ce* pCe_0)
	{
		<Module>.a(pCe_0);
		return pCe_0;
	}

	// Token: 0x06000378 RID: 888 RVA: 0x0001BA98 File Offset: 0x0001AE98
	[SecurityCritical]
	internal unsafe static void b(ce* pCe_0)
	{
		<Module>.b(pCe_0);
	}

	// Token: 0x06000379 RID: 889 RVA: 0x0001BAAC File Offset: 0x0001AEAC
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void a(ce* pCe_0)
	{
		bool flag = false;
		RuntimeHelpers.PrepareConstrainedRegions();
		try
		{
			<Module>.a(pCe_0, "The C++ module failed to load.\n");
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				Interlocked.Increment(ref <Module>.ku);
				flag = true;
			}
			<Module>.d(pCe_0);
		}
		catch (Exception exception_)
		{
			if (flag)
			{
				<Module>.a(pCe_0, exception_);
			}
			<Module>.a(<Module>.a(pCe_0), exception_);
		}
		catch
		{
			if (flag)
			{
				<Module>.a(pCe_0, null);
			}
			<Module>.a(<Module>.a(pCe_0), null);
		}
	}

	// Token: 0x0600037A RID: 890 RVA: 0x0001BB68 File Offset: 0x0001AF68
	[SecurityCritical]
	[DebuggerStepThrough]
	static unsafe <Module>()
	{
		ce ce;
		<Module>.c(ref ce);
		try
		{
			<Module>.a(ref ce);
		}
		catch
		{
			<Module>.a(ldftn(b), (void*)(&ce));
			throw;
		}
		<Module>.b(ref ce);
	}

	// Token: 0x0600037B RID: 891 RVA: 0x0001B67C File Offset: 0x0001AA7C
	[SecuritySafeCritical]
	internal unsafe static string a(cf* pCf_0)
	{
		IntPtr value = new IntPtr(*pCf_0);
		return ((GCHandle)value).Target;
	}

	// Token: 0x0600037C RID: 892 RVA: 0x0001B6A0 File Offset: 0x0001AAA0
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static cf* a(cf* pCf_0, string string_0)
	{
		IntPtr value = new IntPtr(*pCf_0);
		((GCHandle)value).Target = string_0;
		return pCf_0;
	}

	// Token: 0x0600037D RID: 893 RVA: 0x0007A7BC File Offset: 0x000733BC
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void b(cf* pCf_0)
	{
		IntPtr value = new IntPtr(*pCf_0);
		((GCHandle)value).Free();
		*pCf_0 = 0L;
	}

	// Token: 0x0600037E RID: 894 RVA: 0x0001B6F0 File Offset: 0x0001AAF0
	[SecuritySafeCritical]
	[DebuggerStepThrough]
	internal unsafe static cf* a(cf* pCf_0)
	{
		*pCf_0 = ((IntPtr)GCHandle.Alloc(null)).ToPointer();
		return pCf_0;
	}

	// Token: 0x0600037F RID: 895 RVA: 0x0007A7EC File Offset: 0x000733EC
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void c(int* pInt_0)
	{
		if (*(int*)pInt_0 >= -1)
		{
			<Module>.d();
			if (*(int*)pInt_0 == 0)
			{
				*(int*)pInt_0 = -1;
			}
			else if (*(int*)pInt_0 == -1)
			{
				do
				{
					<Module>.g();
					if (*(int*)pInt_0 == 0)
					{
						goto Block_5;
					}
				}
				while (*(int*)pInt_0 == -1);
				goto IL_42;
				Block_5:
				*(int*)pInt_0 = -1;
				<Module>.e();
				return;
			}
			IL_42:
			<Module>.e();
		}
	}

	// Token: 0x06000380 RID: 896 RVA: 0x0001BC30 File Offset: 0x0001B030
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void b(int* pInt_0)
	{
		<Module>.d();
		*(int*)pInt_0 = 0;
		<Module>.f();
		<Module>.e();
	}

	// Token: 0x06000381 RID: 897 RVA: 0x0001BC54 File Offset: 0x0001B054
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static void a(int* pInt_0)
	{
		<Module>.d();
		<Module>.lz++;
		*(int*)pInt_0 = <Module>.lz;
		<Module>.f();
		<Module>.e();
	}

	// Token: 0x06000382 RID: 898 RVA: 0x0001BC88 File Offset: 0x0001B088
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[HandleProcessCorruptedStateExceptions]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal unsafe static void a(method fnptr_0, void* pVoid_0)
	{
		try
		{
			calli(System.Void(System.Void*), pVoid_0, fnptr_0);
		}
		catch when (endfilter(<Module>.a(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x06000383 RID: 899 RVA: 0x0001BD5C File Offset: 0x0001B15C
	[HandleProcessCorruptedStateExceptions]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	internal unsafe static void b(void* pVoid_0, ulong ulong_0, ulong ulong_1, method fnptr_0)
	{
		bool flag = false;
		pVoid_0 = (void*)(ulong_0 * ulong_1 + (byte*)pVoid_0);
		try
		{
			for (;;)
			{
				long num = (long)ulong_1;
				ulong_1 -= 1UL;
				if (num == 0L)
				{
					break;
				}
				pVoid_0 = (void*)((byte*)pVoid_0 - ulong_0);
				calli(System.Void(System.Void*), pVoid_0, fnptr_0);
			}
			flag = true;
		}
		finally
		{
			if (!flag)
			{
				<Module>.a(pVoid_0, ulong_0, ulong_1, fnptr_0);
			}
		}
	}

	// Token: 0x06000384 RID: 900 RVA: 0x0007A840 File Offset: 0x00073440
	[SecurityCritical]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal unsafe static int b(cl* pCl_0)
	{
		cm* ptr = *(long*)pCl_0;
		if (*(int*)ptr != -529697949)
		{
			return 0;
		}
		*<Module>.a() = ptr;
		long num = *(long*)(pCl_0 + 8L / (long)sizeof(cl));
		*<Module>.c() = num;
		<Module>.b();
		return 0;
	}

	// Token: 0x06000385 RID: 901 RVA: 0x0007A87C File Offset: 0x0007347C
	[HandleProcessCorruptedStateExceptions]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	internal unsafe static void a(void* pVoid_0, ulong ulong_0, ulong ulong_1, method fnptr_0)
	{
		try
		{
			for (ulong num = 0UL; num != ulong_1; num += 1UL)
			{
				pVoid_0 = (void*)((byte*)pVoid_0 - ulong_0);
				calli(System.Void(System.Void*), pVoid_0, fnptr_0);
			}
		}
		catch when (endfilter(<Module>.b(Marshal.GetExceptionPointers()) != null))
		{
		}
	}

	// Token: 0x06000386 RID: 902 RVA: 0x0001BDBC File Offset: 0x0001B1BC
	[DebuggerStepThrough]
	[SecurityCritical]
	internal static ValueType ag()
	{
		if (<Module>.lk != null)
		{
			IntPtr value = new IntPtr(<Module>.lk);
			return GCHandle.FromIntPtr(value);
		}
		return null;
	}

	// Token: 0x06000387 RID: 903 RVA: 0x0001C27C File Offset: 0x0001B67C
	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void b(object object_0)
	{
		<Module>.lk = null;
		<Module>.a(object_0);
	}

	// Token: 0x06000388 RID: 904 RVA: 0x0001BDEC File Offset: 0x0001B1EC
	[SecurityCritical]
	[DebuggerStepThrough]
	internal static void a(object object_0)
	{
		ValueType valueType = <Module>.ag();
		if (valueType == null)
		{
			<Module>.lk = GCHandle.ToIntPtr((GCHandle)GCHandle.Alloc(object_0)).ToPointer();
		}
		else
		{
			((GCHandle)valueType).Target = object_0;
		}
	}

	// Token: 0x06000389 RID: 905 RVA: 0x0001BE38 File Offset: 0x0001B238
	[DebuggerStepThrough]
	[SecurityCritical]
	internal static object af()
	{
		ValueType valueType = <Module>.ag();
		if (valueType != null)
		{
			return ((GCHandle)valueType).Target;
		}
		return null;
	}

	// Token: 0x0600038A RID: 906 RVA: 0x0007A8D8 File Offset: 0x000734D8
	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void ae()
	{
		ValueType valueType = <Module>.ag();
		if (valueType != null)
		{
			((GCHandle)valueType).Free();
			<Module>.lk = null;
		}
	}

	// Token: 0x0600038B RID: 907 RVA: 0x0001BE84 File Offset: 0x0001B284
	[SecurityCritical]
	[DebuggerStepThrough]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool ad()
	{
		return (<Module>.af() != null) ? 1 : 0;
	}

	// Token: 0x0600038C RID: 908 RVA: 0x0001C298 File Offset: 0x0001B698
	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void ac()
	{
		if (<Module>.ad() == null)
		{
			<Module>.b(new object());
			<Module>.ll = 0;
		}
		<Module>.ll++;
	}

	// Token: 0x0600038D RID: 909 RVA: 0x0001BEA0 File Offset: 0x0001B2A0
	[SecurityCritical]
	[DebuggerStepThrough]
	internal static void ab()
	{
		<Module>.ll += -1;
		if (<Module>.ll == 0)
		{
			<Module>.ae();
		}
	}

	// Token: 0x0600038E RID: 910 RVA: 0x0001BEC8 File Offset: 0x0001B2C8
	[SecurityCritical]
	[DebuggerStepThrough]
	internal static void aa()
	{
		Monitor.Enter(<Module>.af());
	}

	// Token: 0x0600038F RID: 911 RVA: 0x0001BEE0 File Offset: 0x0001B2E0
	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void z()
	{
		Monitor.Exit(<Module>.af());
	}

	// Token: 0x06000390 RID: 912 RVA: 0x0001BEF8 File Offset: 0x0001B2F8
	[DebuggerStepThrough]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool y()
	{
		bool result = false;
		if (<Module>.ad() != null)
		{
			<Module>.aa();
			result = true;
		}
		return result;
	}

	// Token: 0x06000391 RID: 913 RVA: 0x0001BF18 File Offset: 0x0001B318
	[DebuggerStepThrough]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool x()
	{
		bool result = false;
		if (<Module>.ad() != null)
		{
			<Module>.z();
			result = true;
		}
		return result;
	}

	// Token: 0x06000392 RID: 914 RVA: 0x0001C2C8 File Offset: 0x0001B6C8
	[DebuggerStepThrough]
	[SecurityCritical]
	[return: MarshalAs(UnmanagedType.U1)]
	internal static bool w()
	{
		<Module>.ac();
		return <Module>.ad();
	}

	// Token: 0x06000393 RID: 915 RVA: 0x0001BF38 File Offset: 0x0001B338
	[DebuggerStepThrough]
	[SecurityCritical]
	internal static void v()
	{
		<Module>.ab();
	}

	// Token: 0x06000394 RID: 916 RVA: 0x0007A908 File Offset: 0x00073508
	[SecurityCritical]
	internal unsafe static int a(method fnptr_0, ulong* pUlong_0, method** fnptr_1, method** fnptr_2)
	{
		method system.Void_u0020() = 0L;
		if (fnptr_0 == null)
		{
			return -1;
		}
		if (<Module>.y() == 1)
		{
			try
			{
				method* ptr = (method*)<Module>.DecodePointer(*(long*)fnptr_2);
				method* ptr2 = (method*)<Module>.DecodePointer(*(long*)fnptr_1);
				long num = (long)(ptr2 - ptr);
				if (*pUlong_0 - 1UL < (ulong)num >> 3)
				{
					try
					{
						ulong num2 = *pUlong_0 * 8UL;
						ulong num3 = (num2 < 4096UL) ? num2 : 4096UL;
						IntPtr intPtr = new IntPtr((int)(num2 + num3));
						IntPtr pv = new IntPtr((void*)ptr);
						IntPtr intPtr2 = Marshal.ReAllocHGlobal(pv, intPtr);
						ptr2 = (method*)((byte*)intPtr2.ToPointer() + num);
						ptr = (method*)intPtr2.ToPointer();
						ulong num4 = *pUlong_0;
						ulong num5 = (512UL < num4) ? 512UL : num4;
						*pUlong_0 = num4 + num5;
					}
					catch (OutOfMemoryException)
					{
						IntPtr intPtr3 = new IntPtr((int)(*pUlong_0 * 8UL + 12UL));
						IntPtr pv2 = new IntPtr((void*)ptr);
						IntPtr intPtr4 = Marshal.ReAllocHGlobal(pv2, intPtr3);
						ptr2 = (intPtr4.ToPointer() - ptr) / (IntPtr)sizeof(method) + ptr2;
						ptr = (method*)intPtr4.ToPointer();
						*pUlong_0 += 4UL;
					}
				}
				*(long*)ptr2 = fnptr_0;
				ptr2 += 8L / (long)sizeof(method);
				system.Void_u0020() = fnptr_0;
				*(long*)fnptr_2 = <Module>.EncodePointer((void*)ptr);
				*(long*)fnptr_1 = <Module>.EncodePointer((void*)ptr2);
			}
			catch (OutOfMemoryException)
			{
			}
			finally
			{
				<Module>.x();
			}
			if (system.Void_u0020() != null)
			{
				return 0;
			}
		}
		return -1;
	}

	// Token: 0x06000395 RID: 917 RVA: 0x0007AABC File Offset: 0x000736BC
	[SecurityCritical]
	internal unsafe static void u()
	{
		if (<Module>.li != 0UL)
		{
			method* ptr = (method*)<Module>.DecodePointer((void*)<Module>.lh);
			method* ptr2 = (method*)<Module>.DecodePointer((void*)<Module>.lm);
			if (ptr != -1L && ptr != null && ptr2 != null)
			{
				method* ptr3 = ptr;
				method* ptr4 = ptr2;
				for (;;)
				{
					ptr2 -= 8L / (long)sizeof(method);
					if (ptr2 < ptr)
					{
						break;
					}
					if (*(long*)ptr2 != <Module>.EncodePointer(null))
					{
						void* ptr5 = <Module>.DecodePointer(*(long*)ptr2);
						*(long*)ptr2 = <Module>.EncodePointer(null);
						calli(System.Void(), ptr5);
						method* ptr6 = (method*)<Module>.DecodePointer((void*)<Module>.lh);
						method* ptr7 = (method*)<Module>.DecodePointer((void*)<Module>.lm);
						if (ptr3 != ptr6 || ptr4 != ptr7)
						{
							ptr3 = ptr6;
							ptr = ptr6;
							ptr4 = ptr7;
							ptr2 = ptr7;
						}
					}
				}
				IntPtr hglobal = new IntPtr((void*)ptr);
				Marshal.FreeHGlobal(hglobal);
			}
			<Module>.v();
		}
	}

	// Token: 0x06000396 RID: 918 RVA: 0x0007AB88 File Offset: 0x00073788
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static int t()
	{
		int result = 0;
		if (<Module>.w() == 1)
		{
			<Module>.lh = (method*)<Module>.EncodePointer(Marshal.AllocHGlobal(256).ToPointer());
			<Module>.lm = <Module>.lh;
			<Module>.li = 32UL;
			result = 1;
		}
		return result;
	}

	// Token: 0x06000397 RID: 919 RVA: 0x0001C174 File Offset: 0x0001B574
	[SecurityCritical]
	internal unsafe static int a(method fnptr_0)
	{
		return <Module>.a(<Module>.EncodePointer(fnptr_0), &<Module>.li, &<Module>.lm, &<Module>.lh);
	}

	// Token: 0x06000398 RID: 920 RVA: 0x0007ABD4 File Offset: 0x000737D4
	[DebuggerStepThrough]
	[SecurityCritical]
	internal unsafe static int s()
	{
		if (<Module>.w() == 1)
		{
			<Module>.lo = (method*)<Module>.EncodePointer(Marshal.AllocHGlobal(256).ToPointer());
			<Module>.lj = <Module>.lo;
			<Module>.ln = 32UL;
		}
		return 1;
	}

	// Token: 0x06000399 RID: 921 RVA: 0x0001C19C File Offset: 0x0001B59C
	[HandleProcessCorruptedStateExceptions]
	[SecurityCritical]
	internal unsafe static void r()
	{
		if (<Module>.ln != 0UL)
		{
			method* ptr = (method*)<Module>.DecodePointer((void*)<Module>.lo);
			method* ptr2 = (method*)<Module>.DecodePointer((void*)<Module>.lj);
			try
			{
				if (ptr != -1L && ptr != null && ptr2 != null)
				{
					method* ptr3 = ptr;
					method* ptr4 = ptr2;
					for (;;)
					{
						ptr2 -= 8L / (long)sizeof(method);
						if (ptr2 < ptr || *(long*)ptr2 != <Module>.EncodePointer(null))
						{
							if (ptr2 < ptr)
							{
								break;
							}
							void* ptr5 = <Module>.DecodePointer(*(long*)ptr2);
							*(long*)ptr2 = <Module>.EncodePointer(null);
							calli(System.Void(), ptr5);
							method* ptr6 = (method*)<Module>.DecodePointer((void*)<Module>.lo);
							method* ptr7 = (method*)<Module>.DecodePointer((void*)<Module>.lj);
							if (ptr3 != ptr6 || ptr4 != ptr7)
							{
								ptr3 = ptr6;
								ptr = ptr6;
								ptr4 = ptr7;
								ptr2 = ptr7;
							}
						}
					}
				}
			}
			finally
			{
				IntPtr hglobal = new IntPtr((void*)ptr);
				Marshal.FreeHGlobal(hglobal);
				<Module>.v();
			}
		}
	}

	// Token: 0x0600039A RID: 922
	[SuppressUnmanagedCodeSecurity]
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SecurityCritical]
	[DllImport("KERNEL32.dll")]
	public unsafe static extern void* DecodePointer(void* pVoid_0);

	// Token: 0x0600039B RID: 923
	[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
	[SuppressUnmanagedCodeSecurity]
	[SecurityCritical]
	[DllImport("KERNEL32.dll")]
	public unsafe static extern void* EncodePointer(void* pVoid_0);

	// Token: 0x0600039C RID: 924 RVA: 0x0007AC20 File Offset: 0x00073820
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static int a(method* fnptr_0, method* fnptr_1)
	{
		int num = 0;
		if (fnptr_0 < fnptr_1)
		{
			while (num == 0)
			{
				ulong num2 = (ulong)(*(long*)fnptr_0);
				if (num2 != 0UL)
				{
					num = calli(System.Int32 modopt(System.Runtime.CompilerServices.CallConvCdecl)(), num2);
				}
				fnptr_0 += 8L / (long)sizeof(method);
				if (fnptr_0 >= fnptr_1)
				{
					break;
				}
			}
		}
		return num;
	}

	// Token: 0x0600039D RID: 925 RVA: 0x0007AC58 File Offset: 0x00073858
	[SecurityCritical]
	[DebuggerStepThrough]
	internal unsafe static void a(method* fnptr_0, method* fnptr_1)
	{
		if (fnptr_0 < fnptr_1)
		{
			do
			{
				ulong num = (ulong)(*(long*)fnptr_0);
				if (num != 0UL)
				{
					calli(System.Void modopt(System.Runtime.CompilerServices.CallConvCdecl)(), num);
				}
				fnptr_0 += 8L / (long)sizeof(method);
			}
			while (fnptr_0 < fnptr_1);
		}
	}

	// Token: 0x0600039E RID: 926 RVA: 0x0001C3C4 File Offset: 0x0001B7C4
	[DebuggerStepThrough]
	internal static ModuleHandle q()
	{
		return typeof(cn).Module.ModuleHandle;
	}

	// Token: 0x0600039F RID: 927 RVA: 0x0007AC90 File Offset: 0x00073890
	[DebuggerStepThrough]
	[SecurityCritical]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal unsafe static void a(method* fnptr_0, method* fnptr_1)
	{
		if (fnptr_0 < fnptr_1)
		{
			do
			{
				ulong num = (ulong)(*(long*)fnptr_0);
				if (num != 0UL)
				{
					object obj = calli(System.Void modopt(System.Runtime.CompilerServices.IsConst)*(), <Module>.a(num));
				}
				fnptr_0 += 8L / (long)sizeof(method);
			}
			while (fnptr_0 < fnptr_1);
		}
	}

	// Token: 0x060003A0 RID: 928 RVA: 0x0001C3E8 File Offset: 0x0001B7E8
	[SecurityCritical]
	[DebuggerStepThrough]
	internal static method a(method fnptr_0)
	{
		return <Module>.q().ResolveMethodHandle(fnptr_0).GetFunctionPointer().ToPointer();
	}

	// Token: 0x060003A1 RID: 929 RVA: 0x0001C489 File Offset: 0x0001B889
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void d(void* pVoid_0);

	// Token: 0x060003A2 RID: 930 RVA: 0x0001C4D7 File Offset: 0x0001B8D7
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void* c(ulong ulong_0);

	// Token: 0x060003A3 RID: 931 RVA: 0x0001C853 File Offset: 0x0001BC53
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int b(ab* pAb_0, void* pVoid_0, __arglist);

	// Token: 0x060003A4 RID: 932 RVA: 0x0001C841 File Offset: 0x0001BC41
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(ab* pAb_0, void* pVoid_0, __arglist);

	// Token: 0x060003A5 RID: 933 RVA: 0x0001C82F File Offset: 0x0001BC2F
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(ab* pAb_0);

	// Token: 0x060003A6 RID: 934 RVA: 0x0001C81D File Offset: 0x0001BC1D
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(ab* pAb_0, DFTI_CONFIG_PARAM dfti_CONFIG_PARAM_0, __arglist);

	// Token: 0x060003A7 RID: 935 RVA: 0x0001C80B File Offset: 0x0001BC0B
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(ab** ppAb_0, DFTI_CONFIG_VALUE dfti_CONFIG_VALUE_0, DFTI_CONFIG_VALUE dfti_CONFIG_VALUE_1, int int_0, __arglist);

	// Token: 0x060003A8 RID: 936 RVA: 0x0001C7F9 File Offset: 0x0001BBF9
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int b(ab** ppAb_0, DFTI_CONFIG_VALUE dfti_CONFIG_VALUE_0, int int_0, __arglist);

	// Token: 0x060003A9 RID: 937 RVA: 0x0001C7E7 File Offset: 0x0001BBE7
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int b(ab** ppAb_0, DFTI_CONFIG_VALUE dfti_CONFIG_VALUE_0, __arglist);

	// Token: 0x060003AA RID: 938 RVA: 0x0001C7D5 File Offset: 0x0001BBD5
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(ab** ppAb_0, DFTI_CONFIG_VALUE dfti_CONFIG_VALUE_0, int int_0, __arglist);

	// Token: 0x060003AB RID: 939 RVA: 0x0001C7C3 File Offset: 0x0001BBC3
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(ab** ppAb_0, DFTI_CONFIG_VALUE dfti_CONFIG_VALUE_0, __arglist);

	// Token: 0x060003AC RID: 940 RVA: 0x0001C738 File Offset: 0x0001BB38
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(ab** ppAb_0);

	// Token: 0x060003AD RID: 941 RVA: 0x0001D2CE File Offset: 0x0001C6CE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int b(ap* pAp_0);

	// Token: 0x060003AE RID: 942 RVA: 0x0001A290 File Offset: 0x00019690
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern void b(void* pVoid_0, ulong ulong_0);

	// Token: 0x060003AF RID: 943 RVA: 0x0001A288 File Offset: 0x00019688
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern void a(void* pVoid_0, ulong ulong_0);

	// Token: 0x060003B0 RID: 944 RVA: 0x0001A640 File Offset: 0x00019A40
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern void c(void* pVoid_0);

	// Token: 0x060003B1 RID: 945 RVA: 0x0001D2C8 File Offset: 0x0001C6C8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(ap* pAp_0);

	// Token: 0x060003B2 RID: 946 RVA: 0x0001D2C2 File Offset: 0x0001C6C2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern ap* a(ap* pAp_0, char* pChar_0);

	// Token: 0x060003B3 RID: 947 RVA: 0x0001D2FE File Offset: 0x0001C6FE
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void c(sbyte* pSbyte_0);

	// Token: 0x060003B4 RID: 948 RVA: 0x0001C44D File Offset: 0x0001B84D
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void* a(void* pVoid_0, int int_0, ulong ulong_0);

	// Token: 0x060003B5 RID: 949 RVA: 0x0001E01F File Offset: 0x0001D41F
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern double e(double double_0);

	// Token: 0x060003B6 RID: 950 RVA: 0x0001E019 File Offset: 0x0001D419
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern double d(double double_0);

	// Token: 0x060003B7 RID: 951 RVA: 0x0001E013 File Offset: 0x0001D413
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern double c(double double_0);

	// Token: 0x060003B8 RID: 952 RVA: 0x0001A954 File Offset: 0x00019D54
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern void b(void* pVoid_0);

	// Token: 0x060003B9 RID: 953 RVA: 0x0001D2D4 File Offset: 0x0001C6D4
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void* b(ulong ulong_0);

	// Token: 0x060003BA RID: 954 RVA: 0x0001E00D File Offset: 0x0001D40D
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern double b(double double_0);

	// Token: 0x060003BB RID: 955 RVA: 0x0001C507 File Offset: 0x0001B907
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(a5* pA5_0);

	// Token: 0x060003BC RID: 956 RVA: 0x00019B38 File Offset: 0x00018F38
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern a6* p();

	// Token: 0x060003BD RID: 957 RVA: 0x0001C501 File Offset: 0x0001B901
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern a5* a(a5* pA5_0, a6* pA6_0);

	// Token: 0x060003BE RID: 958 RVA: 0x0001C865 File Offset: 0x0001BC65
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(sbyte* pSbyte_0, sbyte* pSbyte_1, int* pInt_0, a3* pA3_0, int* pInt_1, a3* pA3_1, a3* pA3_2, int* pInt_2, a3* pA3_3, int* pInt_3, a3* pA3_4, int* pInt_4, double* pDouble_0, int* pInt_5);

	// Token: 0x060003BF RID: 959 RVA: 0x0001E001 File Offset: 0x0001D401
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(char* pChar_0, char* pChar_1, char* pChar_2, uint uint_0, ulong ulong_0);

	// Token: 0x060003C0 RID: 960 RVA: 0x0001A648 File Offset: 0x00019A48
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern void* a(ulong ulong_0);

	// Token: 0x060003C1 RID: 961 RVA: 0x0001C46B File Offset: 0x0001B86B
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(void* pVoid_0, bb* pBb_0);

	// Token: 0x060003C2 RID: 962 RVA: 0x0001C465 File Offset: 0x0001B865
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(bd* pBd_0);

	// Token: 0x060003C3 RID: 963 RVA: 0x0001C45F File Offset: 0x0001B85F
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(bd* pBd_0, bd* pBd_1);

	// Token: 0x060003C4 RID: 964 RVA: 0x0001E007 File Offset: 0x0001D407
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern double a(double double_0);

	// Token: 0x060003C5 RID: 965 RVA: 0x0001DF50 File Offset: 0x0001D350
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern void* a(void* pVoid_0, void* pVoid_1, [MarshalAs(UnmanagedType.U1)] bool bool_0);

	// Token: 0x060003C6 RID: 966 RVA: 0x0001DFD7 File Offset: 0x0001D3D7
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void* a(void* pVoid_0, int int_0, ulong ulong_0);

	// Token: 0x060003C7 RID: 967 RVA: 0x0001C483 File Offset: 0x0001B883
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void* b(void* pVoid_0, void* pVoid_1, ulong ulong_0);

	// Token: 0x060003C8 RID: 968 RVA: 0x0001DFC0 File Offset: 0x0001D3C0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern void* a(void* pVoid_0, void* pVoid_1, void* pVoid_2, ulong ulong_0);

	// Token: 0x060003C9 RID: 969 RVA: 0x0001DF40 File Offset: 0x0001D340
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern ulong a(void* pVoid_0, ulong ulong_0, void* pVoid_1, ulong ulong_1);

	// Token: 0x060003CA RID: 970 RVA: 0x0001DFCB File Offset: 0x0001D3CB
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(void* pVoid_0, void* pVoid_1, ulong ulong_0);

	// Token: 0x060003CB RID: 971 RVA: 0x0001E02B File Offset: 0x0001D42B
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern short a(double* pDouble_0);

	// Token: 0x060003CC RID: 972 RVA: 0x0001CA81 File Offset: 0x0001BE81
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(int int_0, double double_0, double* pDouble_0, int int_1, double* pDouble_1, int int_2);

	// Token: 0x060003CD RID: 973 RVA: 0x0001CA6F File Offset: 0x0001BE6F
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void f(int int_0, double* pDouble_0, double* pDouble_1);

	// Token: 0x060003CE RID: 974 RVA: 0x0001CA5D File Offset: 0x0001BE5D
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(int int_0, a3* pA3_0, a3* pA3_1);

	// Token: 0x060003CF RID: 975 RVA: 0x0001C9A9 File Offset: 0x0001BDA9
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern double a(int int_0, double* pDouble_0, int int_1, double* pDouble_1, int int_2);

	// Token: 0x060003D0 RID: 976 RVA: 0x0001C9BB File Offset: 0x0001BDBB
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void e(int int_0, double* pDouble_0, double* pDouble_1);

	// Token: 0x060003D1 RID: 977 RVA: 0x0001C94F File Offset: 0x0001BD4F
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void d(int int_0, double* pDouble_0, double* pDouble_1);

	// Token: 0x060003D2 RID: 978 RVA: 0x0001C93D File Offset: 0x0001BD3D
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void c(int int_0, double* pDouble_0, double* pDouble_1, double* pDouble_2);

	// Token: 0x060003D3 RID: 979 RVA: 0x0001C92B File Offset: 0x0001BD2B
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void b(int int_0, double* pDouble_0, double* pDouble_1, double* pDouble_2);

	// Token: 0x060003D4 RID: 980 RVA: 0x0001C919 File Offset: 0x0001BD19
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void c(int int_0, double* pDouble_0, double* pDouble_1);

	// Token: 0x060003D5 RID: 981 RVA: 0x0001C907 File Offset: 0x0001BD07
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(int int_0, a3* pA3_0, double* pDouble_0);

	// Token: 0x060003D6 RID: 982 RVA: 0x0001C8E3 File Offset: 0x0001BCE3
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(int int_0, double* pDouble_0, double* pDouble_1, double* pDouble_2);

	// Token: 0x060003D7 RID: 983 RVA: 0x0001C8D1 File Offset: 0x0001BCD1
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void b(int int_0, double* pDouble_0, double* pDouble_1);

	// Token: 0x060003D8 RID: 984 RVA: 0x0001C8BF File Offset: 0x0001BCBF
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(int int_0, double* pDouble_0, double* pDouble_1);

	// Token: 0x060003D9 RID: 985 RVA: 0x0001C8AD File Offset: 0x0001BCAD
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(int int_0, double* pDouble_0, double* pDouble_1, double double_0, double double_1, double double_2, double double_3, double* pDouble_2);

	// Token: 0x060003DA RID: 986 RVA: 0x0001CA4B File Offset: 0x0001BE4B
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(void** ppVoid_0);

	// Token: 0x060003DB RID: 987 RVA: 0x0001CA39 File Offset: 0x0001BE39
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(void** ppVoid_0, int* pInt_0, int* pInt_1, double* pDouble_0, double* pDouble_1);

	// Token: 0x060003DC RID: 988 RVA: 0x0001CA27 File Offset: 0x0001BE27
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(method fnptr_0, int* pInt_0, int* pInt_1, double* pDouble_0, double* pDouble_1, double* pDouble_2);

	// Token: 0x060003DD RID: 989 RVA: 0x0001CA15 File Offset: 0x0001BE15
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(void** ppVoid_0, double* pDouble_0, double* pDouble_1, int* pInt_0);

	// Token: 0x060003DE RID: 990 RVA: 0x0001CA03 File Offset: 0x0001BE03
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(void** ppVoid_0, int* pInt_0, int* pInt_1, double* pDouble_0, double* pDouble_1, double* pDouble_2, double* pDouble_3, int* pInt_2, int* pInt_3, double* pDouble_4);

	// Token: 0x060003DF RID: 991 RVA: 0x0001C997 File Offset: 0x0001BD97
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void d(int int_0, a3* pA3_0, a3* pA3_1, a3* pA3_2);

	// Token: 0x060003E0 RID: 992 RVA: 0x0001C985 File Offset: 0x0001BD85
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void c(int int_0, a3* pA3_0, a3* pA3_1, a3* pA3_2);

	// Token: 0x060003E1 RID: 993 RVA: 0x0001C973 File Offset: 0x0001BD73
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void b(int int_0, a3* pA3_0, a3* pA3_1, a3* pA3_2);

	// Token: 0x060003E2 RID: 994 RVA: 0x0001C961 File Offset: 0x0001BD61
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(int int_0, a3* pA3_0, a3* pA3_1, a3* pA3_2);

	// Token: 0x060003E3 RID: 995 RVA: 0x0001C9F1 File Offset: 0x0001BDF1
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(int* pInt_0, int* pInt_1, int* pInt_2, double* pDouble_0, int* pInt_3, double* pDouble_1, int* pInt_4, double* pDouble_2, double* pDouble_3, int* pInt_5, double* pDouble_4, int* pInt_6, int* pInt_7);

	// Token: 0x060003E4 RID: 996 RVA: 0x0001C8F5 File Offset: 0x0001BCF5
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(int int_0, double double_0, double* pDouble_0, int int_1);

	// Token: 0x060003E5 RID: 997 RVA: 0x0001C9DF File Offset: 0x0001BDDF
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern double a(int int_0, double* pDouble_0, int int_1);

	// Token: 0x060003E6 RID: 998 RVA: 0x0001C69B File Offset: 0x0001BA9B
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(double* pDouble_0, double* pDouble_1, int int_0, double double_0);

	// Token: 0x060003E7 RID: 999 RVA: 0x0001C889 File Offset: 0x0001BC89
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(int int_0, double double_0, void* pVoid_0, int int_1);

	// Token: 0x060003E8 RID: 1000 RVA: 0x0001C89B File Offset: 0x0001BC9B
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(int int_0, void* pVoid_0, void* pVoid_1, int int_1, void* pVoid_2, int int_2);

	// Token: 0x060003E9 RID: 1001 RVA: 0x0001C877 File Offset: 0x0001BC77
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(int int_0, void* pVoid_0, int int_1, void* pVoid_1, int int_2);

	// Token: 0x060003EA RID: 1002 RVA: 0x0001C9CD File Offset: 0x0001BDCD
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(int int_0, double* pDouble_0, int int_1, double* pDouble_1, int int_2);

	// Token: 0x060003EB RID: 1003 RVA: 0x0001D2F2 File Offset: 0x0001C6F2
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(aq* pAq_0);

	// Token: 0x060003EC RID: 1004 RVA: 0x0001D2EC File Offset: 0x0001C6EC
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern method a(aq* pAq_0, sbyte* pSbyte_0);

	// Token: 0x060003ED RID: 1005 RVA: 0x0001AE1C File Offset: 0x0001A21C
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern aq* a(char* pChar_0);

	// Token: 0x060003EE RID: 1006 RVA: 0x0001D2E6 File Offset: 0x0001C6E6
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern uint a(aq* pAq_0, sbyte* pSbyte_0, uint uint_0);

	// Token: 0x060003EF RID: 1007 RVA: 0x0001DFC5 File Offset: 0x0001D3C5
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void b(sbyte* pSbyte_0);

	// Token: 0x060003F0 RID: 1008 RVA: 0x0001DFD1 File Offset: 0x0001D3D1
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void* a(void* pVoid_0, void* pVoid_1, ulong ulong_0);

	// Token: 0x060003F1 RID: 1009 RVA: 0x0001E031 File Offset: 0x0001D431
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern ulong a(sbyte* pSbyte_0);

	// Token: 0x060003F2 RID: 1010 RVA: 0x0001E025 File Offset: 0x0001D425
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern double a(double double_0, double double_1);

	// Token: 0x060003F3 RID: 1011 RVA: 0x0001E037 File Offset: 0x0001D437
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern void a(int int_0);

	// Token: 0x060003F4 RID: 1012 RVA: 0x0001DFF5 File Offset: 0x0001D3F5
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void a(void* pVoid_0, int int_0);

	// Token: 0x060003F5 RID: 1013 RVA: 0x0001DFDD File Offset: 0x0001D3DD
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern int o();

	// Token: 0x060003F6 RID: 1014 RVA: 0x0001DFEF File Offset: 0x0001D3EF
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(void* pVoid_0);

	// Token: 0x060003F7 RID: 1015 RVA: 0x0001DFE9 File Offset: 0x0001D3E9
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(void* pVoid_0, void* pVoid_1);

	// Token: 0x060003F8 RID: 1016 RVA: 0x0001DFE3 File Offset: 0x0001D3E3
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(void* pVoid_0, void* pVoid_1, int int_0, void* pVoid_2);

	// Token: 0x060003F9 RID: 1017 RVA: 0x0001C726 File Offset: 0x0001BB26
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(float* pFloat_0, int int_0, float float_0);

	// Token: 0x060003FA RID: 1018 RVA: 0x0001CA93 File Offset: 0x0001BE93
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern void n();

	// Token: 0x060003FB RID: 1019 RVA: 0x0001E049 File Offset: 0x0001D449
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern float b(float float_0);

	// Token: 0x060003FC RID: 1020 RVA: 0x0001E043 File Offset: 0x0001D443
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern float a(float float_0);

	// Token: 0x060003FD RID: 1021 RVA: 0x0001E03D File Offset: 0x0001D43D
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern float a(float float_0, float float_1);

	// Token: 0x060003FE RID: 1022 RVA: 0x000196B0 File Offset: 0x00018AB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern int a(b4* pB4_0, uint uint_0, uint uint_1);

	// Token: 0x060003FF RID: 1023 RVA: 0x000197C0 File Offset: 0x00018BC0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern b7* c(b7* pB7_0);

	// Token: 0x06000400 RID: 1024 RVA: 0x000198B0 File Offset: 0x00018CB0
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern void b(b7* pB7_0);

	// Token: 0x06000401 RID: 1025 RVA: 0x00019700 File Offset: 0x00018B00
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern void a(b7* pB7_0);

	// Token: 0x06000402 RID: 1026 RVA: 0x0001D2DA File Offset: 0x0001C6DA
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern int m();

	// Token: 0x06000403 RID: 1027 RVA: 0x00019BF4 File Offset: 0x00018FF4
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern int b(aq* pAq_0, uint uint_0, void* pVoid_0);

	// Token: 0x06000404 RID: 1028 RVA: 0x0001D2E0 File Offset: 0x0001C6E0
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern aq* l();

	// Token: 0x06000405 RID: 1029 RVA: 0x00019A98 File Offset: 0x00018E98
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern int a(aq* pAq_0, uint uint_0, void* pVoid_0);

	// Token: 0x06000406 RID: 1030 RVA: 0x0001B450 File Offset: 0x0001A850
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal unsafe static extern void* k();

	// Token: 0x06000407 RID: 1031 RVA: 0x0001C4CB File Offset: 0x0001B8CB
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern void j();

	// Token: 0x06000408 RID: 1032 RVA: 0x0001D2F8 File Offset: 0x0001C6F8
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern void a(uint uint_0);

	// Token: 0x06000409 RID: 1033 RVA: 0x0001E04F File Offset: 0x0001D44F
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern void i();

	// Token: 0x0600040A RID: 1034 RVA: 0x0001A684 File Offset: 0x00019A84
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal static extern void h();

	// Token: 0x0600040B RID: 1035 RVA: 0x0001C678 File Offset: 0x0001BA78
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal static extern void g();

	// Token: 0x0600040C RID: 1036 RVA: 0x0001C658 File Offset: 0x0001BA58
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal static extern void f();

	// Token: 0x0600040D RID: 1037 RVA: 0x0001C668 File Offset: 0x0001BA68
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal static extern void e();

	// Token: 0x0600040E RID: 1038 RVA: 0x0001C648 File Offset: 0x0001BA48
	[SuppressUnmanagedCodeSecurity]
	[MethodImpl(MethodImplOptions.Unmanaged | MethodImplOptions.PreserveSig)]
	internal static extern void d();

	// Token: 0x0600040F RID: 1039 RVA: 0x0001DFFB File Offset: 0x0001D3FB
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern int a(cl* pCl_0);

	// Token: 0x06000410 RID: 1040 RVA: 0x0001C477 File Offset: 0x0001B877
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void** c();

	// Token: 0x06000411 RID: 1041 RVA: 0x0001C49B File Offset: 0x0001B89B
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal static extern void b();

	// Token: 0x06000412 RID: 1042 RVA: 0x0001C471 File Offset: 0x0001B871
	[SuppressUnmanagedCodeSecurity]
	[DllImport("", CallingConvention = CallingConvention.Cdecl, SetLastError = true)]
	[MethodImpl(MethodImplOptions.Unmanaged)]
	internal unsafe static extern void** a();

	// Token: 0x04000001 RID: 1 RVA: 0x00020A10 File Offset: 0x0001E410
	internal static s a;

	// Token: 0x04000002 RID: 2 RVA: 0x000209F0 File Offset: 0x0001E3F0
	internal static q b;

	// Token: 0x04000003 RID: 3 RVA: 0x000209C8 File Offset: 0x0001E3C8
	internal static g c;

	// Token: 0x04000004 RID: 4 RVA: 0x000209A8 File Offset: 0x0001E3A8
	internal static q d;

	// Token: 0x04000005 RID: 5 RVA: 0x00020990 File Offset: 0x0001E390
	internal static k e;

	// Token: 0x04000006 RID: 6 RVA: 0x00020970 File Offset: 0x0001E370
	internal static y f;

	// Token: 0x04000007 RID: 7 RVA: 0x00020950 File Offset: 0x0001E350
	internal static z g;

	// Token: 0x04000008 RID: 8 RVA: 0x00020930 File Offset: 0x0001E330
	internal static s h;

	// Token: 0x04000009 RID: 9 RVA: 0x00020910 File Offset: 0x0001E310
	internal static q i;

	// Token: 0x0400000A RID: 10 RVA: 0x000208E8 File Offset: 0x0001E2E8
	internal static u j;

	// Token: 0x0400000B RID: 11 RVA: 0x000208C0 File Offset: 0x0001E2C0
	internal static t k;

	// Token: 0x0400000C RID: 12 RVA: 0x000208A0 File Offset: 0x0001E2A0
	internal static z l;

	// Token: 0x0400000D RID: 13 RVA: 0x00020880 File Offset: 0x0001E280
	internal static y m;

	// Token: 0x0400000E RID: 14 RVA: 0x00020858 File Offset: 0x0001E258
	internal static t n;

	// Token: 0x0400000F RID: 15 RVA: 0x00020830 File Offset: 0x0001E230
	internal static g o;

	// Token: 0x04000010 RID: 16 RVA: 0x00020810 File Offset: 0x0001E210
	internal static z p;

	// Token: 0x04000011 RID: 17 RVA: 0x000207E8 File Offset: 0x0001E1E8
	internal static g q;

	// Token: 0x04000012 RID: 18 RVA: 0x000207C0 File Offset: 0x0001E1C0
	internal static u r;

	// Token: 0x04000013 RID: 19 RVA: 0x00020798 File Offset: 0x0001E198
	internal static g s;

	// Token: 0x04000014 RID: 20 RVA: 0x00020770 File Offset: 0x0001E170
	internal static u t;

	// Token: 0x04000015 RID: 21 RVA: 0x00020758 File Offset: 0x0001E158
	internal static r u;

	// Token: 0x04000016 RID: 22 RVA: 0x00020740 File Offset: 0x0001E140
	internal static k v;

	// Token: 0x04000017 RID: 23 RVA: 0x00020720 File Offset: 0x0001E120
	internal static z w;

	// Token: 0x04000018 RID: 24 RVA: 0x00020D20 File Offset: 0x0001E720
	internal static s x;

	// Token: 0x04000019 RID: 25 RVA: 0x00020D00 File Offset: 0x0001E700
	internal static q y;

	// Token: 0x0400001A RID: 26 RVA: 0x00020CD8 File Offset: 0x0001E6D8
	internal static g z;

	// Token: 0x0400001B RID: 27 RVA: 0x00020CB8 File Offset: 0x0001E6B8
	internal static q aa;

	// Token: 0x0400001C RID: 28 RVA: 0x00020CA0 File Offset: 0x0001E6A0
	internal static k ab;

	// Token: 0x0400001D RID: 29 RVA: 0x00020C80 File Offset: 0x0001E680
	internal static y ac;

	// Token: 0x0400001E RID: 30 RVA: 0x00020C60 File Offset: 0x0001E660
	internal static z ad;

	// Token: 0x0400001F RID: 31 RVA: 0x00020C40 File Offset: 0x0001E640
	internal static s ae;

	// Token: 0x04000020 RID: 32 RVA: 0x00020C20 File Offset: 0x0001E620
	internal static q af;

	// Token: 0x04000021 RID: 33 RVA: 0x00020BF8 File Offset: 0x0001E5F8
	internal static u ag;

	// Token: 0x04000022 RID: 34 RVA: 0x00020BD0 File Offset: 0x0001E5D0
	internal static t ah;

	// Token: 0x04000023 RID: 35 RVA: 0x00020BB0 File Offset: 0x0001E5B0
	internal static z ai;

	// Token: 0x04000024 RID: 36 RVA: 0x00020B90 File Offset: 0x0001E590
	internal static y aj;

	// Token: 0x04000025 RID: 37 RVA: 0x00020B68 File Offset: 0x0001E568
	internal static t ak;

	// Token: 0x04000026 RID: 38 RVA: 0x00020B40 File Offset: 0x0001E540
	internal static g al;

	// Token: 0x04000027 RID: 39 RVA: 0x00020B20 File Offset: 0x0001E520
	internal static z am;

	// Token: 0x04000028 RID: 40 RVA: 0x00020AF8 File Offset: 0x0001E4F8
	internal static g an;

	// Token: 0x04000029 RID: 41 RVA: 0x00020AD0 File Offset: 0x0001E4D0
	internal static u ao;

	// Token: 0x0400002A RID: 42 RVA: 0x00020AA8 File Offset: 0x0001E4A8
	internal static g ap;

	// Token: 0x0400002B RID: 43 RVA: 0x00020A80 File Offset: 0x0001E480
	internal static u aq;

	// Token: 0x0400002C RID: 44 RVA: 0x00020A68 File Offset: 0x0001E468
	internal static r ar;

	// Token: 0x0400002D RID: 45 RVA: 0x00020A50 File Offset: 0x0001E450
	internal static k @as;

	// Token: 0x0400002E RID: 46 RVA: 0x00020A30 File Offset: 0x0001E430
	internal static z at;

	// Token: 0x0400002F RID: 47 RVA: 0x00021030 File Offset: 0x0001EA30
	internal static s au;

	// Token: 0x04000030 RID: 48 RVA: 0x00021010 File Offset: 0x0001EA10
	internal static q av;

	// Token: 0x04000031 RID: 49 RVA: 0x00020FE8 File Offset: 0x0001E9E8
	internal static g aw;

	// Token: 0x04000032 RID: 50 RVA: 0x00020FC8 File Offset: 0x0001E9C8
	internal static q ax;

	// Token: 0x04000033 RID: 51 RVA: 0x00020FB0 File Offset: 0x0001E9B0
	internal static k ay;

	// Token: 0x04000034 RID: 52 RVA: 0x00020F90 File Offset: 0x0001E990
	internal static y az;

	// Token: 0x04000035 RID: 53 RVA: 0x00020F70 File Offset: 0x0001E970
	internal static z a0;

	// Token: 0x04000036 RID: 54 RVA: 0x00020F50 File Offset: 0x0001E950
	internal static s a1;

	// Token: 0x04000037 RID: 55 RVA: 0x00020F30 File Offset: 0x0001E930
	internal static q a2;

	// Token: 0x04000038 RID: 56 RVA: 0x00020F08 File Offset: 0x0001E908
	internal static u a3;

	// Token: 0x04000039 RID: 57 RVA: 0x00020EE0 File Offset: 0x0001E8E0
	internal static t a4;

	// Token: 0x0400003A RID: 58 RVA: 0x00020EC0 File Offset: 0x0001E8C0
	internal static z a5;

	// Token: 0x0400003B RID: 59 RVA: 0x00020EA0 File Offset: 0x0001E8A0
	internal static y a6;

	// Token: 0x0400003C RID: 60 RVA: 0x00020E78 File Offset: 0x0001E878
	internal static t a7;

	// Token: 0x0400003D RID: 61 RVA: 0x00020E50 File Offset: 0x0001E850
	internal static g a8;

	// Token: 0x0400003E RID: 62 RVA: 0x00020E30 File Offset: 0x0001E830
	internal static z a9;

	// Token: 0x0400003F RID: 63 RVA: 0x00020E08 File Offset: 0x0001E808
	internal static g ba;

	// Token: 0x04000040 RID: 64 RVA: 0x00020DE0 File Offset: 0x0001E7E0
	internal static u bb;

	// Token: 0x04000041 RID: 65 RVA: 0x00020DB8 File Offset: 0x0001E7B8
	internal static g bc;

	// Token: 0x04000042 RID: 66 RVA: 0x00020D90 File Offset: 0x0001E790
	internal static u bd;

	// Token: 0x04000043 RID: 67 RVA: 0x00020D78 File Offset: 0x0001E778
	internal static r be;

	// Token: 0x04000044 RID: 68 RVA: 0x00020D60 File Offset: 0x0001E760
	internal static k bf;

	// Token: 0x04000045 RID: 69 RVA: 0x00020D40 File Offset: 0x0001E740
	internal static z bg;

	// Token: 0x04000046 RID: 70 RVA: 0x00059090 File Offset: 0x00056A90
	internal static ae bh;

	// Token: 0x04000047 RID: 71 RVA: 0x00059028 File Offset: 0x00056A28
	internal static af bi;

	// Token: 0x04000048 RID: 72 RVA: 0x00058FC8 File Offset: 0x000569C8
	internal static ag bj;

	// Token: 0x04000049 RID: 73 RVA: 0x00058EF8 File Offset: 0x000568F8
	internal static ah bk;

	// Token: 0x0400004A RID: 74 RVA: 0x00059068 File Offset: 0x00056A68
	internal static ah bl;

	// Token: 0x0400004B RID: 75 RVA: 0x0005C688 File Offset: 0x00059888
	internal static ai bm;

	// Token: 0x0400004C RID: 76 RVA: 0x0005C6B0 File Offset: 0x000598B0
	internal static aj bn;

	// Token: 0x0400004D RID: 77 RVA: 0x00058F20 File Offset: 0x00056920
	internal static ak bo;

	// Token: 0x0400004E RID: 78 RVA: 0x00058F30 File Offset: 0x00056930
	internal static al bp;

	// Token: 0x0400004F RID: 79 RVA: 0x00058F48 File Offset: 0x00056948
	internal static ah bq;

	// Token: 0x04000050 RID: 80 RVA: 0x00058F70 File Offset: 0x00056970
	internal static am br;

	// Token: 0x04000051 RID: 81 RVA: 0x00058F88 File Offset: 0x00056988
	internal static al bs;

	// Token: 0x04000052 RID: 82 RVA: 0x00058FA0 File Offset: 0x000569A0
	internal static ah bt;

	// Token: 0x04000053 RID: 83 RVA: 0x00059000 File Offset: 0x00056A00
	internal static ah bu;

	// Token: 0x04000054 RID: 84 RVA: 0x00059050 File Offset: 0x00056A50
	internal static al bv;

	// Token: 0x04000055 RID: 85 RVA: 0x0005C640 File Offset: 0x00059840
	internal static aj bw;

	// Token: 0x04000056 RID: 86 RVA: 0x00058FE8 File Offset: 0x000569E8
	internal static al bx;

	// Token: 0x04000057 RID: 87 RVA: 0x0005C660 File Offset: 0x00059860
	internal static ai by;

	// Token: 0x04000058 RID: 88 RVA: 0x000590C0 File Offset: 0x00056AC0
	internal static al bz;

	// Token: 0x04000059 RID: 89 RVA: 0x0005C610 File Offset: 0x00059810
	internal static an b0;

	// Token: 0x0400005A RID: 90 RVA: 0x000590D8 File Offset: 0x00056AD8
	internal static aw b1;

	// Token: 0x0400005B RID: 91 RVA: 0x0005C9D0 File Offset: 0x00059BD0
	internal static ac b2;

	// Token: 0x0400005C RID: 92 RVA: 0x00020690 File Offset: 0x0001E090
	internal static method b3;

	// Token: 0x0400005D RID: 93 RVA: 0x0005C008 File Offset: 0x00059208
	internal static ax b4;

	// Token: 0x0400005E RID: 94 RVA: 0x00021050 File Offset: 0x0001EA50
	internal static ad b5;

	// Token: 0x0400005F RID: 95 RVA: 0x0005C970 File Offset: 0x00059B70
	internal static int b6;

	// Token: 0x04000060 RID: 96 RVA: 0x0005C978 File Offset: 0x00059B78
	internal static az b7;

	// Token: 0x04000061 RID: 97 RVA: 0x0005C248 File Offset: 0x00059448
	public static method b8;

	// Token: 0x04000062 RID: 98 RVA: 0x0005C258 File Offset: 0x00059458
	public static method b9;

	// Token: 0x04000063 RID: 99 RVA: 0x0005C238 File Offset: 0x00059438
	public static method ca;

	// Token: 0x04000064 RID: 100 RVA: 0x0005C318 File Offset: 0x00059518
	public static method cb;

	// Token: 0x04000065 RID: 101 RVA: 0x0005C308 File Offset: 0x00059508
	public static method cc;

	// Token: 0x04000066 RID: 102 RVA: 0x0005C2F8 File Offset: 0x000594F8
	public static method cd;

	// Token: 0x04000067 RID: 103 RVA: 0x0005C2E8 File Offset: 0x000594E8
	public static method ce;

	// Token: 0x04000068 RID: 104 RVA: 0x0005C2D8 File Offset: 0x000594D8
	public static method cf;

	// Token: 0x04000069 RID: 105 RVA: 0x0005C2C8 File Offset: 0x000594C8
	public static method cg;

	// Token: 0x0400006A RID: 106 RVA: 0x0005C2B8 File Offset: 0x000594B8
	public static method ch;

	// Token: 0x0400006B RID: 107 RVA: 0x0005C2A8 File Offset: 0x000594A8
	public static method ci;

	// Token: 0x0400006C RID: 108 RVA: 0x0005C298 File Offset: 0x00059498
	public static method cj;

	// Token: 0x0400006D RID: 109 RVA: 0x0005C288 File Offset: 0x00059488
	public static method ck;

	// Token: 0x0400006E RID: 110 RVA: 0x0005C278 File Offset: 0x00059478
	public static method cl;

	// Token: 0x0400006F RID: 111 RVA: 0x0005C268 File Offset: 0x00059468
	public static method cm;

	// Token: 0x04000070 RID: 112 RVA: 0x000213A0 File Offset: 0x0001EDA0
	internal static x cn;

	// Token: 0x04000071 RID: 113 RVA: 0x00021378 File Offset: 0x0001ED78
	internal static a1 co;

	// Token: 0x04000072 RID: 114 RVA: 0x00021060 File Offset: 0x0001EA60
	internal static a2 cp;

	// Token: 0x04000073 RID: 115 RVA: 0x00021064 File Offset: 0x0001EA64
	internal static a2 cq;

	// Token: 0x04000074 RID: 116 RVA: 0x00021390 File Offset: 0x0001ED90
	internal static v cr;

	// Token: 0x04000075 RID: 117 RVA: 0x00021358 File Offset: 0x0001ED58
	internal static s cs;

	// Token: 0x04000076 RID: 118 RVA: 0x00021338 File Offset: 0x0001ED38
	internal static q ct;

	// Token: 0x04000077 RID: 119 RVA: 0x00021310 File Offset: 0x0001ED10
	internal static g cu;

	// Token: 0x04000078 RID: 120 RVA: 0x000212F0 File Offset: 0x0001ECF0
	internal static q cv;

	// Token: 0x04000079 RID: 121 RVA: 0x000212D8 File Offset: 0x0001ECD8
	internal static k cw;

	// Token: 0x0400007A RID: 122 RVA: 0x000212B8 File Offset: 0x0001ECB8
	internal static y cx;

	// Token: 0x0400007B RID: 123 RVA: 0x00021298 File Offset: 0x0001EC98
	internal static z cy;

	// Token: 0x0400007C RID: 124 RVA: 0x00021278 File Offset: 0x0001EC78
	internal static s cz;

	// Token: 0x0400007D RID: 125 RVA: 0x00021258 File Offset: 0x0001EC58
	internal static q c0;

	// Token: 0x0400007E RID: 126 RVA: 0x00021230 File Offset: 0x0001EC30
	internal static u c1;

	// Token: 0x0400007F RID: 127 RVA: 0x00021208 File Offset: 0x0001EC08
	internal static t c2;

	// Token: 0x04000080 RID: 128 RVA: 0x000211E8 File Offset: 0x0001EBE8
	internal static z c3;

	// Token: 0x04000081 RID: 129 RVA: 0x000211C8 File Offset: 0x0001EBC8
	internal static y c4;

	// Token: 0x04000082 RID: 130 RVA: 0x000211A0 File Offset: 0x0001EBA0
	internal static t c5;

	// Token: 0x04000083 RID: 131 RVA: 0x00021178 File Offset: 0x0001EB78
	internal static g c6;

	// Token: 0x04000084 RID: 132 RVA: 0x00021158 File Offset: 0x0001EB58
	internal static z c7;

	// Token: 0x04000085 RID: 133 RVA: 0x00021130 File Offset: 0x0001EB30
	internal static g c8;

	// Token: 0x04000086 RID: 134 RVA: 0x00021108 File Offset: 0x0001EB08
	internal static u c9;

	// Token: 0x04000087 RID: 135 RVA: 0x000210E0 File Offset: 0x0001EAE0
	internal static g da;

	// Token: 0x04000088 RID: 136 RVA: 0x000210B8 File Offset: 0x0001EAB8
	internal static u db;

	// Token: 0x04000089 RID: 137 RVA: 0x000210A0 File Offset: 0x0001EAA0
	internal static r dc;

	// Token: 0x0400008A RID: 138 RVA: 0x00021088 File Offset: 0x0001EA88
	internal static k dd;

	// Token: 0x0400008B RID: 139 RVA: 0x00021068 File Offset: 0x0001EA68
	internal static z de;

	// Token: 0x0400008C RID: 140 RVA: 0x00059220 File Offset: 0x00056C20
	internal static ag df;

	// Token: 0x0400008D RID: 141 RVA: 0x000591A0 File Offset: 0x00056BA0
	internal static am dg;

	// Token: 0x0400008E RID: 142 RVA: 0x00059128 File Offset: 0x00056B28
	internal static ak dh;

	// Token: 0x0400008F RID: 143 RVA: 0x000591F8 File Offset: 0x00056BF8
	internal static ah di;

	// Token: 0x04000090 RID: 144 RVA: 0x00059178 File Offset: 0x00056B78
	internal static ah dj;

	// Token: 0x04000091 RID: 145 RVA: 0x00059100 File Offset: 0x00056B00
	internal static ah dk;

	// Token: 0x04000092 RID: 146 RVA: 0x000591B8 File Offset: 0x00056BB8
	internal static al dl;

	// Token: 0x04000093 RID: 147 RVA: 0x00059240 File Offset: 0x00056C40
	internal static al dm;

	// Token: 0x04000094 RID: 148 RVA: 0x00059138 File Offset: 0x00056B38
	internal static al dn;

	// Token: 0x04000095 RID: 149 RVA: 0x000591D0 File Offset: 0x00056BD0
	internal static aw dp;

	// Token: 0x04000096 RID: 150 RVA: 0x00059258 File Offset: 0x00056C58
	internal static aw dq;

	// Token: 0x04000097 RID: 151 RVA: 0x00059150 File Offset: 0x00056B50
	internal static aw dr;

	// Token: 0x04000098 RID: 152 RVA: 0x0005A090 File Offset: 0x00057A90
	internal static a7 ds;

	// Token: 0x04000099 RID: 153 RVA: 0x0005A040 File Offset: 0x00057A40
	internal static a8 dt;

	// Token: 0x0400009A RID: 154 RVA: 0x0005A018 File Offset: 0x00057A18
	internal static a8 du;

	// Token: 0x0400009B RID: 155 RVA: 0x0005C588 File Offset: 0x00059788
	internal static a9 dv;

	// Token: 0x0400009C RID: 156 RVA: 0x0005C5B0 File Offset: 0x000597B0
	internal static ba dw;

	// Token: 0x0400009D RID: 157 RVA: 0x0005A0B0 File Offset: 0x00057AB0
	internal static bb dx;

	// Token: 0x0400009E RID: 158 RVA: 0x0005A068 File Offset: 0x00057A68
	internal static a8 dy;

	// Token: 0x0400009F RID: 159 RVA: 0x0005C560 File Offset: 0x00059760
	internal static a9 dz;

	// Token: 0x040000A0 RID: 160 RVA: 0x0005C360 File Offset: 0x00059560
	internal static bc d0;

	// Token: 0x040000A1 RID: 161 RVA: 0x0005C348 File Offset: 0x00059548
	internal static bc d1;

	// Token: 0x040000A2 RID: 162 RVA: 0x0005C330 File Offset: 0x00059530
	internal static bc d2;

	// Token: 0x040000A3 RID: 163 RVA: 0x0005C370 File Offset: 0x00059570
	public static method d3;

	// Token: 0x040000A4 RID: 164 RVA: 0x0005C380 File Offset: 0x00059580
	public static method d4;

	// Token: 0x040000A5 RID: 165 RVA: 0x0005C390 File Offset: 0x00059590
	public static method d5;

	// Token: 0x040000A6 RID: 166 RVA: 0x0005C3A0 File Offset: 0x000595A0
	public static method d6;

	// Token: 0x040000A7 RID: 167 RVA: 0x000216A8 File Offset: 0x0001F0A8
	internal static s d7;

	// Token: 0x040000A8 RID: 168 RVA: 0x00021688 File Offset: 0x0001F088
	internal static q d8;

	// Token: 0x040000A9 RID: 169 RVA: 0x00021660 File Offset: 0x0001F060
	internal static g d9;

	// Token: 0x040000AA RID: 170 RVA: 0x00021640 File Offset: 0x0001F040
	internal static q ea;

	// Token: 0x040000AB RID: 171 RVA: 0x00021628 File Offset: 0x0001F028
	internal static k eb;

	// Token: 0x040000AC RID: 172 RVA: 0x00021608 File Offset: 0x0001F008
	internal static y ec;

	// Token: 0x040000AD RID: 173 RVA: 0x000215E8 File Offset: 0x0001EFE8
	internal static z ed;

	// Token: 0x040000AE RID: 174 RVA: 0x000215C8 File Offset: 0x0001EFC8
	internal static s ee;

	// Token: 0x040000AF RID: 175 RVA: 0x000215A8 File Offset: 0x0001EFA8
	internal static q ef;

	// Token: 0x040000B0 RID: 176 RVA: 0x00021580 File Offset: 0x0001EF80
	internal static u eg;

	// Token: 0x040000B1 RID: 177 RVA: 0x00021558 File Offset: 0x0001EF58
	internal static t eh;

	// Token: 0x040000B2 RID: 178 RVA: 0x00021538 File Offset: 0x0001EF38
	internal static z ei;

	// Token: 0x040000B3 RID: 179 RVA: 0x00021518 File Offset: 0x0001EF18
	internal static y ej;

	// Token: 0x040000B4 RID: 180 RVA: 0x000214F0 File Offset: 0x0001EEF0
	internal static t ek;

	// Token: 0x040000B5 RID: 181 RVA: 0x000214C8 File Offset: 0x0001EEC8
	internal static g el;

	// Token: 0x040000B6 RID: 182 RVA: 0x000214A8 File Offset: 0x0001EEA8
	internal static z em;

	// Token: 0x040000B7 RID: 183 RVA: 0x00021480 File Offset: 0x0001EE80
	internal static g en;

	// Token: 0x040000B8 RID: 184 RVA: 0x00021458 File Offset: 0x0001EE58
	internal static u eo;

	// Token: 0x040000B9 RID: 185 RVA: 0x00021430 File Offset: 0x0001EE30
	internal static g ep;

	// Token: 0x040000BA RID: 186 RVA: 0x00021408 File Offset: 0x0001EE08
	internal static u eq;

	// Token: 0x040000BB RID: 187 RVA: 0x000213F0 File Offset: 0x0001EDF0
	internal static r er;

	// Token: 0x040000BC RID: 188 RVA: 0x000213D8 File Offset: 0x0001EDD8
	internal static k es;

	// Token: 0x040000BD RID: 189 RVA: 0x000213B8 File Offset: 0x0001EDB8
	internal static z et;

	// Token: 0x040000BE RID: 190 RVA: 0x00021A60 File Offset: 0x0001F460
	internal static v eu;

	// Token: 0x040000BF RID: 191 RVA: 0x000216C8 File Offset: 0x0001F0C8
	internal static bh ev;

	// Token: 0x040000C0 RID: 192 RVA: 0x000216CC File Offset: 0x0001F0CC
	internal static bj ew;

	// Token: 0x040000C1 RID: 193 RVA: 0x000216D8 File Offset: 0x0001F0D8
	internal static q ex;

	// Token: 0x040000C2 RID: 194 RVA: 0x000216F8 File Offset: 0x0001F0F8
	internal static bi ey;

	// Token: 0x040000C3 RID: 195 RVA: 0x00021708 File Offset: 0x0001F108
	internal static bj ez;

	// Token: 0x040000C4 RID: 196 RVA: 0x00021710 File Offset: 0x0001F110
	internal static g e0;

	// Token: 0x040000C5 RID: 197 RVA: 0x00021738 File Offset: 0x0001F138
	internal static bl e1;

	// Token: 0x040000C6 RID: 198 RVA: 0x00021A70 File Offset: 0x0001F470
	internal static w e2;

	// Token: 0x040000C7 RID: 199 RVA: 0x00021A40 File Offset: 0x0001F440
	internal static s e3;

	// Token: 0x040000C8 RID: 200 RVA: 0x00021A20 File Offset: 0x0001F420
	internal static q e4;

	// Token: 0x040000C9 RID: 201 RVA: 0x000219F8 File Offset: 0x0001F3F8
	internal static g e5;

	// Token: 0x040000CA RID: 202 RVA: 0x000219D8 File Offset: 0x0001F3D8
	internal static q e6;

	// Token: 0x040000CB RID: 203 RVA: 0x000219C0 File Offset: 0x0001F3C0
	internal static k e7;

	// Token: 0x040000CC RID: 204 RVA: 0x000219A0 File Offset: 0x0001F3A0
	internal static y e8;

	// Token: 0x040000CD RID: 205 RVA: 0x00021980 File Offset: 0x0001F380
	internal static z e9;

	// Token: 0x040000CE RID: 206 RVA: 0x00021960 File Offset: 0x0001F360
	internal static s fa;

	// Token: 0x040000CF RID: 207 RVA: 0x00021940 File Offset: 0x0001F340
	internal static q fb;

	// Token: 0x040000D0 RID: 208 RVA: 0x00021918 File Offset: 0x0001F318
	internal static u fc;

	// Token: 0x040000D1 RID: 209 RVA: 0x000218F0 File Offset: 0x0001F2F0
	internal static t fd;

	// Token: 0x040000D2 RID: 210 RVA: 0x000218D0 File Offset: 0x0001F2D0
	internal static z fe;

	// Token: 0x040000D3 RID: 211 RVA: 0x000218B0 File Offset: 0x0001F2B0
	internal static y ff;

	// Token: 0x040000D4 RID: 212 RVA: 0x00021888 File Offset: 0x0001F288
	internal static t fg;

	// Token: 0x040000D5 RID: 213 RVA: 0x00021860 File Offset: 0x0001F260
	internal static g fh;

	// Token: 0x040000D6 RID: 214 RVA: 0x00021840 File Offset: 0x0001F240
	internal static z fi;

	// Token: 0x040000D7 RID: 215 RVA: 0x00021818 File Offset: 0x0001F218
	internal static g fj;

	// Token: 0x040000D8 RID: 216 RVA: 0x000217F0 File Offset: 0x0001F1F0
	internal static u fk;

	// Token: 0x040000D9 RID: 217 RVA: 0x000217C8 File Offset: 0x0001F1C8
	internal static g fl;

	// Token: 0x040000DA RID: 218 RVA: 0x000217A0 File Offset: 0x0001F1A0
	internal static u fm;

	// Token: 0x040000DB RID: 219 RVA: 0x00021788 File Offset: 0x0001F188
	internal static r fn;

	// Token: 0x040000DC RID: 220 RVA: 0x00021770 File Offset: 0x0001F170
	internal static k fo;

	// Token: 0x040000DD RID: 221 RVA: 0x00021750 File Offset: 0x0001F150
	internal static z fp;

	// Token: 0x040000DE RID: 222 RVA: 0x0005CFC8 File Offset: 0x0005A1C8
	internal static double fq;

	// Token: 0x040000DF RID: 223 RVA: 0x0005D0E0 File Offset: 0x0005A2E0
	internal static Struct1 fr;

	// Token: 0x040000E0 RID: 224 RVA: 0x000206C8 File Offset: 0x0001E0C8
	internal static method fs;

	// Token: 0x040000E1 RID: 225 RVA: 0x0005D0C8 File Offset: 0x0005A2C8
	internal static Struct1 ft;

	// Token: 0x040000E2 RID: 226 RVA: 0x000206C0 File Offset: 0x0001E0C0
	internal static method fu;

	// Token: 0x040000E3 RID: 227 RVA: 0x0005D0B0 File Offset: 0x0005A2B0
	internal static Struct1 fv;

	// Token: 0x040000E4 RID: 228 RVA: 0x000206B8 File Offset: 0x0001E0B8
	internal static method fw;

	// Token: 0x040000E5 RID: 229 RVA: 0x0005D098 File Offset: 0x0005A298
	internal static Struct15 fx;

	// Token: 0x040000E6 RID: 230 RVA: 0x000206B0 File Offset: 0x0001E0B0
	internal static method fy;

	// Token: 0x040000E7 RID: 231 RVA: 0x0005D080 File Offset: 0x0005A280
	internal static Struct15 fz;

	// Token: 0x040000E8 RID: 232 RVA: 0x000206A8 File Offset: 0x0001E0A8
	internal static method f0;

	// Token: 0x040000E9 RID: 233 RVA: 0x0005D068 File Offset: 0x0005A268
	internal static Struct15 f1;

	// Token: 0x040000EA RID: 234 RVA: 0x000206A0 File Offset: 0x0001E0A0
	internal static method f2;

	// Token: 0x040000EB RID: 235 RVA: 0x0005D050 File Offset: 0x0005A250
	internal static Struct15 f3;

	// Token: 0x040000EC RID: 236 RVA: 0x00020698 File Offset: 0x0001E098
	internal static method f4;

	// Token: 0x040000ED RID: 237 RVA: 0x0005C3B0 File Offset: 0x000595B0
	public static method f5;

	// Token: 0x040000EE RID: 238 RVA: 0x00021A88 File Offset: 0x0001F488
	public unsafe static int** f6;

	// Token: 0x040000EF RID: 239 RVA: 0x00021D80 File Offset: 0x0001F780
	internal static s f7;

	// Token: 0x040000F0 RID: 240 RVA: 0x00021D60 File Offset: 0x0001F760
	internal static q f8;

	// Token: 0x040000F1 RID: 241 RVA: 0x00021D38 File Offset: 0x0001F738
	internal static g f9;

	// Token: 0x040000F2 RID: 242 RVA: 0x00021D18 File Offset: 0x0001F718
	internal static q ga;

	// Token: 0x040000F3 RID: 243 RVA: 0x00021D00 File Offset: 0x0001F700
	internal static k gb;

	// Token: 0x040000F4 RID: 244 RVA: 0x00021CE0 File Offset: 0x0001F6E0
	internal static y gc;

	// Token: 0x040000F5 RID: 245 RVA: 0x00021CC0 File Offset: 0x0001F6C0
	internal static z gd;

	// Token: 0x040000F6 RID: 246 RVA: 0x00021CA0 File Offset: 0x0001F6A0
	internal static s ge;

	// Token: 0x040000F7 RID: 247 RVA: 0x00021C80 File Offset: 0x0001F680
	internal static q gf;

	// Token: 0x040000F8 RID: 248 RVA: 0x00021C58 File Offset: 0x0001F658
	internal static u gg;

	// Token: 0x040000F9 RID: 249 RVA: 0x00021C30 File Offset: 0x0001F630
	internal static t gh;

	// Token: 0x040000FA RID: 250 RVA: 0x00021C10 File Offset: 0x0001F610
	internal static z gi;

	// Token: 0x040000FB RID: 251 RVA: 0x00021BF0 File Offset: 0x0001F5F0
	internal static y gj;

	// Token: 0x040000FC RID: 252 RVA: 0x00021BC8 File Offset: 0x0001F5C8
	internal static t gk;

	// Token: 0x040000FD RID: 253 RVA: 0x00021BA0 File Offset: 0x0001F5A0
	internal static g gl;

	// Token: 0x040000FE RID: 254 RVA: 0x00021B80 File Offset: 0x0001F580
	internal static z gm;

	// Token: 0x040000FF RID: 255 RVA: 0x00021B58 File Offset: 0x0001F558
	internal static g gn;

	// Token: 0x04000100 RID: 256 RVA: 0x00021B30 File Offset: 0x0001F530
	internal static u go;

	// Token: 0x04000101 RID: 257 RVA: 0x00021B08 File Offset: 0x0001F508
	internal static g gp;

	// Token: 0x04000102 RID: 258 RVA: 0x00021AE0 File Offset: 0x0001F4E0
	internal static u gq;

	// Token: 0x04000103 RID: 259 RVA: 0x00021AC8 File Offset: 0x0001F4C8
	internal static r gr;

	// Token: 0x04000104 RID: 260 RVA: 0x00021AB0 File Offset: 0x0001F4B0
	internal static k gs;

	// Token: 0x04000105 RID: 261 RVA: 0x00021A90 File Offset: 0x0001F490
	internal static z gt;

	// Token: 0x04000106 RID: 262 RVA: 0x000220B0 File Offset: 0x0001FAB0
	internal static s gu;

	// Token: 0x04000107 RID: 263 RVA: 0x00022090 File Offset: 0x0001FA90
	internal static q gv;

	// Token: 0x04000108 RID: 264 RVA: 0x00022068 File Offset: 0x0001FA68
	internal static g gw;

	// Token: 0x04000109 RID: 265 RVA: 0x00022048 File Offset: 0x0001FA48
	internal static q gx;

	// Token: 0x0400010A RID: 266 RVA: 0x00022030 File Offset: 0x0001FA30
	internal static k gy;

	// Token: 0x0400010B RID: 267 RVA: 0x00022010 File Offset: 0x0001FA10
	internal static y gz;

	// Token: 0x0400010C RID: 268 RVA: 0x00021FF0 File Offset: 0x0001F9F0
	internal static z g0;

	// Token: 0x0400010D RID: 269 RVA: 0x00021FD0 File Offset: 0x0001F9D0
	internal static s g1;

	// Token: 0x0400010E RID: 270 RVA: 0x00021FB0 File Offset: 0x0001F9B0
	internal static q g2;

	// Token: 0x0400010F RID: 271 RVA: 0x00021F88 File Offset: 0x0001F988
	internal static u g3;

	// Token: 0x04000110 RID: 272 RVA: 0x00021F60 File Offset: 0x0001F960
	internal static t g4;

	// Token: 0x04000111 RID: 273 RVA: 0x00021F40 File Offset: 0x0001F940
	internal static z g5;

	// Token: 0x04000112 RID: 274 RVA: 0x00021F20 File Offset: 0x0001F920
	internal static y g6;

	// Token: 0x04000113 RID: 275 RVA: 0x00021EF8 File Offset: 0x0001F8F8
	internal static t g7;

	// Token: 0x04000114 RID: 276 RVA: 0x00021ED0 File Offset: 0x0001F8D0
	internal static g g8;

	// Token: 0x04000115 RID: 277 RVA: 0x00021EB0 File Offset: 0x0001F8B0
	internal static z g9;

	// Token: 0x04000116 RID: 278 RVA: 0x00021E88 File Offset: 0x0001F888
	internal static g ha;

	// Token: 0x04000117 RID: 279 RVA: 0x00021E60 File Offset: 0x0001F860
	internal static u hb;

	// Token: 0x04000118 RID: 280 RVA: 0x00021E38 File Offset: 0x0001F838
	internal static g hc;

	// Token: 0x04000119 RID: 281 RVA: 0x00021DF0 File Offset: 0x0001F7F0
	internal static u hd;

	// Token: 0x0400011A RID: 282 RVA: 0x00021DD8 File Offset: 0x0001F7D8
	internal static r he;

	// Token: 0x0400011B RID: 283 RVA: 0x00021DC0 File Offset: 0x0001F7C0
	internal static k hf;

	// Token: 0x0400011C RID: 284 RVA: 0x00021DA0 File Offset: 0x0001F7A0
	internal static z hg;

	// Token: 0x0400011D RID: 285 RVA: 0x00059320 File Offset: 0x00056D20
	internal static am hh;

	// Token: 0x0400011E RID: 286 RVA: 0x000592A8 File Offset: 0x00056CA8
	internal static ak hi;

	// Token: 0x0400011F RID: 287 RVA: 0x000592F8 File Offset: 0x00056CF8
	internal static ah hj;

	// Token: 0x04000120 RID: 288 RVA: 0x00059280 File Offset: 0x00056C80
	internal static ah hk;

	// Token: 0x04000121 RID: 289 RVA: 0x00059338 File Offset: 0x00056D38
	internal static al hl;

	// Token: 0x04000122 RID: 290 RVA: 0x0005C710 File Offset: 0x00059910
	internal static b2 hm;

	// Token: 0x04000123 RID: 291 RVA: 0x000592B8 File Offset: 0x00056CB8
	internal static al hn;

	// Token: 0x04000124 RID: 292 RVA: 0x0005C6D0 File Offset: 0x000598D0
	internal static bn ho;

	// Token: 0x04000125 RID: 293 RVA: 0x00059350 File Offset: 0x00056D50
	internal static aw hp;

	// Token: 0x04000126 RID: 294 RVA: 0x000592D0 File Offset: 0x00056CD0
	internal static aw hq;

	// Token: 0x04000127 RID: 295 RVA: 0x0005C400 File Offset: 0x00059600
	internal static br hr;

	// Token: 0x04000128 RID: 296 RVA: 0x00021E28 File Offset: 0x0001F828
	internal static b3 hs;

	// Token: 0x04000129 RID: 297 RVA: 0x00021E18 File Offset: 0x0001F818
	internal static b3 ht;

	// Token: 0x0400012A RID: 298 RVA: 0x0005D408 File Offset: 0x0005A608
	internal static by hu;

	// Token: 0x0400012B RID: 299 RVA: 0x000206D0 File Offset: 0x0001E0D0
	internal static method hv;

	// Token: 0x0400012C RID: 300 RVA: 0x0005C3C8 File Offset: 0x000595C8
	internal static br hw;

	// Token: 0x0400012D RID: 301 RVA: 0x0005C440 File Offset: 0x00059640
	public static method hx;

	// Token: 0x0400012E RID: 302 RVA: 0x0005C430 File Offset: 0x00059630
	public static method hy;

	// Token: 0x0400012F RID: 303 RVA: 0x0005C490 File Offset: 0x00059690
	public static method hz;

	// Token: 0x04000130 RID: 304 RVA: 0x0005C480 File Offset: 0x00059680
	public static method h0;

	// Token: 0x04000131 RID: 305 RVA: 0x0005C470 File Offset: 0x00059670
	public static method h1;

	// Token: 0x04000132 RID: 306 RVA: 0x0005C460 File Offset: 0x00059660
	public static method h2;

	// Token: 0x04000133 RID: 307 RVA: 0x0005C450 File Offset: 0x00059650
	public static method h3;

	// Token: 0x04000134 RID: 308 RVA: 0x000220D0 File Offset: 0x0001FAD0
	internal static g h4;

	// Token: 0x04000135 RID: 309 RVA: 0x000220F8 File Offset: 0x0001FAF8
	internal static l h5;

	// Token: 0x04000136 RID: 310 RVA: 0x00022124 File Offset: 0x0001FB24
	internal static f h6;

	// Token: 0x04000137 RID: 311 RVA: 0x00022128 File Offset: 0x0001FB28
	internal static f h7;

	// Token: 0x04000138 RID: 312 RVA: 0x0002212C File Offset: 0x0001FB2C
	internal static f h8;

	// Token: 0x04000139 RID: 313 RVA: 0x00022130 File Offset: 0x0001FB30
	internal static f h9;

	// Token: 0x0400013A RID: 314 RVA: 0x00022138 File Offset: 0x0001FB38
	internal static h ia;

	// Token: 0x0400013B RID: 315 RVA: 0x00022140 File Offset: 0x0001FB40
	internal static k ib;

	// Token: 0x0400013C RID: 316 RVA: 0x00022158 File Offset: 0x0001FB58
	internal static n ic;

	// Token: 0x0400013D RID: 317 RVA: 0x00022170 File Offset: 0x0001FB70
	internal static m id;

	// Token: 0x0400013E RID: 318 RVA: 0x00022348 File Offset: 0x0001FD48
	internal static i ie;

	// Token: 0x0400013F RID: 319 RVA: 0x00022358 File Offset: 0x0001FD58
	internal static i ig;

	// Token: 0x04000140 RID: 320 RVA: 0x00022368 File Offset: 0x0001FD68
	internal static l ih;

	// Token: 0x04000141 RID: 321 RVA: 0x00022398 File Offset: 0x0001FD98
	internal static n ii;

	// Token: 0x04000142 RID: 322 RVA: 0x000223B0 File Offset: 0x0001FDB0
	internal static e ij;

	// Token: 0x04000143 RID: 323 RVA: 0x000223C8 File Offset: 0x0001FDC8
	internal static n ik;

	// Token: 0x04000144 RID: 324 RVA: 0x000223E0 File Offset: 0x0001FDE0
	internal static j il;

	// Token: 0x04000145 RID: 325 RVA: 0x000223F0 File Offset: 0x0001FDF0
	internal static h im;

	// Token: 0x04000146 RID: 326 RVA: 0x000223F8 File Offset: 0x0001FDF8
	internal static n @in;

	// Token: 0x04000147 RID: 327 RVA: 0x00022410 File Offset: 0x0001FE10
	internal static m io;

	// Token: 0x04000148 RID: 328 RVA: 0x00022420 File Offset: 0x0001FE20
	internal static n ip;

	// Token: 0x04000149 RID: 329 RVA: 0x00022438 File Offset: 0x0001FE38
	internal static d iq;

	// Token: 0x0400014A RID: 330 RVA: 0x00022180 File Offset: 0x0001FB80
	internal static z ir;

	// Token: 0x0400014B RID: 331 RVA: 0x000221A0 File Offset: 0x0001FBA0
	internal static k @is;

	// Token: 0x0400014C RID: 332 RVA: 0x000221B8 File Offset: 0x0001FBB8
	internal static r it;

	// Token: 0x0400014D RID: 333 RVA: 0x000221D0 File Offset: 0x0001FBD0
	internal static u iu;

	// Token: 0x0400014E RID: 334 RVA: 0x000221F8 File Offset: 0x0001FBF8
	internal static g iv;

	// Token: 0x0400014F RID: 335 RVA: 0x00022220 File Offset: 0x0001FC20
	internal static u iw;

	// Token: 0x04000150 RID: 336 RVA: 0x00022248 File Offset: 0x0001FC48
	internal static g ix;

	// Token: 0x04000151 RID: 337 RVA: 0x00022270 File Offset: 0x0001FC70
	internal static z iy;

	// Token: 0x04000152 RID: 338 RVA: 0x00022290 File Offset: 0x0001FC90
	internal static g iz;

	// Token: 0x04000153 RID: 339 RVA: 0x000222B8 File Offset: 0x0001FCB8
	internal static t i0;

	// Token: 0x04000154 RID: 340 RVA: 0x000222E0 File Offset: 0x0001FCE0
	internal static y i1;

	// Token: 0x04000155 RID: 341 RVA: 0x00022300 File Offset: 0x0001FD00
	internal static z i2;

	// Token: 0x04000156 RID: 342 RVA: 0x00022320 File Offset: 0x0001FD20
	internal static t i3;

	// Token: 0x04000157 RID: 343 RVA: 0x00022448 File Offset: 0x0001FE48
	internal static u i4;

	// Token: 0x04000158 RID: 344 RVA: 0x00022470 File Offset: 0x0001FE70
	internal static q i5;

	// Token: 0x04000159 RID: 345 RVA: 0x00022490 File Offset: 0x0001FE90
	internal static s i6;

	// Token: 0x0400015A RID: 346 RVA: 0x000224B0 File Offset: 0x0001FEB0
	internal static z i7;

	// Token: 0x0400015B RID: 347 RVA: 0x000224D0 File Offset: 0x0001FED0
	internal static y i8;

	// Token: 0x0400015C RID: 348 RVA: 0x000224F0 File Offset: 0x0001FEF0
	internal static k i9;

	// Token: 0x0400015D RID: 349 RVA: 0x00022508 File Offset: 0x0001FF08
	internal static q ja;

	// Token: 0x0400015E RID: 350 RVA: 0x00022528 File Offset: 0x0001FF28
	internal static g jb;

	// Token: 0x0400015F RID: 351 RVA: 0x00022550 File Offset: 0x0001FF50
	internal static q jc;

	// Token: 0x04000160 RID: 352 RVA: 0x00022570 File Offset: 0x0001FF70
	internal static s jd;

	// Token: 0x04000161 RID: 353 RVA: 0x0005D6E8 File Offset: 0x0005A8E8
	internal static b8 je;

	// Token: 0x04000162 RID: 354 RVA: 0x000206E0 File Offset: 0x0001E0E0
	internal static method jf;

	// Token: 0x04000163 RID: 355 RVA: 0x0005D6A0 File Offset: 0x0005A8A0
	internal static b7 jg;

	// Token: 0x04000164 RID: 356 RVA: 0x000206D8 File Offset: 0x0001E0D8
	internal static method jh;

	// Token: 0x04000165 RID: 357 RVA: 0x0005C4A8 File Offset: 0x000596A8
	internal static int ji;

	// Token: 0x04000166 RID: 358 RVA: 0x0005D698 File Offset: 0x0005A898
	internal static bool jj;

	// Token: 0x04000167 RID: 359 RVA: 0x0005A160 File Offset: 0x00057B60
	internal unsafe static b6* jk;

	// Token: 0x04000168 RID: 360 RVA: 0x0005A158 File Offset: 0x00057B58
	internal unsafe static b6* jl;

	// Token: 0x04000169 RID: 361 RVA: 0x0005C4A0 File Offset: 0x000596A0
	internal unsafe static void* jm;

	// Token: 0x0400016A RID: 362 RVA: 0x0005D420 File Offset: 0x0005A620
	internal static int jn;

	// Token: 0x0400016B RID: 363 RVA: 0x00022920 File Offset: 0x00020320
	internal static s jo;

	// Token: 0x0400016C RID: 364 RVA: 0x00022900 File Offset: 0x00020300
	internal static q jp;

	// Token: 0x0400016D RID: 365 RVA: 0x000228D8 File Offset: 0x000202D8
	internal static g jq;

	// Token: 0x0400016E RID: 366 RVA: 0x000228B8 File Offset: 0x000202B8
	internal static q jr;

	// Token: 0x0400016F RID: 367 RVA: 0x000228A0 File Offset: 0x000202A0
	internal static k js;

	// Token: 0x04000170 RID: 368 RVA: 0x00022880 File Offset: 0x00020280
	internal static y jt;

	// Token: 0x04000171 RID: 369 RVA: 0x00022860 File Offset: 0x00020260
	internal static z ju;

	// Token: 0x04000172 RID: 370 RVA: 0x00022840 File Offset: 0x00020240
	internal static s jv;

	// Token: 0x04000173 RID: 371 RVA: 0x00022820 File Offset: 0x00020220
	internal static q jw;

	// Token: 0x04000174 RID: 372 RVA: 0x000227F8 File Offset: 0x000201F8
	internal static u jx;

	// Token: 0x04000175 RID: 373 RVA: 0x000227D0 File Offset: 0x000201D0
	internal static t jy;

	// Token: 0x04000176 RID: 374 RVA: 0x000227B0 File Offset: 0x000201B0
	internal static z jz;

	// Token: 0x04000177 RID: 375 RVA: 0x00022790 File Offset: 0x00020190
	internal static y j0;

	// Token: 0x04000178 RID: 376 RVA: 0x00022768 File Offset: 0x00020168
	internal static t j1;

	// Token: 0x04000179 RID: 377 RVA: 0x00022740 File Offset: 0x00020140
	internal static g j2;

	// Token: 0x0400017A RID: 378 RVA: 0x00022720 File Offset: 0x00020120
	internal static z j3;

	// Token: 0x0400017B RID: 379 RVA: 0x000226F8 File Offset: 0x000200F8
	internal static g j4;

	// Token: 0x0400017C RID: 380 RVA: 0x000226D0 File Offset: 0x000200D0
	internal static u j5;

	// Token: 0x0400017D RID: 381 RVA: 0x000226A8 File Offset: 0x000200A8
	internal static g j6;

	// Token: 0x0400017E RID: 382 RVA: 0x00022680 File Offset: 0x00020080
	internal static u j7;

	// Token: 0x0400017F RID: 383 RVA: 0x00022668 File Offset: 0x00020068
	internal static r j8;

	// Token: 0x04000180 RID: 384 RVA: 0x00022650 File Offset: 0x00020050
	internal static k j9;

	// Token: 0x04000181 RID: 385 RVA: 0x00022630 File Offset: 0x00020030
	internal static z ka;

	// Token: 0x04000182 RID: 386 RVA: 0x0005D830 File Offset: 0x0005AA30
	internal static bu kb;

	// Token: 0x04000183 RID: 387 RVA: 0x000206E8 File Offset: 0x0001E0E8
	internal static method kc;

	// Token: 0x04000184 RID: 388 RVA: 0x0005C4B0 File Offset: 0x000596B0
	internal static double kd;

	// Token: 0x04000185 RID: 389 RVA: 0x0005E000 File Offset: 0x0005B200
	internal static cb ke;

	// Token: 0x04000186 RID: 390 RVA: 0x000206F0 File Offset: 0x0001E0F0
	internal static method kf;

	// Token: 0x04000187 RID: 391 RVA: 0x00020638 File Offset: 0x0001E038
	internal static cc kg;

	// Token: 0x04000188 RID: 392 RVA: 0x00020688 File Offset: 0x0001E088
	internal static method kh;

	// Token: 0x04000189 RID: 393 RVA: 0x00022A48 File Offset: 0x00020448
	internal static b9 ki;

	// Token: 0x0400018A RID: 394 RVA: 0x00022A38 File Offset: 0x00020438
	internal static b9 kj;

	// Token: 0x0400018B RID: 395
	[FixedAddressValueType]
	internal static int kk;

	// Token: 0x0400018C RID: 396 RVA: 0x00020648 File Offset: 0x0001E048
	internal static method kl;

	// Token: 0x0400018D RID: 397
	[FixedAddressValueType]
	internal static Progress km;

	// Token: 0x0400018E RID: 398 RVA: 0x00020660 File Offset: 0x0001E060
	internal static method kn;

	// Token: 0x0400018F RID: 399 RVA: 0x00022A58 File Offset: 0x00020458
	internal static b9 ko;

	// Token: 0x04000190 RID: 400 RVA: 0x00022A68 File Offset: 0x00020468
	internal static b9 kp;

	// Token: 0x04000191 RID: 401
	[FixedAddressValueType]
	internal static Progress kq;

	// Token: 0x04000192 RID: 402 RVA: 0x0005E014 File Offset: 0x0005B214
	internal static bool kr;

	// Token: 0x04000193 RID: 403 RVA: 0x0005C534 File Offset: 0x00059734
	internal static TriBool ks;

	// Token: 0x04000194 RID: 404 RVA: 0x0005E017 File Offset: 0x0005B217
	internal static bool kt;

	// Token: 0x04000195 RID: 405 RVA: 0x0005E010 File Offset: 0x0005B210
	internal static int ku;

	// Token: 0x04000196 RID: 406
	[FixedAddressValueType]
	internal static int kv;

	// Token: 0x04000197 RID: 407 RVA: 0x0005E016 File Offset: 0x0005B216
	internal static bool kw;

	// Token: 0x04000198 RID: 408
	[FixedAddressValueType]
	internal static bool kx;

	// Token: 0x04000199 RID: 409
	[FixedAddressValueType]
	internal static Progress ky;

	// Token: 0x0400019A RID: 410 RVA: 0x0005E015 File Offset: 0x0005B215
	internal static bool kz;

	// Token: 0x0400019B RID: 411
	[FixedAddressValueType]
	internal static Progress k0;

	// Token: 0x0400019C RID: 412 RVA: 0x0005C530 File Offset: 0x00059730
	internal static TriBool k1;

	// Token: 0x0400019D RID: 413 RVA: 0x000206F8 File Offset: 0x0001E0F8
	internal static ci k2;

	// Token: 0x0400019E RID: 414 RVA: 0x00020708 File Offset: 0x0001E108
	internal static ci k3;

	// Token: 0x0400019F RID: 415 RVA: 0x00020668 File Offset: 0x0001E068
	internal static method k4;

	// Token: 0x040001A0 RID: 416 RVA: 0x00020630 File Offset: 0x0001E030
	internal static ci k5;

	// Token: 0x040001A1 RID: 417 RVA: 0x00020678 File Offset: 0x0001E078
	internal static ci k6;

	// Token: 0x040001A2 RID: 418 RVA: 0x00020670 File Offset: 0x0001E070
	internal static method k7;

	// Token: 0x040001A3 RID: 419 RVA: 0x00020700 File Offset: 0x0001E100
	internal static ci k8;

	// Token: 0x040001A4 RID: 420 RVA: 0x00020640 File Offset: 0x0001E040
	internal static method k9;

	// Token: 0x040001A5 RID: 421 RVA: 0x00020680 File Offset: 0x0001E080
	internal static ci la;

	// Token: 0x040001A6 RID: 422 RVA: 0x00020658 File Offset: 0x0001E058
	internal static method lb;

	// Token: 0x040001A7 RID: 423 RVA: 0x00020650 File Offset: 0x0001E050
	internal static method lc;

	// Token: 0x040001A8 RID: 424 RVA: 0x0005C538 File Offset: 0x00059738
	public static method ld;

	// Token: 0x040001A9 RID: 425 RVA: 0x0005C548 File Offset: 0x00059748
	public static method le;

	// Token: 0x040001AA RID: 426 RVA: 0x00022A78 File Offset: 0x00020478
	public unsafe static int** lf;

	// Token: 0x040001AB RID: 427 RVA: 0x00022A80 File Offset: 0x00020480
	public unsafe static int** lg;

	// Token: 0x040001AC RID: 428 RVA: 0x0005E1A0 File Offset: 0x0005B3A0
	internal unsafe static method* lh;

	// Token: 0x040001AD RID: 429 RVA: 0x0005E198 File Offset: 0x0005B398
	internal static ulong li;

	// Token: 0x040001AE RID: 430
	[FixedAddressValueType]
	internal unsafe static method* lj;

	// Token: 0x040001AF RID: 431
	[FixedAddressValueType]
	internal unsafe static void* lk;

	// Token: 0x040001B0 RID: 432
	[FixedAddressValueType]
	internal static int ll;

	// Token: 0x040001B1 RID: 433 RVA: 0x0005E1A8 File Offset: 0x0005B3A8
	internal unsafe static method* lm;

	// Token: 0x040001B2 RID: 434
	[FixedAddressValueType]
	internal static ulong ln;

	// Token: 0x040001B3 RID: 435
	[FixedAddressValueType]
	internal unsafe static method* lo;

	// Token: 0x040001B4 RID: 436 RVA: 0x00022960 File Offset: 0x00020360
	internal static ao lp;

	// Token: 0x040001B5 RID: 437 RVA: 0x00062000 File Offset: 0x0005AC00
	internal static ca lq;

	// Token: 0x040001B6 RID: 438 RVA: 0x0005DF80 File Offset: 0x0005B180
	internal static b5 lr;

	// Token: 0x040001B7 RID: 439 RVA: 0x000205F8 File Offset: 0x0001DFF8
	internal static cg ls;

	// Token: 0x040001B8 RID: 440 RVA: 0x0005D990 File Offset: 0x0005AB90
	internal static __scrt_native_startup_state lt;

	// Token: 0x040001B9 RID: 441 RVA: 0x0005D998 File Offset: 0x0005AB98
	internal unsafe static void* lu;

	// Token: 0x040001BA RID: 442 RVA: 0x000205D0 File Offset: 0x0001DFD0
	internal static cj lv;

	// Token: 0x040001BB RID: 443 RVA: 0x000205F0 File Offset: 0x0001DFF0
	internal static cg lw;

	// Token: 0x040001BC RID: 444 RVA: 0x0005C4BC File Offset: 0x000596BC
	internal static uint lx;

	// Token: 0x040001BD RID: 445 RVA: 0x000205E8 File Offset: 0x0001DFE8
	internal static cj ly;

	// Token: 0x040001BE RID: 446 RVA: 0x0005C558 File Offset: 0x00059758
	internal static int lz;
}
