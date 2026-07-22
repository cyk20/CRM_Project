using CRM.Business.Interfaces;
using CRM.DataAccess.Repository;
using CRM.DTO.Customer;
using CRM.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Business.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IRepository<Customer> _customerRepository;

        public CustomerService(IRepository<Customer> customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<CustomerReadDto> CreateAsync(CustomerCreateDto dto)
        {
            var customer = new Customer
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                Source = dto.Source,
                CompanyId = dto.CompanyId,
                AssignedUserId = dto.AssignedUserId,
                Status = dto.Status
            };

            await _customerRepository.AddAsync(customer);
            await _customerRepository.SaveChangesAsync();

            return new CustomerReadDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PhoneNumber = customer.PhoneNumber,
                Email = customer.Email,
                Source = customer.Source,
                CompanyId = customer.CompanyId,
                AssignedUserId = customer.AssignedUserId,
                Status = customer.Status,
                CreatedDate = customer.CreatedDate
            };
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null)
            {
                throw new KeyNotFoundException("Müşteri bulunamadı.");
            }

            _customerRepository.Delete(customer);
            await _customerRepository.SaveChangesAsync();
        }

        public async Task<List<CustomerReadDto>> GetAllAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            var result = new List<CustomerReadDto>();

            foreach (var customer in customers)
            {
                result.Add(new CustomerReadDto
                {
                    Id = customer.Id,
                    FirstName = customer.FirstName,
                    LastName = customer.LastName,
                    PhoneNumber = customer.PhoneNumber,
                    Email = customer.Email,
                    Source = customer.Source,
                    CompanyId = customer.CompanyId,
                    AssignedUserId = customer.AssignedUserId,
                    Status = customer.Status,
                    CreatedDate = customer.CreatedDate
                });
            }

            return result;
        }

        public async Task<CustomerReadDto?> GetByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);

            if (customer == null)
            {
                return null;
            }

            return new CustomerReadDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                PhoneNumber = customer.PhoneNumber,
                Email = customer.Email,
                Source = customer.Source,
                CompanyId = customer.CompanyId,
                AssignedUserId = customer.AssignedUserId,
                Status = customer.Status,
                CreatedDate = customer.CreatedDate
            };
        }

        public async Task UpdateAsync(CustomerUpdateDto dto)
        {
            var customer = await _customerRepository.GetByIdAsync(dto.Id);

            if (customer == null)
            {
                throw new KeyNotFoundException("Müşteri bulunamadı.");
            }

            customer.FirstName = dto.FirstName;
            customer.LastName = dto.LastName;
            customer.PhoneNumber = dto.PhoneNumber;
            customer.Email = dto.Email;
            customer.Source = dto.Source;
            customer.CompanyId = dto.CompanyId;
            customer.AssignedUserId = dto.AssignedUserId;
            customer.Status = dto.Status;

            _customerRepository.Update(customer);
            await _customerRepository.SaveChangesAsync();
        }
    }
}
