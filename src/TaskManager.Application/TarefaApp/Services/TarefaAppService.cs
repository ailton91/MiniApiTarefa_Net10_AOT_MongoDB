using AutoMapper;
using TaskManager.Application.Results;
using TaskManager.Application.TarefaApp.Commands;
using TaskManager.Application.TarefaApp.Mappers;
using TaskManager.Application.TarefaApp.Response;
using TaskManager.Domain.Entities;
using TaskManager.Domain.IRepositoriesMongoDB;

namespace TaskManager.Application.TarefaApp.Services
{
    public class TarefaAppService : ITarefaAppService
    {
        private readonly ITarefasMongoDBRepository _tarefaMongoDBRepository;
        private readonly TarefaMapper _mapper;  

        public TarefaAppService(ITarefasMongoDBRepository tarefaMongoDBRepository, TarefaMapper mapper)
        {
            _tarefaMongoDBRepository = tarefaMongoDBRepository;
            _mapper = mapper;
        }

        public async Task<ResultsAPI<TarefaResponse>> ObterPorIdAsync(Guid id, CancellationToken cancellationToken)
        {

            Tarefa tarefa = await _tarefaMongoDBRepository.ObterPorIdAsync(id, cancellationToken);

            if (tarefa == null)
                return ResultsAPI<TarefaResponse>.NotFound();

            TarefaResponse response = _mapper.ToResponse(tarefa);

            return ResultsAPI<TarefaResponse>.Success(response);

        }

        public async Task<ResultsAPI<IEnumerable<TarefaResponse>>> ObterTodosAsync(CancellationToken cancellationToken)
        {
            IEnumerable<Tarefa> listaTarefas = await _tarefaMongoDBRepository.ObterTodosAsync(cancellationToken);

            IEnumerable<TarefaResponse> listaTarefasResponse = _mapper.ToResponse(listaTarefas);

            return ResultsAPI<IEnumerable<TarefaResponse>>.Success(listaTarefasResponse);
        }

        public async Task<ResultsAPI<TarefaResponse>> CriarTarefaAsync(CriarTarefaCommand criarTarefaCommand, CancellationToken cancellationToken)
        {
            Tarefa tarefa = _mapper.CriarToEntity(criarTarefaCommand);
            Tarefa tarefaAdicionada = await _tarefaMongoDBRepository.CriarTarefaAsync(tarefa, cancellationToken);
            TarefaResponse response = _mapper.ToResponse(tarefaAdicionada);
            return ResultsAPI<TarefaResponse>.Success(response);
        }

        public async Task<ResultsAPI<TarefaResponse>> AtualizarAsync(Guid id, AtuaizarTarefasCommand atualizarTarefaCommand, CancellationToken cancellationToken)
        {
            Tarefa tarefa = _mapper.AtualizarToEntity(atualizarTarefaCommand);
            Tarefa tarefaAtualizada = await _tarefaMongoDBRepository.AtualizarAsync(id, tarefa, cancellationToken);
            TarefaResponse response = _mapper.ToResponse(tarefaAtualizada);
            return ResultsAPI<TarefaResponse>.Success(response);
        }

        public async Task<ResultsAPI> DeletarTarefaAsync(Guid id, CancellationToken cancellationToken)
        {
            await _tarefaMongoDBRepository.RemoverAsync(id, cancellationToken);
            return ResultsAPI.Success();
        }

        public async Task<ResultsAPI> DeletarTodasTarefasAsync(CancellationToken cancellationToken)
        {
            IEnumerable<Tarefa> listaTarefas = await _tarefaMongoDBRepository.ObterTodosAsync(cancellationToken);
            
            foreach (var tarefa in listaTarefas)
            {
                await _tarefaMongoDBRepository.RemoverAsync(tarefa.Id, cancellationToken);
            }
            return ResultsAPI.Success();
        }
    }
}
