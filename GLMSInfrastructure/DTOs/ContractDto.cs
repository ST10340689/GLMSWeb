using GLMSInfrastructure.Models.Enums;

namespace GLMSInfrastructure.DTOs
{
    public class ContractDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ServiceLevel { get; set; }
        public ContractStatus Status { get; set; }
        public string? SignedAgreementPath { get; set; }
    }
}