using CRM.Business.Interfaces;
using CRM.DataAccess.Repository;
using CRM.DTO.Sale;
using CRM.Entities.Models;

namespace CRM.Business.Services
{
    public class SaleService : ISaleService
    {
        private readonly IRepository<Sale> _saleRepository;

        public SaleService(IRepository<Sale> saleRepository)
        {
            _saleRepository = saleRepository;
        }

        public async Task<SaleReadDto> CreateAsync(SaleCreateDto dto)
        {
            var sale = new Sale
            {
                QuoteId = dto.QuoteId,
                CustomerId = dto.CustomerId,
                SaleDate = dto.SaleDate,
                TotalAmount = dto.TotalAmount,
                Status = dto.Status,
                Notes = dto.Notes
            };

            await _saleRepository.AddAsync(sale);
            await _saleRepository.SaveChangesAsync();

            return new SaleReadDto
            {
                Id = sale.Id,
                QuoteId = sale.QuoteId,
                CustomerId = sale.CustomerId,
                SaleDate = sale.SaleDate,
                TotalAmount = sale.TotalAmount,
                Status = sale.Status,
                Notes = sale.Notes
            };
        }

        public async Task DeleteAsync(int id)
        {
            var sale = await _saleRepository.GetByIdAsync(id);

            if (sale == null)
            {
                throw new KeyNotFoundException("Satış bulunamadı.");
            }

            _saleRepository.Delete(sale);
            await _saleRepository.SaveChangesAsync();
        }

        public async Task<List<SaleReadDto>> GetAllAsync()
        {
            var sales = await _saleRepository.GetAllAsync();
            var result = new List<SaleReadDto>();

            foreach (var sale in sales)
            {
                result.Add(new SaleReadDto
                {
                    Id = sale.Id,
                    QuoteId = sale.QuoteId,
                    CustomerId = sale.CustomerId,
                    SaleDate = sale.SaleDate,
                    TotalAmount = sale.TotalAmount,
                    Status = sale.Status,
                    Notes = sale.Notes
                });
            }

            return result;
        }

        public async Task<SaleReadDto?> GetByIdAsync(int id)
        {
            var sale = await _saleRepository.GetByIdAsync(id);

            if (sale == null)
            {
                return null;
            }

            return new SaleReadDto
            {
                Id = sale.Id,
                QuoteId = sale.QuoteId,
                CustomerId = sale.CustomerId,
                SaleDate = sale.SaleDate,
                TotalAmount = sale.TotalAmount,
                Status = sale.Status,
                Notes = sale.Notes
            };
        }

        public async Task UpdateAsync(SaleUpdateDto dto)
        {
            var sale = await _saleRepository.GetByIdAsync(dto.Id);

            if (sale == null)
            {
                throw new KeyNotFoundException("Satış bulunamadı.");
            }

            sale.QuoteId = dto.QuoteId;
            sale.CustomerId = dto.CustomerId;
            sale.SaleDate = dto.SaleDate;
            sale.TotalAmount = dto.TotalAmount;
            sale.Status = dto.Status;
            sale.Notes = dto.Notes;

            _saleRepository.Update(sale);
            await _saleRepository.SaveChangesAsync();
        }
    }
}