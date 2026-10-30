using DataAccessLayer.Initialization;
using Services.Interfaces;

namespace Services.Implementations
{
    public class ApplicationInitializer : IApplicationInitializer
    {
        private readonly DataInitializer _dataInitializer;

        public ApplicationInitializer(DataInitializer dataInitializer)
        {
            _dataInitializer = dataInitializer;
        }

        public void Initialize()
        {
            _dataInitializer.SeedData();
        }
    }
}
