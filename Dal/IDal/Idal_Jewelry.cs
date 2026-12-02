using Dal.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.IDal
{
    public interface Idal_Jewelry
    {
        public Task<List<models.Jewelry>> SelectAllAsync();
        public Task<models.Jewelry> SelectByIDAsync(int id);
        public Task create(models.Jewelry jewelry);
        public Task Update(models.Jewelry jewelry, int id);
        public Task Delete( int id);
    }
   
}
