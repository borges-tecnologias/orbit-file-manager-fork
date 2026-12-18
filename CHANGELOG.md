# Changelog

Todas as mudanças relevantes desta edição do Orbit ficam registradas aqui.

O formato segue o [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/). As versões acompanham as do [Orbit original](https://github.com/danny19862025/orbit-file-manager), com o sufixo `-ptbr.N` para as revisões da tradução.

## [Não lançado]

Nada por enquanto.

## [1.0.3-ptbr.1] — 2026-12-17

Primeira versão da edição Linux com a interface em português do Brasil. Baseada no código-fonte do Orbit 1.0.4 (edição Linux 1.0.3).

### Adicionado

- **Tradução completa para português do Brasil** da edição Linux: cerca de 800 textos, incluindo janela principal, menus, avisos, diálogos, todas as páginas de Configurações, Propriedades, Converter, Trancar pasta, Espaço em disco, Conectar a um servidor, Abrir com e Pesquisar.
- **Sistema de idiomas** (`linux/src/Loc.cs`):
  - `L.T("texto")` para textos fixos e `L.F($"texto {valor}")` para frases com valores;
  - extensão `{local:Tr '...'}` para os layouts AXAML;
  - o texto em inglês serve de chave, então o que não tem tradução continua em inglês.
- **Dicionário** `linux/i18n/pt-BR.json` com 815 entradas, embutido no executável. Qualquer `linux/i18n/*.json` novo é incluído automaticamente.
- **Detecção automática do idioma** pelas variáveis `LANGUAGE`, `LC_ALL`, `LC_MESSAGES` e `LANG`. Qualquer idioma `pt` usa a tradução; os demais continuam em inglês.
- **Variável `ORBIT_LANG`** (`en` ou `pt-BR`) para forçar o idioma só no Orbit.
- **Tipos de arquivo traduzidos** ("Imagem PNG", "Documento de texto simples"), lidos das traduções do banco MIME do sistema (`/usr/share/mime`).
- **Datas por extenso no formato brasileiro** na janela de Propriedades ("quinta-feira, 17 de dezembro de 2026 · 21:23").
- **Capturas de tela** da edição em português em `docs/screenshots/pt-BR/`.
- **README.md em português**, com instalação, escolha de idioma, compilação, funcionamento da tradução e como corrigi-la.
- **Este CHANGELOG.md.**
- **Pacote `.deb`** (`orbit-file-manager-1.0.3-linux-x86_64.deb`, versão `1.0.3+ptbr1`). Ele instala para todo o sistema:
  - o app em `/opt/orbit` e o comando `/usr/bin/orbit`;
  - o atalho no menu e o ícone em 48, 64, 128 e 256 px;
  - a documentação em `/usr/share/doc/orbit-file-manager`.

  Ele declara as dependências de execução (ICU, OpenSSL, fontconfig, X11), recomenda `gvfs-backends` e `udisks2`, e sugere as ferramentas opcionais (mpv, ffmpeg, poppler-utils…).
- **Script `linux/build-deb.sh`** para gerar o `.deb` a partir da pasta criada pelo `build-release.sh`, com o arquivo `.sha256`.
- **Nomes em português no atalho do menu:** "Gerenciador de arquivos", "Nova janela" e "Abrir a Lixeira" (`Name[pt_BR]`, `GenericName[pt_BR]`, `Comment[pt_BR]`, `Keywords[pt_BR]`).

### Alterado

- **Frases reescritas para a tradução:** as que o inglês montava em pedaços ("Copied" + "3 items", "item" + "s") agora são frases inteiras. Assim o plural e a concordância ficam certos em português:
  - exclusão para a Lixeira e falhas ao copiar ou mover (`FileOps.cs`);
  - progresso de cópia e movimentação;
  - resultado da conversão (`ConvertWindow.cs`);
  - força da senha (`LockWindow.cs`);
  - número de páginas de PDF (`MainWindow.Preview.cs`);
  - contagem e esvaziamento da Lixeira (`MainWindow.Tools.cs`);
  - avisos de "recortado" e "copiado" (`MainWindow.Input.cs`, `MainWindow.Split.cs`);
  - seleção, espaço livre e tipos "Link para…" e "Arquivo XYZ".
- **Etiquetas de cor e seções da barra lateral:** são traduzidas só na hora de exibir. Os nomes salvos nas configurações continuam em inglês, então trocar de idioma não perde nada.
- **Valores padrão de `Dialog.Ask`:** "Yes" e "No" passaram a ser traduzidos dentro do método (`Dialogs.cs`), porque C# não permite chamar funções em valores padrão de parâmetros.
- **Duas constantes de texto viraram propriedades** para poderem ser traduzidas: `ReadOnlyArchive` (`MainWindow.Archives.cs`) e `RecycledHint` (`MainWindow.Tools.cs`).
- **Ícone do Orbit no Dock do GNOME/Ubuntu:** o `install.sh` agora grava o atalho com o caminho completo do ícone e atualiza o cache com `gtk-update-icon-cache -f -t`. Antes, o ícone aparecia em branco quando o cache de ícones do usuário estava desatualizado (a pasta `~/.local/share/icons/hicolor` não tem `index.theme`).
- **Categorias do atalho:** saiu `Utility`, que fazia o Orbit poder aparecer duas vezes em alguns menus.
- **`README.md` original renomeado para `README.en.md`.** O conteúdo foi mantido sem alterações, e o link em `linux/README.md` foi atualizado.

### Não alterado

- **Edição Windows:** `Orbit.csproj` e os arquivos `.xaml` da raiz continuam só em inglês.
- **Formatos de dados:** configurações, pastas trancadas (`.orbitlock`) e o índice de pesquisa continuam iguais. Esta edição lê e grava os mesmos arquivos da versão original.
- **Dados internos não traduzidos:** nomes de teclas, atalhos padrão, nomes reservas das pastas do sistema, nomes de temas e o roteiro de testes automáticos.

[Não lançado]: #não-lançado
[1.0.3-ptbr.1]: #103-ptbr1--2026-12-17
