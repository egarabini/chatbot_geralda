-- ============================================================
-- SCHEMA: mcp_intellicare
-- Descrição: Schema para o sistema MCP Intellicare - Chatbot Geralda
-- Data: 2025-01-20
-- Versão: POC 1
-- ============================================================

-- Criar schema se não existir
CREATE SCHEMA IF NOT EXISTS mcp_intellicare;

-- Configurar search_path
SET search_path TO mcp_intellicare, public;

-- ============================================================
-- Tabela: jornadas_ec
-- Descrição: Jornadas de Engenharia do Cuidado (CTC-AH)
-- ============================================================
CREATE TABLE IF NOT EXISTS mcp_intellicare.jornadas_ec (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    paciente_id VARCHAR(50) NOT NULL,
    paciente_nome VARCHAR(200) NOT NULL,
    telefone_whatsapp VARCHAR(20) NOT NULL,
    data_alta TIMESTAMP NOT NULL,
    unidade_origem VARCHAR(100),
    status VARCHAR(20) NOT NULL DEFAULT 'ATIVA', -- ATIVA, CONCLUIDA, CANCELADA
    metadados JSONB,
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMP NOT NULL DEFAULT NOW(),
    CONSTRAINT uk_jornadas_paciente_data UNIQUE (paciente_id, data_alta)
);

-- Índices
CREATE INDEX IF NOT EXISTS idx_jornadas_paciente_id ON mcp_intellicare.jornadas_ec(paciente_id);
CREATE INDEX IF NOT EXISTS idx_jornadas_status ON mcp_intellicare.jornadas_ec(status);
CREATE INDEX IF NOT EXISTS idx_jornadas_data_alta ON mcp_intellicare.jornadas_ec(data_alta);

-- Comentários
COMMENT ON TABLE mcp_intellicare.jornadas_ec IS 'Jornadas de Coordenação da Transição do Cuidado pós-alta hospitalar';
COMMENT ON COLUMN mcp_intellicare.jornadas_ec.paciente_id IS 'Identificador único do paciente no sistema';
COMMENT ON COLUMN mcp_intellicare.jornadas_ec.status IS 'Status da jornada: ATIVA, CONCLUIDA, CANCELADA';

-- ============================================================
-- Tabela: contextos_ativos
-- Descrição: Contextos operacionais da jornada (C21, C22, C12, etc)
-- ============================================================
CREATE TABLE IF NOT EXISTS mcp_intellicare.contextos_ativos (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    jornada_id UUID NOT NULL,
    contexto_codigo VARCHAR(10) NOT NULL, -- C21, C22, C12, C99
    status VARCHAR(20) NOT NULL DEFAULT 'ATIVO', -- ATIVO, CONCLUIDO, CANCELADO
    dados JSONB,
    iniciado_em TIMESTAMP NOT NULL DEFAULT NOW(),
    concluido_em TIMESTAMP,
    created_at TIMESTAMP NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMP NOT NULL DEFAULT NOW(),
    CONSTRAINT fk_contextos_jornada 
        FOREIGN KEY (jornada_id) 
        REFERENCES mcp_intellicare.jornadas_ec(id) 
        ON DELETE CASCADE,
    CONSTRAINT chk_contexto_codigo 
        CHECK (contexto_codigo IN ('C21', 'C22', 'C12', 'C99', 'C23', 'C24', 'C5', 'C20'))
);

-- Índices
CREATE INDEX IF NOT EXISTS idx_contextos_jornada_id ON mcp_intellicare.contextos_ativos(jornada_id);
CREATE INDEX IF NOT EXISTS idx_contextos_status ON mcp_intellicare.contextos_ativos(status);
CREATE INDEX IF NOT EXISTS idx_contextos_codigo ON mcp_intellicare.contextos_ativos(contexto_codigo);
CREATE INDEX IF NOT EXISTS idx_contextos_jornada_ativo ON mcp_intellicare.contextos_ativos(jornada_id, status) WHERE status = 'ATIVO';

-- Comentários
COMMENT ON TABLE mcp_intellicare.contextos_ativos IS 'Contextos operacionais que modulam protocolos da jornada';
COMMENT ON COLUMN mcp_intellicare.contextos_ativos.contexto_codigo IS 'Código do contexto: C21=Boas-vindas, C22=Notificação APS, C12=Handoff, C99=Encerrado';

