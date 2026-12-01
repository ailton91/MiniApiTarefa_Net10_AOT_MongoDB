namespace TaskManager.Domain.Entities
{
    public sealed class Tarefa : BaseEntity
    {
        public string Titulo { get; private set; }
        public string? Descricao { get; private set; }
        public bool Concluida { get; private set; } = false;
        public string Nome { get; private set; }

        public Tarefa(string nome, string titulo, string descricao)
        {
            ValidarTitulo(titulo);
            ValidarNome(nome);
            Id = Guid.NewGuid();
            Nome = nome;
            Titulo = titulo;
            Descricao = descricao;
            DataCadastro = DateTimeOffset.Now;
            DataAtualizacao = null;
        }

        public void Atualizar(string nome, string titulo, string descricao, bool concluida)
        {
            ValidarTitulo(titulo);
            ValidarNome(nome);
            Nome = nome;
            Titulo = titulo;
            Descricao = descricao;
            Concluida = concluida;
            DataAtualizacao = DateTimeOffset.Now;
        }

        private static void ValidarTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("O título da tarefa não pode ser nulo ou vazio.", nameof(titulo));

            if (titulo.Length > 100)
                throw new ArgumentException("O título da tarefa não pode ter mais de 100 caracteres.", nameof(titulo));
        }

        static void ValidarNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome da tarefa não pode ser nulo ou vazio.", nameof(nome));

            if (nome.Length > 100)
                throw new ArgumentException("O nome da tarefa não pode ter mais de 100 caracteres.", nameof(nome));
        }

    }
}
