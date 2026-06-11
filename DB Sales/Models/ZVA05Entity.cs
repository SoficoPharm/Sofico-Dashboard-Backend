////using Microsoft.EntityFrameworkCore;
////using System;
////using System.ComponentModel.DataAnnotations;
////using System.ComponentModel.DataAnnotations.Schema;

////namespace DBSales.Models
////{
////    [Table("ZVA05Data")]
////    public class ZVA05Entity
////    {
////        [Key]
////        public int Id { get; set; }

////        [MaxLength(2)]
////        public string? Gbstk { get; set; }

////        [MaxLength(2)]
////        public string? Gbsta { get; set; }

////        [MaxLength(50)]
////        public string? GbstkT { get; set; }

////        [MaxLength(50)]
////        public string? GbstaT { get; set; }

////        [MaxLength(2)]
////        public string? Lfgsk { get; set; }

////        [MaxLength(50)]
////        public string? LfgskT { get; set; }

////        [MaxLength(2)]
////        public string? Lfgsa { get; set; }

////        [MaxLength(50)]
////        public string? LfgsaT { get; set; }

////        [MaxLength(10)]
////        public string? Abgru { get; set; }

////        [MaxLength(100)]
////        public string? AbgruT { get; set; }

////        [MaxLength(10)]
////        public string? Lifsk { get; set; }

////        [MaxLength(100)]
////        public string? LifskT { get; set; }

////        [MaxLength(10)]
////        public string? Faksk { get; set; }

////        [MaxLength(100)]
////        public string? FakskT { get; set; }

////        [MaxLength(2)]
////        public string? VbrkRfbsk { get; set; }

////        public bool? VbrkFksto { get; set; }

////        [MaxLength(5)]
////        public string? VbrkClrst { get; set; }

////        [MaxLength(50)]
////        public string? Vbeln { get; set; }

////        [MaxLength(10)]
////        public string? Posnr { get; set; }

////        [MaxLength(20)]
////        public string? Kunnr { get; set; }

////        public DateTime? SbillErdatBegin { get; set; }
////        public DateTime? SbillErdatEnd { get; set; }

////        [MaxLength(50)]
////        public string? Vkbur { get; set; }

////        [MaxLength(200)]
////        public string? T001wName1 { get; set; }

////        [MaxLength(50)]
////        public string? Matnr { get; set; }

////        [MaxLength(200)]
////        public string? Arktx { get; set; }

////        [MaxLength(50)]
////        public string? VbapMatkl { get; set; }

////        [MaxLength(200)]
////        public string? T023tWgbez { get; set; }

////        [MaxLength(50)]
////        public string? VbrkVbeln { get; set; }

////        public DateTime? VbrkFkdat { get; set; }
////        public DateTime? Erdat { get; set; }

////        [MaxLength(10)]
////        public string? Erzet { get; set; }

////        public DateTime? Edatu { get; set; }

////        [MaxLength(4)]
////        public string? Auart { get; set; }

////        [MaxLength(100)]
////        public string? AuartT { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbrpWavwr { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbrpNetwr { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbrpMwsbp { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbrpKzwi1 { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbrpKzwi2 { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbrpKzwi3 { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbrpKzwi4 { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbrpKzwi5 { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbrpKzwi6 { get; set; }

////        [Precision(18, 3)]
////        public decimal? VbrpFkimg { get; set; }

////        public DateTime? VbrkErdat { get; set; }

////        [MaxLength(10)]
////        public string? VbrpPstyv { get; set; }

////        [MaxLength(2)]
////        public string? VbrpPrsfd { get; set; }

////        public DateTime? VbrpFkdatAna { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? Netwr { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbapNetwr { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbrkNetwr { get; set; }

////        [MaxLength(10)]
////        public string? Vtweg { get; set; }

////        [MaxLength(2)]
////        public string? Vbtyp { get; set; }

////        [MaxLength(2)]
////        public string? VbakVbtyp { get; set; }

