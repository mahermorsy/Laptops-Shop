using LapshopPro.BuinessLogic;
using LapshopPro.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public interface IISaleInvoiceItem
    {
        public List<TbSalesInvoiceItem> GetSalesInvoiceId(int id);

        public bool Save(IList<TbSalesInvoiceItem> Items, int salesInvoiceId, bool isNew);


        public bool Delete(int itemid);
    }
    public class ClsSalesInvoiceItmes : IISaleInvoiceItem
    {
        private readonly LapShopContext _context;

        // ✅ Constructor
        public ClsSalesInvoiceItmes(LapShopContext context)
        {
            _context = context;
        }
        public List<TbSalesInvoiceItem> GetSalesInvoiceId(int id)
        {
            try
            {
                var Items = _context.TbSalesInvoiceItems.Where(i => i.InvoiceId == id).ToList();

                if (Items == null)
                    return new List<TbSalesInvoiceItem>();
                else
                    return Items;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);

            }
        }
        public bool Save(IList<TbSalesInvoiceItem> ListItems, int salesInvoiceId, bool isNew)
        {
            if (ListItems == null) return false;

            if (isNew)
            {
                foreach (var item in ListItems)
                {
                    item.InvoiceId = salesInvoiceId;
                }
                _context.TbSalesInvoiceItems.AddRange(ListItems);
                _context.SaveChanges();
                return true;
            }

            var DBSalesInvoiceItems = _context.TbSalesInvoiceItems.Where(i => i.InvoiceId == salesInvoiceId).ToList();
            foreach (var item in DBSalesInvoiceItems)
            {
                var IsExistIte = ListItems.FirstOrDefault(A => A.InvoiceItemId == item.InvoiceItemId);
                if (IsExistIte == null)
                {

                    _context.TbSalesInvoiceItems.Remove(item);
                }
                else {

                    _context.Entry(item).CurrentValues.SetValues(IsExistIte); // تعديل
                }
            }

            foreach (var item in ListItems)
            {
                var IsExistIte = DBSalesInvoiceItems.FirstOrDefault(A => A.InvoiceItemId == item.InvoiceItemId);
                if (IsExistIte == null)
                {
                    item.InvoiceId = salesInvoiceId;
                    _context.TbSalesInvoiceItems.Add(item); // اضافه 
                }
            }
            _context.SaveChanges();
            return true;
        }

         public bool Delete(int SalesInvoiceItemid){
            try
            {
                List<TbSalesInvoiceItem> items =
                    _context.TbSalesInvoiceItems.Where(c => c.InvoiceId == SalesInvoiceItemid && c.CurrentState == 1).ToList();
               if(items.Count == 0) return false;
                foreach (var item in items)
                    {

                        item.CurrentState = 0;
                 
                }
                    _context.SaveChanges();
                
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
