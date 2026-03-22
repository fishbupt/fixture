using System;
using System.Runtime.InteropServices;

namespace AFR
{
	// Token: 0x0200001E RID: 30
	[ComVisible(true)]
	[Guid("AEE0558F-E6C1-4480-A536-D8D62020C73F")]
	public interface IAutoFixtureRemoval
	{
		// Token: 0x060001AA RID: 426
		[DispId(1)]
		void ShowWizard(string name = "");

		// Token: 0x060001AB RID: 427
		[DispId(2)]
		void AFR_INITialize();

		// Token: 0x060001AC RID: 428
		[DispId(3)]
		void AFR_FIXTure_INPuts(int int_0);

		// Token: 0x060001AD RID: 429
		[DispId(4)]
		int AFR_FIXTure_INPuts_q();

		// Token: 0x060001AE RID: 430
		[DispId(5)]
		void AFR_FIXTure_MEASurement(int int_0);

		// Token: 0x060001AF RID: 431
		[DispId(6)]
		int AFR_FIXTure_MEASurement_q();

		// Token: 0x060001B0 RID: 432
		[DispId(7)]
		void AFR_FIXTure_REFZ(int int_0, double double_0);

		// Token: 0x060001B1 RID: 433
		[DispId(8)]
		int AFR_FIXTure_REFZ_SELect_q();

		// Token: 0x060001B2 RID: 434
		[DispId(9)]
		double AFR_FIXTure_REFZ_VALue_q();

		// Token: 0x060001B3 RID: 435
		[DispId(10)]
		void AFR_FIXTure_CMATch(bool bool_0);

		// Token: 0x060001B4 RID: 436
		[DispId(11)]
		bool AFR_FIXTure_CMATch_q();

		// Token: 0x060001B5 RID: 437
		[DispId(12)]
		void AFR_FIXTure_CLENgth(bool bool_0);

		// Token: 0x060001B6 RID: 438
		[DispId(13)]
		bool AFR_FIXTure_CLENgth_q();

		// Token: 0x060001B7 RID: 439
		[DispId(14)]
		void AFR_FIXTure_BLIMited(bool bool_0);

		// Token: 0x060001B8 RID: 440
		[DispId(15)]
		bool AFR_FIXTure_BLIMited_q();

		// Token: 0x060001B9 RID: 441
		[DispId(16)]
		void AFR_FIXTure_CDUT(bool bool_0);

		// Token: 0x060001BA RID: 442
		[DispId(17)]
		bool AFR_FIXTure_CDUT_q();

		// Token: 0x060001BB RID: 443
		[DispId(18)]
		void AFR_STANdard_USE(int stan, bool bool_0);

		// Token: 0x060001BC RID: 444
		[DispId(19)]
		string AFR_STANdard_USE_q();

		// Token: 0x060001BD RID: 445
		[DispId(20)]
		void AFR_STANdard_ALLOpen(bool bool_0);

		// Token: 0x060001BE RID: 446
		[DispId(21)]
		bool AFR_STANdard_ALLOpen_q();

		// Token: 0x060001BF RID: 447
		[DispId(22)]
		void AFR_STANdard_ALLShort(bool bool_0);

		// Token: 0x060001C0 RID: 448
		[DispId(23)]
		bool AFR_STANdard_ALLShort_q();

		// Token: 0x060001C1 RID: 449
		[DispId(24)]
		void AFR_STANdard_THRU(int int_0, double double_0);

		// Token: 0x060001C2 RID: 450
		[DispId(25)]
		int AFR_STANdard_THRU_TYPE_q();

		// Token: 0x060001C3 RID: 451
		[DispId(26)]
		double AFR_STANdard_THRU_DELay_q();

		// Token: 0x060001C4 RID: 452
		[DispId(27)]
		void AFR_STANdard_LOAD(int stan, string filename, int int_0, int int_1, int int_2, int int_3);

		// Token: 0x060001C5 RID: 453
		[DispId(28)]
		string AFR_STANdard_LOAD_q(int stan);

		// Token: 0x060001C6 RID: 454
		[DispId(29)]
		void AFR_STANdard_EDIT_IMPedance_METHod(int meth);

		// Token: 0x060001C7 RID: 455
		[DispId(30)]
		int AFR_STANdard_EDIT_IMPedance_METHod_q();

		// Token: 0x060001C8 RID: 456
		[DispId(31)]
		void AFR_STANdard_EDIT_IMPedance(int stan, double double_0);

