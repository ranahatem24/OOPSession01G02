using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSession01G02
{
    internal struct Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Point (int _X, int _Y)
        {
            X = _X;
            Y = _Y;
        }
        //-------------------
        public double DistanceFromOrigin()
        {
            return Math.Sqrt(X * X + Y * Y);

        }
        //------------------
        public static void GetMessage()
        {
            Console.WriteLine("Struct Point");
        }
        //----------------
        public override string ToString()
        {
            return $"{X}:{Y}";
        }

    }
}
