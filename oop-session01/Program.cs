using System.Security.Cryptography;
using System.Threading.Channels;

namespace oop_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            //Consider the following code:

            //public struct DeliveryAddress
            //{
            //public string City;
            //public string Street;
            //}

            //public class Customer
            //{
            //public string Name;
            //}

            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            // My Answer ==> Modifying the copy doesn't affect the original DeliveryAddress variable
            // because struct is a value type ==> copying creates an independent copy
            // with its own memory and changes to one don't affect the other

            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            // My Answer ==> Modifying the copied variable affect the original Customer variable
            // because class is a reference type ==> copying creates two references refer to the same object
            // in Heap and changes to one affect the other 
            #endregion

            #region Q02
            // Consider the following struct:

            //public struct Shipment
            //{
            //public string Description;
            //public double Weight;
            //public decimal DeliveryFee;
            //}

            // a) Identify at least three problems with this design from an encapsulation perspective.
            // My Answer ==> without using encapsulation there are 3 problems :
            // 1) There's no way to protect certain values from being changed 
            // 2) Attribute values can be modified directly from outside the struct ( because attributes have public access modifire)
            // 3)  It becomes difficult to perform data validation without encapsulation 

            //b) How can private fields and public properties improve this design?
            // My Answer ==> Making fields private and exposing them through public properties solves
            // the three problems :
            // 1)Making the fields private prevents any code outside the struct from
            //    accessing or modifying them directly ==> changes can only happen
            //    through the public properties
            // 2) The set accessor inside the property can add validation before
            //    storing the value
            // 3) We can use "private set" to allow
            //    reading its value from outside ==> but prevent changing it
            #endregion

            #region Q03
            //Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that
            //the original did not change.

            //DeliveryAddress delivery_1 = new DeliveryAddress("Cairo", "Al Mo3z" , 10);
            //DeliveryAddress delivery_2;
            //delivery_2 = delivery_1;
            //delivery_2.BuildingNumber = 5;
            //Console.WriteLine(delivery_1.GetFullAddress());
            //Console.WriteLine(delivery_2.GetFullAddress());

            #endregion


        }
    }
}
