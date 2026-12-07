using System.ComponentModel.DataAnnotations;

namespace WebApplication2.entites
{
    public class plan:base_entity
    {
        
        public string name { get; set; } = default!;
        [Required(ErrorMessage = "requieerd ")]
        [StringLength(200, MinimumLength = 5, ErrorMessage = "from 5 to 200 lenght")]
        public string describtion { get; set; } = default!;
        [Required(ErrorMessage = "requieerd ")]
        public int durationdays { get; set; }
        [Range(1 , 10000 , ErrorMessage ="price from 1 to 10000")]
        public decimal price { get; set; }
        public bool isactive{ get; set; }
        #region membership
        public ICollection<membership> manymembership { get; set; } = new HashSet<membership>();

        #endregion



    }
}