-- ============================================================
-- Tabela: conversacoes
-- Descrição: Conversas multicanal com pacientes/família
-- ============================================================
CREATE TABLE IF NOT EXISTS mcp_intellicare.conversacoes (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    jornada_id UUID NOT NULL,
    canal VARCHAR(20) NOT NULL, -- whatsapp, email, sms, rocket_chat
    canal_identificador VARCHAR(100), -- número whatsapp, email, etc
    rocket_chat_room_id VARCHAR(50),
    status VARCHAR(20) NOT NULL DEFAULT 'ATIVA', -- ATIVA, ENCERRADA
    criada_em TIMESTAMP NOT NULL DEFAULT NOW(),
    encerrada_em TIMESTAMP,
    CONSTRAINT fk_conversacoes_jornada 
        FOREIGN KEY (jornada_id) 
        REFERENCES mcp_intellicare.jornadas_ec(id) 
        ON DELETE CASCADE,
    CONSTRAINT chk_canal 
        CHECK (canal IN ('whatsapp', 'email', 'sms', 'rocket_chat'))
);

-- Índices
CREATE INDEX IF NOT EXISTS idx_conversacoes_jornada_id ON mcp_intellicare.conversacoes(jornada_id);
CREATE INDEX IF NOT EXISTS idx_conversacoes_canal ON mcp_intellicare.conversacoes(canal);
CREATE INDEX IF NOT EXISTS idx_conversacoes_status ON mcp_intellicare.conversacoes(status);
CREATE INDEX IF NOT EXISTS idx_conversacoes_rocket_room ON mcp_intellicare.conversacoes(rocket_chat_room_id) WHERE rocket_chat_room_id IS NOT NULL;

-- Comentários
COMMENT ON TABLE mcp_intellicare.conversacoes IS 'Conversas multicanal associadas às jornadas';

-- ============================================================
-- Tabela: mensagens
-- Descrição: Mensagens enviadas/recebidas nas conversações
-- ============================================================
CREATE TABLE IF NOT EXISTS mcp_intellicare.mensagens (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    conversacao_id UUID NOT NULL,
    contexto_id UUID,
    direcao VARCHAR(10) NOT NULL, -- inbound, outbound
    conteudo TEXT NOT NULL,
    tipo_conteudo VARCHAR(20) DEFAULT 'text', -- text, image, audio, document
    metadados JSONB,
    enviada_em TIMESTAMP NOT NULL DEFAULT NOW(),
    entregue_em TIMESTAMP,
    lida_em TIMESTAMP,
    CONSTRAINT fk_mensagens_conversacao 
        FOREIGN KEY (conversacao_id) 
        REFERENCES mcp_intellicare.conversacoes(id) 
        ON DELETE CASCADE,
    CONSTRAINT fk_mensagens_contexto 
        FOREIGN KEY (contexto_id) 
        REFERENCES mcp_intellicare.contextos_ativos(id) 
        ON DELETE SET NULL,
    CONSTRAINT chk_direcao 
        CHECK (direcao IN ('inbound', 'outbound')),
    CONSTRAINT chk_tipo_conteudo 
        CHECK (tipo_conteudo IN ('text', 'image', 'audio', 'document', 'location'))
);

-- Índices
CREATE INDEX IF NOT EXISTS idx_mensagens_conversacao_id ON mcp_intellicare.mensagens(conversacao_id);
CREATE INDEX IF NOT EXISTS idx_mensagens_contexto_id ON mcp_intellicare.mensagens(contexto_id);
CREATE INDEX IF NOT EXISTS idx_mensagens_direcao ON mcp_intellicare.mensagens(direcao);
CREATE INDEX IF NOT EXISTS idx_mensagens_enviada_em ON mcp_intellicare.mensagens(enviada_em DESC);

-- Comentários
COMMENT ON TABLE mcp_intellicare.mensagens IS 'Mensagens trocadas nas conversações (journaling completo)';

-- ============================================================
-- Tabela: entregas (deliveries)
-- Descrição: Rastreamento de entregas de mensagens
-- ============================================================
CREATE TABLE IF NOT EXISTS mcp_intellicare.entregas (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    mensagem_id UUID NOT NULL,
    canal_message_id VARCHAR(100), -- ID externo do WhatsApp/Email
    status VARCHAR(20) NOT NULL, -- sent, delivered, read, failed
    tentativa INT NOT NULL DEFAULT 1,
    erro_descricao TEXT,
    timestamp TIMESTAMP NOT NULL DEFAULT NOW(),
    CONSTRAINT fk_entregas_mensagem 
        FOREIGN KEY (mensagem_id) 
        REFERENCES mcp_intellicare.mensagens(id) 
        ON DELETE CASCADE
);