		// Token: 0x060001C9 RID: 457
		[DispId(32)]
		double AFR_STANdard_EDIT_IMPedance_q(int stan);

		// Token: 0x060001CA RID: 458
		[DispId(33)]
		void AFR_STANdard_EDIT_GATE(int stan, double double_0);

		// Token: 0x060001CB RID: 459
		[DispId(34)]
		double AFR_STANdard_EDIT_GATE_q(int stan);

		// Token: 0x060001CC RID: 460
		[DispId(35)]
		void AFR_STANdard_EDIT_FLENgth(int stan, double double_0);

		// Token: 0x060001CD RID: 461
		[DispId(36)]
		double AFR_STANdard_EDIT_FLENgth_q(int stan);

		// Token: 0x060001CE RID: 462
		[DispId(37)]
		void AFR_SAVE_TYPE(int int_0);

		// Token: 0x060001CF RID: 463
		[DispId(38)]
		int AFR_SAVE_TYPE_q();

		// Token: 0x060001D0 RID: 464
		[DispId(39)]
		void AFR_SAVE_PORTs(int int_0);

		// Token: 0x060001D1 RID: 465
		[DispId(40)]
		int AFR_SAVE_PORTs_q();

		// Token: 0x060001D2 RID: 466
		[DispId(41)]
		void AFR_SAVE_FILename(string string_0, string string_1);

		// Token: 0x060001D3 RID: 467
		[DispId(42)]
		string AFR_SAVE_FILename_q(int fixt);

		// Token: 0x060001D4 RID: 468
		[DispId(43)]
		void SetIDN(string string_0);

		// Token: 0x060001D5 RID: 469
		[DispId(44)]
		void SetInstalledAfrOptions(string opts);

		// Token: 0x060001D6 RID: 470
		[DispId(45)]
		void AFR_FIXTure_PREView();

		// Token: 0x060001D7 RID: 471
		[DispId(46)]
		void AFR_STANdard_DATA_IMPedance_q(int stan, int name, [In] [Out] ref float[] xyPairs);

		// Token: 0x060001D8 RID: 472
		[DispId(47)]
		double AFR_STANdard_DATA_IMPedance_MARKer_Y_q(int stan, int name, double double_0);

		// Token: 0x060001D9 RID: 473
		[DispId(48)]
		void AFR_FIXTure_PREView_DATA_IMPedance_q(int name, [In] [Out] ref float[] xyPairs);

		// Token: 0x060001DA RID: 474
		[DispId(49)]
		double AFR_FIXTure_PREView_DATA_IMPedance_MARKer_Y_q(int name, double double_0);

		// Token: 0x060001DB RID: 475
		[DispId(50)]
		void AFR_STANdard_MEASure(int stan, int int_0, int int_1, int int_2, int int_3);

		// Token: 0x060001DC RID: 476
		[DispId(51)]
		void AFR_SAVE_IMPedance_NORMalize(bool bool_0);

		// Token: 0x060001DD RID: 477
		[DispId(52)]
		bool AFR_SAVE_IMPedance_NORMalize_q();

		// Token: 0x060001DE RID: 478
		[DispId(53)]
		void AFR_FIXTure_SET_SYSZ(bool bool_0);

		// Token: 0x060001DF RID: 479
		[DispId(54)]
		bool AFR_FIXTure_SET_SYSZ_q();

		// Token: 0x060001E0 RID: 480
		[DispId(55)]
		void AFR_ADVanced_MCONversion(bool bool_0);

		// Token: 0x060001E1 RID: 481
		[DispId(56)]
		bool AFR_ADVanced_MCONversion_q();

		// Token: 0x060001E2 RID: 482
		[DispId(57)]
		void AFR_ADVanced_TIME_STARt(double startTime);

		// Token: 0x060001E3 RID: 483
		[DispId(58)]
		double AFR_ADVanced_TIME_STARt_q();

		// Token: 0x060001E4 RID: 484
		[DispId(59)]
		void AFR_ADVanced_TIME_STOP(double stopTime);

		// Token: 0x060001E5 RID: 485
		[DispId(60)]
		double AFR_ADVanced_TIME_STOP_q();

		// Token: 0x060001E6 RID: 486
		[DispId(61)]
		void AFR_FIXTure_USE_THRUs(bool bool_0);

		// Token: 0x060001E7 RID: 487
		[DispId(62)]
		bool AFR_FIXTure_USE_THRUs_q();

