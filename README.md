<img src="Assets/orbit-256.png" width="96" alt="Ícone do Orbit" align="right">

# Orbit — edição em português do Brasil

**O Orbit, gerenciador de arquivos rápido e moderno, agora com a interface traduzida para português do Brasil.**

Esta é uma versão do [Orbit File Manager](https://github.com/danny19862025/orbit-file-manager), de danny19862025, com uma tradução completa para pt-BR da edição Linux. O app é o mesmo: abas, quatro modos de exibição, pesquisa instantânea, pré-visualização, arquivos compactados, visão dividida, rede e temas. A diferença é que ele fala português, e continua em inglês para quem usa o sistema em inglês.

> O manual completo do Orbit (em inglês) está em [README.en.md](README.en.md). As mudanças desta edição estão em [CHANGELOG.md](CHANGELOG.md).

![Orbit em português](docs/screenshots/pt-BR/janela-principal.png)

---

## Sumário

- [O que foi traduzido](#o-que-foi-traduzido)
- [Instalação](#instalação)
- [Escolha do idioma](#escolha-do-idioma)
- [Compilar a partir do código](#compilar-a-partir-do-código)
- [Como a tradução funciona](#como-a-tradução-funciona)
- [Ajustar ou corrigir uma tradução](#ajustar-ou-corrigir-uma-tradução)
- [Ícone sumido no Dock do Ubuntu](#ícone-sumido-no-dock-do-ubuntu)
- [Limitações conhecidas](#limitações-conhecidas)
- [Créditos e licença](#créditos-e-licença)

---

## O que foi traduzido

Toda a interface da edição Linux: cerca de 800 textos.

- **Janela principal:** barra lateral, barra de ferramentas, colunas, barra de status, abas e caminho.
- **Menus:** clique com o botão direito, Novo, Exibir, Ordenar, Filtrar e Mais opções.
- **Janelas:** Configurações (todas as páginas), Propriedades, Converter, Trancar pasta, Espaço em disco, Conectar a um servidor, Abrir com e Pesquisar.
- **Avisos e diálogos:** confirmações de exclusão, conflitos ao copiar, erros de rede, mensagens de progresso.
- **Atalhos de teclado:** nomes das ações e das categorias.

Alguns detalhes que deixam o resultado natural:

- **Termos do sistema:** usa os mesmos nomes do Ubuntu e do Nautilus (Lixeira, Pasta pessoal, Área de trabalho, Locais, Favoritos, Unidades, Etiquetas), para o Orbit combinar com o resto do desktop.
- **Tipos de arquivo:** aparecem em português ("Documento de texto simples", "Pacote Zip", "Imagem PNG"), lidos das traduções que o próprio sistema já tem.
- **Datas:** seguem o formato brasileiro ("quinta-feira, 17 de dezembro de 2026 · 21:23").
- **Plurais e frases:** são montados certo em português ("1 item", "3 itens copiados", "faltam 2 caracteres"), em vez de colar pedaços de frases em inglês.
- **Arquivos criados:** pastas e arquivos novos recebem nomes em português ("Nova pasta", "Novo documento de texto").

<p>
<img src="docs/screenshots/pt-BR/configuracoes.png" width="49%" alt="Configurações em português">
<img src="docs/screenshots/pt-BR/converter.png" width="49%" alt="Janela Converter em português">
</p>

## Instalação

Há duas formas, e as duas já incluem tudo o que o Orbit precisa, sem instalar o .NET à parte.

### Pacote .deb (Ubuntu, Debian, Mint, Pop!_OS…)

Instala para todos os usuários do computador, em `/opt/orbit`, com o comando `orbit`, o atalho no menu e o ícone em vários tamanhos:

```sh
sudo apt install ./orbit-file-manager-1.0.3-linux-x86_64.deb
```

Para remover: `sudo apt remove orbit-file-manager`. As configurações em `~/.config/Orbit` são mantidas.

> Se você já tinha instalado pelo `.tar.gz` (em `~/.local/opt/orbit`), rode antes o `uninstall.sh` dessa instalação. Senão, o atalho e o comando `orbit` da versão do seu usuário continuam tendo prioridade sobre os do `.deb`.

### Pacote .tar.gz (qualquer distribuição)

Instala só para o seu usuário, sem sudo:

```sh
tar xf Orbit-1.0.3-linux-x64.tar.gz
cd Orbit-1.0.3-linux-x64
./install.sh            # só para o seu usuário: ~/.local/opt/orbit, atalho no menu e comando `orbit`
./install.sh --default  # …e torna o Orbit o app padrão para abrir pastas
```

Para remover, use `./uninstall.sh` (com `--purge`, apaga também as configurações).

Os dois pacotes são gerados em `dist/` pelos scripts de compilação ([veja abaixo](#compilar-a-partir-do-código)). Cada um vem com um arquivo `.sha256` para conferir o download: `sha256sum -c <arquivo>.sha256`.

Os programas auxiliares opcionais (mpv, ffmpeg, poppler, udisks2, rclone…) são os mesmos da versão original e estão listados em [linux/README.md](linux/README.md).

## Escolha do idioma

O Orbit segue o idioma do sistema, então não há nada para configurar. Ele verifica, nesta ordem, as variáveis `ORBIT_LANG`, `LANGUAGE`, `LC_ALL`, `LC_MESSAGES` e `LANG`:

| Idioma do sistema | Orbit aparece em |
|---|---|
| `pt_BR.UTF-8`, `pt_PT…` ou qualquer `pt` | Português do Brasil |
| `en_US.UTF-8`, `C` ou outro idioma | Inglês (texto original) |

Para forçar um idioma só no Orbit:

```sh
ORBIT_LANG=en orbit      # abre em inglês
ORBIT_LANG=pt-BR orbit   # abre em português
```

As configurações salvas (tema, etiquetas, abas, atalhos) não dependem do idioma. Dá para alternar entre português e inglês sem perder nada.

## Compilar a partir do código

É preciso ter o [.NET 10 SDK](https://dotnet.microsoft.com/download). Ele pode ser instalado só no seu usuário, sem sudo:

```sh
curl -fsSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
bash dotnet-install.sh --channel 10.0 --install-dir ~/.dotnet
```

Para testar durante o desenvolvimento:

```sh
~/.dotnet/dotnet run --project linux/Orbit.Linux.csproj
```

Para gerar os pacotes de distribuição em `dist/`:

```sh
DOTNET=~/.dotnet/dotnet linux/build-release.sh linux-x64   # Orbit-<versão>-linux-x64.tar.gz
linux/build-deb.sh                                          # orbit-file-manager-<versão>-linux-x86_64.deb
```

O `build-deb.sh` usa a pasta criada pelo `build-release.sh` e precisa de `dpkg-deb`, `fakeroot` e `python3-pil` (para gerar os tamanhos menores do ícone). As variáveis `DEB_VERSION` e `DEB_MAINTAINER` mudam a versão e o responsável que aparecem no pacote.

Esta tradução vale apenas para a **edição Linux** (`linux/`). A edição Windows (`Orbit.csproj`, na raiz) não foi alterada.

## Como a tradução funciona

A tradução foi pensada para mexer o mínimo no código original e facilitar a incorporação de versões novas do Orbit.

**O texto em inglês é a chave.** No código, cada texto visível passa por uma função de tradução. Se não houver tradução, o texto em inglês aparece normalmente.

| Onde | Como fica |
|---|---|
| Texto fixo em C# | `L.T("Move to Trash")` |
| Texto com valores em C# | `L.F($"Copied {n} items")` procura a chave `"Copied {0} items"` |
| Layout AXAML | `Text="{local:Tr 'Sort'}"` |

Arquivos envolvidos:

| Arquivo | Papel |
|---|---|
| `linux/src/Loc.cs` | Detecta o idioma, carrega o dicionário e oferece `L.T`, `L.F` e a extensão `Tr` para AXAML |
| `linux/i18n/pt-BR.json` | O dicionário: inglês → português (815 entradas) |
| `linux/Orbit.Linux.csproj` | Embute todos os `linux/i18n/*.json` no executável |
| `linux/src/Mime.cs` | Lê o nome traduzido dos tipos de arquivo no banco MIME do sistema (`/usr/share/mime`) |

Textos que também servem de identificador interno **não** são traduzidos na origem, para não quebrar nada:

- nomes reservas das pastas do sistema (`Xdg.UserDir`);
- códigos de teclas e atalhos padrão;
- nomes das seções da barra lateral e das cores das etiquetas, que ficam salvos nas configurações (estes são traduzidos só na hora de exibir);
- o nome do tema "System / Wallpaper";
- saídas de programas que o Orbit lê (como o `Pages:` do `pdfinfo`);
- o roteiro de testes automáticos (`MainWindow.Test.cs`).

## Ajustar ou corrigir uma tradução

1. Abra `linux/i18n/pt-BR.json`.
2. Encontre o texto em inglês (a chave, à esquerda) e altere só o valor em português (à direita).
3. Mantenha os marcadores como `{0}`, `{1}` e `{0:N0}`: eles são trocados por nomes, números e tamanhos. Podem mudar de posição na frase, mas não podem sumir.
4. Recompile e reinstale ([veja acima](#compilar-a-partir-do-código)).

Exemplo:

```json
"Moved {0} items to the Trash": "{0} itens movidos para a Lixeira",
```

Para traduzir um texto que ainda aparece em inglês, envolva-o no código com `L.T(...)` ou `L.F($"...")` e adicione a chave ao JSON.

Para **outro idioma**, crie `linux/i18n/<idioma>.json` com as mesmas chaves e inclua o idioma na função `Pick()` de `Loc.cs`.

## Ícone sumido no Dock do Ubuntu

No GNOME (Ubuntu), o ícone do Orbit aparecia em branco no Dock quando o cache de ícones do usuário estava desatualizado. **Nesta edição isso já vem corrigido:** tanto o `install.sh` quanto o `.deb` apontam o atalho para o caminho completo do ícone, e o `install.sh` força a atualização do cache.

Se você instalou uma versão anterior e o ícone continua sumido, corrija à mão:

```sh
f=~/.local/share/applications/orbit-file-manager.desktop
sed -i "s|^Icon=.*|Icon=$HOME/.local/share/icons/hicolor/256x256/apps/orbit-file-manager.png|" "$f"
gtk-update-icon-cache -f -t ~/.local/share/icons/hicolor
update-desktop-database ~/.local/share/applications
```

Depois, encerre a sessão e entre de novo.

## Limitações conhecidas

- **Nomes de teclas em inglês:** Ctrl, Shift, Enter, Space e Del continuam em inglês nos menus e na página de atalhos, porque também funcionam como identificadores internos.
- **Nomes próprios em inglês:** os nomes dos temas (Catppuccin, Tokyo Night…) e dos pacotes de ícones (Papirus, Adwaita…) não foram traduzidos. As descrições deles foram.
- **Tipos de arquivo:** um tipo que não tenha tradução no banco MIME do sistema aparece em inglês.
- **Menus de clique direito:** foram traduzidos, mas não conferidos por captura de tela (a ferramenta de teste não captura menus flutuantes). Se algo estiver estranho, ajuste em `pt-BR.json`.
- **Edição Windows:** continua só em inglês.

## Créditos e licença

- **Orbit File Manager:** criado por **danny19862025**, licença MIT. Código original, site e versões oficiais em [github.com/danny19862025/orbit-file-manager](https://github.com/danny19862025/orbit-file-manager).
- **Tradução e sistema de idiomas:** feitos nesta edição.
- **Licenças:** a licença está em [LICENSE](LICENSE), e as bibliotecas de terceiros em [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt). Os créditos completos estão no [README original](README.en.md#credits-and-licence).
# orbit-file-manager-fork
