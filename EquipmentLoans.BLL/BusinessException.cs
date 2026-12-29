using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EquipmentLoans.BLL
{
    // Thrown when a business rule is broken (the controller turns it into 400 Bad Request)
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message) { }
    }
}