		// Token: 0x060001E8 RID: 488
		[DispId(63)]
		void AFR_ADVanced_Window_Manual(bool bool_0);

		// Token: 0x060001E9 RID: 489
		[DispId(64)]
		bool AFR_ADVanced_Window_Manual_q();

		// Token: 0x060001EA RID: 490
		[DispId(65)]
		void AFR_ADVanced_WINDow_COEFficient(int int_0);

		// Token: 0x060001EB RID: 491
		[DispId(66)]
		int AFR_ADVanced_WINDow_COEFficient_q();

		// Token: 0x060001EC RID: 492
		[DispId(67)]
		void AFR_ADVanced_RESet();

		// Token: 0x060001ED RID: 493
		[DispId(68)]
		void SetInstalledAfrSupportContracts(string supportContracts);

		// Token: 0x060001EE RID: 494
		[DispId(69)]
		void AFR_ADVanced_DUTGate_Manual(bool bool_0);

		// Token: 0x060001EF RID: 495
		[DispId(70)]
		bool AFR_ADVanced_DUTGate_Manual_q();

		// Token: 0x060001F0 RID: 496
		[DispId(71)]
		void AFR_ADVanced_DUTGate_COEFficient(double double_0);

		// Token: 0x060001F1 RID: 497
		[DispId(72)]
		double AFR_ADVanced_DUTGate_COEFficient_q();

		// Token: 0x060001F2 RID: 498
		[DispId(73)]
		void AFR_ADVanced_DUTGate_REFLection_Manual(bool bool_0);

		// Token: 0x060001F3 RID: 499
		[DispId(74)]
		bool AFR_ADVanced_DUTGate_REFLection_Manual_q();

		// Token: 0x060001F4 RID: 500
		[DispId(75)]
		void AFR_ADVanced_DUTGate_DOMain(int domain);

		// Token: 0x060001F5 RID: 501
		[DispId(76)]
		int AFR_ADVanced_DUTGate_DOMain_q();

		// Token: 0x060001F6 RID: 502
		[DispId(77)]
		void AFR_ADVanced_DUTGate_ILFitting_MANual(bool bool_0);

		// Token: 0x060001F7 RID: 503
		[DispId(78)]
		bool AFR_ADVanced_DUTGate_ILFitting_MANual_q();

		// Token: 0x060001F8 RID: 504
		[DispId(79)]
		void AFR_ADVanced_FIXTure_IMPedance_FTUNe_STATe(bool bool_0);

		// Token: 0x060001F9 RID: 505
		[DispId(80)]
		bool AFR_ADVanced_FIXTure_IMPedance_FTUNe_STATe_q();

		// Token: 0x060001FA RID: 506
		[DispId(81)]
		void AFR_ADVanced_AUTO_ITERate_METHod_CHECk(bool bool_0);

		// Token: 0x060001FB RID: 507
		[DispId(82)]
		bool AFR_ADVanced_AUTO_ITERate_METHod_CHECk_q();

		// Token: 0x060001FC RID: 508
		[DispId(83)]
		void AFR_ADVanced_AUTO_ITERate_REFZ_SET(bool bool_0);

		// Token: 0x060001FD RID: 509
		[DispId(84)]
		bool AFR_ADVanced_AUTO_ITERate_REFZ_SET_q();

		// Token: 0x060001FE RID: 510
		[DispId(85)]
		string AFR_ADVanced_VERSion();

		// Token: 0x060001FF RID: 511
		[DispId(86)]
		void AFR_ADVanced_REFLection_GATing_MODE(int mode);

		// Token: 0x06000200 RID: 512
		[DispId(87)]
		int AFR_ADVanced_REFLection_GATing_MODE_q();

		// Token: 0x06000201 RID: 513
		[DispId(88)]
		void AFR_ADVanced_REFLection_GATing_MODE_MINinum_NVALue(double nval);

		// Token: 0x06000202 RID: 514
		[DispId(89)]
		double AFR_ADVanced_REFLection_GATing_MODE_MINinum_NVALue_q();

		// Token: 0x06000203 RID: 515
		[DispId(90)]
		void AFR_ADVanced_REFLection_GATing_MODE_CUSTom_POSition(int posNum, double double_0);

		// Token: 0x06000204 RID: 516
		[DispId(91)]
		double AFR_ADVanced_REFLection_GATing_MODE_CUSTom_POSition_q(int posNum);

