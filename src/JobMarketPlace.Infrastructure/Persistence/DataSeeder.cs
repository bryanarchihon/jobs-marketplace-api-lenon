using JobMarketPlace.Application.Interfaces;
using JobMarketPlace.Domain.Entities;

namespace JobMarketPlace.Infrastructure.Persistence
{
    public class DataSeeder
    {
        private readonly ICustomerRepository _customerRepo;
        private readonly IContractorRepository _contractorRepo;

        public DataSeeder(ICustomerRepository customerRepo, IContractorRepository contractorRepo)
        {
            _customerRepo = customerRepo;
            _contractorRepo = contractorRepo;
        }

        public async Task SeedAsync()
        {
            // Only seed if no data exists
            var existing = await _customerRepo.SearchAsync("a", 1, 1);
            if (existing.Count > 0) return;

            var firstNames = new[]
            {
            "James", "Mary", "John", "Patricia", "Robert", "Jennifer", "Michael", "Linda",
            "William", "Elizabeth", "David", "Barbara", "Richard", "Susan", "Joseph", "Jessica",
            "Thomas", "Sarah", "Charles", "Karen", "Christopher", "Lisa", "Daniel", "Nancy",
            "Matthew", "Betty", "Anthony", "Margaret", "Mark", "Sandra", "Donald", "Ashley",
            "Steven", "Dorothy", "Paul", "Kimberly", "Andrew", "Emily", "Joshua", "Donna"
        };

            var lastNames = new[]
            {
            "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis",
            "Rodriguez", "Martinez", "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson",
            "Thomas", "Taylor", "Moore", "Jackson", "Martin", "Lee", "Perez", "Thompson",
            "White", "Harris", "Sanchez", "Clark", "Ramirez", "Lewis", "Robinson",
            "Walker", "Young", "Allen", "King", "Wright", "Scott", "Torres", "Nguyen",
            "Hill", "Flores", "Green", "Adams", "Nelson", "Baker", "Hall", "Rivera",
            "Campbell", "Mitchell", "Carter", "Roberts"
        };

            // Seed 1000 customers
            var random = new Random(42); // Fixed seed for reproducibility
            for (int i = 0; i < 1000; i++)
            {
                await _customerRepo.AddAsync(new Customer
                {
                    Id = Guid.NewGuid(),
                    FirstName = firstNames[random.Next(firstNames.Length)],
                    LastName = lastNames[random.Next(lastNames.Length)]
                });
            }

            var businessPrefixes = new[]
            {
            "Apex", "Summit", "Prime", "Elite", "Alpha", "Global", "Pacific", "Atlas",
            "Vertex", "Nova", "Stellar", "Phoenix", "Titan", "Quantum", "Nexus",
            "Pinnacle", "Horizon", "Vanguard", "Sterling", "Catalyst"
        };

            var businessSuffixes = new[]
            {
            "Solutions", "Services", "Consulting", "Technologies", "Enterprises",
            "Industries", "Systems", "Group", "Partners", "Associates"
        };

            // Seed 200 contractors
            for (int i = 0; i < 200; i++)
            {
                await _contractorRepo.AddAsync(new Contractor
                {
                    Id = Guid.NewGuid(),
                    Name = $"{businessPrefixes[random.Next(businessPrefixes.Length)]} {businessSuffixes[random.Next(businessSuffixes.Length)]}",
                    Rating = Math.Round((decimal)(random.NextDouble() * 4 + 1), 2) // 1.00 to 5.00
                });
            }
        }
    }
}
