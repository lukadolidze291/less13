using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp3
{
    internal static class CollectionHelper
    {

        public static void PrintAllElemnts<T>(this IEnumerable<T> collection)
        {
            foreach (var item in collection)
            {
                Console.WriteLine(item);
            }
        }


        public static void PrintReverseAllElemnts<T>(this IEnumerable<T> collection)
        {

            foreach (var item in collection.Reverse())
            {
                Console.WriteLine(item);
            }
        }


        public static T GetFirstElement<T>(IEnumerable<T> collection)
        {
            foreach (var item in collection)
            {
                return item;
            }

            return default;
        }


        public static T GetLastElement<T>(IEnumerable<T> collection)
        {
            T last = default;

            foreach (var item in collection)
            {
                last = item;
            }
            return last;
        }

        public static T FindElement<T>(this IEnumerable<T> collection, T el)
        {
            foreach (var item in collection)
            {
                if (item.Equals(el))
                {
                    return el;
                }
            }
            return default;
        }



        public static List<T> FindElementsMetia<T>(this IEnumerable<T> collection, T el)
        {
            List<T> list = new List<T>();
            foreach (var item in collection)
            {
                if (item is IComparable<T> comparable && comparable.CompareTo(el) > 0)
                {
                    list.Add(item);
                }
            }

            return list;
        }


        public static List<T> CustomFilter<T>(this IEnumerable<T> collection, Predicate<T> logika)
        {
            List<T> newList = new List<T>();

            foreach (var item in collection)
            {
                if (logika(item))
                {
                    newList.Add(item);
                }
            }

            return newList;
        }





        public static bool IsValidAll<T>(this IEnumerable<T> collection, Predicate<T> logika)
        {

            if (collection == null || collection == default)
            {
                return false;
            }


            foreach (var item in collection)
            {
                if (!logika(item))
                {
                    return false;
                }
            }
            return true;
        }


        public static bool ContainsElement<T>(this IEnumerable<T> collection, T element)
        {
            foreach (var item in collection)
            {
                if (item.Equals(element))
                {
                    return true;
                }
            }
            return false;
        }


        public static int CountElements<T>(this IEnumerable<T> collection)
        {
            int count = 0;
            foreach (var item in collection)
            {
                count++;
            }
            return count;
        }


        public static int FindIndex<T>(this IEnumerable<T> collection, T element)
        {
            int index = 0;
            foreach (var item in collection)
            {
                if (item.Equals(element))
                {
                    return index;
                }
                index++;
            }
            return -1;
        }


    }
}
