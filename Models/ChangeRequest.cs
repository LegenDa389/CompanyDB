using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CompanyApp.Models
{
    public class ChangeRequest
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string FieldName { get; set; }
        public string NewValue { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ProcessedDate { get; set; }
        public string Comment { get; set; }
    }
}
