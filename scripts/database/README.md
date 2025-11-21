# Scripts de Banco de Dados - MCP Intellicare

## ?? Estrutura

```
scripts/
??? database/
    ??? README.md (este arquivo)
    ??? 001_create_schema_mcp_intellicare.sql  ? Schema inicial POC 1
    ??? (próximos scripts serão numerados sequencialmente)
```

## ?? Ordem de Execução

Execute os scripts na ordem numérica:

1. **001_create_schema_mcp_intellicare.sql** - Schema e tabelas iniciais (POC 1)
   - Cria schema `mcp_intellicare`
   - Cria tabelas: jornadas_ec, contextos_ativos, conversacoes, mensagens, entregas, eventos_auditoria
   - Configura índices, constraints e triggers

## ?? Como Executar

### Opção 1: Via psql
```bash
psql -h 161.97.141.186 -p 5432 -U postgres -d GCCuidadoDEV -f scripts/database/001_create_schema_mcp_intellicare.sql
```

### Opção 2: Via PgAdmin
1. Abrir PgAdmin
2. Conectar ao banco GCCuidadoDEV
3. Abrir Query Tool
4. Carregar o arquivo SQL
5. Executar

### Opção 3: Via .NET Migrations (futuro)
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## ?? Schema Criado

### mcp_intellicare.jornadas_ec
Jornadas de Coordenação da Transição do Cuidado pós-alta hospitalar.

**Campos principais:**
- `id` (UUID) - Chave primária
- `paciente_id` (VARCHAR) - ID do paciente
- `paciente_nome` (VARCHAR) - Nome completo
- `telefone_whatsapp` (VARCHAR) - Contato WhatsApp
- `data_alta` (TIMESTAMP) - Data/hora da alta hospitalar
- `status` (VARCHAR) - ATIVA, CONCLUIDA, CANCELADA

### mcp_intellicare.contextos_ativos
Contextos operacionais que modulam os protocolos.

**Códigos de contexto:**
- `C21` - Boas-vindas inicial
- `C22` - Notificação para APS
- `C12` - Handoff para agente humano
- `C99` - Jornada encerrada
- `C23, C24, C5, C20` - Futuros

### mcp_intellicare.conversacoes
Conversas multicanal (WhatsApp, Email, SMS, Rocket.Chat).

### mcp_intellicare.mensagens
Todas as mensagens enviadas/recebidas (journaling completo).

### mcp_intellicare.entregas
Rastreamento de status de entrega (sent, delivered, read, failed).

### mcp_intellicare.eventos_auditoria
Log completo de auditoria para LGPD (quem, o quê, quando).

## ?? Configurações

### Connection String (appsettings.json)
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=161.97.141.186;Port=5432;Database=GCCuidadoDEV;Username=postgres;Password=Crazy#57LB"
}
```

### Verificar Schema Criado
```sql
-- Listar tabelas do schema
SELECT table_name 
FROM information_schema.tables 
WHERE table_schema = 'mcp_intellicare'
ORDER BY table_name;

-- Verificar índices
SELECT indexname, tablename 
FROM pg_indexes 
WHERE schemaname = 'mcp_intellicare';
```

## ?? Segurança

?? **Importante:**
- Todos os scripts usam `IF NOT EXISTS` - são idempotentes
- Podem ser executados múltiplas vezes sem erros
- Permissões de usuário comentadas - ajustar conforme ambiente

## ?? Versionamento

Novos scripts devem seguir a convenção:
- `00X_descricao_da_alteracao.sql`
- Sempre incrementar o número
- Documentar mudanças neste README

## ?? Referências

- Documentação completa: `C:\Projetos\MVP-GERALDA\Documentos\Versao0\`
- Especificação Técnica: `POC_Especificacao_Tecnica.md`
- Especificação Funcional: `POC_Especificacao_Funcional.md`
