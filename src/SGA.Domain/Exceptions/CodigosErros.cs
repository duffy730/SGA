namespace SGA.Domain.Exceptions;

public static class CodigosErro
{
    // Projeto
    public const string ProjetoNomeObrigatorio = "PROJETO_NOME_OBRIGATORIO";
    public const string ProjetoNomeMuitoLongo = "PROJETO_NOME_MUITO_LONGO";
    public const string ProjetoNomeDuplicado = "PROJETO_NOME_DUPLICADO";
    public const string ProjetoDescricaoMuitoLonga = "PROJETO_DESCRICAO_MUITO_LONGA";
    public const string ProjetoUrlInvalida = "PROJETO_URL_INVALIDA";
    public const string ProjetoStackMuitoLonga = "PROJETO_STACK_MUITO_LONGA";
    public const string ProjetoStatusInvalido = "PROJETO_STATUS_INVALIDO";
    public const string ProjetoNaoEncontrado = "PROJETO_NAO_ENCONTRADO";
    public const string ProjetoExcluidoNaoEncontrado = "PROJETO_EXCLUIDO_NAO_ENCONTRADO";
    public const string ProjetoJaExcluido = "PROJETO_JA_EXCLUIDO";
    public const string ProjetoNaoEstaExcluido = "PROJETO_NAO_ESTA_EXCLUIDO";
    public const string ProjetoConcluidoComTarefasAbertas = "PROJETO_CONCLUIDO_COM_TAREFAS_ABERTAS";
    public const string ProjetoConcluidoNaoAceitaTarefas = "PROJETO_CONCLUIDO_NAO_ACEITA_TAREFAS";
    public const string ProjetoNotionUrlInvalida = "PROJETO_NOTION_URL_INVALIDA";
    public const string ProjetoNotionUrlMuitoLonga = "PROJETO_NOTION_URL_MUITO_LONGA";

    // Tarefa
    public const string TarefaTituloObrigatorio = "TAREFA_TITULO_OBRIGATORIO";
    public const string TarefaTituloMuitoLongo = "TAREFA_TITULO_MUITO_LONGO";
    public const string TarefaDescricaoMuitoLonga = "TAREFA_DESCRICAO_MUITO_LONGA";
    public const string TarefaPrioridadeInvalida = "TAREFA_PRIORIDADE_INVALIDA";
    public const string TarefaStatusInvalido = "TAREFA_STATUS_INVALIDO";
    public const string TarefaProjetoObrigatorio = "TAREFA_PROJETO_OBRIGATORIO";
    public const string TarefaNaoEncontrada = "TAREFA_NAO_ENCONTRADA";
    public const string TarefaJaExcluida = "TAREFA_JA_EXCLUIDA";
    public const string TarefaMovimentoInvalido = "TAREFA_MOVIMENTO_INVALIDO";
    public const string TarefaExcluidaNaoEncontrada = "TAREFA_EXCLUIDA_NAO_ENCONTRADA";
    public const string TarefaProjetoExcluido = "TAREFA_PROJETO_EXCLUIDO";

    // Etiqueta (fase 2)
    public const string EtiquetaNomeObrigatorio = "ETIQUETA_NOME_OBRIGATORIO";
    public const string EtiquetaNomeDuplicado = "ETIQUETA_NOME_DUPLICADO";
    public const string EtiquetaCorInvalida = "ETIQUETA_COR_INVALIDA";
    public const string EtiquetaNaoEncontrada = "ETIQUETA_NAO_ENCONTRADA";
    public const string EtiquetaJaVinculada = "ETIQUETA_JA_VINCULADA";

    // Nota técnica (fase 2)
    public const string NotaConteudoObrigatorio = "NOTA_CONTEUDO_OBRIGATORIO";
    public const string NotaTipoInvalido = "NOTA_TIPO_INVALIDO";
    public const string NotaNaoEncontrada = "NOTA_NAO_ENCONTRADA";
    public const string NotaTarefaObrigatoria = "NOTA_TAREFA_OBRIGATORIA";

    // Gerais e banco
    public const string DadosInvalidos = "DADOS_INVALIDOS";
    public const string RequisicaoInvalida = "REQUISICAO_INVALIDA";
    public const string IdInvalido = "ID_INVALIDO";
    public const string BancoErroAoSalvar = "BANCO_ERRO_AO_SALVAR";
    public const string BancoConflitoConcorrencia = "BANCO_CONFLITO_CONCORRENCIA";
    public const string BancoIndisponivel = "BANCO_INDISPONIVEL";
    public const string ErroInesperado = "ERRO_INESPERADO";
}