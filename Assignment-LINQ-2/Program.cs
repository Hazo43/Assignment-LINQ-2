using Assignment_LINQ_2;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;
using System.Threading;
using static Assignment_LINQ_2.ListGenerator;
using static System.Net.Mime.MediaTypeNames;
namespace Assignment_LINQ_2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region LINQ - Element Operators


            #region  1. Get first Product out of Stock 

            //var result = ProductList.FirstOrDefault( product => product.UnitsInStock == 0 );

            //Console.WriteLine( result );

            #endregion

            #region 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.


            //// ------------------------- First -----------------------

            //var result = ProductList.First(product => product.UnitPrice >= 1000);
            //Console.WriteLine(result);

            ////   OutPut  => 'Sequence contains no matching element


            //// ------------------------- FirstOrDefault -----------------------


            //var result = ProductList.FirstOrDefault(product => product.UnitPrice >= 1000);
            //Console.WriteLine(result);

            // // out put  => Empty


            #endregion

            #region 3. Retrieve the second number greater than 5 ( Int [] Arr = {5, 4, 1, 3, 9, 8, 6, 7, 2, 0};)

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //// Way 
            //var result = Arr.Where(x => x > 5).First();

            //// another Way
            //result = Arr.First(x => x > 5);

            //Console.WriteLine( result);


            #endregion

            #endregion

            #region  LINQ - Aggregate Operators

            #region 1. Uses Count to get the number of odd numbers in the array

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Count(count => count % 2 == 1);  
            //Console.WriteLine(result);           // output => 5 -> ( 5,1,3,9,7 )

            #endregion

            #region  2. Return a list of customers and how many orders each has.

            //var result = CustomerList.GroupBy( group => group.CustomerID)
            //                         .Select( order  => new 
            //                         {
            //                              CustomerID = order.Key,
            //                              CountOrder = order.Count(),

            //                         });


            //foreach (var item in result)
            //Console.WriteLine(item);



            #endregion

            #region  3. Return a list of categories and how many products each has

            //var result = ProductList.GroupBy(group => group.Category)
            //                        .Select(category => new
            //                        {
            //                            CategoryName = category.Key,
            //                            CategoryCount = category.Count(),
            //                        });

            //foreach (var item in result) 
            //    Console.WriteLine(item);

            #endregion

            #region  4. Get the total of the numbers in an array.

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Sum();          // true
            //var result = Arr.Sum(x => x);    // true 

            //Console.WriteLine(result);

            #endregion

            #region 5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //string[] strings = ["dictionary_english.txt"];

            //var resul = strings.Sum( x => x.Length);
            //Console.WriteLine(resul);

            #endregion

            #region 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //string[] strings = ["dictionary ", "_english" , "txt"];

            //var resul = strings.MinBy(x => x.Length);
            //Console.WriteLine(resul);

            #endregion

            #region 7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //string[] strings = ["dictionary ", "_english", "txt"];

            //var resul = strings.MaxBy(x => x.Length);
            //Console.WriteLine(resul);

            #endregion

            #region  8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //string[] strings = ["dictionary ", "_english", "txt"];

            //var resul = strings.Average(x => x.Length);
            //Console.WriteLine(resul);

            #endregion

            #region 9. Get the total units in stock for each product category.

            //var result = ProductList.GroupBy(group => group.Category)
            //                        .Select(unit => new
            //                        {
            //                           NameCategory = unit.Key,
            //                            TotalUnitInStock = unit.Sum( sum => sum.UnitsInStock) 
            //                        });


            //foreach ( var item in result )
            //    Console.WriteLine(item);


            #endregion

            #region   10. Get the cheapest price among each category's products

            //var result = ProductList.GroupBy(group => group.Category)
            //                        .Select(cheap => new
            //                        {
            //                            NameCategory = cheap.Key,
            //                            Cheapest = cheap.Min(sum => sum.UnitPrice)
            //                        });

            //foreach (var item in result)
            //    Console.WriteLine($"Category: {item.NameCategory}, Cheapest Product: {item.Cheapest}, Price: {item.Cheapest}");



            #endregion

            #region 11. Get the products with the cheapest price in each category (Use Let)

            // ---------------- help by ChatGpt ------------------------

            //var result = from product in ProductList
            //             group product by product.Category
            //             into cheap
            //             let cheapest = cheap.Min(min => min.UnitPrice)
            //             from product in cheap
            //             where product.UnitPrice == cheapest
            //             select new
            //             {
            //                 Category = cheap.Key,
            //                 NameProduct = product.ProductName,
            //                 UnitInPrice = product.UnitPrice
            //             };

            //foreach (var item in result )
            //    Console.WriteLine(item);


            #endregion

            #region 12. Get the most expensive price among each category's products.

            //var result = ProductList.GroupBy(group => group.Category)
            //                        .Select(max => new
            //                        {
            //                            Category = max.Key,
            //                            expensiveProduct = max.Max( x => x.UnitPrice)

            //                        });


            //foreach (var item in result) 
            //    Console.WriteLine($" Caregory : {item.Category} , Most Expensive Price {item.expensiveProduct}");


            #endregion

            #region  13. Get the products with the most expensive price in each category.

            //var result = ProductList.GroupBy(group => group.Category)
            //                        .Select(max => new
            //                        {
            //                            Category = max.Key,
            //                            expensiveProduct = max.MaxBy(x => x.UnitPrice)

            //                        });


            //foreach (var item in result)
            //    Console.WriteLine(item);


            #endregion

            #region 14. Get the average price of each category's products.

            //var result = ProductList.GroupBy(group => group.Category)
            //                        .Select(Avrage => new
            //                        {
            //                            Category = Avrage.Key,
            //                            Average = Avrage.Average(Avg => Avg.UnitPrice)

            //                        });


            //foreach (var item in result)
            //    Console.WriteLine($" Category Name = {item.Category} , Average Price = {item.Average}");

            #endregion

            #endregion

            #region LINQ - Set Operators


            #region 1. Find the unique Category names from Product List

            // --------------- فقط Category هيجيب اسم ال

            //var result = ProductList.Select( product => product.Category).Distinct();

            //foreach (var item in result)
            //    Console.WriteLine(item);


            // -------------- هيجيب الصف كلو  ---------------

            //var result = ProductList.UnionBy(ProductList , product => product.Category);

            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region  2. Produce a Sequence containing the unique first letter from both product and customer names.
            // يجيب الحرف الاول من كب منتج و الحرف الاول من كل عميل

            //var result = ProductList.Select(Product => Product.ProductName[0])
            //                         .Union
            //                         (
            //                           CustomerList.Select(Customer => Customer.CustomerName[0])
            //                         );

            //foreach ( var item in result ) 
            //    Console.WriteLine( item );

            #endregion

            #region 3. Create one sequence that contains the common first letter from both product and customer names.
            // بس بشرط يكون اول حرف مشتلرك بينهم customers و من كل products اطبع اول حرف من كل

            //var result = ProductList.Select(Product => Product.ProductName[0])
            //                         .Intersect
            //                         (
            //                           CustomerList.Select(Customer => Customer.CustomerName[0])
            //                         );

            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region 4. Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            // customers يعني الرقم الي هيطبع لازم ميكونش موجود عند ال customers يكون غير موجود عند ال products اطبع الحرف الاول من كل

            //var result = ProductList.Select(Product => Product.ProductName[0])
            //                         .Except
            //                         (
            //                           CustomerList.Select(Customer => Customer.CustomerName[0])
            //                         );

            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region 5. Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates
            // و يسمح بالتكرار عادي products و من كل customers اطبع اخر 3 حروف من كل 

            //var result = ProductList.Select(Product => Product.ProductName.TakeLast(3).ToArray())
            //                         .Concat
            //                         (
            //                           CustomerList.Select(Customer => Customer.CustomerName.TakeLast(3).ToArray())
            //                         );

            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #endregion

            #region  LINQ - Partitioning Operators


            #region 1. Get the first 3 orders from customers in Washington
            // 
            //var result = CustomerList.Where(order => order.Region == "WA")
            //                          .SelectMany( x => x.Orders).Take(3);

            //foreach (var item in result)
            //    Console.WriteLine(item);



            #endregion

            #region 2. Get all but the first 2 orders from customers in Washington.
            // ل اةل 2 Skip بس اعمل Washington هات كل الطلبات الي من

            //var result = CustomerList.Where(order => order.Region == "WA")
            //                          .SelectMany(x => x.Orders).Skip(2);

            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region 3. Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.
            // بتاعها index اطبع الارقام اللي اقل من ال
            // هيفضل يلف لحد ما يلاقي رقم مش محقق الشرط و يروح يطبع الباقي بقا

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.TakeWhile((number, inder) => number > inder);

            //foreach (var number in result) 
            //    Console.WriteLine(number);


            #endregion

            #region 4.Get the elements of the array starting from the first element divisible by 3.
            // ل اي رقم مش بيقبل القسمه علي 3 بس اول لما يلاقي الرقم الي بيقبل القسم علي 3 هيروح يطبع كل اللي بعدو  skip عاوز اعمل  

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.SkipWhile( number => number % 3 != 0 );

            //foreach ( var number in result )  
            //    Console.WriteLine( number );

            #endregion

            #region 5. Get the elements of the array starting from the first element less than its position.

            // اطبعو هو و كل الي بعدو index اول لما تلاقي عنصر اقل من ال


            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.SkipWhile((number, index) => number > index);

            //foreach (var number in result)
            //    Console.WriteLine(number);

            #endregion

            #endregion

            #region  LINQ - Quantifiers


            #region 1. Determine if any of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First) contain the substring 'ei'.


            //string[] numbers = [" dictionary ", "english", "txt"];

            //var result = numbers.Any(x => x.Contains("ei"));

            //Console.WriteLine(result);

            #endregion

            #region 2. Return a grouped a list of products only for categories that have at least one product that is out of stock.
            // UnitsInStock == 0 لو علي الاقل واحده فيهم تكون grouped a list of products only اطبع

            //var result = ProductList.GroupBy(group => group.Category)
            //                        .Where(prooduct => prooduct.Any(any => any.UnitsInStock == 0));


            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);

            //    foreach (var product in item)
            //        Console.WriteLine($" Product Name = {product.ProductName} , UnitInStock = {product.UnitsInStock}");
            //}


            #endregion

            #region 3. Return a grouped a list of products only for categories that have all of their products in stock.
            // لازم كلو اللي هيطب يكون منطبق عليه الشرط UnitsInStock > 0 الي categories هيطبع كل ال

            //var result = ProductList.GroupBy(group => group.Category)
            //                    .Where(prooduct => prooduct.All(any => any.UnitsInStock > 0));


            //foreach (var item in result)
            //{
            //    Console.WriteLine(item.Key);

            //    foreach (var product in item)
            //        Console.WriteLine($" Product Name = {product.ProductName} , UnitInStock = {product.UnitsInStock}");
            //}

            #endregion


            #endregion

            #region LINQ – Grouping Operators

            #region 1.Use group by to partition a list of numbers by their remainder when divided by 5
            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            //var result = numbers.GroupBy( x => x % 5 );

            //foreach ( var item in result )
            //{
            //    Console.WriteLine($" Number With a Remainder = {item.Key} Then When Divided by 5");

            //    foreach ( var item2 in item )
            //        Console.WriteLine(item2);
            //}

            #endregion

            #region 2.	Uses group by to partition a list of words by their first letter.Use dictionary_english.txt for Input
            // group by علي حسب اول حرف وبعد كدا اي كلمه بتبدا ب الحرف دا هتبقي ضمن الترتيب او  group by هيعمل 

            //List<string> strings = ["dictionary", "english", "txt" , "Ali" , "Sayed" , "Aya" , "Hazo"];

            //var result = strings.GroupBy(word => word[0]);

            //foreach (var s in result)
            //{
            //    Console.WriteLine($" Char -> {s.Key}");

            //    foreach(var t in s)
            //    {
            //        Console.WriteLine($" Words -> ( {t} )" );
            //    }
            //}


            #endregion

            #region 3. Use Group By with a custom comparer that matches words that are consists of the same Characters Together
            // Consider this Array as an Input

            //  String[] Arr = { "from", "salt", "earn", " last", "near", "form" };

            // --------- Solve By Chat GPt -------------------

            //var result = Arr.GroupBy( words => new string(words.OrderBy( x => x).ToArray() ) );


            //foreach ( var item in result )
            //{
            //    Console.WriteLine(item.Key);

            //    foreach ( var item2 in item )
            //    {
            //        Console.WriteLine(item2);
            //    }
            //    Console.WriteLine("----------");
            //}

            #endregion

            #endregion

            #region LINQ - Trasformation Operator


            #region 1. Return a Sequence Of Just The Names Of A List Of Product 


            //var result = ProductList.Select(product => product.ProductName);


            //result = from product in ProductList
            //         select product.ProductName;


            //foreach (var item in result) 
            //    Console.WriteLine(item);


            #endregion


            #region 2️. Produce a sequence of the uppercase and lowercase versions of each word in the original Array
            // Lower و مرا اطبعها Upper مرا اطبعها  string[] حول ال

            // string[] words = { "aPPLE", "BlUeBeRrY", "cHeRrY" };

            // var result = words.Select(word => new
            //                 {
            //                   Upper = word.ToUpper(),
            //                   Lower = word.ToLower(),
            //                 });


            //foreach (var item in result)
            // {
            //     Console.WriteLine($" Loewr => {item.Lower} , Upper => {item.Upper}");
            // }


            #endregion


            #region 3️. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type


            //var result = ProductList.Select(product => new
            //                        {
            //                           Name = product.ProductName,
            //                           Price = product.UnitPrice,
            //                        });

            //foreach (var item in result) 
            //    Console.WriteLine(item);


            #endregion


            #region 4️. Determine if the value of int in an array match their position in the array
            // True طلع  index لو في نفس ال false بتاعو طلع index لو الرقم مش في نفس ال 

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Select((number, index) => number == index);

            //Console.WriteLine(" Number : in Place ?");
            //foreach ( var i in result )
            //    Console.WriteLine(i);

            


            #endregion



            #endregion


        }
    }
}
