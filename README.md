# GravityCircuit (PT-BR)

**Jogue Gravity Circuit em português do Brasil.** A tradução não oficial 1.0 adiciona o português ao seletor de idiomas do jogo e mantém os idiomas originais disponíveis.

**[↓ Baixar o instalador 1.0 para Windows](https://github.com/vss-vinicius/GravityCircuit-PT-BR/releases/download/v1.0/GravityCircuit-PTBR.exe)** · [Pacote completo em ZIP](https://github.com/vss-vinicius/GravityCircuit-PT-BR/releases/download/v1.0/GravityCircuit-PTBR-v1.0.zip) · [Notas da versão](https://github.com/vss-vinicius/GravityCircuit-PT-BR/releases/tag/v1.0) · [Relatar um problema](https://github.com/vss-vinicius/GravityCircuit-PT-BR/issues/new)

**Compatibilidade** — Gravity Circuit **1.2.2, build 23498764**, da Steam para Windows 64 bits. Requer o jogo instalado e o .NET Framework 4.5 ou superior.

O instalador já contém a tradução. O ZIP é opcional e traz o mesmo instalador, as instruções e o código-fonte. O programa funciona localmente e não tem assinatura digital.

## Como instalar

1. Feche o Gravity Circuit. Se baixou o ZIP, extraia o conteúdo em uma pasta.
2. Abra `GravityCircuit-PTBR.exe`. O instalador procura o jogo nas bibliotecas da Steam.
3. Se o campo **Executável do jogo** estiver vazio, clique em **Procurar** e selecione `Gravity Circuit\win64_steam\GravityCircuit.exe`. Para localizar a pasta, abra a biblioteca da Steam, clique com o botão direito no jogo e escolha **Gerenciar → Explorar arquivos locais**.
4. Clique em **Instalar PT-BR** e aguarde a confirmação. Abra o jogo pela Steam.
5. Se precisar trocar o idioma, procure **PORTUGUÊS BR** com a bandeira do Brasil no seletor ou escolha **PT-BR** nas opções de idioma do jogo.

## O que foi traduzido

A versão 1.0 reúne **2.563 entradas em 19 grupos de texto**. Inclui diálogos da campanha e de personagens opcionais, tutoriais, menus, golpes, chips, pinturas, desafios, compêndio, simulações e descrições do editor. Também há ajustes em textos da interface e nos créditos.

A tradução é textual. O áudio, os logotipos, as imagens de cenário, os mapas dos jogadores e as conquistas no cliente Steam permanecem como no original.

## Como verificar ou remover

Abra o instalador e clique em **Verificar**. Uma instalação completa tem **59 arquivos**. Se algum deles tiver sido alterado por outro mod, o instalador avisa e preserva o arquivo.

Para desinstalar, feche o jogo, clique em **Remover PT-BR** e confirme. **Remova a tradução antes de atualizar o jogo**, pois os ajustes de interface dependem da versão indicada acima. A verificação de integridade da Steam não limpa os arquivos da tradução no AppData.

<details>
<summary>Onde ficam os arquivos e como o instalador funciona</summary>

O instalador lê a sua cópia de `GravityCircuit.exe` para conferir a versão e adaptar 20 scripts de interface. Os 39 recursos da tradução e os scripts ficam nestas pastas do Windows.

- `%APPDATA%\Gravity Circuit\content`
- `%APPDATA%\Gravity Circuit\lua`

O instalador não altera o executável, a pasta da Steam, os saves nem os mapas criados pelos jogadores. O próprio jogo pode gravar a preferência de idioma.

[Código do instalador](fonte/Tradutor.cs) · [Instruções de compilação](fonte/COMPILAR.txt) · [Dados da tradução](fonte/dados.zip)

</details>

## Testes e suporte

As 2.563 entradas foram conferidas entre as tabelas CSV e Lua. O jogo abriu em português no PC de teste. A campanha inteira ainda não foi revisada em tela.

Se encontrar uma fala cortada ou um erro de tradução, [abra uma issue](https://github.com/vss-vinicius/GravityCircuit-PT-BR/issues/new) com o nome da fase, o trecho e, se possível, uma captura de tela. Para erros de instalação, informe a versão do jogo e a mensagem exibida pelo instalador.

<details>
<summary>Verificar os downloads por SHA-256</summary>

| Arquivo | SHA-256 |
| --- | --- |
| `GravityCircuit-PTBR.exe` | `94db3728b1a554b6cb4c3cf26c6c70cf5bd8d4efd5c74bfe268e05599423b216` |
| `GravityCircuit-PTBR-v1.0.zip` | `ef4b0baef4c509624cccc35fc7ea6cebcc285246dd331bbea43886b4f3d4ae9e` |

</details>

---

Tradução independente de [@vss-vinicius](https://github.com/vss-vinicius). *Gravity Circuit* pertence aos respectivos titulares. Este projeto não tem vínculo oficial com os desenvolvedores ou a distribuidora.
