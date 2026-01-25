namespace IdCardGenerator.Models
{
    public class Person
    {
        public int PersonId { get; set; }
        public string PersonType { get; set; }

        public string? PhotoPath { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }

        public string? Email { get; set; }
        public string? MobileNo { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string State { get; set; }
        public string Pincode { get; set; }

        public string? AadhaarNo { get; set; }
        public string? PANNo { get; set; }

        public string? RollNo { get; set; }
        public string? Course { get; set; }
        public string? Standard { get; set; }
        public string? Division { get; set; }
        public DateTime? AdmissionDate { get; set; }

        public string? EmployeeCode { get; set; }
        public string? Department { get; set; }
        public string? Designation { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public decimal? Salary { get; set; }

        public int? EntityId { get; set; }
        public int? CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }
    }

}
