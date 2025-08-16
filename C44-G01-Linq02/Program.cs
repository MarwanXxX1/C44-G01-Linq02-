using Day_01_G03;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace LINQ_Assignment
{
    class Program
    {
        static void Main(string[] args)
        {
            var products = ListGenerator.ProductsList;
            var categories = ListGenerator.CategoryList;

            
            XDocument doc = XDocument.Load("Customers.xml");
            var customers = doc.Descendants("Customer")
                               .Select(c => new
                               {
                                   CustomerID = c.Attribute("CustomerID")?.Value,
                                   CompanyName = c.Element("CompanyName")?.Value,
                                   Orders = c.Descendants("Order")
                                             .Select(o => new
                                             {
                                                 OrderID = (int)o.Attribute("OrderID"),
                                                 OrderDate = (DateTime)o.Element("OrderDate"),
                                                 Total = (decimal)o.Element("Total")
                                             }).ToList()
                               }).ToList();

            
            string[] dictionary = File.ReadAllLines("dictionary_english.txt");

            #region Element Operators
            var q1 = products.First(p => p.UnitsInStock == 0);
            var q2 = products.FirstOrDefault(p => p.UnitPrice > 1000);
            int[] arr1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var q3 = arr1.Where(n => n > 5).Skip(1).First();
            #endregion

            #region Aggregate Operators
            int[] arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var q4 = arr2.Count(n => n % 2 == 1);
            var q5 = customers.Select(c => new { c.CustomerID, OrdersCount = c.Orders.Count });
            var q6 = products.GroupBy(p => p.CategoryID)
                             .Select(g => new { Category = g.Key, Count = g.Count() });
            var q7 = arr2.Sum();
            var q8 = dictionary.Sum(w => w.Length);
            var q9 = dictionary.Min(w => w.Length);
            var q10 = dictionary.Max(w => w.Length);
            var q11 = dictionary.Average(w => w.Length);
            #endregion

            #region Ordering Operators
            var q12 = products.OrderBy(p => p.ProductName);
            string[] arr3 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var q13 = arr3.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            var q14 = products.OrderByDescending(p => p.UnitsInStock);
            string[] arr4 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var q15 = arr4.OrderBy(w => w.Length).ThenBy(w => w);
            var q16 = arr3.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
            var q17 = products.OrderBy(p => p.CategoryID)
                              .ThenByDescending(p => p.UnitPrice);
            var q18 = arr3.OrderBy(w => w.Length)
                          .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
            var q19 = arr4.Where(w => w.Length > 1 && w[1] == 'i')
                          .Reverse();
            #endregion

            #region Transformation Operators
            var q20 = products.Select(p => p.ProductName);
            string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            var q21 = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            var q22 = products.Select(p => new { p.ProductName, Price = p.UnitPrice });
            int[] arr5 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var q23 = arr5.Select((n, i) => new { Number = n, InPlace = n == i });
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };
            var q24 = from a in numbersA
                      from b in numbersB
                      where a < b
                      select new { A = a, B = b };
            var q25 = customers.SelectMany(c => c.Orders)
                               .Where(o => o.Total < 500);
            var q26 = customers.SelectMany(c => c.Orders)
                               .Where(o => o.OrderDate.Year >= 1998);
            #endregion
        }
    }
}
