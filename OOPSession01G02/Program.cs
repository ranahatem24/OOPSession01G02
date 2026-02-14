using HelperG02;

namespace OOPSession01G02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Class
            #region Declaring A Variable From Class
            Student Student01;// Declare A Variable Of Type Stuent
                              //Stuent01 = new Student();// Create A New Instance Of The Student Class
                              // And Assign It To The Variable
                              //-------------------
                              //Stuent01.Name = "Rana";
                              //Stuent01.Age = 20;
                              ////----------------------
                              //Student01 = new Student("Rana", 24);
                              //Student01.Introduce();
                              //Console.WriteLine(Student01.GetBirthYear());
                              ////------------------------------
                              //Student.WelcomeMessage();

            #endregion
            #region Constructor Chaing
            //Student St01 = new Student("Rana", 24);
            // Student St02 = new Student(50);
            //Student St03 = new Student();
            #endregion
            #endregion

            #region Struct
            #region Declaring A Variable From Struct
            //Point P01 = new Point(3, 4);
            //Console.WriteLine($"P01:{P01}");
            //Console.WriteLine($"P01.DistanceFromOrigin:{P01.DistanceFromOrigin()}");
            //-------------
            //Point P02 = new Point();
            //Console.WriteLine($"P02={P02}");
            //--------------
            //Point P03;
            //// Declaring A Variable Of Type Point Without Initializing It
            //P03.X = 10;
            //--------------------
            //Point P04 = new() { X = 10, Y = 20 };
            //Console.WriteLine(P04.DistanceFromOrigin());
            //Point.GetMessage();
            #endregion
            #region Value Type Behavior
            //Point P01 = new Point(10, 20);
            //Point P02 = P01;//Create Copy
            //Console.WriteLine($"P01:{P01}");
            //Console.WriteLine($"P02:{P02}");
            //Console.WriteLine("After Change");
            //P02.X = 30;
            //Console.WriteLine($"P01:{P01}");
            //Console.WriteLine($"P02:{P02}");

            #endregion
            #endregion

            #region Class Library
            //int Result = MathHelper.Add(10, 20);
            ////-----------------
            //string ValidEmail = "Rana@gmail.com";
            //string InvalidEmail = "ranagmailcom";
            //Console.WriteLine(ValidationHelper.IsValidEmail(ValidEmail));
            //Console.WriteLine(ValidationHelper.IsValidEmail(InvalidEmail));

            #endregion
            #region Access Modifiers
            //Employee emp = new Employee(10, "Rana", 5000);
            //emp._Name = "Ahemd";
            ////emp._Id Invalid

            #endregion


        }

    }
}
