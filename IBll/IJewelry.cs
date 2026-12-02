using Dto;
using System.Reflection;

namespace IBll
{
    public interface IJewelry
    {
        public Task<List<Dto.Jewelry>> SelectAllAsync();
        public Task<Dto.Jewelry> SelectByIDAsync(int id);
        public Task create(Dto.Jewelry jewelry);
        public Task Update(Dto.Jewelry jewelry, int id);
        public Task Delete( int id);
    }
}