-- Índices
CREATE INDEX IF NOT EXISTS idx_entregas_mensagem_id ON mcp_intellicare.entregas(mensagem_id);
CREATE INDEX IF NOT EXISTS idx_entregas_status ON mcp_intellicare.entregas(status);
CREATE INDEX IF NOT EXISTS idx_entregas_canal_message_id ON mcp_intellicare.entregas(canal_message_id);

-- Comentários
COMMENT ON TABLE mcp_intellicare.entregas IS 'Rastreamento de status de entrega das mensagens';

-- ============================================================
-- Tabela: eventos_auditoria
-- Descrição: Log de auditoria de todas as ações no sistema
-- ============================================================
CREATE TABLE IF NOT EXISTS mcp_intellicare.eventos_auditoria (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    jornada_id UUID,
    usuario_id VARCHAR(50),
    tipo_evento VARCHAR(50) NOT NULL, -- JORNADA_CRIADA, CONTEXTO_TRANSICAO, MENSAGEM_ENVIADA, etc
    entidade_tipo VARCHAR(50), -- jornada, contexto, mensagem
    entidade_id UUID,
    dados_antes JSONB,
    dados_depois JSONB,
    timestamp TIMESTAMP NOT NULL DEFAULT NOW(),
    ip_origem VARCHAR(45),
    CONSTRAINT fk_auditoria_jornada 
        FOREIGN KEY (jornada_id) 
        REFERENCES mcp_intellicare.jornadas_ec(id) 
        ON DELETE SET NULL
);

-- Índices
CREATE INDEX IF NOT EXISTS idx_auditoria_jornada_id ON mcp_intellicare.eventos_auditoria(jornada_id);
CREATE INDEX IF NOT EXISTS idx_auditoria_usuario_id ON mcp_intellicare.eventos_auditoria(usuario_id);
CREATE INDEX IF NOT EXISTS idx_auditoria_tipo_evento ON mcp_intellicare.eventos_auditoria(tipo_evento);
CREATE INDEX IF NOT EXISTS idx_auditoria_timestamp ON mcp_intellicare.eventos_auditoria(timestamp DESC);

-- Comentários
COMMENT ON TABLE mcp_intellicare.eventos_auditoria IS 'Log de auditoria completo de todas as operações (LGPD)';

-- ============================================================
-- Funções e Triggers
-- ============================================================

-- Função para atualizar updated_at automaticamente
CREATE OR REPLACE FUNCTION mcp_intellicare.update_updated_at_column()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = NOW();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

-- Trigger para jornadas_ec
DROP TRIGGER IF EXISTS trg_jornadas_updated_at ON mcp_intellicare.jornadas_ec;
CREATE TRIGGER trg_jornadas_updated_at
    BEFORE UPDATE ON mcp_intellicare.jornadas_ec
    FOR EACH ROW
    EXECUTE FUNCTION mcp_intellicare.update_updated_at_column();

-- Trigger para contextos_ativos
DROP TRIGGER IF EXISTS trg_contextos_updated_at ON mcp_intellicare.contextos_ativos;
CREATE TRIGGER trg_contextos_updated_at
    BEFORE UPDATE ON mcp_intellicare.contextos_ativos
    FOR EACH ROW
    EXECUTE FUNCTION mcp_intellicare.update_updated_at_column();

-- ============================================================
-- Dados de exemplo (DEVELOPMENT ONLY)
-- ============================================================

-- Inserir jornada de exemplo (comentado - descomentar se necessário)
-- INSERT INTO mcp_intellicare.jornadas_ec (paciente_id, paciente_nome, telefone_whatsapp, data_alta, unidade_origem, status)
-- VALUES ('PAC001', 'Maria Silva', '+5561999887766', NOW() - INTERVAL '2 days', 'Unidade Coronária', 'ATIVA')
-- ON CONFLICT (paciente_id, data_alta) DO NOTHING;

-- ============================================================
-- Permissões (ajustar conforme ambiente)
-- ============================================================

-- GRANT USAGE ON SCHEMA mcp_intellicare TO app_user;
-- GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA mcp_intellicare TO app_user;
-- GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA mcp_intellicare TO app_user;

-- ============================================================
-- Fim do Script
-- ============================================================
