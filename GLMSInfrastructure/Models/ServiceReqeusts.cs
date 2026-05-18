namespace GLMSInfrastructure.Models;

using GLMSInfrastructure.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

public class ServiceRequest
{
    public int Id { get; set; }

    public int ContractId { get; set; }

    [ForeignKey("ContractId")]
    public Contract? Contract { get; set; }

    public string Description { get; set; }

    public decimal CostUSD { get; set; }

    public decimal ExchangeRate { get; set; }

    public decimal CostZAR { get; set; }

    public ServiceRequestStatus Status { get; set; }
}
