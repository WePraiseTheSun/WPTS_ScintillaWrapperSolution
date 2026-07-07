using System;
using System.Collections.Generic;
using System.Linq;

namespace SampleApp
{
    /// <summary>
    /// Sample C# file demonstrating keywords, comments, strings, numbers,
    /// verbatim strings, preprocessor directives and code folding.
    /// </summary>
    public class OrderProcessor
    {
        private readonly List<Order> _orders = new List<Order>();
        private const decimal TaxRate = 0.10m;

        #region Public API

        public void Add(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            // TODO: validate order lines before accepting
            _orders.Add(order);
        }

        public decimal TotalIncludingTax()
        {
            decimal subtotal = _orders.Sum(o => o.Amount);
            return subtotal * (1 + TaxRate);
        }

        #endregion

        public string Describe()
        {
            var path = @"C:\Reports\orders.txt";   // verbatim string
            string message = $"Processed {_orders.Count} orders on {DateTime.Now:d}";

            for (int i = 0; i < _orders.Count; i++)
            {
                if (_orders[i].Amount > 1_000m)
                {
                    Console.WriteLine("Large order: {0}", _orders[i].Id);
                }
            }

            // FIXME: handle empty order list
            return message + " -> " + path;
        }
    }

    public class Order
    {
        public Guid Id { get; } = Guid.NewGuid();
        public decimal Amount { get; set; }
    }
}
