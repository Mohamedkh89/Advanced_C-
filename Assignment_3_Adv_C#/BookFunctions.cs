using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adv_C_
{
    
    public class BookFunctions
    {
        
        public static string GetTitle(Book B)
        {
            if (B is not null)
            {
                return $"Title : {B.Title}";
            }
            return "Not Found";
        }
        public static string GetAuthors(Book B)
        {
            if (B is not null)
            {
                return $"Author : {B.Authors}";
            }
            return "Not Found";
        }
        public static string GetPrice(Book B)
        {
            if (B is not null)
            {
                return $"Price : {B.Price}";
            }
            return "Not Found";
        }

    }
}
