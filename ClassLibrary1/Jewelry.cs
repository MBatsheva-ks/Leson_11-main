namespace Bll
{
    public class Jewelry:IBll.IJewelry
    {
        Dal.IDal.Idal_Jewelry j;
        public Jewelry(Dal.IDal.Idal_Jewelry j)
        {
            this.j = j;
        }
        public async Task<List<Dto.Jewelry>> SelectAllAsync()
        {
            var q1 = await j.SelectAllAsync();
            return converts.JewelryConverter.ToDtoJewelry(q1);
        }
        public async Task<Dto.Jewelry> SelectByIDAsync(int id)
        {
            var q1 = await j.SelectByIDAsync(id);
            return converts.JewelryConverter.ToDtoJewelry(q1);
        }
        public async Task create(Dto.Jewelry jewelry)
        {
            //if(jewelry == null)
            //{
            //    throw new Exception("jewelry is null");
            //}
            var q1 =converts.JewelryConverter.ToDalJewelry(jewelry); 
            await j.create(q1);
            
        }
        public async Task Update(Dto.Jewelry jewelry, int id)
        {
            //if (jewelry == null)
            //{
            //    throw new Exception("jewelry is null");
            //}
            var q1 = converts.JewelryConverter.ToDalJewelry(jewelry);
            await j.Update(q1, id);

        }
        public async Task Delete( int id)
        {
            await j.Delete( id);
        }
    }
    }