////        [MaxLength(200)]
////        public string? TvkbtBezei { get; set; }

////        [MaxLength(50)]
////        public string? LipsCharg { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbapSubtot1 { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbapSubtot2 { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbapSubtot3 { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbapSubtot4 { get; set; }

////        [Column(TypeName = "decimal(18,3)")]
////        public decimal? VbapSubtot5 { get; set; }

////        [MaxLength(10)]
////        public string? VbapKdgrpAna { get; set; }

////        public DateTime CreatedAt { get; set; } = DateTime.Now;
////        public DateTime? UpdatedAt { get; set; }

////        [MaxLength(100)]
////        public string? BatchId { get; set; }
////    }
////}
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

//namespace DBSales.Models
//{
//    [Table("ZVA05Data")]
//    public class ZVA05Entity
//    {
//        [Key]
//        public int Id { get; set; }

//        // =========================
//        // Header / Sales Order
//        // =========================
//        [MaxLength(50)]
//        public string? Vbeln { get; set; }

//        [MaxLength(4)]
//        public string? Auart { get; set; }

//        [MaxLength(100)]
//        public string? AuartT { get; set; }

//        public DateTime? Audat { get; set; }

//        [MaxLength(10)]
//        public string? Augru { get; set; }

//        [MaxLength(100)]
//        public string? AugruT { get; set; }

//        [MaxLength(50)]
//        public string? Bstnk { get; set; }

//        [MaxLength(50)]
//        public string? Ernam { get; set; }

//        public DateTime? Erdat { get; set; }

//        [MaxLength(50)]
//        public string? Erzet { get; set; }

//        [MaxLength(10)]
//        public string? Faksk { get; set; }

//        [MaxLength(100)]
//        public string? FakskT { get; set; }

//        [MaxLength(200)]
//        public string? Ktext { get; set; }

//        [MaxLength(20)]
//        public string? Kunnr { get; set; }

//        [MaxLength(20)]
//        public string? Kurst { get; set; }

//        [MaxLength(10)]
//        public string? Lifsk { get; set; }

//        [MaxLength(100)]
//        public string? LifskT { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? Netwr { get; set; }

//        [MaxLength(10)]
//        public string? Spart { get; set; }

//        [MaxLength(100)]
//        public string? SpartT { get; set; }

//        [MaxLength(2)]
//        public string? Vbtyp { get; set; }

//        [MaxLength(50)]
//        public string? Vkbur { get; set; }

//        [MaxLength(10)]
//        public string? Vkgrp { get; set; }

//        [MaxLength(10)]
//        public string? Vkorg { get; set; }

//        [MaxLength(200)]
//        public string? VkorgT { get; set; }

//        [MaxLength(10)]
//        public string? Vtweg { get; set; }

//        [MaxLength(100)]
//        public string? VtwegT { get; set; }

//        [MaxLength(10)]
//        public string? Waerk { get; set; }

//        [MaxLength(2)]
//        public string? Gbstk { get; set; }

//        [MaxLength(50)]
//        public string? GbstkT { get; set; }

//        [MaxLength(2)]
//        public string? Lfgsk { get; set; }

//        [MaxLength(50)]
//        public string? LfgskT { get; set; }

//        [MaxLength(200)]
//        public string? NameKunag { get; set; }

//        [MaxLength(100)]
//        public string? XpcptKunag { get; set; }

//        // =========================
//        // Item / VBAP
//        // =========================
//        [MaxLength(10)]
//        public string? Posnr { get; set; }

//        [MaxLength(10)]
//        public string? Abgru { get; set; }

//        [MaxLength(100)]
//        public string? AbgruT { get; set; }

//        [MaxLength(200)]
//        public string? Arktx { get; set; }

//        [MaxLength(50)]
//        public string? Charg { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? Kbmeng { get; set; }

//        [MaxLength(20)]
//        public string? Kmein { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? Kpein { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? Kwmeng { get; set; }

