using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cookie_class
{
    class Cookie
    {
        public string _type;
        public bool _withChocolate;
        public Cookie(string type, bool withChocolate) { 
            this._type = type;
            this._withChocolate = withChocolate;
        }

        public void showCookie()
        {
            if (_withChocolate)
                Console.WriteLine($"This {_type} cookie is very good, it has chocolate as well!");
            else Console.WriteLine($"This {_type} cookie is very good, but it doesn't have any chocolate.");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Cookie cookie = new Cookie("chocolate", true);

            cookie.showCookie();
        }
    }
}
