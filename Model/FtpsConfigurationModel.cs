using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Model
{
    public class FtpsConfigurationModel
    {
        [Key]

        public int Id { get; set; }
        
        public int HorsePower {  get; set; }
        

        public double Subsidy { get; set; }
    

        public double BeneficiaryContribution { get; set; }
        

        public double TotalAmount { get; set; }

    }
}
