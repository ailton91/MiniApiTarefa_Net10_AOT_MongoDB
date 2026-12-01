using System;
using System.Collections.Generic;
using System.Text;

namespace TaskManager.Domain.Entities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; }
        public DateTimeOffset DataCadastro { get; set; }
        public DateTimeOffset? DataAtualizacao { get; set; }
    }
}
