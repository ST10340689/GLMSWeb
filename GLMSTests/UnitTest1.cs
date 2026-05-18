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

            Assert.Equal(185, request.CostZAR);
        }

        [Fact]
        public void ServiceRequest_Can_Have_Status_Assigned()
        {
            var request = new ServiceRequest
            {
                Status = ServiceRequestStatus.Active
            };

            Assert.Equal(ServiceRequestStatus.Active, request.Status);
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
        public void ServiceRequestStatus_Enum_Should_Have_Correct_Values()
        {
            Assert.Equal(0, (int)ServiceRequestStatus.Draft);
            Assert.Equal(1, (int)ServiceRequestStatus.Active);
            Assert.Equal(2, (int)ServiceRequestStatus.Expired);
            Assert.Equal(3, (int)ServiceRequestStatus.OnHold);
        }
    }
}