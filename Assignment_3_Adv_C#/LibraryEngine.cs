using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Adv_C_
{

    public delegate string BookDelegate(Book book);
    public class LibraryEngine
    {
        public static void ProcessBooks(List<Book> blist, BookDelegate fPtr)
        {
            foreach (Book B in blist)
                Console.WriteLine(fPtr(B));
        }
        public static void ProcessBooks2(List<Book> blist, Func<Book, string> fPtr)
        {
            foreach (Book B in blist)
                Console.WriteLine(fPtr(B));
        }

    }
}