//        [MaxLength(50)]
//        public string? Lgort { get; set; }

//        [MaxLength(50)]
//        public string? Matnr { get; set; }

//        [MaxLength(20)]
//        public string? Meins { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? Netpr { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbapNetwr { get; set; }

//        [MaxLength(10)]
//        public string? Shkzg { get; set; }

//        [MaxLength(20)]
//        public string? Vrkme { get; set; }

//        [MaxLength(50)]
//        public string? Vstel { get; set; }

//        [MaxLength(50)]
//        public string? Werks { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? Zmeng { get; set; }

//        [MaxLength(2)]
//        public string? Gbsta { get; set; }

//        [MaxLength(50)]
//        public string? GbstaT { get; set; }

//        [MaxLength(50)]
//        public string? SgtRcat { get; set; }

//        [MaxLength(2)]
//        public string? Lfgsa { get; set; }

//        [MaxLength(50)]
//        public string? LfgsaT { get; set; }

//        [MaxLength(50)]
//        public string? Bstkd { get; set; }

//        [Column(TypeName = "decimal(18,5)")]
//        public decimal? Kursk { get; set; }

//        public DateTime? Prsdt { get; set; }

//        [MaxLength(50)]
//        public string? Zpavw { get; set; }

//        [MaxLength(20)]
//        public string? Pernr { get; set; }

//        [MaxLength(20)]
//        public string? Parvw { get; set; }

//        [MaxLength(50)]
//        public string? VbpaAdrnr { get; set; }

//        [MaxLength(20)]
//        public string? VbpaKunnr { get; set; }

//        [MaxLength(200)]
//        public string? NameKunnr { get; set; }

//        [MaxLength(100)]
//        public string? XpcptKunnr { get; set; }

//        [MaxLength(10)]
//        public string? Etenr { get; set; }

//        public DateTime? Edatu { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? Wmeng { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? Bmeng { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? Cmeng { get; set; }

//        public DateTime? Wadat { get; set; }

//        public DateTime? Mbdat { get; set; }

//        [MaxLength(10)]
//        public string? Ettyp { get; set; }

//        [MaxLength(10)]
//        public string? Vlaufz { get; set; }

//        [MaxLength(20)]
//        public string? Vlauez { get; set; }

//        [MaxLength(20)]
//        public string? Vlaufk { get; set; }

//        public DateTime? Vinsdat { get; set; }
//        public DateTime? Vabndat { get; set; }
//        public DateTime? Vuntdat { get; set; }
//        public DateTime? Vbegdat { get; set; }
//        public DateTime? Venddat { get; set; }

//        [MaxLength(50)]
//        public string? Vkuesch { get; set; }

//        [MaxLength(50)]
//        public string? Vaktsch { get; set; }

//        [MaxLength(100)]
//        public string? VaktschT { get; set; }

//        public DateTime? Veindat { get; set; }
//        public DateTime? Vwundat { get; set; }

//        [MaxLength(50)]
//        public string? Vkuepar { get; set; }

//        [MaxLength(50)]
//        public string? Vkuegru { get; set; }

//        [MaxLength(50)]
//        public string? Vbelkue { get; set; }

//        public DateTime? Vbedkue { get; set; }
//        public DateTime? Vdemdat { get; set; }
//        public DateTime? Vasda { get; set; }

//        [MaxLength(200)]
//        public string? NamePernr { get; set; }

//        [MaxLength(50)]
//        public string? EmployeeId { get; set; }

//        [MaxLength(20)]
//        public string? VbakZsMonth { get; set; }

//        [MaxLength(2)]
//        public string? VbakVbtyp { get; set; }

//        [MaxLength(10)]
//        public string? VbapKdgrpAna { get; set; }

//        [MaxLength(50)]
//        public string? VbapVgbel { get; set; }

//        [MaxLength(50)]
//        public string? VbapKnumaAg { get; set; }

