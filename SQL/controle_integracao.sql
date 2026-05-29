-- Tabela de auditoria das chamadas recebidas pelo API Gateway.
-- Rodar no Supabase (SQL Editor) do EasyPanel.
-- A aplicação controladora consulta esta tabela para exibir o status das integrações.

CREATE TABLE IF NOT EXISTS public.controle_integracao (
    id                    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    endpoint              text        NOT NULL,                  -- ex: /api/integracao/pag_funcionario
    tabela                text        NOT NULL,                  -- assunto/tabela (ex: pag_funcionario)
    acao                  text        NULL,                      -- INSERT | UPDATE | DELETE
    origem                text        NULL,                      -- IP ou DNS de quem chamou o gateway
    quantidade_registros  integer     NULL,                      -- qtde de registros do payload
    situacao              text        NOT NULL DEFAULT 'em_andamento', -- em_andamento | erro | sucesso
    mensagem_erro         text        NULL,
    data_inicio           timestamptz NOT NULL DEFAULT now(),
    data_fim              timestamptz NULL,
    created_at            timestamptz NOT NULL DEFAULT now()
);

-- Índices úteis para o painel controlador
CREATE INDEX IF NOT EXISTS idx_controle_integracao_situacao   ON public.controle_integracao (situacao);
CREATE INDEX IF NOT EXISTS idx_controle_integracao_tabela     ON public.controle_integracao (tabela);
CREATE INDEX IF NOT EXISTS idx_controle_integracao_data_ini   ON public.controle_integracao (data_inicio DESC);
