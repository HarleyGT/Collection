using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Enumeracoes.Entities.Enums;

namespace Enumeracoes.Entities
{
    internal class Order
    {
        public int Id { set; get; }
        public DateTime Moment { set; get; }
        public OrderStatus Status { set; get; }

        public override string ToString()
        {
            return Id + ", " + Moment + ", " + Status;
        }
    }
}