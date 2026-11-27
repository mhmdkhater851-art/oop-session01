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
        }
    }
}
