using System.Collections;
using System.Net;
using static Linq2.Data.ListGenerator;
namespace Linq2

{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region #1
            //var result = ProductList?.Where(P => P.UnitsInStock == 0).Take (1);

            // var result = ProductList?.Where(P => P.UnitPrice >100).Take(1);

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr?.Where(P => P > 5).Skip(1).Take(1);

            //foreach (var  i in result)
            //{
            //    Console.WriteLine(i);

            //}
            #endregion
            #region #2
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };  
            //var result = Arr?.Count(P => P % 2 != 0);

            //        var result = CustomerList
            //.Select(c => new
            //{
            //    Customer = c.CustomerName,
            //    OrdersCount = c.Orders.Count()
            //});

            //        var result = ProductList?
            //.Select(cat => new
            //{
            //    Category = cat.Category,
            //    ProductsCount = cat.ProductID
            //}); 


            //foreach (var i in result)
            //{
            //    Console.WriteLine(i);
            //}

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr?.Sum();

            //string[] words = { "dictionary english txt" };
            //var totalChars = words.Sum(w => w.Length);
            //Console.WriteLine( totalChars );
            //var minLength = words.Min(w => w.Length);
            //Console.WriteLine(minLength);
            //var maxLength = words.Max(w => w.Length);
            //Console.WriteLine(maxLength);
            //var avgLength = words.Average(w => w.Length);
            //Console.WriteLine(avgLength);

            //var result = from P in ProductList
            //             where P.UnitsInStock > 0
            //             group P by P.Category;

            //foreach (var Categry in result)
            //{
            //    Console.WriteLine(Categry.Key);
            //    foreach (var  product in Categry)
            //    {
            //        Console.WriteLine( product);
            //    }
            //}

            //        var result =
            //from p in ProductList
            //group p by p.Category into g
            //select new
            //{
            //    Category = g.Key,
            //    CheapestPrice = g.Min(x => x.UnitPrice)
            //};



            //        foreach (var i in result)
            //        {
            //            Console.WriteLine( i);
            //        }

            //        var result =
            //from p in ProductList
            //group p by p.Category into g
            //let minPrice = g.Min(x => x.UnitPrice)
            //select new
            //{
            //    Category = g.Key,
            //    CheapestProducts =
            //        from prod in g
            //        where prod.UnitPrice == minPrice
            //        select prod
            //};
            //        foreach (var  i in result)
            //        {
            //            Console.WriteLine( i);   
            //        }


            //        var result =
            //from p in ProductList
            //group p by p.Category into g
            //select new
            //{
            //    Category = g.Key,
            //    CheapestPrice = g.Max(x => x.UnitPrice)
            //};



            //        foreach (var i in result)
            //        {
            //            Console.WriteLine(i);
            //        }

            //        var result =
            //from p in ProductList
            //group p by p.Category into g
            //let maxPrice = g.Max(x => x.UnitPrice)
            //select new
            //{
            //    Category = g.Key,
            //    MostExpensiveProducts =
            //        from prod in g
            //        where prod.UnitPrice == maxPrice
            //        select prod
            //};
            //        foreach (var  i in result)
            //        {
            //            Console.WriteLine( i);
            //        }

            //        var result =
            //from p in ProductList
            //group p by p.Category into g
            //select new
            //{
            //    Category = g.Key,
            //    AveragePrice = g.Average(x => x.UnitPrice)
            //};
            //        foreach (var  i in result)
            //        {
            //            Console.WriteLine( i);
            //        }
            #endregion
            #region #3
            //        var result =
            //(from p in ProductList
            // select p.Category)
            //.Distinct();


            //        var result =
            //(from p in ProductList
            // select p.ProductName[0])
            //.Union
            //(from c in CustomerList
            // select c.CustomerName[0])
            //.Distinct();

            //        var result =
            //(from p in ProductList
            // select p.ProductName[0])
            //.Intersect
            //(from c in CustomerList
            // select c.CustomerName[0]);

            //        var result =
            //(from p in ProductList
            // select p.ProductName[0])
            //.Except
            //(from c in CustomerList
            // select c.CustomerName[0]);

            //        var result =
            //(from p in ProductList
            // select p.ProductName.Length <= 3
            //        ? p.ProductName
            //        : p.ProductName.Substring(p.ProductName.Length - 3))
            //.Concat
            //(from c in CustomerList
            // select c.CustomerName.Length <= 3
            //        ? c.CustomerName
            //        : c.CustomerName.Substring(c.CustomerName.Length - 3));


            //foreach (var i in result)
            //{
            //    Console.WriteLine(i);
            //}

            #endregion
            #region #4
            //  var result = CustomerList?.Where(P => P.City  == "Washington").Select(P => P.Orders).Take(3);

            // var result = CustomerList?.Where(P => P.City  == "Washington").Select(P => P.Orders).Skip(3);

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.TakeWhile((num, index) => num >= index);

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.SkipWhile(n => n % 3 != 0);

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.SkipWhile((num, index) => num >= index);

            //foreach (var  i in result)
            //{
            //    Console.WriteLine( i);
            //}



            #endregion
            #region #5

            //        var result = ProductList
            //.GroupBy(p => p.Category)
            //.Where(g => g.Any(p => p.UnitsInStock == 0));

            //        var result =
            //from g in
            //    (from p in ProductList
            //     group p by p.Category)
            //where g.All(p => p.UnitsInStock > 0)
            //select g;

            //        foreach (var  i in result)
            //        {
            //            Console.WriteLine( i);
            //        }
            #endregion
            #region #7
            //string[] Arr = { "from", "salt", "earn", " last", "near", "form" };

            //var grouped = Arr
            //    .Select(w => w.Trim()) 
            //    .GroupBy(w => String.Concat(w.OrderBy(c => c))); 

            //foreach (var group in grouped)
            //{
            //    Console.WriteLine( string.Join("\n", group)+"\n....");
            //}
            #endregion

        }
    }
}
