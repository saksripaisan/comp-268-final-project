using WWI.WebAPI.Repositories.Interfaces;
using WWI.WebAPI.Services.Interfaces;
using WWI.WebAPI.Models;
using WWI.WebAPI.Data.DTOs

namespace WWI.WebAPI.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IPersonRepository _personRepo;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(ICustomerRepository customerRepo, IPersonRepository personRepo, ILogger<CustomerService> logger)
        {
            _customerRepository = customerRepo;
            _personRepo = personRepo;
            _logger = logger;
        }
        public async Task<CustomerProfileDto?> GetCustomerProfileAsync(int customerId)
        {
            var customer = await _customerRepository.GetCustomerWithProfileAsync(customerId, asNoTracking: true);
            if (customer == null)
            {
                return null;
            }

            return MapToProfileDto(customer);
        }

        public async Task<(bool Success, string? ErrorMessage, CustomerProfileDto? Data)> UpdateCustomerProfileAsync(
       int customerId,
       UpdateCustomerProfileDto request)
        {
            var customer = await _customerRepository.GetCustomerWithProfileAsync(customerId, asNoTracking: false);
            if (customer == null)
            {
                return (false, "NOT_FOUND", null);
            }

            if (request.PhoneNumber != null)
            {
                var phone = request.PhoneNumber.Trim();
                if (string.IsNullOrEmpty(phone))
                {
                    return (false, "PhoneNumber cannot be empty.", null);
                }
                customer.PhoneNumber = phone;
            }

            if (request.FaxNumber != null)
            {
                var fax = request.FaxNumber.Trim();
                customer.FaxNumber = string.IsNullOrEmpty(fax) ? null : fax;
            }
}
