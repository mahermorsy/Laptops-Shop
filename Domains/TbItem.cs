    using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LapshopPro.Models;

public partial class TbItem
{
    [ValidateNever]
    public int ItemId { get; set; }

    [Required(ErrorMessage ="Please Enter Item Name")]
    public string ItemName { get; set; } = null!;

    [Required(ErrorMessage = "Please Enter Sale Price")]
    [DataType(DataType.Currency)]
    [Range(5000,120000,ErrorMessage ="Please Enter Price Between 5000 EGP And 120000 EGP ")]
    public decimal SalesPrice { get; set; }

    [Required(ErrorMessage = "Please Enter Purshase Price")]
    [DataType(DataType.Currency)]
    [Range(4000, 100000, ErrorMessage = "Please Enter Price Between 4000 EGP And 100000 EGP ")]
    public decimal PurchasePrice { get; set; }

    [Required(ErrorMessage = "Please Enter Category Id")]
    public int CategoryId { get; set; }

    public string? ImageName { get; set; }

    [ValidateNever]
    public DateTime CreatedDate { get; set; }

    [ValidateNever]
    public string CreatedBy { get; set; } = null!;

    [ValidateNever]
    public int CurrentState { get; set; }

    [ValidateNever]
    public string? UpdatedBy { get; set; }

    [ValidateNever]
    public DateTime? UpdatedDate { get; set; }

    public string? Description { get; set; }

    public string? Gpu { get; set; }

    [Required(ErrorMessage = "Please Enter HardDisk Size")]
    [Range(128, 2000, ErrorMessage = "Please Enter Ram Size Between 128 GB And 2 TB ")]
    public string? HardDisk { get; set; }

    public int? ItemTypeId { get; set; }

    public string? Processor { get; set; }

    [Required(ErrorMessage = "Please Enter Ram Size")]
    [Range(4, 120, ErrorMessage = "Please Enter Ram Size Between 4 GB And 120 GB ")]
    public int? RamSize { get; set; }

    public string? ScreenReslution { get; set; }

    public string? ScreenSize { get; set; }

    public string? Weight { get; set; }

    public int? OsId { get; set; }


    [ValidateNever]
    public virtual TbCategory Category { get; set; } = null!;

    [ValidateNever]
    public virtual TbItemType? ItemType { get; set; }

    [ValidateNever]
    public virtual TbO? Os { get; set; }

    public virtual ICollection<TbItemDiscount> TbItemDiscounts { get; set; } = new List<TbItemDiscount>();

    public virtual ICollection<TbItemImage> TbItemImages { get; set; } = new List<TbItemImage>();

    public virtual ICollection<TbPurchaseInvoiceItem> TbPurchaseInvoiceItems { get; set; } = new List<TbPurchaseInvoiceItem>();

    public virtual ICollection<TbSalesInvoiceItem> TbSalesInvoiceItems { get; set; } = new List<TbSalesInvoiceItem>();

    public virtual ICollection<TbCustomer> Customers { get; set; } = new List<TbCustomer>();
}
