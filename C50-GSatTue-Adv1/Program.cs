using System.Numerics;

namespace C50_GSatTue_Adv1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Questions


            //Q1: What is a generic class? Why use generics?
            //  a class that has type parameter  it's members could use it
            // , we define the data type when we create an object from it => (public class Employee<T>);
            // type security=> without generic we will need to cast variabls (not safe) , usability => use the code many times for different data types ,
            // better performance => avoid boxing and unboxing and cleaner code => smaller whenever we needed to edit something we'll change it in one place .

            //Q3:What are multiple type parameters? Write Pair<TKey,TValue >.
            // when we make more than one generic type and we should also define them when we use the class,method ..etc

            //Q4: What is a generic method? Write Swap<T> method.
            // a method with type parameter (can be more than one) we define it hen we call it .
            // it can be generic even if the class isn't generic
            // (a method that has a type parameter , should be defined when we call it.)

            // Q6: What is a generic interface? Write IRepository<T>.
            // an interface that has type parameter ,it's members can use it

            //Q7: What is the 'struct' constraint? Write an example.
            //  should be struct like int , double ..etc .

            //Q8: What is the 'class' constraint? Write an example.
            // should be reference type => string , created class ..etc

            //Q9: What is the 'new()' constraint? Write an example.
            // should have parameterless constructor 

            //Q10: What is the interface constraint? Write an example.
            // should be implemented the interface

            //Q11: What is the base class constraint? Write an example.
            // should inherite from it directly or undirectly

            //Q12: How do you apply multiple constraints? Write an example.
            // there's is property constraints (class, struct , base ) choose just one
            // class => interfaces(any number) => new()

            // Q13: What does the 'default' keyword do in generics?
            // it works at the runtime , return the default value of the data type, if it was int it'll return 0 
            // string it'll retun null .. etc ;

            #endregion
        }
        #region examples

        //public static T Struct<T>(T x, T y) where T : struct
        //{
        //    return x;
        //}
        //public static T Class<T>(T x, T y) where T : class
        //{
        //    return x;
        //}
        //public static T New<T>(T x, T y) where T : new()
        //{
        //    return new T();
        //}
        //public static int Interface<T>(T x, T y) where T : IComparable
        //{
        //    return x.CompareTo(y);
            
        //}
        //public static int Base<T>(T x, T y) where T : BaseClass 
        //{
        //    return x.Id;
        //}
        //public static T MultipleConstraints<T>(T x, T y) where T : class,INumber<T>,IComparable,ICloneable, new()
        //{
        //    int res = x.CompareTo(y);
        //    return new T();
        //}

        #endregion 





    }
}
