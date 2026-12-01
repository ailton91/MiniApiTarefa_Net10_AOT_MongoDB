using MongoDB.Driver;
using TaskManager.Domain.Entities;
using TaskManager.Domain.IRepositoriesMongoDB;

namespace TaskManager.Infra.DataMongoDB.RepositoriesMongoDB
{
    public class TarefaMongoDBRepository : ITarefasMongoDBRepository
    {
        private readonly IMongoCollection<Tarefa> _tarefaCollection;

        public TarefaMongoDBRepository(IMongoDatabase mongoDatabase)
        {
            _tarefaCollection = mongoDatabase.GetCollection<Tarefa>("Tarefas");
        }

        public async Task<Tarefa> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                Tarefa tarefa = await _tarefaCollection.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
                return tarefa;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<IEnumerable<Tarefa>> ObterTodosAsync(CancellationToken cancellationToken)
        {
            try
            {
                IEnumerable<Tarefa> listaTarefas = await _tarefaCollection.FindSync(x => true).ToListAsync(cancellationToken);
                return listaTarefas;
            }
            catch (Exception)
            {
                throw;
            }
            
        }

        public async Task<Tarefa> CriarTarefaAsync(Tarefa tarefa, CancellationToken cancellationToken)
        {
            try
            {
                await _tarefaCollection.InsertOneAsync(tarefa, null, cancellationToken);
                return tarefa;
            }
            catch (Exception)
            {
                throw;
            }
            
        }

        public async Task<Tarefa> AtualizarAsync(Guid id, Tarefa tarefa, CancellationToken cancellationToken)
        {
            try
            {
                await _tarefaCollection.ReplaceOneAsync(x => x.Id == id, tarefa);
                return tarefa;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task RemoverAsync(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                await _tarefaCollection.DeleteOneAsync(x => x.Id == id, cancellationToken);
            }
            catch (Exception)
            {
                throw;
            }
        }
        
    }
}
