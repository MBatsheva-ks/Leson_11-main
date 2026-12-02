using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bll.converts
{
    public class JewelryConverter
    {
        public static Dto.Jewelry ToDtoJewelry(Dal.models.Jewelry jewelry)
        {
            Dto.Jewelry  j=new Dto.Jewelry();
            j.JewelryName = jewelry.JewelryName;
            j.Price = jewelry.Price;
            j.Description = jewelry.Description;
            return j;
        }
        public static List<Dto.Jewelry> ToDtoJewelry(List<Dal.models.Jewelry> jewelryList)
        {
            List<Dto.Jewelry>Lnew= new List<Dto.Jewelry>();
            foreach (var item in jewelryList)
            {
                Lnew.Add(ToDtoJewelry(item));
            }
            return Lnew;    
        }
        public static Dal.models.Jewelry ToDalJewelry(Dto.Jewelry jewelry)
        {
            Dal.models.Jewelry j = new Dal.models.Jewelry();
            j.JewelryName = jewelry.JewelryName;
            j.Price = jewelry.Price;
            j.Description = jewelry.Description;
            return j;
        }
    }
}
    