using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBhotel.Entity
{
    public class Reservation
    {

		[Key]
        public int Id { get; set; }

		[Required]
        public string FName { get; set; }

		[Required]
        public string LName { get; set; }

        public DateTime Birthday { get; set; }

		
        public string Gender { get; set; }

		[MaxLength(50)]
		public string PhoneNumber { get; set; }

		[MaxLength(50)]
		[EmailAddress]
		public string Email { get; set; }

		public required int GuestNumber { get; set; }

		[MaxLength]
		public string Address { get; set; }

		[MaxLength(50)]
		public string apt_suite { get; set; }

		[MaxLength()]
		public string City { get; set; }

		[MaxLength(50)]
		public string State { get; set; }

		[MaxLength(10)]
		public string ZipCode { get; set; }

		[MaxLength(10)]
		public string room_type { get; set; }
        
		[MaxLength(10)]
        public string room_floor { get; set; }

		[MaxLength(10)]
        public string room_number { get; set; }

		public float total_bill { get; set; }

		[MaxLength(10)]
		public string payment_type { get; set; }

		[MaxLength(10)]
		public string card_type { get; set; }

		[MaxLength(50)]
		public string card_number { get; set; }

		[MaxLength(50)]
		public string card_exp { get; set; }

		[MaxLength(10)]
		public string card_cvc { get; set; }
		[Required]
		public DateTime arrival_time { get; set; }
		[Required]
        public DateTime leaving_time { get; set; }

		public bool check_in {  get; set; }

		[Required]
		public int break_fast {  get; set; }
		
		[Required]
		public int lunch { get; set; }

		[Required]
		public int dinner { get; set; }

		[Required]
		public bool cleaning { get; set; }

		[Required]
		public bool towel {  get; set; }

		[Required]
		public bool s_surprise { get; set; }

		[Required]

		public bool supply_status { get; set; }

		[Required]
		public int food_bill { get; set; }

		
    }
}
