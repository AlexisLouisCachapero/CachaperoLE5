using BlogDataLibrary.Database;

namespace BlogDataLibrary.Data
{
    public class SQLData
    {
        private readonly ISqlDataAccess _db;
        private const string connectionStringName = "SqlDb";

        public SQLData(ISqlDataAccess db)
        {
            _db = db;
        }
    }
}

