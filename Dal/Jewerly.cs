using Dal.models;

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{
    public class Jewerly : IDal.Idal_Jewelry
    {
        models.JewelryShopMContext db;

        
        public Jewerly(models.JewelryShopMContext db)
        {
            this.db = db;
        }

        public async Task<List<Jewelry>> SelectAllAsync()
        {
            throw new NotImplementedException();

            return await db.Jewelries.Include(o=>o.CategoryCodeNavigation).ToListAsync();
        }
        
        public async Task<models.Jewelry> SelectByIDAsync(int id)
        {
            throw new NotImplementedException();
            return await db.Jewelries.FindAsync(id);
        }
        public async Task create(Jewelry jewelry)
        {
            throw new NotImplementedException();
            db.Jewelries.Add(jewelry);
            await db.SaveChangesAsync();
        }
        public async Task Update(models.Jewelry jewelry, int id)
        {
            throw new NotImplementedException();
            var existingJewelry = await db.Jewelries.FindAsync(id);
            if (existingJewelry != null)
            {
                existingJewelry.JewelryName = jewelry.JewelryName;
                existingJewelry.Price = jewelry.Price;
                existingJewelry.Description = jewelry.Description;
                existingJewelry.CategoryCode = jewelry.CategoryCode;
                await db.SaveChangesAsync();
            }
        }
        public async Task Delete(int id)
        {
            throw new NotImplementedException();
            var existingJewelry = await db.Jewelries.FindAsync(id);
            if (existingJewelry != null)
            {
                db.Jewelries.Remove(existingJewelry);
                await db.SaveChangesAsync();
            }
        }   
    }
}

