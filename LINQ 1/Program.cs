using LINQ_1.Data;
using static LINQ_1.Data.ListGenerator;
namespace LINQ_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Out of stock
            //var outOfStockProduct = ProductList?.Where(p => p.UnitsInStock == 0);
            //foreach (var product in outOfStockProduct)
            //    Console.WriteLine($"{product.ProductName} is out of stock."); 
            #endregion

            #region In stock and cost more than 3.00 per unit
            //var result = ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);
            //foreach (var item in result) 
            //    Console.WriteLine($"{item.ProductName} - {item.UnitPrice:C}"); 
            #endregion

            #region Returns digits whose name is shorter than their value
            //string[] Arr = { "zero", "one", "two", "three", "four","five", "six", "seven", "eight", "nine" };
            //var result = Arr.Select((N,I)=> new {Name = N,  Value = I }).Where(x => x.Name.Length < x.Value).ToList();

            //foreach (var item in result)
            //    Console.WriteLine(item); 
            #endregion

            #region Sort a list of products by name
            //var productsByName = ProductList.OrderBy(p => p.ProductName);

            //foreach (var product in productsByName)
            //    Console.WriteLine(product.ProductName); 
            #endregion

            #region Uses a custom comparer to do a case-insensitive sort of the words in an array

            //string[] Arr1 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr1.OrderBy(x => x, StringComparer.OrdinalIgnoreCase);

            //foreach (var x in result)
            //    Console.WriteLine(x);
            #endregion

            #region Sort a list of products by units in stock from highest to lowest

            //var result = ProductList.OrderByDescending(p => p.UnitsInStock);

            //foreach (var item in result) 
            //    Console.WriteLine(item); 
            #endregion

            #region Sort a list of digits, first by length of their name, and then alphabetically by the name itself
            //string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var sortedDigits = digits.OrderBy(s => s.Length).ThenBy(s => s);

            //foreach (var item in sortedDigits)
            //    Console.WriteLine(item); 
            #endregion

            #region Sort first by-word length and then by a case-insensitive sort of the words in an array
            //string[] Arr2 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr2.OrderBy(x => x).ThenBy(x => x, StringComparer.OrdinalIgnoreCase);

            //foreach (var x in result) 
            //    Console.WriteLine(x); 
            #endregion

            #region Sort a list of products, first by category, and then by unit price, from highest to lowest
            //var result = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            //foreach (var item in result) 
            //    Console.WriteLine(item); 
            #endregion

            #region Sort first by-word length and then by a case-insensitive descending sort of the words in an array
            //string[] Arr3 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr3.OrderBy(p=>p.Length).ThenByDescending(p=>p, StringComparer.OrdinalIgnoreCase);

            //foreach (var item in result) 
            //    Console.WriteLine(item); 
            #endregion

            #region Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array
            //string[] digits2 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = digits2.Where(s => s.Length > 1 && s[1] == 'i').Reverse();

            //foreach (var digit in result) 
            //    Console.WriteLine(digit); 
            #endregion

            #region Return a sequence of just the names of a list of products
            //var productName = ProductList.Select(p => p.ProductName);

            //foreach (var product in productName)
            //    Console.WriteLine(product); 
            #endregion

            #region Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types)
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var wordCases = words
            //    .Select(w => new
            //    {
            //        Upper = w.ToUpper(),
            //        Lower = w.ToLower()
            //    });

            //foreach (var w in wordCases)
            //    Console.WriteLine($"Upper: {w.Upper}, Lower: {w.Lower}"); 
            #endregion

            #region Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type

            //var productInfo = ProductList
            //    .Select(p => new
            //    {
            //        p.ProductName,
            //        p.Category,
            //        Price = p.UnitPrice
            //    });

            //foreach (var p in productInfo)
            //    Console.WriteLine($"{p.ProductName} ({p.Category}) - Price: {p.Price}"); 
            #endregion

            #region Determine if the value of int in an array matches their position in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var inPlace = Arr.Select((value, index) => new { Number = value, InPlace = (value == index) });

            //Console.WriteLine("Number:\tIn-place?");
            //foreach (var item in inPlace)
            //    Console.WriteLine($"{item.Number}: {item.InPlace}"); 
            #endregion

            #region Returns all pairs of numbers (numbersA < numbersB)

            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var pairs = from a in numbersA
            //            from b in numbersB
            //            where a < b
            //            select new { a, b };

            //Console.WriteLine("Pairs where a < b:");
            //foreach (var pair in pairs)
            //    Console.WriteLine($"{pair.a} is less than {pair.b}"); 
            #endregion

            #region Select all orders where the order total is less than 500.00
            //var result = CustomerList.SelectMany(c => c.Orders).Where(o => o.Total < 500.00M);

            //foreach (var o in result)
            //    Console.WriteLine($"Order ID: {o.OrderID}, Total: {o.Total}"); 
            #endregion

            #region Select all orders where the order was made in 1998 or later
            //var result = CustomerList.SelectMany(c => c.Orders).Where(o => o.OrderDate.Year >= 1998);

            //foreach (var o in result)
            //    Console.WriteLine($"Order ID: {o.OrderID}, Date: {o.OrderDate:d}"); 
            #endregion

        }
    }
}
