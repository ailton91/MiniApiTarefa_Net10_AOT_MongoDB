using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Infra.DataMongoDB.ContextMongoDB
{
    public sealed class DatabaseMongoDBContext : IDatabaseMongoDBContext
    {
        public string DatabaseName { get; set; } = string.Empty;
        public string ConnectionString { get; set; } = string.Empty;
    }
}