		// Token: 0x06000205 RID: 517
		[DispId(92)]
		void AFR_ADVanced_REFLection_GATing_SPIKe_TOLerance(double double_0);

		// Token: 0x06000206 RID: 518
		[DispId(93)]
		double AFR_ADVanced_REFLection_GATing_SPIKe_TOLerance_q();

		// Token: 0x06000207 RID: 519
		[DispId(94)]
		void AFR_ADVanced_REFLection_ILFitting_LOW_STARt(double start);

		// Token: 0x06000208 RID: 520
		[DispId(95)]
		double AFR_ADVanced_REFLection_ILFitting_LOW_STARt_q();

		// Token: 0x06000209 RID: 521
		[DispId(96)]
		void AFR_ADVanced_REFLection_ILFitting_LOW_STOP(double stop);

		// Token: 0x0600020A RID: 522
		[DispId(97)]
		double AFR_ADVanced_REFLection_ILFitting_LOW_STOP_q();

		// Token: 0x0600020B RID: 523
		[DispId(98)]
		void AFR_ADVanced_REFLection_ILFitting_LOW_MPOint(double mpoint);

		// Token: 0x0600020C RID: 524
		[DispId(99)]
		double AFR_ADVanced_REFLection_ILFitting_LOW_MPOint_q();

		// Token: 0x0600020D RID: 525
		[DispId(100)]
		void AFR_ADVanced_REFLection_ILFitting_LOW_MSPan(double mspan);

		// Token: 0x0600020E RID: 526
		[DispId(101)]
		double AFR_ADVanced_REFLection_ILFitting_LOW_MSPan_q();

		// Token: 0x0600020F RID: 527
		[DispId(102)]
		void AFR_ADVanced_REFLection_ILFitting_HIGH_STARt(double start);

		// Token: 0x06000210 RID: 528
		[DispId(103)]
		double AFR_ADVanced_REFLection_ILFitting_HIGH_STARt_q();

		// Token: 0x06000211 RID: 529
		[DispId(104)]
		void AFR_ADVanced_REFLection_ILFitting_HIGH_STOP(double stop);

		// Token: 0x06000212 RID: 530
		[DispId(105)]
		double AFR_ADVanced_REFLection_ILFitting_HIGH_STOP_q();

		// Token: 0x06000213 RID: 531
		[DispId(106)]
		void AFR_ADVanced_REFLection_ILFitting_HIGH_MPOint(double mpoint);

		// Token: 0x06000214 RID: 532
		[DispId(107)]
		double AFR_ADVanced_REFLection_ILFitting_HIGH_MPOint_q();

		// Token: 0x06000215 RID: 533
		[DispId(108)]
		void AFR_ADVanced_REFLection_ILFitting_HIGH_MSPan(double mspan);

		// Token: 0x06000216 RID: 534
		[DispId(109)]
		double AFR_ADVanced_REFLection_ILFitting_HIGH_MSPan_q();

		// Token: 0x06000217 RID: 535
		[DispId(110)]
		void AFR_STANdard_NPORt_LOAD(int fixtSelect, int fixtureNum, int standardType, string fileName, int int_0, int int_1, int int_2, int int_3);

		// Token: 0x06000218 RID: 536
		[DispId(111)]
		string AFR_STANdard_NPORt_LOAD_q(int fixtSelect, int fixtureNum, int standardType);

		// Token: 0x06000219 RID: 537
		[DispId(112)]
		void AFR_StANdard_NPORt_MEASure(int fixtSelect, int fixtureNum, int standardType, int int_0, int int_1, int int_2, int int_3);

		// Token: 0x0600021A RID: 538
		[DispId(113)]
		void AFR_StANdard_NPORt_USE(int fixtSelect, int fixtureNum, int standardType, bool isOn);

		// Token: 0x0600021B RID: 539
		[DispId(114)]
		bool AFR_StANdard_NPORt_USE_q(int fixtSelect, int fixtureNum, int standardType);

		// Token: 0x0600021C RID: 540
		[DispId(115)]
		string AFR_StANdard_NPORt_USE_CATalog_q();

		// Token: 0x0600021D RID: 541
		[DispId(116)]
		void AFR_ADVanced_THRU_GATE_ALGorithm(int int_0);

		// Token: 0x0600021E RID: 542
		[DispId(117)]
		int AFR_ADVanced_THRU_GATE_ALGorithm_q();
	}
}
