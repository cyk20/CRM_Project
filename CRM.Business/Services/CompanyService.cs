using CRM.Business.Interfaces;
using CRM.DataAccess.Repository;
using CRM.DTO.Company;
using CRM.Entities.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CRM.Business.Services
{
    public class CompanyService: ICompanyService
    {
        private readonly IRepository<Company> _companyRepository;

        public CompanyService(IRepository<Company> companyRepository)
        {
            _companyRepository = companyRepository;
        }

        public async Task<CompanyReadDto> CreateAsync(CompanyCreateDto dto)
        {
            var company = new Company
            {
                CompanyName = dto.CompanyName,
                TaxNumber = dto.TaxNumber,
                TaxOffice = dto.TaxOffice,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                City = dto.City,
                Address = dto.Address,
                IsActive = dto.IsActive
            };

            await _companyRepository.AddAsync(company);
            await _companyRepository.SaveChangesAsync();

            return new CompanyReadDto
            {
                Id = company.Id,
                CompanyName = company.CompanyName,
                TaxNumber = company.TaxNumber,
                PhoneNumber = company.PhoneNumber,
                Email = company.Email,
                City = company.City,
                Address = company.Address,
                IsActive = company.IsActive,
                 
            };
        }

        public async Task DeleteAsync(int id)
        {
            var company = await _companyRepository.GetByIdAsync(id);

            if (company == null)
            {
                throw new KeyNotFoundException("Müşteri bulunamadı.");
            }

            _companyRepository.Delete(company);
            await _companyRepository.SaveChangesAsync();
        }

        public async Task<List<CompanyReadDto>> GetAllAsync()
        {
            var companys = await _companyRepository.GetAllAsync();
            var result = new List<CompanyReadDto>();

            foreach (var company in companys)
            {
                result.Add(new CompanyReadDto
                {
                    Id = company.Id,
                    CompanyName = company.CompanyName,
                    TaxNumber = company.TaxNumber,
                    PhoneNumber = company.PhoneNumber,
                    Email = company.Email,
                    City = company.City,
                    Address = company.Address,
                    IsActive = company.IsActive,
                });
            }

            return result;
        }

        public async Task<CompanyReadDto?> GetByIdAsync(int id)
        {
            var company = await _companyRepository.GetByIdAsync(id);

            if (company == null)
            {
                return null;
            }

            return new CompanyReadDto
            {
                Id = company.Id,
                CompanyName = company.CompanyName,
                TaxNumber = company.TaxNumber,
                PhoneNumber = company.PhoneNumber,
                Email = company.Email,
                City = company.City,
                Address = company.Address,
                IsActive = company.IsActive,
            };
        }

        public async Task UpdateAsync(CompanyUpdateDto dto)
        {
            var company = await _companyRepository.GetByIdAsync(dto.Id);

            if (company == null)
            {
                throw new KeyNotFoundException("Müşteri bulunamadı.");
            }

            company.CompanyName = dto.CompanyName;
            company.TaxNumber = dto.TaxNumber;
            company.TaxOffice = dto.TaxNumber;
            company.Email = dto.Email;
            company.PhoneNumber = dto.PhoneNumber;
            company.City = dto.City;
            company.Address = dto.Address;
            company.IsActive = dto.IsActive;

            _companyRepository.Update(company);
            await _companyRepository.SaveChangesAsync();
        }
    }
}
