namespace CRM.DTO.Note
{
    public class NoteReadDto
    {
        public int Id { get; set; }
        public int? CustomerId { get; set; }
        public int? CompanyId { get; set; }
        public int? OpportunityId { get; set; }
        public string? NoteTitle { get; set; }
        public required string NoteContent { get; set; }
        public int CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}