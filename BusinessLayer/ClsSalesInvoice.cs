using LapshopPro.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public interface ISalesInvoice
    {
        public List<VwSalesInvoice> GetItemsTypeList();
        public TbSalesInvoice? FindByID(int? id);
        public bool Save(TbSalesInvoice Invoice, List<TbSalesInvoiceItem> ItemsList, bool Isnew, string userId);
        public bool Delete(int itemid);
    }
    public class ClsSalesInvoice : ISalesInvoice
    {
      
            private readonly LapShopContext _context;
            private IISaleInvoiceItem _iSaleInvoiceItem;


            // ✅ Constructor
            public ClsSalesInvoice(LapShopContext context, IISaleInvoiceItem iSaleInvoiceItem)
            {
                _context = context;
                _iSaleInvoiceItem = iSaleInvoiceItem;
               
            }

            public List<VwSalesInvoice> GetItemsTypeList()
            {
                try
                {
                    var ItemsTypeList = _context.VwSalesInvoices.ToList();
                    return ItemsTypeList;
                }
                catch
                {
                    return new List<VwSalesInvoice>();
                }
            }

            public TbSalesInvoice? FindByID(int? id)
            {
                try
                {
           
                    return _context.TbSalesInvoices
                        .FirstOrDefault(c => c.InvoiceId == id && c.CurrentState == 1);
                }
                catch
                {
                    return null;
                }
            }

            public  bool Save(TbSalesInvoice Invoice, List<TbSalesInvoiceItem> ItemsList,bool Isnew , string userId)
            {
           

            using var transaction = _context.Database.BeginTransaction();   
            try
                {
                    if (Invoice.InvoiceId == 0)
                    {
                    Invoice.CreatedBy = userId;
                    Invoice.InvoiceDate = DateTime.Now;
                    Invoice.CreatedDate = DateTime.Now;
                    Invoice.DelivryDate = DateTime.Now;
                    Invoice.CurrentState = 1;
                    _context.TbSalesInvoices.Add(Invoice);
                    }
                    else
                    {
                    Invoice.UpdatedBy = userId;
                    Invoice.UpdatedDate = DateTime.Now;
                        _context.Entry(Invoice).State = EntityState.Modified;
                    }
                    _context.SaveChanges();
                    _iSaleInvoiceItem.Save(ItemsList, Invoice.InvoiceId, Isnew);        
                     transaction.Commit();

                    return true;
                }
                catch (Exception ex)
            {
                transaction.Rollback();
                var msg = ex.Message;
                var inner = ex.InnerException?.Message;
                throw new Exception($"Save failed: {msg} | Inner: {inner}");
            }
            }

            public bool Delete(int itemid)
            {
                try
                {
                    TbSalesInvoice item = FindByID(itemid);
                    if (item == null)
                        return false;

                    item.CurrentState = 0;
                    _context.SaveChanges();
                _iSaleInvoiceItem.Delete(item.InvoiceId);
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }
    
}
