using Application.Mappings;
using AutoMapper;
using Microsoft.Extensions.Logging;

namespace SharedTest.Fixtures
{
    public class MapperFixture
    {
        public IMapper Mapper { get; }

        public MapperFixture()
        {
            
            var loggerFactory = LoggerFactory.Create(builder => { });

            var config = new MapperConfiguration(
                cfg => cfg.AddProfile<CustomerProfile>(),
                loggerFactory
            );

            config.AssertConfigurationIsValid();
            Mapper = config.CreateMapper();
        }
    }
}
