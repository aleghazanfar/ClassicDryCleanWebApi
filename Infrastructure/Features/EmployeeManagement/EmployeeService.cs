using DataBaseModels.Entities;
using Infrastructure.Repositories;
using static Azure.Core.HttpHeader;

namespace Infrastructure.Features.EmployeeManagement
{
    public class EmployeeService
    {
        private readonly IRepository<Employee> _repository;
        private readonly ISequenceService _sequenceService;
        public EmployeeService(IRepository<Employee> repository, ISequenceService sequenceService)
        {
            _repository = repository;
            _sequenceService = sequenceService;
        }
        public async Task<List<Employee>> GetAllAsync()
        {
            //return await _repository.GetAllAsync();
            return await _repository.FindAsync(x => x.IsActive);
        }
        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
        public async Task CreateAsync(EmployeeDTO dto)
        {

            var existingEmployee = await _repository.GetByIdAsync(dto.Id);
            if (existingEmployee == null)
            {
                var Id= await _sequenceService.GetNextSequenceValueAsync("InvoiceSequence");
                var InvoiceNumber= $"CDC-{DateTime.Now:yy}-{Id:D4}";
                existingEmployee = new Employee();
                await _repository.AddAsync(existingEmployee);

            }

            existingEmployee.Name = dto.Name;
            existingEmployee.DepartmentId = dto.DepartmentId;
            existingEmployee.ContactNo = dto.ContactNo;
            existingEmployee.Address = dto.Address;
            await _repository.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var employee = await _repository.GetByIdAsync(id);

            if (employee == null)
                throw new Exception("Employee not found.");
            employee.IsActive = false;
            await _repository.SaveChangesAsync();
        }
    }
}