//        [MaxLength(50)]
//        public string? VbapNrabKnumh { get; set; }

//        [MaxLength(50)]
//        public string? VbapRoute { get; set; }

//        [MaxLength(50)]
//        public string? VbapMvgr1 { get; set; }

//        [MaxLength(50)]
//        public string? VbapMvgr2 { get; set; }

//        [MaxLength(50)]
//        public string? VbapMvgr3 { get; set; }

//        [MaxLength(50)]
//        public string? VbapMatkl { get; set; }

//        [MaxLength(10)]
//        public string? VbapSpart { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbapKwmeng { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbapKbmeng { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbepCmeng { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbepWmeng { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbepBmeng { get; set; }

//        [MaxLength(50)]
//        public string? VbkdKdkg1 { get; set; }

//        [MaxLength(50)]
//        public string? VbkdKdkg2 { get; set; }

//        [MaxLength(50)]
//        public string? VbkdKdkg3 { get; set; }

//        [MaxLength(50)]
//        public string? VbkdKdkg4 { get; set; }

//        [MaxLength(50)]
//        public string? VbkdKdkg5 { get; set; }

//        [MaxLength(20)]
//        public string? VbkdSdabw { get; set; }

//        [MaxLength(100)]
//        public string? VbkdIhrez { get; set; }

//        // =========================
//        // Delivery / LIPS / LIKP
//        // =========================
//        [MaxLength(50)]
//        public string? LipsVbeln { get; set; }

//        [MaxLength(10)]
//        public string? LipsPosnr { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? LipsLfimg { get; set; }

//        [MaxLength(50)]
//        public string? LipsCharg { get; set; }

//        public DateTime? VbrpFkdatAna { get; set; }

//        public DateTime? LikpLfdat { get; set; }

//        [MaxLength(20)]
//        public string? LikpLfart { get; set; }

//        [MaxLength(10)]
//        public string? LikpWbstk { get; set; }

//        [MaxLength(10)]
//        public string? LikpFkstk { get; set; }

//        [MaxLength(100)]
//        public string? FkstkDesc { get; set; }

//        [MaxLength(100)]
//        public string? WbstkDesc { get; set; }

//        [MaxLength(50)]
//        public string? DelvN { get; set; }

//        [MaxLength(20)]
//        public string? DelvIN { get; set; }

//        [MaxLength(20)]
//        public string? CountPosnr { get; set; }

//        // =========================
//        // Billing / VBRP / VBRK
//        // =========================
//        [MaxLength(50)]
//        public string? VbrpVgbel { get; set; }

//        [MaxLength(50)]
//        public string? VbrkVbeln { get; set; }

//        [MaxLength(10)]
//        public string? VbrpPosnr { get; set; }

//        [MaxLength(10)]
//        public string? VbrpUepos { get; set; }

//        [Precision(18, 3)]
//        public decimal? VbrpFkimg { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpNetwr { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpMwsbp { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpKzwi1 { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpKzwi2 { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpKzwi3 { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpKzwi4 { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpKzwi5 { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpKzwi6 { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpKzwio { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpKzwip { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpKzwir { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpKzwit { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpKzwiv { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpKzwiw { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrpWavwr { get; set; }

//        [MaxLength(10)]
//        public string? VbrpPstyv { get; set; }

//        [MaxLength(50)]
//        public string? VbrpCharg { get; set; }

//        [MaxLength(100)]
//        public string? VbrpItemCatName { get; set; }

//        [MaxLength(2)]
//        public string? VbrpPrsfd { get; set; }

//        [MaxLength(10)]
//        public string? VbrkFkart { get; set; }

//        public DateTime? VbrkFkdat { get; set; }

//        [MaxLength(2)]
//        public string? VbrkRfbsk { get; set; }

//        public bool? VbrkFksto { get; set; }

//        [MaxLength(5)]
//        public string? VbrkClrst { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrkNetwr { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbrkMwsbk { get; set; }

