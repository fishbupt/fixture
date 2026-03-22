using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AgilentPNA835x
{
	// Token: 0x02000154 RID: 340
	[CompilerGenerated]
	[DefaultMember("Name")]
	[Guid("9BB9010F-5F44-4709-BAEE-9AC48428BC6A")]
	[TypeIdentifier]
	[ComImport]
	public interface IMeasurement2 : IMeasurement
	{
		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x060012CF RID: 4815
		// (set) Token: 0x060012D0 RID: 4816
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060012D1 RID: 4817
		void _VtblGap1_19();

		// Token: 0x060012D2 RID: 4818
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object getData([In] NADataStore DataStore, [In] NADataFormat DataFormat);

		// Token: 0x060012D3 RID: 4819
		void _VtblGap2_7();

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x060012D5 RID: 4821
		// (set) Token: 0x060012D4 RID: 4820
		[DispId(22)]
		NACalType CalibrationType { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060012D6 RID: 4822
		void _VtblGap3_29();

		// Token: 0x060012D7 RID: 4823
		[DispId(47)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060012D8 RID: 4824
		void _VtblGap4_19();

		// Token: 0x060012D9 RID: 4825
		[DispId(62)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetXAxisValues();
	}
}
