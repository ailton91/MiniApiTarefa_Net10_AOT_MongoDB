using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Infra.DataMongoDB.ContextMongoDB
{
    public interface IDatabaseMongoDBContext
    {
        string DatabaseName { get; set; }
        string ConnectionString { get; set; }
    }
}
