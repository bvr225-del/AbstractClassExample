using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractClassExample
{
    //If you want to create any class as abstract class,class before use abstract keyword.
    //In normal class whatever you are perform all the things you can do in abstract class also.
    //here abstract class we just add abstract methods,abstract properties....create for future implementation
    //Abstract class is a collection of abstract members and non abstract members(static and non static variables and methods)
    // Default access modifier of a abstract class will be public
    //abstarct class is a partially implemented class.
    //if you know some methods implemention and if you don't know some methods implemetation  we can go for abstarct class.
    public abstract class Employee
    {//at a time if you want to create 2 varaibles with same datatype..you can go with below process
        protected int eid, eage;//2 varaiables declared(but value not assigned to these variables)
        protected string ename, eaddress;//2 varaiables declared(but value not assigned to these variables)
        public double bonus, ca;//2 varaiables declared(but value not assigned to these variables)
        public static string collegeName;//In abstarct class we can also create static variables
        private string employeeName;//In abstract class we can also create non static variables
        public string EmployeeName //In abstract class we can create properties also.
        {
            get { return employeeName; }
            set { employeeName = value; }
        }
        public Employee()//In abstarct class we can create normal constructor  also.
        {//normal construtor usage is assign the data to non static variables
            eid = 10;
            ename = "sachin";
        }
        //public static Employee(int a)//static constructor not allowed accessmodifiers and parameters.if you write it wll throw compiletime error.
        //{
        //    collegeName = "JNTU";
        //}
        static Employee()//In abstract class we can create static constructor  also.
        {//static  construtor usage is assign the data to  static variables
            collegeName = "JNTU";//in static constructor we can assign the data for static variables only.
                                 //  employeeName = "vasu";//you can't assign the data to non static variables in satic constructor.it will throw error
        }
        public abstract void DisplayManagerData();//this is abstractmethod,it conatins only method heading(or)method declaration.it doesnot conatin method body.
        public static void DisplayCollegeName()//this is Static method,it contains method heading+methodbody
        {
            //only static constructor doesnot having accessmodfiers and parameters.if you apply parameters and accessmodifiers it will throw compiletime error.
            Console.WriteLine(collegeName);
        }
        //public  abstract void DisplayCollegeName(int a)//static memebres can't marked as abstarct,it will throw error.
        //{
        //    //abstact method doesnot contain method body,if you create method body,it will throw compiletime error.
        //    Console.WriteLine(collegeName);
        //}
        public void GetEmpDetails()//this is normal method,it contains method heading+methodbody
        {
            Console.WriteLine("enter employee id details: ");
            eid = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter ename: ");
            ename = Console.ReadLine();
            Console.WriteLine("bonus is: ");
            bonus = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("enter CA: ");
            ca = Convert.ToDouble(Console.ReadLine());
        }
    }
}
/*
 * A class which contains one or more abstract function or non-abstract functions is known as abstract class.
* To make any class as abstract use abstract keyword
* It is compulsory to create new derived class from abstract class.
* Abstract METHODS contains only method heading but not method body
* Abstract METHOD Tells “what to do” In Future,if you want you can implement in child class.
* It contain both abstract and non-abstract function/Method
* We can’t declare static methods as abstract method but inside a abstract class we can declare static method (non abstract method)
* Abstract class always acts like a base class.
 *In one abstract class writing atleast one abstract method is optional.
 *if you are not writing any one abstract method abstract class will not throw any error.
 */