# GravityCircuit (PT-BR)

Tradução não oficial de *Gravity Circuit* para português do Brasil. O português aparece como uma opção própria e os idiomas originais continuam disponíveis.

**Compatibilidade** — Steam para Windows 64 bits, jogo **1.2.2, build 23498764**. Requer o jogo instalado e o .NET Framework 4.5 ou superior. Para testar a 1.1, prefira o .NET Framework 4.8 ou mais recente.

| Versão | Download | Qual escolher? |
| --- | --- | --- |
| **1.1 para testes** | **[Baixar o ZIP da 1.1](https://github.com/vss-vinicius/GravityCircuit-PT-BR/raw/refs/heads/main/GravityCircuit-PTBR-v1.1-teste.zip)** | Para testar a bandeira do Brasil nas opções e a revisão de 230 textos. |
| **1.0** | [Instalador para Windows](https://github.com/vss-vinicius/GravityCircuit-PT-BR/releases/download/v1.0/GravityCircuit-PTBR.exe) · [ZIP completo](https://github.com/vss-vinicius/GravityCircuit-PT-BR/releases/download/v1.0/GravityCircuit-PTBR-v1.0.zip) | Para jogar com o instalador já testado no Windows. |

## O que mudou na 1.1

<img src="imagens/Bandeira-BR.png" width="96" height="64" alt="Prévia da bandeira do Brasil em pixel art" />

A bandeira de **24 × 16 pixels** foi feita para aparecer entre as setas em **Opções → Idioma do jogo**, no lugar do texto `PT-BR`. A imagem acima é uma prévia ampliada. A bandeira grande do seletor inicial continua igual.

- **Revisão de texto.** Foram alteradas 230 das 2.563 entradas, incluindo diálogos, comandos, tutoriais e equipamentos. No editor, a descrição do Circuito de Reparo agora identifica a chefe como Trace.
- **Comparação com o jogo.** O botão **Comparar** procura chaves ausentes e textos idênticos nas tabelas em inglês e em português. Nomes de personagens e botões podem coincidir. A comparação é local.
- **Atualização da 1.0.** O novo instalador reconhece os arquivos da versão anterior e permite atualizar sem removê-los primeiro.

> **Em teste.** O desenho e a troca de idioma foram simulados em Lua. A compilação no Windows e a posição da bandeira dentro do jogo ainda precisam de confirmação. O rótulo `VERSION` no canto da tela inicial continua em inglês.

[Relatório da revisão](v1.1-teste/REVISAO.txt) · [Código da 1.1](v1.1-teste/fonte) · [Relatar um problema](https://github.com/vss-vinicius/GravityCircuit-PT-BR/issues/new)

## Instalar ou atualizar para a 1.1

1. Feche o jogo. Se já usa a tradução 1.0, deixe-a instalada.
2. [Baixe o ZIP da 1.1](https://github.com/vss-vinicius/GravityCircuit-PT-BR/raw/refs/heads/main/GravityCircuit-PTBR-v1.1-teste.zip) e escolha **Extrair tudo**. Mantenha a pasta `fonte` junto de `Instalar.cmd`.
3. Abra **`Instalar.cmd`** na pasta extraída. Ele usa o compilador do .NET Framework do Windows para criar e abrir `GravityCircuit-PTBR-1.1.exe` nessa mesma pasta. O instalador não tem assinatura digital.
4. Se o jogo não for detectado, clique em **Procurar** e selecione `Gravity Circuit\win64_steam\GravityCircuit.exe`. Na biblioteca da Steam, use **Gerenciar → Explorar arquivos locais** para encontrar a pasta.
5. Clique em **Atualizar PT-BR** ou **Instalar PT-BR**. Aguarde a confirmação e abra o jogo pela Steam.

Para testar a bandeira, abra **Opções → Idioma do jogo**, mude para outro idioma e volte ao português. Se continuar aparecendo apenas `PT-BR`, envie uma captura da opção ao [relatar o problema](https://github.com/vss-vinicius/GravityCircuit-PT-BR/issues/new).

## Usar a versão 1.0

Com o jogo fechado, [baixe o instalador 1.0](https://github.com/vss-vinicius/GravityCircuit-PT-BR/releases/download/v1.0/GravityCircuit-PTBR.exe), abra-o e clique em **Instalar PT-BR**. Na 1.0, procure **PORTUGUÊS BR** no seletor inicial ou **PT-BR** nas opções. [Ver as notas da versão 1.0](https://github.com/vss-vinicius/GravityCircuit-PT-BR/releases/tag/v1.0).

**Para voltar da 1.1 para a 1.0**, use **Remover PT-BR** no instalador da 1.1 antes de executar o da 1.0. O instalador antigo não reconhece os arquivos novos.

## O que foi traduzido

As duas versões cobrem **2.563 entradas em 19 grupos**. Incluem diálogos da campanha e de personagens opcionais, tutoriais, menus, golpes, chips, pinturas, desafios, compêndio, simulações e descrições do editor. Também há ajustes na interface e nos créditos.

A tradução é textual. O áudio, os logotipos, as imagens de cenário, os mapas dos jogadores e as conquistas no cliente Steam permanecem como no original.

## Verificar ou remover

Abra o instalador da versão em uso e clique em **Verificar**. Uma instalação completa tem **59 arquivos**. Se outro mod alterar um deles, o instalador avisa e preserva o arquivo.

Para desinstalar, feche o jogo, clique em **Remover PT-BR** e confirme. **Remova a tradução antes de atualizar o jogo.** Os ajustes de interface dependem da versão indicada acima. A verificação de integridade da Steam não limpa os arquivos da tradução no AppData.

<details>
<summary>Arquivos e código-fonte</summary>

O instalador lê sua cópia de `GravityCircuit.exe` para conferir a versão e adaptar 20 scripts de interface. Os 39 recursos da tradução e os scripts ficam nas seguintes pastas do Windows.

- `%APPDATA%\Gravity Circuit\content`
- `%APPDATA%\Gravity Circuit\lua`

O instalador não altera o executável, a pasta da Steam, os saves nem os mapas criados pelos jogadores. O próprio jogo pode gravar a preferência de idioma.

- **1.1** · [Instalador](v1.1-teste/fonte/Tradutor.cs) · [Bandeira](v1.1-teste/fonte/bandeira.lua) · [Comparação](v1.1-teste/fonte/Auditoria.cs) · [Instruções](v1.1-teste/LEIA-ME.txt)
- **1.0** · [Instalador](fonte/Tradutor.cs) · [Compilação](fonte/COMPILAR.txt) · [Dados da tradução](fonte/dados.zip)

</details>

## Testes e suporte

As tabelas CSV e Lua da 1.1 têm os mesmos 2.563 textos e nenhuma entrada vazia. A campanha inteira ainda não foi revisada em tela. Se encontrar uma fala cortada ou um erro de tradução, [abra uma issue](https://github.com/vss-vinicius/GravityCircuit-PT-BR/issues/new) com a versão da tradução, o nome da fase, o trecho e, se possível, uma captura de tela. Para erros de instalação, informe a versão do jogo e a mensagem exibida.

<details>
<summary>Verificar os downloads por SHA-256</summary>

| Arquivo | SHA-256 |
| --- | --- |
| `GravityCircuit-PTBR-v1.1-teste.zip` | `91e449bc99fc9c4552229206798ff881197133c2613e914d6f7a24408df98be1` |
| `GravityCircuit-PTBR.exe` | `94db3728b1a554b6cb4c3cf26c6c70cf5bd8d4efd5c74bfe268e05599423b216` |
| `GravityCircuit-PTBR-v1.0.zip` | `ef4b0baef4c509624cccc35fc7ea6cebcc285246dd331bbea43886b4f3d4ae9e` |

</details>

---

Tradução independente de [@vss-vinicius](https://github.com/vss-vinicius). *Gravity Circuit* pertence aos respectivos titulares. Este projeto não tem vínculo oficial com os desenvolvedores ou a distribuidora.
