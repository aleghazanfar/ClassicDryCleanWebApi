namespace Infrastructure.Features.EmployeeManagement
{
    public class EmployeeDTO
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Department { get; set; }
        public int DepartmentId { get; set; }

        public DateTime DateOfJoining { get; set; }

        public string Address { get; set; }

        public string CNIC { get; set; }

        public int ContactNo { get; set; }
    }
}
