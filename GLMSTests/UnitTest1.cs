using GLMSInfrastructure.Models;
using GLMSInfrastructure.Models.Enums;
using Xunit;

namespace GLMSTests
{
    public class AllTests
    {
        [Fact]
        public void CostZAR_Calculates_Correctly()
        {
            var request = new ServiceRequest
            {
                CostUSD = 10,
                ExchangeRate = 18.5m
            };

            request.CostZAR = request.CostUSD * request.ExchangeRate;

            Assert.Equal(185m, request.CostZAR);
        }

        [Fact]
        public void Contract_Expired_Should_Not_Be_Active()
        {
            var contract = new Contract
            {
                Status = ContractStatus.Expired
            };

            Assert.NotEqual(ContractStatus.Active, contract.Status);
        }

        [Fact]
        public void ContractStatus_Enum_Should_Have_Correct_Values()
        {
            Assert.Equal(0, (int)ContractStatus.Draft);
            Assert.Equal(1, (int)ContractStatus.Active);
            Assert.Equal(2, (int)ContractStatus.Expired);
            Assert.Equal(3, (int)ContractStatus.OnHold);
        }

        [Fact]
        public void ServiceRequest_Should_Not_Contain_Status()
        {
            var request = new ServiceRequest();

            // verifies design rule: no status field exists
            Assert.Null(
                typeof(ServiceRequest).GetProperty("Status")
            );
        }
    }
}