//        [MaxLength(100)]
//        public string? VbrkFkartName { get; set; }

//        [MaxLength(20)]
//        public string? VbrkBzirk { get; set; }

//        [MaxLength(100)]
//        public string? VbrkBzirkName { get; set; }

//        public DateTime? VbrkErdat { get; set; }

//        // =========================
//        // Dispatch / Mobile / Transport
//        // =========================
//        [MaxLength(10)]
//        public string? ZsdRbillsReceived { get; set; }

//        public DateTime? ZsdRbillsReceivedDate { get; set; }

//        [MaxLength(50)]
//        public string? ZsdRbillsReceivedNo { get; set; }

//        [MaxLength(50)]
//        public string? ZsdMobDispatchInZone { get; set; }

//        [Column(TypeName = "decimal(18,2)")]
//        public decimal? ZsdMobDispatchZoneDistance { get; set; }

//        [MaxLength(20)]
//        public string? ZsdMobDispatchPernr { get; set; }

//        [MaxLength(100)]
//        public string? ZsdMobDispatchDispatchBy { get; set; }

//        public DateTime? ZsdMobDispatchDispatchDate { get; set; }

//        [MaxLength(20)]
//        public string? ZsdMobDispatchDispatchTime { get; set; }

//        [MaxLength(100)]
//        public string? DispatchDelStat { get; set; }

//        [MaxLength(100)]
//        public string? ZsdMobDispatchRejectReason { get; set; }

//        [MaxLength(100)]
//        public string? DisDeliverStatus { get; set; }

//        [MaxLength(50)]
//        public string? VttkTknum { get; set; }

//        [MaxLength(20)]
//        public string? VttkShtyp { get; set; }

//        [MaxLength(100)]
//        public string? VttkShtypName { get; set; }

//        [MaxLength(20)]
//        public string? VttkSdabw { get; set; }

//        [MaxLength(50)]
//        public string? VttkRoute { get; set; }

//        [MaxLength(100)]
//        public string? VttkRouteName { get; set; }

//        [MaxLength(50)]
//        public string? VttkAdd01 { get; set; }

//        [MaxLength(50)]
//        public string? VttkText1 { get; set; }

//        public DateTime? VttkDptbg { get; set; }

//        [MaxLength(20)]
//        public string? VttkUptbg { get; set; }

//        public DateTime? VttkDatbg { get; set; }

//        [MaxLength(20)]
//        public string? VttkUatbg { get; set; }

//        public DateTime? VttkDpten { get; set; }

//        [MaxLength(20)]
//        public string? VttkUpten { get; set; }

//        public DateTime? VttkDaten { get; set; }

//        [MaxLength(20)]
//        public string? VttkUaten { get; set; }

//        // =========================
//        // Text / Descriptions
//        // =========================
//        [MaxLength(200)]
//        public string? TvkbtBezei { get; set; }

//        [MaxLength(200)]
//        public string? Pa0001Ename { get; set; }

//        [MaxLength(200)]
//        public string? TvgrtBezei { get; set; }

//        [MaxLength(200)]
//        public string? T151tKtext { get; set; }

//        [MaxLength(200)]
//        public string? T023tWgbez { get; set; }

//        [MaxLength(200)]
//        public string? Tvrot1Bezei { get; set; }

//        [MaxLength(200)]
//        public string? T001wName1 { get; set; }

//        [MaxLength(200)]
//        public string? KonaBotext { get; set; }

//        [MaxLength(200)]
//        public string? KonaAbrex { get; set; }

//        [MaxLength(200)]
//        public string? TspatVtext { get; set; }

//        [MaxLength(50)]
//        public string? VbakKvgr1 { get; set; }

//        [MaxLength(50)]
//        public string? VbakKvgr2 { get; set; }

//        [MaxLength(50)]
//        public string? VbakKvgr3 { get; set; }

