using CRM.Business.Interfaces;
using CRM.DataAccess.Repository;
using CRM.DTO.Quote;
using CRM.Entities.Models;

namespace CRM.Business.Services
{
    public class QuoteService : IQuoteService
    {
        private readonly IRepository<Quote> _quoteRepository;

        public QuoteService(IRepository<Quote> quoteRepository)
        {
            _quoteRepository = quoteRepository;
        }

        public async Task<QuoteReadDto> CreateAsync(QuoteCreateDto dto)
        {
            var quote = new Quote
            {
                CustomerId = dto.CustomerId,
                OpportunityId = dto.OpportunityId,
                QuoteNumber = dto.QuoteNumber,
                QuoteDate = dto.QuoteDate,
                ValidUntilDate = dto.ValidUntilDate,
                TotalAmount = dto.TotalAmount,
                Status = dto.Status
            };

            await _quoteRepository.AddAsync(quote);
            await _quoteRepository.SaveChangesAsync();

            return new QuoteReadDto
            {
                Id = quote.Id,
                CustomerId = quote.CustomerId,
                OpportunityId = quote.OpportunityId,
                QuoteNumber = quote.QuoteNumber,
                QuoteDate = quote.QuoteDate,
                ValidUntilDate = quote.ValidUntilDate,
                TotalAmount = quote.TotalAmount,
                Status = quote.Status
            };
        }

        public async Task DeleteAsync(int id)
        {
            var quote = await _quoteRepository.GetByIdAsync(id);

            if (quote == null)
            {
                throw new KeyNotFoundException("Teklif bulunamadı.");
            }

            _quoteRepository.Delete(quote);
            await _quoteRepository.SaveChangesAsync();
        }

        public async Task<List<QuoteReadDto>> GetAllAsync()
        {
            var quotes = await _quoteRepository.GetAllAsync();
            var result = new List<QuoteReadDto>();

            foreach (var quote in quotes)
            {
                result.Add(new QuoteReadDto
                {
                    Id = quote.Id,
                    CustomerId = quote.CustomerId,
                    OpportunityId = quote.OpportunityId,
                    QuoteNumber = quote.QuoteNumber,
                    QuoteDate = quote.QuoteDate,
                    ValidUntilDate = quote.ValidUntilDate,
                    TotalAmount = quote.TotalAmount,
                    Status = quote.Status
                });
            }

            return result;
        }

        public async Task<QuoteReadDto?> GetByIdAsync(int id)
        {
            var quote = await _quoteRepository.GetByIdAsync(id);

            if (quote == null)
            {
                return null;
            }

            return new QuoteReadDto
            {
                Id = quote.Id,
                CustomerId = quote.CustomerId,
                OpportunityId = quote.OpportunityId,
                QuoteNumber = quote.QuoteNumber,
                QuoteDate = quote.QuoteDate,
                ValidUntilDate = quote.ValidUntilDate,
                TotalAmount = quote.TotalAmount,
                Status = quote.Status
            };
        }

        public async Task UpdateAsync(QuoteUpdateDto dto)
        {
            var quote = await _quoteRepository.GetByIdAsync(dto.Id);

            if (quote == null)
            {
                throw new KeyNotFoundException("Teklif bulunamadı.");
            }

            quote.CustomerId = dto.CustomerId;
            quote.OpportunityId = dto.OpportunityId;
            quote.QuoteNumber = dto.QuoteNumber;
            quote.QuoteDate = dto.QuoteDate;
            quote.ValidUntilDate = dto.ValidUntilDate;
            quote.TotalAmount = dto.TotalAmount;
            quote.Status = dto.Status;

            _quoteRepository.Update(quote);
            await _quoteRepository.SaveChangesAsync();
        }
    }
}