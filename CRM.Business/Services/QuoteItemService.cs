using CRM.Business.Interfaces;
using CRM.DataAccess.Repository;
using CRM.DTO.QuoteItem;
using CRM.Entities.Models;

namespace CRM.Business.Services
{
    public class QuoteItemService : IQuoteItemService
    {
        private readonly IRepository<QuoteItem> _quoteItemRepository;

        public QuoteItemService(IRepository<QuoteItem> quoteItemRepository)
        {
            _quoteItemRepository = quoteItemRepository;
        }

        public async Task<QuoteItemReadDto> CreateAsync(QuoteItemCreateDto dto)
        {
            var quoteItem = new QuoteItem
            {
                QuoteId = dto.QuoteId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                DiscountRate = dto.DiscountRate,
                VatRate = dto.VatRate,
                LineTotal = dto.LineTotal
            };

            await _quoteItemRepository.AddAsync(quoteItem);
            await _quoteItemRepository.SaveChangesAsync();

            return new QuoteItemReadDto
            {
                Id = quoteItem.Id,
                QuoteId = quoteItem.QuoteId,
                ProductId = quoteItem.ProductId,
                Quantity = quoteItem.Quantity,
                UnitPrice = quoteItem.UnitPrice,
                DiscountRate = quoteItem.DiscountRate,
                VatRate = quoteItem.VatRate,
                LineTotal = quoteItem.LineTotal
            };
        }

        public async Task DeleteAsync(int id)
        {
            var quoteItem = await _quoteItemRepository.GetByIdAsync(id);

            if (quoteItem == null)
            {
                throw new KeyNotFoundException("Teklif kalemi bulunamadı.");
            }

            _quoteItemRepository.Delete(quoteItem);
            await _quoteItemRepository.SaveChangesAsync();
        }

        public async Task<List<QuoteItemReadDto>> GetAllAsync()
        {
            var quoteItems = await _quoteItemRepository.GetAllAsync();
            var result = new List<QuoteItemReadDto>();

            foreach (var quoteItem in quoteItems)
            {
                result.Add(new QuoteItemReadDto
                {
                    Id = quoteItem.Id,
                    QuoteId = quoteItem.QuoteId,
                    ProductId = quoteItem.ProductId,
                    Quantity = quoteItem.Quantity,
                    UnitPrice = quoteItem.UnitPrice,
                    DiscountRate = quoteItem.DiscountRate,
                    VatRate = quoteItem.VatRate,
                    LineTotal = quoteItem.LineTotal
                });
            }

            return result;
        }

        public async Task<QuoteItemReadDto?> GetByIdAsync(int id)
        {
            var quoteItem = await _quoteItemRepository.GetByIdAsync(id);

            if (quoteItem == null)
            {
                return null;
            }

            return new QuoteItemReadDto
            {
                Id = quoteItem.Id,
                QuoteId = quoteItem.QuoteId,
                ProductId = quoteItem.ProductId,
                Quantity = quoteItem.Quantity,
                UnitPrice = quoteItem.UnitPrice,
                DiscountRate = quoteItem.DiscountRate,
                VatRate = quoteItem.VatRate,
                LineTotal = quoteItem.LineTotal
            };
        }

        public async Task UpdateAsync(QuoteItemUpdateDto dto)
        {
            var quoteItem = await _quoteItemRepository.GetByIdAsync(dto.Id);

            if (quoteItem == null)
            {
                throw new KeyNotFoundException("Teklif kalemi bulunamadı.");
            }

            quoteItem.QuoteId = dto.QuoteId;
            quoteItem.ProductId = dto.ProductId;
            quoteItem.Quantity = dto.Quantity;
            quoteItem.UnitPrice = dto.UnitPrice;
            quoteItem.DiscountRate = dto.DiscountRate;
            quoteItem.VatRate = dto.VatRate;
            quoteItem.LineTotal = dto.LineTotal;

            _quoteItemRepository.Update(quoteItem);
            await _quoteItemRepository.SaveChangesAsync();
        }
    }
}