//        [MaxLength(50)]
//        public string? VbakKvgr4 { get; set; }

//        [MaxLength(50)]
//        public string? VbakKvgr5 { get; set; }

//        [MaxLength(50)]
//        public string? ZsdMobAppRenInZone { get; set; }

//        [Column(TypeName = "decimal(18,2)")]
//        public decimal? ZsdMobAppRenZoneDistance { get; set; }

//        // =========================
//        // Subtotals
//        // =========================
//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbapSubtot1 { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbapSubtot2 { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbapSubtot3 { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbapSubtot4 { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbapSubtot5 { get; set; }

//        [Column(TypeName = "decimal(18,3)")]
//        public decimal? VbapSubtot6 { get; set; }

//        // =========================
//        // Search / Filter fields from payload
//        // =========================
//        [MaxLength(50)]
//        public string? Svbeln { get; set; }

//        [MaxLength(20)]
//        public string? Skunnr { get; set; }

//        [MaxLength(50)]
//        public string? Smatnr { get; set; }

//        public DateTime? SerdatBegin { get; set; }
//        public DateTime? SerdatEnd { get; set; }

//        [MaxLength(50)]
//        public string? Smatkl { get; set; }

//        [MaxLength(10)]
//        public string? Svkorg { get; set; }

//        [MaxLength(10)]
//        public string? Svtweg { get; set; }

//        [MaxLength(10)]
//        public string? Sspart { get; set; }

//        [MaxLength(50)]
//        public string? Svkbur { get; set; }

//        [MaxLength(20)]
//        public string? S20fkart { get; set; }

//        [MaxLength(50)]
//        public string? S20vbeln { get; set; }

//        public DateTime? SfkdatBegin { get; set; }
//        public DateTime? SfkdatEnd { get; set; }

//        [MaxLength(50)]
//        public string? Sernam { get; set; }

//        [MaxLength(20)]
//        public string? S20RFBSK { get; set; }

//        [MaxLength(20)]
//        public string? S20CLRST { get; set; }

//        [MaxLength(20)]
//        public string? S20BZIRK { get; set; }

//        [MaxLength(20)]
//        public string? S20PRSFD { get; set; }

//        [MaxLength(20)]
//        public string? S20REC { get; set; }

//        [MaxLength(50)]
//        public string? S22TKNUM { get; set; }

//        [MaxLength(50)]
//        public string? S21KNUMA { get; set; }

//        public DateTime? SbillErdatBegin { get; set; }
//        public DateTime? SbillErdatEnd { get; set; }

//        // =========================
//        // Audit
//        // =========================
//        public DateTime CreatedAt { get; set; } = DateTime.Now;
//        public DateTime? UpdatedAt { get; set; }

