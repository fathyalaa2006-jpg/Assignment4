using Assignment4.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment4
{
    internal class Book
    {
        private string password= "secret";
        internal int CopiesInStock = 5;

        public string title;

        public Genre Genre { get; set; }

    }
}
