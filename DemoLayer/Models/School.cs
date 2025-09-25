using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DemoLayer.Models
{
    public class School
    {
        /// <summary>
        /// Unique identifier for the school
        /// </summary>
        [Key]
        [Display(Name ="School Id")]
        public int Id { get; set; }

        /// <summary>
        /// Name of the school
        /// </summary>
        [Display(Name = "School Name")]
        public string Name { get; set; }

        /// <summary>
        /// Address of the school
        /// </summary>
        [Display(Name = "School Address")]
        public string Address { get; set; }

        /// <summary>
        /// City where the school is located
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// State where the school is located
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// Zip code of the school's location
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// Date when the school was established
        /// </summary>
        public DateTime Established { get; set; }
    }
}
