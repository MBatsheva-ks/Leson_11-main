using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class JewelryController: ControllerBase
    {
        IBll.IJewelry J;
        public JewelryController(IBll.IJewelry J)
        {
            this.J = J; 
        }
        [HttpGet]
        public async Task<List<Dto.Jewelry>> Getasync()
        { 
            return await J.SelectAllAsync();    
        }
        [HttpGet("{id}")]
        public async Task<Dto.Jewelry> GetByID(int id)
        {
            return await J.SelectByIDAsync(id);
        }
        [HttpPost]
        public async Task CreateJewelry(Dto.Jewelry jewelry )
        {
            await J.create(jewelry);
            
        }
        [HttpPut("{id}")]
        public async Task UpdateJewelry(Dto.Jewelry jewelry, int id)
        {
            await J.Update(jewelry, id);

        }
        [HttpDelete("{id}")]
        public async Task DeleteJewelry( int id)
        {
            await J.Delete( id);

        }
    }
}
