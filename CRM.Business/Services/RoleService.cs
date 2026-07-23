using CRM.Business.Interfaces;
using CRM.DataAccess.Repository;
using CRM.DTO.Role;
using CRM.Entities.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace CRM.Business.Services
{
    public class RoleService: IRoleService
    {
        private readonly IRepository<Role> _RoleRepository;

        public RoleService(IRepository<Role> RoleRepository)
        {
            _RoleRepository = RoleRepository;
        }

        public async Task<RoleReadDto> CreateAsync(RoleCreateDto dto)
        {
            var role = new Role
            {
                RoleName = dto.RoleName,
                RoleDesciption = dto.RoleDesciption,
                
            };

            await _RoleRepository.AddAsync(role);
            await _RoleRepository.SaveChangesAsync();

            return new RoleReadDto
            {
                Id = role.Id,
                RoleName = role.RoleName,
                RoleDesciption = role.RoleDesciption,
              
            };
        }

        public async Task DeleteAsync(int id)
        {
            var role = await _RoleRepository.GetByIdAsync(id);

            if (role == null)
            {
                throw new KeyNotFoundException("Müşteri bulunamadı.");
            }

            _RoleRepository.Delete(role);
            await _RoleRepository.SaveChangesAsync();
        }

        public async Task<List<RoleReadDto>> GetAllAsync()
        {
            var roles = await _RoleRepository.GetAllAsync();
            var result = new List<RoleReadDto>();

            foreach (var role in roles)
            {
                result.Add(new RoleReadDto
                {
                    Id = role.Id,
                    RoleName = role.RoleName,
                    RoleDesciption = role.RoleDesciption,
                    
                });
            }

            return result;
        }

        public async Task<RoleReadDto?> GetByIdAsync(int id)
        {
            var role = await _RoleRepository.GetByIdAsync(id);

            if (role == null)
            {
                return null;
            }

            return new RoleReadDto
            {
                Id = role.Id,
                RoleName = role.RoleName,
                RoleDesciption = role.RoleDesciption,
                
            };
        }

        public async Task UpdateAsync(RoleUpdateDto dto)
        {
            var role = await _RoleRepository.GetByIdAsync(dto.Id);

            if (role == null)
            {
                throw new KeyNotFoundException("Müşteri bulunamadı.");
            }

            role.RoleName = dto.RoleName;
            role.RoleDesciption = dto.RoleDesciption;
            

            _RoleRepository.Update(role);
            await _RoleRepository.SaveChangesAsync();
        }
    }
}