//        [MaxLength(100)]
//        public string? BatchId { get; set; }
//    }
//}

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DBSales.Models
{
    [Table("ZVA05Data")]
    public class ZVA05Entity
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]
        public string? Vbeln { get; set; }

        [MaxLength(10)]
        public string? Posnr { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? Netwr { get; set; }

        public DateTime? Audat { get; set; }

        [MaxLength(50)]
        public string? Erzet { get; set; }

        [MaxLength(20)]
        public string? Pernr { get; set; }

        [MaxLength(20)]
        public string? Parvw { get; set; }

        [MaxLength(50)]
        public string? Bstnk { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? Kbmeng { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? Kwmeng { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? Netpr { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbapNetwr { get; set; }

        [MaxLength(50)]
        public string? VbrkVbeln { get; set; }

        [MaxLength(10)]
        public string? VbrpPosnr { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrkNetwr { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpNetwr { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpMwsbp { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpFkimg { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbepBmeng { get; set; }

        [MaxLength(5)]
        public string? VbrpPrsfd { get; set; }

        [MaxLength(10)]
        public string? VbrpUepos { get; set; }

        [MaxLength(20)]
        public string? VbrkFkart { get; set; }

        public DateTime? VbrkFkdat { get; set; }

        [MaxLength(5)]
        public string? VbrkRfbsk { get; set; }

        [MaxLength(5)]
        public string? VbrkClrst { get; set; }

        [MaxLength(50)]
        public string? Ernam { get; set; }

        [MaxLength(20)]
        public string? Werks { get; set; }

        [MaxLength(200)]
        public string? T001wName1 { get; set; }

        [MaxLength(50)]
        public string? Vkbur { get; set; }

        [MaxLength(200)]
        public string? TvkbtBezei { get; set; }

        [MaxLength(20)]
        public string? Vkorg { get; set; }

        [MaxLength(20)]
        public string? Vtweg { get; set; }

        [MaxLength(100)]
        public string? VtwegT { get; set; }

        [MaxLength(20)]
        public string? Kunnr { get; set; }

        [MaxLength(200)]
        public string? NameKunag { get; set; }

        [MaxLength(50)]
        public string? Matnr { get; set; }

        [MaxLength(250)]
        public string? Arktx { get; set; }

        [MaxLength(50)]
        public string? VbapMatkl { get; set; }

        [MaxLength(200)]
        public string? T023tWgbez { get; set; }

        [MaxLength(50)]
        public string? VbrpCharg { get; set; }

        [MaxLength(20)]
        public string? VbapKdgrpAna { get; set; }

        [MaxLength(200)]
        public string? T151tKtext { get; set; }

        [MaxLength(5)]
        public string? Vbtyp { get; set; }

        [MaxLength(10)]
        public string? Auart { get; set; }

        [MaxLength(20)]
        public string? Vrkme { get; set; }

        [MaxLength(20)]
        public string? VbrkBzirk { get; set; }

        [MaxLength(200)]
        public string? VbrkBzirkName { get; set; }

        public DateTime? Prsdt { get; set; }
        public DateTime? Edatu { get; set; }
        public DateTime? Wadat { get; set; }
        public DateTime? Mbdat { get; set; }

        [MaxLength(5)]
        public string? Gbstk { get; set; }

        [MaxLength(5)]
        public string? Lfgsk { get; set; }

        [MaxLength(5)]
        public string? Gbsta { get; set; }

        [MaxLength(5)]
        public string? Lfgsa { get; set; }

        [MaxLength(50)]
        public string? GbstkT { get; set; }

        [MaxLength(50)]
        public string? LfgskT { get; set; }

        [MaxLength(50)]
        public string? GbstaT { get; set; }

        [MaxLength(50)]
        public string? LfgsaT { get; set; }

        [MaxLength(200)]
        public string? AuartT { get; set; }

        [MaxLength(20)]
        public string? VbakZsMonth { get; set; }

        [MaxLength(50)]
        public string? VbapKnumaAg { get; set; }

        [MaxLength(50)]
        public string? VbapRoute { get; set; }

        [MaxLength(20)]
        public string? VbapSpart { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpKzwi1 { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpKzwi2 { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpKzwi3 { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpKzwi4 { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpKzwi5 { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpKzwi6 { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpKzwio { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpKzwip { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpKzwir { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpKzwit { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpKzwiv { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? VbrpKzwiw { get; set; }

        public bool? VbrkFksto { get; set; }

        [MaxLength(5)]
        public string? ZsdRbillsReceived { get; set; }

        public DateTime? ZsdRbillsReceivedDate { get; set; }

        [MaxLength(50)]
        public string? ZsdRbillsReceivedNo { get; set; }

        [MaxLength(50)]
        public string? ZsdMobDispatchInZone { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ZsdMobDispatchZoneDistance { get; set; }

        [MaxLength(20)]
        public string? ZsdMobDispatchPernr { get; set; }

        [MaxLength(100)]
        public string? ZsdMobDispatchDispatchBy { get; set; }

        public DateTime? ZsdMobDispatchDispatchDate { get; set; }

        [MaxLength(20)]
        public string? ZsdMobDispatchDispatchTime { get; set; }

        [MaxLength(100)]
        public string? DispatchDelStat { get; set; }

        [MaxLength(100)]
        public string? ZsdMobDispatchRejectReason { get; set; }

        [MaxLength(100)]
        public string? DisDeliverStatus { get; set; }

        [MaxLength(50)]
        public string? VttkTknum { get; set; }

        [MaxLength(20)]
        public string? VttkShtyp { get; set; }

        [MaxLength(200)]
        public string? VttkShtypName { get; set; }

        [MaxLength(20)]
        public string? VttkSdabw { get; set; }

        [MaxLength(50)]
        public string? VttkRoute { get; set; }

        [MaxLength(200)]
        public string? VttkRouteName { get; set; }

        [MaxLength(50)]
        public string? VttkAdd01 { get; set; }

        [MaxLength(50)]
        public string? VttkText1 { get; set; }

        public DateTime? VttkDptbg { get; set; }

        [MaxLength(20)]
        public string? VttkUptbg { get; set; }

        public DateTime? VttkDatbg { get; set; }

        [MaxLength(20)]
        public string? VttkUatbg { get; set; }

        public DateTime? VttkDpten { get; set; }

        [MaxLength(20)]
        public string? VttkUpten { get; set; }

        public DateTime? VttkDaten { get; set; }

        [MaxLength(20)]
        public string? VttkUaten { get; set; }

        [MaxLength(200)]
        public string? TspatVtext { get; set; }

        [MaxLength(50)]
        public string? ZsdMobAppRenInZone { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ZsdMobAppRenZoneDistance { get; set; }

        [MaxLength(50)]
        public string? LipsVbeln { get; set; }

        [MaxLength(10)]
        public string? LipsPosnr { get; set; }

        public DateTime? VbrkErdat { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? TotGross { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? TotOrder { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? TotInvoices { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? TotDiscount { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? TotReturn { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? RetailBl { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? SdBl { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? CosmoBl { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? PrvtHosptlBl { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? TendrBl { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? ExportBl { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal? ClinicBl { get; set; }

        [MaxLength(50)]
        public string? Svbeln { get; set; }

        [MaxLength(20)]
        public string? Skunnr { get; set; }

        [MaxLength(50)]
        public string? Smatnr { get; set; }

        public DateTime? SerdatBegin { get; set; }
        public DateTime? SerdatEnd { get; set; }

        [MaxLength(50)]
        public string? Smatkl { get; set; }

        [MaxLength(20)]
        public string? Svkorg { get; set; }

        [MaxLength(20)]
        public string? Svtweg { get; set; }

        [MaxLength(20)]
        public string? Sspart { get; set; }

        [MaxLength(50)]
        public string? Svkbur { get; set; }

        [MaxLength(20)]
        public string? S20fkart { get; set; }

        [MaxLength(50)]
        public string? S20vbeln { get; set; }

        public DateTime? SfkdatBegin { get; set; }
        public DateTime? SfkdatEnd { get; set; }

        [MaxLength(50)]
        public string? Sernam { get; set; }

        [MaxLength(20)]
        public string? S20rfbsk { get; set; }

        [MaxLength(20)]
        public string? S20clrst { get; set; }

        [MaxLength(20)]
        public string? S20bzirk { get; set; }

        [MaxLength(20)]
        public string? S20prsfd { get; set; }

        [MaxLength(20)]
        public string? S20rec { get; set; }

        [MaxLength(50)]
        public string? S22tknum { get; set; }

        [MaxLength(50)]
        public string? S21knuma { get; set; }

        [MaxLength(50)]
        public string? Skdgrp { get; set; }

        public DateTime? SbillErdatBegin { get; set; }
        public DateTime? SbillErdatEnd { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        [MaxLength(100)]
        public string? BatchId { get; set; }
    }
}