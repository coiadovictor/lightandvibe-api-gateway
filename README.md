# LightAndVibe API Gateway — Integração Supabase

Gateway .NET 8 que recebe payloads **criptografados** (AES-256-GCM) do app legado
`Yak.RH.Automacao.Supabase`, descriptografa, resolve o tipo pela tabela e faz
`Upsert`/`Delete` no Supabase. Roda em container no EasyPanel (Hostinger).

## Fluxo

```
Legado (SELECT no SQL Server)
   └─ cifra {tabela, acao, dados} (AES-256-GCM, chave única)
      └─ POST /api/integracao/{tabela}  (header X-Api-Key)
            └─ Gateway: descriptografa → upsert/delete no Supabase
                  └─ regras especiais (ocorrência 87, delete em cascata)
                  └─ auditoria em controle_integracao
```

## Endpoint

`POST /api/integracao/{tabela}`

- Header: `X-Api-Key: <ApiKey>`
- Body: `{ "payload": "<base64 do envelope AES-256-GCM>" }`
- Envelope (texto claro, antes de cifrar): `{ "tabela": "...", "acao": "INSERT|UPDATE|DELETE", "dados": <objeto ou array> }`
- Formato do envelope cifrado: `Base64( nonce[12] || tag[16] || ciphertext )`

## Configuração (env vars no EasyPanel)

Os valores reais **não** ficam no `appsettings.json` (placeholders) — defina por env var:

| Variável | Descrição |
|---|---|
| `Supabase__Url` | URL do Supabase (ex.: https://...easypanel.host) |
| `Supabase__Key` | service_role key (JWT) do Supabase |
| `Integracao__EncryptionKey` | Chave AES-256 em Base64 (32 bytes) — **a mesma no legado** |
| `Integracao__ApiKey` | Chave de API (header X-Api-Key) — **a mesma no legado** |

Gerar a `EncryptionKey` (Base64 de 32 bytes):

```bash
openssl rand -base64 32
```

> A **mesma** EncryptionKey e ApiKey precisam estar configuradas no app legado
> (`appsettings`/env: `Integracao:EncryptionKey`, `Integracao:ApiKey`, `Gateway:Url`).

## Banco

Antes do primeiro uso, rode no Supabase o DDL de auditoria:
`SQL/controle_integracao.sql`. As demais tabelas (pag_*, fat_*) são as mesmas já
usadas pelo legado.

## Branches e ambientes

| Branch | Ambiente | Supabase |
|---|---|---|
| `develop` | Homologação | `n8n-n8n-supabase-homolog` |
| `main` | Produção | `n8n-rh-supabase-producao` |

O EasyPanel deve ter **dois serviços Docker**, um por branch. As env vars abaixo
devem ser configuradas em cada serviço (valores distintos por ambiente).

## Deploy (EasyPanel)

Build da imagem via `Dockerfile` (porta 8080). O EasyPanel faz o proxy/HTTPS.
O `ForwardedHeaders` já está configurado para capturar o IP real do chamador
(coluna `origem` em `controle_integracao`).

### Env vars obrigatórias por serviço

**Serviço `develop` (homologação):**

| Variável | Valor |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Homolog` |
| `Supabase__Url` | `https://n8n-n8n-supabase-homolog.pantq2.easypanel.host` |
| `Supabase__Key` | service_role JWT do Supabase homolog |
| `Integracao__EncryptionKey` | EncryptionKey homolog (Base64 32 bytes) |
| `Integracao__ApiKey` | ApiKey homolog |

**Serviço `main` (produção):**

| Variável | Valor |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `Supabase__Url` | `https://n8n-rh-supabase-producao.pantq2.easypanel.host` |
| `Supabase__Key` | service_role JWT do Supabase produção |
| `Integracao__EncryptionKey` | EncryptionKey produção (Base64 32 bytes) |
| `Integracao__ApiKey` | ApiKey produção |

> As chaves `EncryptionKey` e `ApiKey` devem ser **idênticas** às configuradas no
> app legado `Yak.RH.Automacao.Supabase` para o mesmo ambiente.

## Observações

- **Models duplicados:** os models Postgrest (`Models/Supabase/*.cs`) são cópias
  dos do legado. Mudança de schema exige editar nos dois repositórios.
