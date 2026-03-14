using FinEaseIndia.Models;
using MongoDB.Driver;

namespace FinEaseIndia.MongoDbContext
{
    public class MongoContext
    {
        private readonly IMongoDatabase _database;
        public MongoContext(IConfiguration configuration)
        {
            var connectionString = configuration["MongoDB:ConnectionString"];
            var databaseName = configuration["MongoDB:DatabaseName"];

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }
        public IMongoCollection<ApplyForLoan> applyloan => _database.GetCollection<ApplyForLoan>("ApplyForLoan");

        public IMongoCollection<LoanSolution> loanSolutions => _database.GetCollection<LoanSolution>("LoanSolution");

        public IMongoCollection<FinancialInsight> financialInsights => _database.GetCollection<FinancialInsight>("FinancialInsight");

        public IMongoCollection<ContactUs> contactUs => _database.GetCollection<ContactUs>("ContactUs");

        public IMongoCollection<FinancialPartner> financialPartners => _database.GetCollection<FinancialPartner>("FinancialPartner");

        public IMongoCollection<User> Users => _database.GetCollection<User>("User");

        public IMongoCollection<ContactStatusMaster> contactstatus =>  _database.GetCollection<ContactStatusMaster>("ContactStatusMaster");

    }
}
