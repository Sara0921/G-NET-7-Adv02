using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2
{
    public class ReportGenerator
    {
        // ------------------------------------------------------------------------
        // Task 01: Smart Product Search (Using Generic Func)
        // ------------------------------------------------------------------------
      
        public List<T> SearchItems<T>(List<T> items, Func<T, bool> condition)
        {
            List<T> result = [];
            foreach (var item in items)
            {
                if (condition(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }

        // ------------------------------------------------------------------------
        // Task 03.1: Print Reports (Using Generic Action)
        // ------------------------------------------------------------------------
    
        public void PrintReport<T>(List<T> items, Action<T> action)
        {
            foreach (var item in items)
            {
                action(item);
            }
        }

        // ------------------------------------------------------------------------
        // Task 03.2: Transform Products (Using Generics for both Input and Output)
        // ------------------------------------------------------------------------
        
        public List<TResult> TransformItems<TSource, TResult>(List<TSource> items, Func<TSource, TResult> transform)
        {
            List<TResult> result = new List<TResult>();
            foreach (var item in items)
            {
                result.Add(transform(item));
            }
            return result;
        }

        // ------------------------------------------------------------------------
        // Task 03.3: Filter Products (Using Generic Predicate)
        // ------------------------------------------------------------------------
       
        public List<T> FilterItems<T>(List<T> items, Predicate<T> match)
        {
            List<T> result = new List<T>();
            foreach (var item in items)
            {
                if (match(item))
                {
                    result.Add(item);
                }
            }
            return result;
        }
    }
}
