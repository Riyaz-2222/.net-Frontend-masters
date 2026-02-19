// wap for constructors
using System;
namespace MyFirstApp
{
    class Constructor
    {
        int id;
        string name;
        public Constructor(int id, string name)
        {
            this.id = id;
            this.name = name;
        }

        public Constructor(string name)
        {
            this.name = name;
        }

        public void display()
        {
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Name: " + name);
        }
    }
    
}