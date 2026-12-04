using C50_GSatTue_OOP01.Structs;

namespace C50_GSatTue_OOP01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Part 01 : Theoretical Questions

            #region Question 1

            // a]
            // When the copy varible modified, the another varible will remain
            // the same because struct is a value type. 

            // b]
            // When any varible modified, the another varible will modified also
            // because they have the same address of the object because the class is reference type.

            #endregion

            #region Question 2

            // a]
            // 1] you can access all the fields inside or outside class and cannot make any 
            // field (readOnly), but you can set it to any value from anywhere (No Control Over Data).
            // 2] you cannot make any validation when setting any field, any value 
            // will stored on it
            // 3] any change in this public fields will make error and you must 
            // change it also and make it the same in the class.

            // b]
            // Using private fields and public properties improves encapsulation by hiding internal data,
            // controlling access, and making validation

            #endregion

            #endregion

            #region Part 02 : Practical

            #region Question 1

            DeliveryAddress deliveryAddress01 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress deliveryAddress02 = deliveryAddress01;

            deliveryAddress02.City = "Giza";
            deliveryAddress02.Street = "Nile Street";
            deliveryAddress02.BuildingNumber = 10;

            Console.WriteLine("Original Address:");
            Console.WriteLine(deliveryAddress01.GetFullAddress());
            Console.WriteLine("Copied Address:");
            Console.WriteLine(deliveryAddress02.GetFullAddress());



            #endregion

            #endregion

        }
    }
}
