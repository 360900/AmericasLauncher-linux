// SPDX-License-Identifier: GPL-3.0-only
namespace AmericasLauncher.Services;

// English text ||| Brazilian Portuguese text. {0}, {1}: any text; {n0}: a number. Lines starting with # are comments.
public static partial class Localizer
{
    private const string PtData = """
# ---- sidebar and window
- New Update available ||| - Nova atualização disponível
Minimize ||| Minimizar
Maximize / Restore ||| Maximizar / Restaurar
Close ||| Fechar
Github Page ||| Página do GitHub
Home ||| Início
Launch ||| Iniciar
Save ||| Saves
Mods ||| Mods
Port Status ||| Status do port
Runners ||| Runners
Settings ||| Configurações
Language ||| Idioma
A new launcher update is available ||| Há uma nova atualização do launcher disponível
Questions & Requests? ||| Perguntas e sugestões?
Collapse menu ||| Recolher menu
Expand menu ||| Expandir menu
General ||| Geral
Library ||| Biblioteca
More ||| Mais
Show runner pages ||| Mostrar páginas dos runners
Hide runner pages ||| Ocultar páginas dos runners
Latest ||| Mais recente
Contributors ||| Colaboradores
release ||| versão
releases ||| versões
Newer ||| Mais recente
Older ||| Mais antiga
change ||| alteração
changes ||| alterações
areas ||| áreas
fix ||| correção
fixes ||| correções
Fix ||| Correção
Click here ||| Clique aqui
# ---- launch page
Rename this runner ||| Renomear este runner
Launch options for this runner ||| Opções de inicialização deste runner
Runner Status ||| Status do runner
Please select a runner ||| Selecione um runner
Runner Settings ||| Configurações do runner
GPU: Off ||| GPU: desat.
Console: OFF ||| Console: NÃO
Console: N/A ||| Console: n/d
Choose your graphics card (AMD, Nvidia, or Off). When Off, recommended settings are disabled. ||| Escolha sua placa de vídeo (AMD, Nvidia ou desativada). Quando desativada, as configurações recomendadas ficam desativadas.
Click to cycle between Xbox Series X, Xbox Series S, and OFF for this runner. ||| Clique para alternar entre Xbox Series X, Xbox Series S e NÃO para este runner.
↻  Update Source ||| ↻  Atualizar código
Download or update the runner's source with git. Nothing is built or run. ||| Baixa ou atualiza o código-fonte do runner com o git. Nada é compilado nem executado.
Install / Update ||| Instalar / Atualizar
⚙  Build ||| ⚙  Compilar
Build the source that is already downloaded. The source is not updated. ||| Compila o código-fonte já baixado. O código não é atualizado.
▶  Launch Game ||| ▶  Iniciar jogo
Ultrawide (native) ||| Ultrawide (nativa)
Start maximized ||| Iniciar com a janela maximizada
Emulator version: - ||| Versão do emulador: -
Emulator version: not installed ||| Versão do emulador: não instalado
Emulator version: unknown ||| Versão do emulador: desconhecida
Emulator version: {0} ||| Versão do emulador: {0}
Source: {0} · not built yet ||| Código: {0} · ainda não compilado
Source: {0} · built: {1} ||| Código: {0} · compilado: {1}
Game Folder and Game Exe are not selected. Please select them in Settings. ||| A pasta do jogo e o executável do jogo não foram selecionados. Selecione-os em Configurações.
Send ||| Enviar
Git is unavailable ||| O Git não está disponível
Downloaded, not built ||| Baixado, não compilado
Not installed ||| Não instalado
Checking for updates... ||| Verificando atualizações...
Source newer than build ||| Código mais novo que a compilação
Up to date ||| Em dia
New update available ||| Nova atualização disponível
Could not check for updates ||| Não foi possível verificar atualizações
Best with Both ||| Melhor com ambas
Best with AMD ||| Melhor com AMD
Best with Nvidia ||| Melhor com Nvidia
Best with Unknown ||| Melhor com: desconhecido
Custom GitHub Repository ||| Repositório do GitHub personalizado
Green: Runner is installed and up to date. ||| Verde: o runner está instalado e em dia.
Red: Runner repository was deleted or is no longer working. ||| Vermelho: o repositório do runner foi excluído ou não funciona mais.
Yellow: New source upstream (Update Source), or downloaded but not built yet (Build). ||| Amarelo: há código novo no repositório (Atualizar código), ou ele foi baixado mas ainda não compilado (Compilar).
Yellow: Runner is installed, but an update is available. ||| Amarelo: o runner está instalado, mas há uma atualização disponível.
Black: Runner is not built yet. ||| Preto: o runner ainda não foi compilado.
Black: Runner is not installed yet. ||| Preto: o runner ainda não foi instalado.
# ---- home
Welcome to Americas Launcher ||| Boas-vindas ao Americas Launcher
Install a runner, choose your settings and launch your own copy of the game. The Launcher is free and will always remain free. ||| Instale um runner, escolha suas configurações e inicie sua própria cópia do jogo. O launcher é gratuito e sempre será.
Quick Play ||| Jogo rápido
Start setup ||| Iniciar configuração
Check Update ||| Verificar atualização
Build ||| Compilar
Play ||| Jogar
Update ||| Atualizar
Quick Play settings ||| Configurações do jogo rápido
Change Settings ||| Alterar configurações
New Setup ||| Nova configuração
Delete Setup ||| Excluir configuração
Planned / Future Updates ||| Atualizações planejadas / futuras
•  More launcher languages will be added over time (English, Russian, Spanish, French, Turkish, Polish, Portuguese and Simplified Chinese are already available). ||| •  Mais idiomas serão adicionados ao launcher com o tempo (inglês, russo, espanhol, francês, turco, polonês, português e chinês simplificado já estão disponíveis).
•  The Kelvaroq runner will be added. It is still being built by its own developer and will be added here once it is published. ||| •  O runner Kelvaroq será adicionado. Ele ainda está sendo criado pelo próprio desenvolvedor e será adicionado aqui quando for publicado.
•  Runner updates will be supported, and the launcher will be kept up to date with them. ||| •  As atualizações dos runners terão suporte, e o launcher será mantido em dia com elas.
Release Notes ||| Notas da versão
Record run ||| Gravar teste
Frame count ||| Total de quadros
Slowest {0} · FPS ||| {0} mais lento · FPS
Measure performance ||| Medir desempenho
Use the same route and settings. FPS is based on PresentMon intervals. ||| Use o mesmo trajeto e as mesmas configurações. O FPS é calculado pelos intervalos do PresentMon.
Import CSV ||| Importar CSV
Copy report ||| Copiar relatório
Export JSON ||| Exportar JSON
Clear results ||| Limpar resultados
Average FPS ||| FPS médio
Duration (s) ||| Duração (s)
Swap chains ||| Cadeias de troca
Start a game or import a PresentMon CSV. ||| Inicie um jogo ou importe um CSV do PresentMon.
Run this PresentMon console? Capture starts after 5 seconds. ||| Executar este console do PresentMon? A captura começa após 5 segundos.
Reports include measurements only. ||| Os relatórios incluem apenas as medições.
Capture failed. Check the game and PresentMon. ||| Falha na captura. Verifique o jogo e o PresentMon.
Choose a CSV for one process with MsBetweenPresents. ||| Escolha um CSV de um único processo com MsBetweenPresents.
Report copied. ||| Relatório copiado.
Copy or save log ||| Copiar ou salvar o log
Copy log ||| Copiar log
Save log ||| Salvar log
Log copied. ||| Log copiado.
Common paths are hidden. Remove any remaining personal details before sharing. ||| Os caminhos comuns foram ocultados. Remova outros dados pessoais antes de compartilhar.
Apply ||| Aplicar
Vodka in Larp Based ||| Vodka em Larp Based
Gimzzy in Larp Based ||| Gimzzy em Larp Based
Not every runtime is required to run the game. You can download only the ones you need. ||| O jogo não precisa de todos os componentes de execução. Baixe apenas os necessários.
Buy me a coffee ||| Me pague um café
Runner: {0}. Check Update, Build, then Play. ||| Runner: {0}. Verificar atualização, Compilar e depois Jogar.
Set up once: pick a runner and its settings. After that it is just Check Update, Build and Play. ||| Configure uma vez: escolha um runner e suas configurações. Depois disso, é só Verificar atualização, Compilar e Jogar.
Darner has nothing to build: Update downloads darner.exe. ||| O Darner não tem nada para compilar: Atualizar baixa o darner.exe.
Setup saved. Press Check Update. ||| Configuração salva. Pressione Verificar atualização.
Checking... ||| Verificando...
darner.exe is not downloaded yet. Press Update. ||| O darner.exe ainda não foi baixado. Pressione Atualizar.
A new release is available ({0}). Press Update. ||| Há uma nova versão disponível ({0}). Pressione Atualizar.
A new release is available. Press Update. ||| Há uma nova versão disponível. Pressione Atualizar.
Up to date. ||| Em dia.
Not installed yet. Press Update to download it, then Build. ||| Ainda não instalado. Pressione Atualizar para baixar e depois Compilar.
This Custom Runner has no GitHub URL yet. Use the gear > Change Settings. ||| Este runner personalizado ainda não tem URL do GitHub. Use a engrenagem > Alterar configurações.
Could not read the latest release. ||| Não foi possível ler a versão mais recente.
Could not check (offline or git missing). ||| Não foi possível verificar (sem conexão ou falta o git).
Could not check: {0} ||| Não foi possível verificar: {0}
Rename runner ||| Renomear runner
Name for this Custom Runner: ||| Nome deste runner personalizado:
OK ||| OK
Cancel ||| Cancelar
Next ||| Avançar
1. Choose the runner for Quick Play: ||| 1. Escolha o runner do jogo rápido:
Darner: DLSS settings ||| Darner: configurações de DLSS
{0}: Custom Runner settings ||| {0}: configurações do runner personalizado
{0}: Recommended settings & Launch options ||| {0}: configurações recomendadas e opções de inicialização
Save and finish setup ||| Salvar e concluir a configuração
Save and close ||| Salvar e fechar
New Custom Runner ||| Novo runner personalizado
{0}: settings ||| {0}: configurações
Add runner ||| Adicionar runner
Enter the GitHub URL of this Custom Runner first. ||| Informe primeiro a URL do GitHub deste runner personalizado.
Delete the Quick Play setup? Installed runners and their settings are kept. ||| Excluir a configuração do jogo rápido? Os runners instalados e suas configurações são mantidos.
Start a new setup? It replaces the current one. ||| Iniciar uma nova configuração? Ela substitui a atual.
# ---- nvidia page
  by TrustNo1-Coder |||   por TrustNo1-Coder
Formerly Nvidia - VIctory: renamed to Darner, but it still runs the same. Best with Nvidia. Install downloads the newest darner.exe from the Darner releases on git.gtahub.st; Play with Framegen starts it and shows its log below. ||| Antigo Nvidia - VIctory: agora se chama Darner, mas continua funcionando igual. Melhor com Nvidia. Instalar baixa o darner.exe mais recente das versões do Darner no git.gtahub.st; Jogar com Framegen o inicia e mostra o log dele abaixo.
1. Get the runner ||| 1. Obter o runner
Install ▾ ||| Instalar ▾
Install last ||| Instalar a mais recente
Install old ||| Instalar uma antiga
Downloads the newest darner.exe. ||| Baixa o darner.exe mais recente.
Install last downloads the newest darner.exe. Install old lets you pick an earlier release. Both ask where to save it. ||| "Instalar a mais recente" baixa o darner.exe mais recente. "Instalar uma antiga" permite escolher uma versão anterior. As duas perguntam onde salvar.
Pick an earlier release of darner.exe, for when the newest one is broken. ||| Escolha uma versão anterior do darner.exe, caso a mais recente esteja com problema.
Install an older version ||| Instalar uma versão antiga
Choose a release of darner.exe to download: ||| Escolha uma versão do darner.exe para baixar:
Loading releases... ||| Carregando versões...
Could not load the releases: {0} ||| Não foi possível carregar as versões: {0}
No releases with a darner.exe were found. ||| Nenhuma versão com darner.exe foi encontrada.
{0}  (installed) ||| {0}  (instalada)
Check for updates ||| Verificar atualizações
Checks whether the runner has a newer release. ||| Verifica se o runner tem uma versão mais recente.
2. Play ||| 2. Jogar
Play with Framegen ||| Jogar com Framegen
Starts the downloaded darner.exe. ||| Inicia o darner.exe baixado.
Stop ||| Parar
3. DLSS settings ||| 3. Configurações de DLSS
The same settings as the game's F1 menu, saved to darner-settings.txt (only these are changed; the rest of the file stays as it is). Applies at the next start. ||| As mesmas configurações do menu F1 do jogo, salvas em darner-settings.txt (só estas são alteradas; o resto do arquivo fica como está). Aplicam-se na próxima inicialização.
To change these settings, install the Darner runner and run the game once. The settings file is created automatically when it runs. ||| Para alterar estas configurações, instale o runner Darner e execute o jogo uma vez. O arquivo de configurações é criado automaticamente ao executá-lo.
FRAME GENERATION ||| GERAÇÃO DE QUADROS
FRAME GEN TYPE ||| TIPO DE GERAÇÃO DE QUADROS
FRAME RATE CAP ||| LIMITE DE FPS
CONSOLE ||| CONSOLE
SERIES X PICTURE ||| IMAGEM SERIES X
SERIES S PICTURE (sets the DLSS mode) ||| IMAGEM SERIES S (define o modo DLSS)
DLSS MODEL ||| MODELO DLSS
MFG Unlocker (mod, RTX 20/30) ||| MFG Unlocker (mod, RTX 20/30)
A mod, not from this project: DLSS frame generation on RTX 20 and 30 cards. ||| Um mod que não é deste projeto: geração de quadros DLSS em placas RTX 20 e 30.
FPS at the top ||| FPS no topo
Shows the frame rate at the top of the picture. ||| Mostra a taxa de quadros no topo da imagem.
Stats panel (F3) ||| Painel de estatísticas (F3)
The stats panel in the game. ||| O painel de estatísticas dentro do jogo.
Fullscreen (no border) ||| Tela cheia (sem bordas)
Mouse capture ||| Captura do mouse
Mouse and keyboard ||| Mouse e teclado
Plays with mouse and keyboard (F1 > KEY BINDINGS in the game changes the keys). ||| Joga com mouse e teclado (F1 > KEY BINDINGS no jogo altera as teclas).
Keybinds ||| Teclas
Preload shaders (next start only) ||| Pré-carregar shaders (só na próxima inicialização)
Makes every shader before the game starts: takes a while, maybe a long time. Done once, at the next Play with Framegen. ||| Cria todos os shaders antes de o jogo iniciar: demora um pouco, talvez bastante. Feito uma vez, no próximo Jogar com Framegen.
Other settings ||| Outras configurações
The rest of the game's F1 menu: picture tweaks, controls and performance switches. Saved with the same Save button. ||| O restante do menu F1 do jogo: ajustes de imagem, controles e opções de desempenho. Salvo com o mesmo botão Salvar.
Save settings ||| Salvar configurações
Tip: once you are inside the game, press F1 to open the game's own settings menu (DLSS, frame generation, frame rate cap and more). ||| Dica: dentro do jogo, pressione F1 para abrir o menu de configurações do próprio jogo (DLSS, geração de quadros, limite de FPS e mais).
Log ||| Log
Installed: {0} (release {1}) ||| Instalado: {0} (versão {1})
Installed: {0} ||| Instalado: {0}
Not installed yet. Click Install. ||| Ainda não instalado. Clique em Instalar.
Downloading darner.exe... ||| Baixando darner.exe...
Downloading darner.exe... {n0}% ||| Baixando darner.exe... {n0}%
Downloading darner.exe... {n0} MB ||| Baixando darner.exe... {n0} MB
Install failed: {0} ||| Falha na instalação: {0}
Latest release: {0}. The installed version is unknown: click Install to update. ||| Versão mais recente: {0}. A versão instalada é desconhecida: clique em Instalar para atualizar.
Up to date (release {0}). ||| Em dia (versão {0}).
An update is available ({0} -> {1}). Click Install to update. ||| Há uma atualização disponível ({0} -> {1}). Clique em Instalar para atualizar.
Could not check (offline?). ||| Não foi possível verificar (sem conexão?).
Loaded from {0} ||| Carregado de {0}
Saved. Applies at the next start of darner.exe. ||| Salvo. Aplica-se na próxima inicialização do darner.exe.
Could not save: {0} ||| Não foi possível salvar: {0}
Choose the folder with your game files and exe ||| Escolha a pasta com os arquivos e o exe do jogo
darner.exe must be downloaded into the folder where your game files and the game's exe are (the folder that contains game_scarlett_master.exe). ||| O darner.exe precisa ser baixado na pasta onde estão os arquivos do jogo e o exe do jogo (a pasta que contém game_scarlett_master.exe).
Next, choose that folder. ||| Em seguida, escolha essa pasta.
# ---- keybinds window
Mouse and keyboard defaults (Darner) ||| Padrões de mouse e teclado (Darner)
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. They are saved in bindings.ini in {0}. ||| Ative "Mouse e teclado" e salve. No jogo, pressione F1 > Key bindings (mouse and keyboard) para alterar as teclas. Elas são salvas em bindings.ini em {0}.
Sensitivity ||| Sensibilidade
Move up ||| Mover para a frente
Move down ||| Mover para trás
Move left ||| Mover para a esquerda
Move right ||| Mover para a direita
Right trigger (RT) ||| Gatilho direito (RT)
Left trigger (LT) ||| Gatilho esquerdo (LT)
Left bumper (LB) ||| Botão superior esquerdo (LB)
Right bumper (RB) ||| Botão superior direito (RB)
Left stick click (LS) ||| Clique do analógico esquerdo (LS)
Right stick click (RS) ||| Clique do analógico direito (RS)
Menu ||| Menu
View ||| View
D-pad up ||| Direcional para cima
D-pad down ||| Direcional para baixo
D-pad left ||| Direcional para a esquerda
D-pad right ||| Direcional para a direita
# ---- port status
Data is fetched live from  ||| Os dados são obtidos ao vivo de
Loading... ||| Carregando...
Refresh ||| Recarregar
Overall progress · closest effort to playable ||| Progresso geral · projeto mais próximo de ser jogável
Top 3 avg: --% ||| Média do top 3: --%
Top 3 avg: {0}% · Reached: {1} ||| Média do top 3: {0}% · Alcançado: {1}
Story progress ||| Progresso da história
Rendering ||| Renderização
Performance ||| Desempenho
Stability ||| Estabilidade
What changed ||| O que mudou
Click any runner to open its GitHub repository in your browser. ||| Clique em qualquer runner para abrir o repositório dele no GitHub no seu navegador.
Open GitHub ↗ ||| Abrir GitHub ↗
Standalone program. Opens its GitHub repository. ||| Programa independente. Abre o repositório dele no GitHub.
Report a test ||| Relatar um teste
Failed to load: {0} ||| Falha ao carregar: {0}
# ---- save and mods
All Victory-based runners support this page. ||| Todos os runners baseados no Victory têm suporte a esta página.
Save folder ||| Pasta de saves
Found automatically: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrada automaticamente: %LOCALAPPDATA%\darner\data\<TITLE_ID>\saves. O title ID é diferente em cada computador, então o launcher o procura para você. A pasta não pode ser alterada aqui.
Open save folder ||| Abrir pasta de saves
No save folder yet. Install the Darner runner and run the game once; the folder is created automatically. ||| Ainda não há pasta de saves. Instale o runner Darner e execute o jogo uma vez; a pasta é criada automaticamente.
Only works with the Darner based runner. ||| Funciona apenas com o runner baseado no Darner.
Mods folder ||| Pasta de mods
%LOCALAPPDATA%\darner\mods. The launcher creates it if it is missing. The runner loads every .dll in it at the next start. The folder cannot be changed here. ||| %LOCALAPPDATA%\darner\mods. O launcher a cria se não existir. O runner carrega todos os .dll dela na próxima inicialização. A pasta não pode ser alterada aqui.
Open mods folder ||| Abrir pasta de mods
No mods are installed. ||| Nenhum mod instalado.
Installed in the mods folder: {0} ||| Instalados na pasta de mods: {0}
The mods folder could not be created: {0} ||| Não foi possível criar a pasta de mods: {0}
Open folder ||| Abrir pasta
Could not open the folder: {0} ||| Não foi possível abrir a pasta: {0}
# ---- settings
Configure your game directory, executable path, storage, and launcher updates. ||| Configure a pasta do jogo, o caminho do executável, o armazenamento e as atualizações do launcher.
Check for Updates ||| Verificar atualizações
Auto Update: OFF ||| Atualização automática: NÃO
Auto Update: ON ||| Atualização automática: SIM
Discord RPC: OFF ||| Discord RPC: NÃO
Discord RPC: ON ||| Discord RPC: SIM
Show Build: OFF ||| Mostrar build: NÃO
Show Build: ON ||| Mostrar build: SIM
Current version ||| Versão atual
Current version: v{0} ||| Versão atual: v{0}
Update Now ||| Atualizar agora
Game Folder ||| Pasta do jogo
Select Game Folder ||| Selecionar pasta do jogo
Game Executable ||| Executável do jogo
Select Game Exe ||| Selecionar exe do jogo
In Settings, select the folder containing your game files. ||| Nas configurações, selecione a pasta que contém os arquivos do jogo.
In Settings, select the game's .exe file inside the Game Folder. ||| Nas configurações, selecione o arquivo .exe do jogo dentro da pasta do jogo.
Use the folder containing this .exe as your new Game Folder? ||| Usar a pasta que contém este arquivo .exe como a nova pasta do jogo?
Open Settings ||| Abrir configurações
Custom Runners ||| Runners personalizados
Runners you added from the Launch list. Enter the GitHub repository URL without .git at the end. Example: https://github.com/Marvisak/VIctory ||| Runners que você adicionou pela lista Iniciar. Informe a URL do repositório do GitHub sem .git no final. Exemplo: https://github.com/Marvisak/VIctory
Its name and URL are cleared. Installed files are kept. ||| O nome e a URL são apagados. Os arquivos instalados são mantidos.
GitHub repository URL ||| URL do repositório do GitHub
Example: https://github.com/Marvisak/VIctory (no .git at the end) ||| Exemplo: https://github.com/Marvisak/VIctory (sem .git no final)
Progress and logs for {0} are on its page. ||| O progresso e os logs de {0} estão na página dele.
Recommended Settings & Launch Options ||| Configurações recomendadas e opções de inicialização
What each runner's project recommends (pick your GPU on the Launch screen) and your own extra arguments and variables for it. Yours win over the recommended ones. ||| O que o projeto de cada runner recomenda (escolha sua GPU na tela Iniciar) e seus próprios argumentos e variáveis extras para ele. Os seus têm prioridade sobre os recomendados.
Recommended settings ||| Configurações recomendadas
Recommended settings: ON ||| Configurações recomendadas: SIM
Recommended settings: OFF ||| Configurações recomendadas: NÃO
Launch options ||| Opções de inicialização
RUNNER ||| RUNNER
EXTRA ARGUMENTS ||| ARGUMENTOS EXTRAS
Added after the runner's own arguments, e.g. --console series-s ||| Adicionados depois dos argumentos do próprio runner, ex.: --console series-s
ENVIRONMENT VARIABLES ||| VARIÁVEIS DE AMBIENTE
Name ||| Nome
Value ||| Valor
Remove ||| Remover
None yet. Add one, or paste a list of NAME=value lines. ||| Nenhuma ainda. Adicione uma ou cole uma lista de linhas NAME=value.
+ Add ||| + Adicionar
Add a variable ||| Adicionar uma variável
Paste list ||| Colar lista
Add NAME=value lines from the clipboard ||| Adiciona linhas NAME=value da área de transferência
Copy list ||| Copiar lista
Copy these variables as NAME=value lines ||| Copia estas variáveis como linhas NAME=value
Remove all ||| Remover todas
Remove every variable for this runner ||| Remove todas as variáveis deste runner
Storage & Cache ||| Armazenamento e cache
Cool Start removes default builds and caches. Saves, mods and custom folders are kept. ||| Cool Start remove as compilações e caches padrão. Os jogos salvos, mods e pastas personalizadas são mantidos.
Remove the builds and caches listed below? ||| Remover as compilações e caches abaixo?
This deletes files in these folders except data, saves and mods. Your local save exports, custom folders and game files are kept. ||| Os arquivos destas pastas serão excluídos, exceto data, saves e mods. Os jogos salvos exportados, as pastas personalizadas e os arquivos do jogo serão mantidos.
Cool Start (Reset) ||| Cool Start (redefinir)
Review default builds and caches before deleting them ||| Confira as compilações e caches padrão antes de excluir
Refresh Sizes ||| Recalcular tamanhos
Custom Directories ||| Pastas personalizadas
Runners Folder ||| Pasta de runners
Browse... ||| Procurar...
Reset ||| Redefinir
Pipeline Cache ||| Cache de pipelines
Pipeline / Shader Cache ||| Cache de pipelines / shaders
Delete Cache ||| Excluir cache
Installed Runners ||| Runners instalados
Delete ||| Excluir
Review Before Build: OFF ||| Revisar antes de compilar: NÃO
Review Before Build: ON ||| Revisar antes de compilar: SIM
Splits Install / Update into Update Source (downloads the runner with git, builds and runs nothing) and Build (builds the downloaded source without updating it), so a runner's new code can be checked before it is built. ||| Divide Instalar / Atualizar em Atualizar código (baixa o runner com o git, sem compilar nem executar nada) e Compilar (compila o código baixado sem atualizá-lo), para que o código novo de um runner possa ser conferido antes de ser compilado.
Select Custom Runners Directory ||| Selecione a pasta de runners personalizada
Select Custom Pipeline / Shader Cache Directory ||| Selecione a pasta personalizada do cache de pipelines / shaders
Select the game folder ||| Selecione a pasta do jogo
Select the game exe (game_scarlett_master.exe) ||| Selecione o exe do jogo (game_scarlett_master.exe)
Recommended settings are disabled for Darner (the runner manages its own settings). ||| As configurações recomendadas ficam desativadas para o Darner (o runner gerencia as próprias configurações).
GPU is set to Off — recommended settings are disabled. ||| A GPU está desativada: as configurações recomendadas ficam desativadas.
This runner has no recommended settings. ||| Este runner não tem configurações recomendadas.
Arguments: {0} ||| Argumentos: {0}
Environment variables: none. ||| Variáveis de ambiente: nenhuma.
Environment variables: ||| Variáveis de ambiente:
No runners are installed yet. Install one on the Launch page first. ||| Ainda não há runners instalados. Instale um primeiro na página Iniciar.
Nothing to paste: copy lines like NAME=value first. ||| Nada para colar: copie antes linhas como NAME=value.
Nothing to copy yet. ||| Ainda não há nada para copiar.
Copied {n0} variable(s) to the clipboard. ||| {n0} variável(is) copiada(s) para a área de transferência.
Could not copy: {0} ||| Não foi possível copiar: {0}
Not saved: {0} ||| Não salvo: {0}
Saved. No launch options. It starts normally. ||| Salvo. Sem opções de inicialização. Inicia normalmente.
No launch options. It starts normally. ||| Sem opções de inicialização. Inicia normalmente.
Saved. {n0} variable(s), arguments: {1}. ||| Salvo. {n0} variável(is), argumentos: {1}.
Saved. {n0} variable(s). ||| Salvo. {n0} variável(is).
{n0} variable(s), arguments: {1}. ||| {n0} variável(is), argumentos: {1}.
{n0} variable(s). ||| {n0} variável(is).
Add a name. ||| Adicione um nome.
A name cannot contain =. ||| Um nome não pode conter =.
This name is already in a row above. ||| Este nome já está em uma linha acima.
# ---- launcher update
No releases published yet (current: v{0}). ||| Nenhuma versão publicada ainda (atual: v{0}).
Update available: {0} (current: v{1}). ||| Atualização disponível: {0} (atual: v{1}).
You are up to date (v{0}). ||| Você está em dia (v{0}).
Latest release: {0} (current: v{1}). ||| Versão mais recente: {0} (atual: v{1}).
Could not check for updates: {0} ||| Não foi possível verificar atualizações: {0}
Update failed: {0} ||| Falha na atualização: {0}
Update {0} found, but its download is not ready yet. ||| Atualização {0} encontrada, mas o download dela ainda não está pronto.
Updating to {0}... the launcher restarts by itself. ||| Atualizando para {0}... o launcher reinicia sozinho.
Updating to {0}: {1} ||| Atualizando para {0}: {1}
Auto Update failed: {0} ||| Falha na atualização automática: {0}
Downloading update... ||| Baixando atualização...
Extracting update... ||| Extraindo atualização...
Restarting launcher... ||| Reiniciando o launcher...
Downloading update... {0}% ||| Baixando atualização... {0}%
Checking the download... ||| Verificando o download...
Installing update... ||| Instalando atualização...
# ---- dialogs
Error ||| Erro
Cool Start (Clean Reset) ||| Cool Start (redefinição completa)
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files. ||| O Cool Start vai excluir todos os runners instalados (Victory / XCL) e o cache de pipelines/shaders, e redefinir os arquivos locais do Americas Launcher.
Are you sure you want to start fresh? ||| Tem certeza de que deseja começar do zero?
Cool Start complete. All runners and local files have been reset. ||| Cool Start concluído. Todos os runners e arquivos locais foram redefinidos.
Cool Start failed: {0} ||| Falha no Cool Start: {0}
Remove all {n0} environment variable(s) for {1}? ||| Remover todas as {n0} variável(is) de ambiente de {1}?
Remove all variables ||| Remover todas as variáveis
Failed to delete pipeline cache: {0} ||| Não foi possível excluir o cache de pipelines: {0}
Failed to delete {0}: {1} ||| Não foi possível excluir {0}: {1}
No GitHub URL is set for this runner yet. ||| Ainda não há URL do GitHub definida para este runner.
Could not open browser: {0} ||| Não foi possível abrir o navegador: {0}
Before you launch ||| Antes de iniciar
No file chooser found. Install zenity or kdialog, or type the path in the box and press Enter. ||| Nenhum seletor de arquivos encontrado. Instale o zenity ou o kdialog, ou digite o caminho na caixa e pressione Enter.
The game folder does not exist: {0} ||| A pasta do jogo não existe: {0}
The game exe does not exist: {0} ||| O executável do jogo não existe: {0}
Local folder... ||| Pasta local...
Use a local source folder instead of a GitHub URL: nothing is downloaded, updated or checked. ||| Use uma pasta de origem local em vez de uma URL do GitHub: nada é baixado, atualizado ou verificado.
Show Pre-launch Tips: ON ||| Mostrar dicas antes de jogar: SIM
Show Pre-launch Tips: OFF ||| Mostrar dicas antes de jogar: NÃO
Shows the tips before a game starts. Turn this off to skip that dialog; it can be turned back on here at any time. ||| Mostra as dicas antes de o jogo começar. Desative para pular essa janela; você pode reativá-la aqui a qualquer momento.
Don't show this again ||| Não mostrar novamente
Before the game starts: ||| Antes de o jogo começar:
• The Pipeline option no longer exists. The game already collects its cache while you play. By the second or third time you play, the pipelines are built. ||| • A opção Pipeline não existe mais. O jogo já cria o cache enquanto você joga. Na segunda ou terceira vez que jogar, os pipelines já estarão prontos.
• The Xbox Series S / X option does not work with some runners. If you get a black screen or a crash, try the other Xbox Series version. ||| • A opção Xbox Series S / X não funciona com alguns runners. Se aparecer uma tela preta ou o jogo travar, tente a outra versão do Xbox Series.
• Using each runner's recommended settings is advised. You can see the recommended settings and what they do in Settings. ||| • É recomendável usar as configurações recomendadas de cada runner. Você pode ver quais são e o que fazem em Configurações.
What limits FPS (F2) ||| O que limita os FPS (F2)
A line at the top says what holds the frame rate back (the card, the CPU, shaders still being made) and what may help. F2 turns it on or off while you play. ||| Uma linha no topo mostra o que está segurando a taxa de quadros (a placa, a CPU, shaders ainda sendo criados) e o que pode ajudar. F2 a liga ou desliga enquanto você joga.
Controls ||| Controles
Auto: Controller prompts, keyboard ones when mouse and keyboard is on. Gamepad, DualSense: Controllers only. Keyboard: The game always sees the keyboard and mouse. ||| Auto: indicações de controle, ou de teclado quando mouse e teclado estão ativados. Gamepad, DualSense: só controles. Keyboard: o jogo sempre vê o teclado e o mouse.
Vehicle auto-center ||| Centralização automática em veículos
On: The game swings the camera back behind a vehicle you drive. Off: The camera stays where you turned it. ||| Sim: o jogo volta a câmera para trás do veículo que você dirige. Não: a câmera fica onde você a virou.
English keyboard ||| Teclado em inglês
On: An english keyboard layout is used in the game window, so another language input does not take the keys. ||| Sim: a janela do jogo usa o layout de teclado em inglês, para que a entrada de outro idioma não capture as teclas.
GPU (part of its name) ||| GPU (parte do nome)
Which graphics card runs the game, on a pc with more than one. Auto lets windows and the game pick. ||| Qual placa de vídeo roda o jogo em um PC com mais de uma. Auto deixa o Windows e o jogo escolherem.
Frame gen paused in movies ||| Geração de quadros pausada em vídeos
On: Frame generation pauses while the game plays a movie. In the world the game works on a movie nearly every frame, so on may leave frame generation off the whole time. ||| Sim: a geração de quadros pausa enquanto o jogo exibe um vídeo. No mundo aberto, o jogo trabalha com um vídeo em quase todo quadro, então ativar pode deixar a geração de quadros desligada o tempo todo.
Force 3x on RTX 40 (mod) ||| Forçar 3x em RTX 40 (mod)
RTX 40: 3x DLSS frame gen through MFG unlocker (a mod). No flip metering on RTX 40: Pacing is less even than 2x. If the card gives fewer, 2x stays. Applies at next start. ||| RTX 40: geração de quadros DLSS 3x pelo MFG Unlocker (um mod). Sem flip metering na RTX 40: o ritmo é menos uniforme que em 2x. Se a placa entregar menos, fica em 2x. Aplica-se na próxima inicialização.
Light estimate ||| Estimativa de luz
Light for places the game lights with its ray tracing, made without it. Higher is brighter in shade. Off: None, so rooms and shadows are darker. ||| Luz para lugares que o jogo ilumina com ray tracing, feita sem ele. Mais alto deixa as sombras mais claras. Off: nenhuma, então ambientes internos e sombras ficam mais escuros.
Gray shadow lift ||| Realce de sombras cinza
Brightens dark scene pixels before the interface. 0% is off, 100% is the maximum gray lift. Applies live and saves without restarting. ||| Clareia os pixels escuros da cena antes da interface. 0% é desligado, 100% é o realce máximo de cinza. Aplica na hora e salva sem reiniciar.
Neutral probe light ||| Luz neutra de sondas
On: Plain gray light where the light estimate has none, in place of a coloured cast. No effect with ray tracing on or light estimate off. ||| Sim: luz cinza simples onde a estimativa de luz não tem nenhuma, em vez de um tom colorido. Sem efeito com ray tracing ligado ou estimativa de luz desligada.
Reflection estimate ||| Estimativa de reflexos
On: Reflections get a stand-in for what they would show, in place of the sky. It can take odd colours: Off if reflections look wrong. ||| Sim: os reflexos recebem um substituto do que mostrariam, em vez do céu. Pode pegar cores estranhas: desative se os reflexos parecerem errados.
Fog cap ||| Limite de luz da névoa
The most light the fog and haze may have. Lower keeps fog from glowing too bright. None: As the game makes it. ||| O máximo de luz que a névoa e a neblina podem ter. Mais baixo evita que a névoa brilhe demais. None: como o jogo a faz.
Ray tracing ||| Ray tracing
The ray tracing of the game: Light, shadows, reflections. Looks best, but slower, and it needs more card memory. Off: Light estimate stands in. ||| O ray tracing do jogo: luz, sombras, reflexos. Fica mais bonito, mas é mais lento e exige mais memória da placa. Off: a estimativa de luz o substitui.
Water light ||| Luz da água
On: The water gets the light of its own depth. Off: The water is darker and bluer, a little faster. ||| Sim: a água recebe a luz da própria profundidade. Não: a água fica mais escura e azulada, e um pouco mais rápida.
Face relocation and heat haze ||| Realocação de rostos e distorção de calor
Left out: Two steps of the game are skipped, the face relocation and the heat haze. Faster, and they broke the picture on some cards. Run: The game does both. ||| Left out: duas etapas do jogo são puladas, a realocação de rostos e a distorção de calor. Mais rápido, e elas quebravam a imagem em algumas placas. Run: o jogo faz as duas.
Repainted textures ||| Texturas repintadas
Textures the game paints again without saying so are looked at this often. Oftener shows changes sooner, but costs time. Off: The usual checks. ||| Texturas que o jogo repinta sem avisar são verificadas com esta frequência. Mais vezes mostra as mudanças antes, mas custa tempo. Off: as verificações normais.
Early depth test ||| Teste de profundidade antecipado
On: Pixels hidden behind others are dropped before they are coloured, as on the console. Faster. Off is for tests. ||| Sim: pixels escondidos atrás de outros são descartados antes de serem coloridos, como no console. Mais rápido. Desativar serve para testes.
Skip big copy-backs ||| Pular cópias de volta grandes
On: What shaders write into big buffers stays on the card, not copied back to the pc each frame. Faster. Off only to test a missing part of the picture. ||| Sim: o que os shaders escrevem em buffers grandes fica na placa e não é copiado de volta ao PC a cada quadro. Mais rápido. Desative só para testar se falta uma parte da imagem.
Soft views (no cut freezes) ||| Visões suaves (sem travar nos cortes)
On: Memory the game maps twice is kept as copies, not as windows views, which froze the game at cuts. ||| Sim: a memória que o jogo mapeia duas vezes é mantida como cópias, e não como visões do Windows, que travavam o jogo nos cortes.
Texture no wait ||| Texturas sem espera
On: A texture still loading is shown with what is there, not waited for. Fewer stalls, a blurry texture for a moment. ||| Sim: uma textura ainda carregando é mostrada com o que já existe, sem esperar. Menos travadas, mas uma textura borrada por um momento.
Relay (speed, triangles) ||| Relay (velocidade, triângulos)
Sends the drawing of the game to the card from a thread of ours. Higher stages are faster, and may show broken triangles on some pcs: Lower it if they do. ||| Envia o desenho do jogo para a placa a partir de uma thread nossa. Níveis mais altos são mais rápidos e podem mostrar triângulos quebrados em alguns PCs: reduza se isso acontecer.
Card steps ||| Etapas na placa
Steps that waited for the card on the CPU are done on the card in order. Higher stages are faster: Lower it if the picture breaks. ||| Etapas que esperavam pela placa na CPU são feitas na placa, em ordem. Níveis mais altos são mais rápidos: reduza se a imagem quebrar.
Constants after placed copies ||| Constantes após cópias posicionadas
On: A fill that reads what a copy just wrote takes it from the card, not after a wait. Faster on some pcs. ||| Sim: um preenchimento que lê o que uma cópia acabou de escrever o pega da placa, sem esperar. Mais rápido em alguns PCs.
Narrow GPU barriers ||| Barreiras de GPU estreitas
On: The waits between GPU work cover only what is used, not everything. Can be faster. A test: Off if the picture breaks. ||| Sim: as esperas entre trabalhos da GPU cobrem só o que é usado, e não tudo. Pode ser mais rápido. É um teste: desative se a imagem quebrar.
Indirect batch ||| Lote indireto
Draws the game has the card work out are sent in batches. Higher stages batch more: Faster. Lower it if parts of the picture go missing. ||| Os desenhos que o jogo manda a placa calcular são enviados em lotes. Níveis mais altos agrupam mais: mais rápido. Reduza se partes da imagem sumirem.
Card compares from (KB) ||| Comparação na placa a partir de (KB)
The smallest game buffer checked for changes on the card in place of the CPU. 64 checks more of them there: Less CPU time, more card memory. ||| O menor buffer do jogo cujas mudanças são verificadas na placa em vez da CPU. 64 verifica mais deles lá: menos tempo de CPU, mais memória da placa.
Constants heap in place ||| Heap de constantes no lugar
On: The small graphics heap of the game lives in card memory in place, not as copies. A test: Off if the picture breaks. ||| Sim: o pequeno heap gráfico do jogo fica na memória da placa, no lugar, e não como cópias. É um teste: desative se a imagem quebrar.
Thin lists ||| Listas finas
Video memory limit ||| Limite de memória de vídeo
Caps the video memory the game uses, leaving room for other programs. A number in MB, at least 2048. Empty: Windows' budget. ||| Limita a memória de vídeo que o jogo usa, deixando espaço para outros programas. Um número em MB, no mínimo 2048. Vazio: o limite do Windows.
Clear shader cache ||| Limpar cache de shaders
On: Deletes the translated shaders at start, so they are built again. Use after an update breaks the picture. ||| Sim: exclui os shaders traduzidos ao iniciar, para que sejam criados de novo. Use se uma atualização quebrar a imagem.
Preload shaders ||| Pré-carregar shaders
On: Builds all shaders before the game starts. Fewer stutters later, but a long first wait. ||| Sim: cria todos os shaders antes de o jogo iniciar. Menos travadas depois, mas uma espera inicial longa.
On: The drawing calls of the game are recorded on our threads. Usually faster. Frame generation needs it, or async submit. ||| Sim: as chamadas de desenho do jogo são gravadas nas nossas threads. Costuma ser mais rápido. A geração de quadros precisa disso ou do envio assíncrono.
Join parts ||| Juntar partes
How many parts of the game work are sent to the card as one. 8 sends fewer, bigger pieces: Less CPU time. ||| Quantas partes do trabalho do jogo são enviadas à placa como uma só. 8 envia menos pedaços, porém maiores: menos tempo de CPU.
Async submit (frame gen without thin) ||| Envio assíncrono (geração de quadros sem listas finas)
On: Work for the card is sent from a thread of ours, in order. Lets frame generation run with thin lists off. ||| Sim: o trabalho para a placa é enviado de uma thread nossa, em ordem. Permite que a geração de quadros funcione com as listas finas desativadas.
Controls and display ||| Controles e tela
Frame generation ||| Geração de quadros
Performance (advanced) ||| Desempenho (avançado)
Picture ||| Imagem
Hardware ray tracing ||| Ray tracing por hardware
The rays of the game on the ray tracing cores of the card. A trial: in place of Ray tracing above, not with it. The ray tracing shaders are translated again. ||| Os raios do jogo nos núcleos de ray tracing da placa. Um experimento: no lugar do Ray tracing acima, não junto com ele. Os shaders de ray tracing são traduzidos de novo.
More options ||| Mais opções
Delete darner.exe in folder ||| Excluir darner.exe da pasta
Deletes the darner.exe in the folder you chose. ||| Exclui o darner.exe da pasta que você escolheu.
Stop the game before deleting darner.exe. ||| Pare o jogo antes de excluir o darner.exe.
There is no darner.exe to delete yet. Install the runner first. ||| Ainda não há darner.exe para excluir. Instale o runner primeiro.
Could not delete darner.exe: {0} ||| Não foi possível excluir o darner.exe: {0}
1. Custom Runner 1 ||| 1. Runner personalizado 1
2. Custom Runner 2 ||| 2. Runner personalizado 2
3. Custom Runner 3 ||| 3. Runner personalizado 3
1. Get FoxHound ||| 1. Obter o FoxHound
1080p to 1440p ||| 1080p a 1440p
1113x626 (Balanced) ||| 1113x626 (Equilibrado)
1280x720 (Quality) ||| 1280x720 (Qualidade)
2. Game Settings ||| 2. Configurações do jogo
3. Settings ||| 3. Configurações
30 (the game) ||| 30 (o jogo)
640x360 (Ultra Performance, fastest) ||| 640x360 (Ultra desempenho, o mais rápido)
6x (most) ||| 6x (máximo)
960x540 (Performance) ||| 960x540 (Desempenho)
Auto ||| Automático
Auto (by mode) ||| Automático (conforme o modo)
Balanced ||| Equilibrado
DARK AREAS (number, e.g. 0.8) ||| ÁREAS ESCURAS (número, ex.: 0.8)
DISPLAY ||| TELA
DLAA (native) ||| DLAA (nativo)
Default ||| Padrão
Downloads foxhound-windows-x64.zip from the latest release and unpacks it. ||| Baixa o foxhound-windows-x64.zip da versão mais recente e o descompacta.
FRAME RATE ||| TAXA DE QUADROS
FSR 3 (older cards) ||| FSR 3 (placas antigas)
Full (default) ||| Completa (padrão)
GAME EXE (game_scarlett_master.exe) ||| EXECUTÁVEL DO JOGO (game_scarlett_master.exe)
Half ||| Metade
High ||| Alta
Install ||| Instalar
LOG (e.g. warn) ||| LOG (ex.: warn)
Launch Game ||| Iniciar jogo
Low ||| Baixa
Medium ||| Média
Needs a restart. Loading screens and menu art stay at full resolution on every setting. ||| Requer reinicialização. As telas de carregamento e a arte dos menus ficam em resolução total em qualquer opção.
None ||| Nenhum
Off ||| Desativado
Open FoxHound ||| Abrir FoxHound
PROCESS PRIORITY ||| PRIORIDADE DO PROCESSO
PROFILE ||| PERFIL
Quality ||| Qualidade
RESOLUTION ||| RESOLUÇÃO
Releases page ||| Página de versões
Runs standalone. Install downloads the FoxHound zip and unpacks it; Launch Game starts Foxhound.exe, which has its own settings window (press F1 in the game for its settings). ||| Funciona sozinho. Instalar baixa o zip do FoxHound e o descompacta; Iniciar jogo inicia o Foxhound.exe, que tem a própria janela de configurações (pressione F1 no jogo para as configurações dele).
STREAMLINE FOLDER (for DLSS; bin\x64 of NVIDIA's Streamline SDK) ||| PASTA DO STREAMLINE (para DLSS; bin\x64 do SDK Streamline da NVIDIA)
Series S (faster) ||| Series S (mais rápido)
Starts Foxhound.exe. Its settings (resolution, DLSS, folders ...) are in its own window. ||| Inicia o Foxhound.exe. As configurações dele (resolução, DLSS, pastas...) ficam na própria janela.
TEXTURE LOADING ||| CARREGAMENTO DE TEXTURAS
TEXTURE QUALITY (lower uses less video memory) ||| QUALIDADE DAS TEXTURAS (mais baixa usa menos memória de vídeo)
Ultra Performance ||| Ultra desempenho
VRAM LIMIT (GB, or auto) ||| LIMITE DE VRAM (GB, ou automático)
WATER (value from launcher.ini) ||| ÁGUA (valor do launcher.ini)
Written as it is. Use the value your launcher.ini already has. ||| Gravado como está. Use o valor que o seu launcher.ini já tem.
Americas Launcher crashed ||| O Americas Launcher travou
Turn on "Mouse and keyboard" and save. In the game, press F1 > Key bindings (mouse and keyboard) to change the keys. ||| Ative "Mouse e teclado" e salve. No jogo, pressione F1 > Key bindings (mouse and keyboard) para alterar as teclas.
Could not save: ||| Não foi possível salvar:
Downloading FoxHound... ||| Baixando o FoxHound...
Game exe (game_scarlett_master.exe) ||| Executável do jogo (game_scarlett_master.exe)
Run Foxhound.exe once first: the settings file is created then. ||| Execute o Foxhound.exe uma vez primeiro: o arquivo de configurações é criado nesse momento.
Saved. FoxHound uses them the next time it starts. ||| Salvo. O FoxHound as usará na próxima vez que iniciar.
Streamline folder (bin\x64) ||| Pasta do Streamline (bin\x64)
Unpacking... ||| Descompactando...
The mods folder could not be created: ||| Não foi possível criar a pasta de mods:
Could not check: ||| Não foi possível verificar:
Custom Runner ||| Runner personalizado
Auto Update failed: ||| Falha na atualização automática:
Could not check for updates: ||| Não foi possível verificar atualizações:
Failed to load: ||| Falha ao carregar:
Install failed:  ||| Falha na instalação: 
Loaded from ||| Carregado de
Update failed: ||| Falha na atualização:
Custom Runner 1 ||| Runner personalizado 1
Custom Runner 2 ||| Runner personalizado 2
Custom Runner 3 ||| Runner personalizado 3
Prebuilt: Install last or Install old downloads leila.exe. Nothing is built. ||| Arquivo pronto: «Instalar a última» ou «Instalar uma antiga» baixa o leila.exe. Nada é compilado.
Could not load the FoxHound releases: {0} ||| Não foi possível carregar as versões do FoxHound: {0}
(experimental) ||| (experimental)
(installed) ||| (instalada)
No releases with a foxhound zip were found. ||| Nenhuma versão com o zip do foxhound foi encontrada.
Choose a FoxHound release to download: ||| Escolha uma versão do FoxHound para baixar:
Install last downloads the newest stable FoxHound. Install old lets you pick any release, experimental ones included. ||| «Instalar a última» baixa o FoxHound estável mais recente. «Instalar uma antiga» permite escolher qualquer versão, inclusive as experimentais.
Downloads the newest stable foxhound-windows-x64.zip. Experimental releases are not used. ||| Baixa o foxhound-windows-x64.zip estável mais recente. Versões experimentais não são usadas.
Pick any FoxHound release, including experimental ones. ||| Escolha qualquer versão do FoxHound, inclusive as experimentais.
Darner Save ||| Salvamentos do Darner
VIctory Based Runners Save ||| Salvamentos dos runners baseados em VIctory
Darner Mods ||| Mods do Darner
VIctory Based Runners Mods ||| Mods dos runners baseados em VIctory
Works with the Victory based runners. ||| Funciona com os runners baseados em Victory.
No save folder yet. Run a Victory-based runner once; the folder is created automatically. ||| Ainda não há pasta de salvamentos. Execute um runner baseado em Victory uma vez; a pasta é criada automaticamente.
Found automatically: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrada automaticamente: %LOCALAPPDATA%\victory\data\<TITLE_ID>\saves. O title ID é diferente em cada computador, por isso o launcher o procura para você. A pasta não pode ser alterada aqui.
%LOCALAPPDATA%\victory\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\victory\mods. O launcher a cria se estiver faltando. A pasta não pode ser alterada aqui.
Recommended Runners for now ||| Runners recomendados por enquanto
NVIDIA ||| NVIDIA
AMD ||| AMD
•  Darner ||| •  Darner
•  Foxhound ||| •  Foxhound
•  ReVIctory ||| •  ReVIctory
Mods Installer ||| Instalador de mods
ViceX-Darner ||| ViceX-Darner
GitHub ||| GitHub
Check for updates ||| Verificar atualizações
Delete ||| Apagar
Clear all mods ||| Limpar todos os mods
Darner Mods Folder ||| Pasta de mods do Darner
VIctory Based Runners Mods Folder ||| Pasta de mods dos runners baseados em VIctory
Not installed for any runner. ||| Não instalado para nenhum runner.
Warning: the mods listed here are the responsibility of their authors. Check the GitHub page yourself and make sure you trust a mod before you install or update it. This launcher does not check them for safety. ||| Aviso: os mods listados aqui são de responsabilidade de seus autores. Verifique você mesmo a página do GitHub e confirme que confia em um mod antes de instalá-lo ou atualizá-lo. Este launcher não verifica a segurança deles.
Working... ||| Trabalhando...
Check manually added exe ||| Verificar o exe adicionado manualmente
Pick a darner.exe you put in place yourself. It counts as downloaded; its version is shown as unknown. ||| Escolha um darner.exe que você mesmo colocou. Ele conta como baixado; a versão aparece como desconhecida.
Delete everything about darner ||| Apagar tudo sobre o Darner
Deletes darner.exe and the darner folder in %LOCALAPPDATA% (settings, cache, NVIDIA files, saves). ||| Apaga darner.exe e a pasta darner em %LOCALAPPDATA% (configurações, cache, arquivos NVIDIA, saves).
Stop the game before deleting darner. ||| Feche o jogo antes de apagar o darner.
There is nothing to delete yet. Install the runner first. ||| Ainda não há nada para apagar. Instale o runner primeiro.
Wait until darner has finished. ||| Aguarde o darner terminar.
Choose the darner.exe you added yourself ||| Escolha o darner.exe que você adicionou
The file must be darner.exe. ||| O arquivo deve ser darner.exe.
Checking darner.exe against all releases... ||| Verificando darner.exe com todas as versões...
darner.exe is set. Note: game_scarlett_master.exe was not found in that folder; darner must be in the game's folder. ||| darner.exe definido. Observação: game_scarlett_master.exe não foi encontrado nessa pasta; o darner precisa estar na pasta do jogo.
NVIDIA REFLEX ||| NVIDIA REFLEX
On ||| Ligado
On + Boost ||| Ligado + Boost
UPSCALE ||| UPSCALE
SERIES X INPUT (sets the DLSS mode) ||| ENTRADA SERIES X (define o modo DLSS)
SERIES S INPUT (sets the DLSS mode) ||| ENTRADA SERIES S (define o modo DLSS)
SERIES X OUTPUT ||| SAÍDA SERIES X
SERIES S OUTPUT ||| SAÍDA SERIES S
Off (no DLSS) ||| Desligado (sem DLSS)
Off (no DLSS): 1280x720 ||| Desligado (sem DLSS): 1280x720
DLAA: 1920x1080 (not supported on Series S) ||| DLAA: 1920x1080 (não suportado no Series S)
Quality: 1280x720 ||| Qualidade: 1280x720
Balanced: 1113x626 ||| Equilibrado: 1113x626
Performance: 960x540 ||| Desempenho: 960x540
Ultra Performance: 640x360 ||| Ultra desempenho: 640x360
1920x1080 (the game's) ||| 1920x1080 (o do jogo)
2560x1440 (experimental) ||| 2560x1440 (experimental)
3840x2160 (experimental, 8 GB cards may run out of memory) ||| 3840x2160 (experimental, placas de 8 GB podem ficar sem memória)
Needs DLSS on, or FSR 4 as the frame generation type. ||| Precisa de DLSS ativado, ou FSR 4 como tipo de geração de quadros.
Get NVIDIA DLSS files ||| Obter arquivos NVIDIA DLSS
Get AMD FSR files ||| Obter arquivos AMD FSR
Open darner-settings.txt ||| Abrir darner-settings.txt
Preloads the shaders once, for this start only, then launches the game. ||| Pré-carrega os shaders uma vez, só para esta inicialização, e depois abre o jogo.
Downloads: each button opens a window that runs the Darner command (darner get-dlss, or darner get-fsr) and stays open until you close it. ||| Downloads: cada botão abre uma janela que executa o comando do Darner (darner get-dlss ou darner get-fsr) e fica aberta até você fechá-la.
Pipeline / shared cache for Darner ||| Cache de pipeline / compartilhado do Darner
Storage & Cache ||| Armazenamento e cache
Auto Save ||| Salvamento automático
Re-Save ||| Restaurar salvamento
Darner Save folder ||| Pasta de salvamentos do Darner
VIctory Based Runners Save folder ||| Pasta de salvamentos dos runners baseados em VIctory
Saves from the saves folder of the GitHub repository. Install puts the chosen save into Darner, the Victory based runners, or both. ||| Salvamentos da pasta saves do repositório do GitHub. Instalar coloca o salvamento escolhido no Darner, nos runners baseados em VIctory ou em ambos.
Controls and display ||| Controles e tela
Performance (advanced) ||| Desempenho (avançado)
FPS and stats position ||| Posição de FPS e estatísticas
Which corner the frame-rate line and the stats panel sit in. Pick one where they do not cover the game's own display, such as health (top left) or cash and ammo (top right). ||| O canto onde ficam a linha de FPS e o painel de estatísticas. Escolha um que não cubra os indicadores do jogo, como a vida (canto superior esquerdo) ou dinheiro e munição (canto superior direito).
Top left ||| Canto superior esquerdo
Top right ||| Canto superior direito
Bottom left ||| Canto inferior esquerdo
Bottom right ||| Canto inferior direito
Stats panel transparency ||| Transparência do painel de estatísticas
How see-through the stats panel is. ||| O quanto o painel de estatísticas é transparente.
HDR (turn on Windows HDR first) ||| HDR (ative primeiro o HDR do Windows)
On: The game renders HDR for your screen's brightness. Off: SDR, as before. ||| Ligado: o jogo renderiza HDR conforme o brilho da tela. Desligado: SDR, como antes.
Map key speed ||| Velocidade das teclas no mapa
How far the keys push the stick in the map and menus, so WASD moves the selection slower. 1 is full speed, as the game has it. On foot keys are not changed. ||| Quanto as teclas empurram o analógico no mapa e nos menus, então o WASD move a seleção mais devagar. 1 é a velocidade total do jogo. As teclas a pé não mudam.
0.5 (default) ||| 0,5 (padrão)
1 (full) ||| 1 (total)
Skip intro videos ||| Pular vídeos de introdução
On: Skips the logos and intro videos at the start. Videos during play still play. ||| Ligado: pula os logotipos e vídeos de introdução no início. Os vídeos durante o jogo continuam sendo reproduzidos.
Sharpen amount ||| Quantidade de nitidez
Sharpens the picture DLSS makes, before the interface is drawn. Higher is sharper. Only with DLSS on. ||| Deixa mais nítida a imagem que o DLSS gera, antes de desenhar a interface. Valor maior é mais nítido. Somente com DLSS ligado.
Sharpener ||| Sharpener
NIS follows edges. CAS sharpens fine texture too. CAS only works on a picture of 8-bit colour; else NIS. ||| NIS segue as bordas. CAS também deixa nítidas as texturas finas. CAS só funciona com imagem de cor de 8 bits; caso contrário, NIS.
Texture LOD bias ||| Viés de LOD de texturas
A texture level-of-detail bias added to the samplers the game makes. OFF is the game's own. ||| Um viés de nível de detalhe de textura somado aos amostradores do jogo. OFF é o valor do próprio jogo.
AUTO (DLSS) ||| AUTO (DLSS)
AUTO SOFT ||| AUTO SUAVE
Card reads game memory ||| A placa lê a memória do jogo
On: The card reads parts of the game memory where they are, not a copy. Less PC memory. May be slower or not work with every card. Off: copies, as before. ||| Ligado: a placa lê partes da memória do jogo onde elas estão, sem copiar. Menos memória do PC. Pode ser mais lento ou não funcionar com todas as placas. Desligado: cópias, como antes.
Off (copies) ||| Desligado (cópias)
Part ||| Parcial
Part and buffers ||| Parcial e buffers
World Smith Trainer VI ||| World Smith Trainer VI
Install worldsmith.dll into: ||| Instalar worldsmith.dll em:
Choose at least one runner. ||| Escolha pelo menos um runner.
WARNING: This warning applies to ALL mods in this list. The mods are the responsibility of their authors. Check each mod's GitHub page yourself and make sure you trust it before you install it. ||| AVISO: este aviso vale para TODOS os mods desta lista. Os mods são de responsabilidade de seus autores. Verifique você mesmo a página do GitHub de cada mod e confirme que confia nele antes de instalá-lo.
1. Get ReVIctory ||| 1. Obter ReVIctory
Launch ReVIctory ||| Iniciar ReVIctory
Running... ||| Em execução...
Choose a ReVIctory release to download: ||| Escolha uma versão do ReVIctory para baixar:
Install downloads victory.exe into your Game Folder (set in Settings). Launch Game starts it; Stop Game ends it. ||| Install baixa o victory.exe na sua Pasta do jogo (em Configurações). Iniciar jogo o inicia; Parar jogo o encerra.
Set the Game Folder in Settings first. victory.exe is downloaded into it. ||| Defina primeiro a Pasta do jogo em Configurações. O victory.exe será baixado nela.
Delete victory.exe in folder ||| Excluir victory.exe na pasta
Delete everything about ReVIctory ||| Excluir tudo sobre o ReVIctory
ASPECT RATIO (Series X 1440p picture) ||| PROPORÇÃO (imagem 1440p Series X)
1.5. Get Community Fix ||| 1.5. Obter o Community Fix
3. Game settings ||| 3. Configurações do jogo
A community patch/fix for larp.exe, but it is not required. When you update the runner normally, you need to apply this patch again. ||| Um patch/fix da comunidade para o larp.exe, mas não é obrigatório. Ao atualizar o runner normalmente, é preciso aplicar este patch de novo.
(Patch applied) ||| (Patch aplicado)
(Not applied, but not required) ||| (Não aplicado, mas não é obrigatório)
Install V ||| Instalar V
Delete Community fix ||| Excluir o Community Fix
Change game folder ||| Alterar pasta do jogo
Change folder ||| Alterar pasta
Pick the game folder. It is also the Game Folder in Settings, and game-dir.txt is rewritten with it. ||| Escolha a pasta do jogo. Ela também é a Game Folder nas Configurações, e o game-dir.txt é reescrito com ela.
Choose the game folder ||| Escolha a pasta do jogo
Choose a fix release (newest first): ||| Escolha uma versão do fix (mais recentes primeiro):
Choose a CNF release to download: ||| Escolha uma versão do CNF para baixar:
Download the normal runner first: 1. Get the runner. ||| Baixe primeiro o runner normal: 1. Obter o runner.
Not applied yet. Click Install V. ||| Ainda não aplicado. Clique em Instalar V.
Puts back the normal larp.exe (larp-original.exe). Works only while the fix is applied. ||| Restaura o larp.exe normal (larp-original.exe). Funciona só enquanto o fix estiver aplicado.
Launch options could not be opened ({0}). Changes will not be saved until the launcher is restarted. ||| Não foi possível abrir as opções de inicialização ({0}). As alterações não serão salvas até o launcher ser reiniciado.
Launch options could not be read ({0}). Changes will not be saved until the launcher is restarted. ||| Não foi possível ler as opções de inicialização ({0}). As alterações não serão salvas até o launcher ser reiniciado.
Launch options could not be read ({0}). The file was kept as {1}. ||| Não foi possível ler as opções de inicialização ({0}). O arquivo foi mantido como {1}.
The launch options file was damaged; it was kept as {0} and rewritten. ||| O arquivo de opções de inicialização estava danificado; foi mantido como {0} e reescrito.
Unknown error ||| Erro desconhecido
2x ||| 2x
3x ||| 3x
4x ||| 4x
5x ||| 5x
1920x1080 (DLAA) ||| 1920x1080 (DLAA)
Memory ||| Memória
Tools ||| Ferramentas
Keyboard ||| Teclado
Gamepad ||| Controle
DualSense (native) ||| DualSense (nativo)
Left out ||| Desativado
Run (slower, smears) ||| Executar (mais lento, borrado)
Every frame ||| Todo quadro
Every 4 frames ||| A cada 4 quadros
0% (off) ||| 0% (desligado)
10% ||| 10%
20% ||| 20%
30% ||| 30%
40% ||| 40%
50% ||| 50%
60% ||| 60%
70% ||| 70%
80% ||| 80%
90% ||| 90%
100% (max) ||| 100% (máx.)
1 (off) ||| 1 (desligado)
0 (off) ||| 0 (desligado)
Saved in {0}. FoxHound reads them when it starts. Keys this page does not show are kept as they are. ||| Guardado em {0}. O FoxHound os lê ao iniciar. As chaves que esta página não mostra são mantidas como estão.
No FoxHound settings yet. Run Foxhound.exe once and choose its game folder; then these settings appear here. ||| Ainda não há configurações do FoxHound. Execute o Foxhound.exe uma vez e escolha a pasta do jogo; então essas configurações aparecerão aqui.
GPU: AMD ||| GPU: AMD
GPU: Nvidia ||| GPU: Nvidia
GitHub ↗ ||| GitHub ↗
•  CNF ||| •  CNF
Your current save was kept in a backup folder called saves.old, next to the saves folder, for: {0}. ||| Seu save atual foi mantido em uma pasta de backup chamada saves.old, ao lado da pasta de saves, para: {0}.
This backup stays the same from now on, however often you install. To bring your current save back, press Re-Save. ||| Este backup permanece o mesmo daqui em diante, não importa quantas vezes você instale. Para trazer seu save atual de volta, pressione Re-Save.
VIctory Based Runners ||| Runners baseados em VIctory
There is no victory.exe to delete yet. Install the runner first. ||| Ainda não há victory.exe para excluir. Instale o runner primeiro.
{0} is not in the CNF folder. Install CNF again. ||| {0} não está na pasta do CNF. Instale o CNF novamente.
Delete everything in the mods folder of {0}? ||| Excluir tudo na pasta de mods de {0}?
Some files could not be deleted: ||| Alguns arquivos não puderam ser excluídos:
Frame-rate cap ||| Limite de quadros
Upscaler ||| Upscaler
Upscaler mode ||| Modo do upscaler
Upscaler sharpening ||| Nitidez do upscaler
Frame generator ||| Gerador de quadros
Texture detail ||| Detalhe das texturas
Render scale (title's) ||| Escala de renderização (do jogo)
Temporal anti-aliasing ||| Anti-serrilhado temporal
Motion blur ||| Desfoque de movimento
Motion blur limit ||| Limite do desfoque de movimento
Motion blur scale ||| Escala do desfoque de movimento
Gamma ||| Gama
Sync interval ||| Intervalo de sincronização
Desired frame rate ||| Taxa de quadros desejada
Sun shadow quality ||| Qualidade das sombras do sol
Global illumination quality ||| Qualidade da iluminação global
Graphics quality preset ||| Predefinição de qualidade gráfica
Lighting quality ||| Qualidade da iluminação
Local shadow quality ||| Qualidade das sombras locais
Mirror quality ||| Qualidade dos espelhos
Particle quality ||| Qualidade das partículas
Reflection quality ||| Qualidade dos reflexos
Subsurface scattering ||| Dispersão subsuperficial
Tessellation ||| Tesselação
Texture quality ||| Qualidade das texturas
Volumetrics quality ||| Qualidade dos volumétricos
Water quality ||| Qualidade da água
Asynchronous compute ||| Computação assíncrona
Light through thin surfaces ||| Luz através de superfícies finas
Ray-tracing structure quality ||| Qualidade das estruturas de ray tracing
Damage models ||| Modelos de dano
Decal quality ||| Qualidade dos decalques
Decoration texture shift ||| Deslocamento das texturas de decoração
Deep surface quality ||| Qualidade de superfícies profundas
Sun screen-space shadows ||| Sombras do sol em espaço de tela
Fur display quality ||| Qualidade de exibição do pelo
Grass detail distance ||| Distância de detalhe da grama
Hair memory budget ||| Orçamento de memória do cabelo
Hair simulation quality ||| Qualidade da simulação do cabelo
Object detail distance ||| Distância de detalhe dos objetos
Texture distance, all ||| Distância das texturas, todas
Texture distance, high mat ||| Distância de texturas, material alto
Texture distance, medium mat ||| Distância de texturas, material médio
Texture distance, low mat ||| Distância de texturas, material baixo
Texture distance, buildings ||| Distância de texturas, edifícios
Texture distance, objects ||| Distância de texturas, objetos
Texture distance, HD models ||| Distância de texturas, modelos HD
Texture distance, lone HD ||| Distância de texturas, HD isolado
Texture distance, distant ||| Distância de texturas, distante
Texture distance, far 1 ||| Distância de texturas, distante 1
Texture distance, far 2 ||| Distância de texturas, distante 2
Texture distance, far 3 ||| Distância de texturas, distante 3
Texture distance, far 4 ||| Distância de texturas, distante 4
Small object cull size ||| Tamanho de descarte de objetos pequenos
Texture upgrades a frame ||| Melhorias de textura por quadro
Texture streaming quality ||| Qualidade do streaming de texturas
Lens flare resolution shift ||| Deslocamento de resolução do lens flare
People texture limit ||| Limite de texturas de pessoas
People props texture limit ||| Limite de texturas dos acessórios de pessoas
Parallax occlusion quality ||| Qualidade da oclusão por paralaxe
Ray-traced sun shadows ||| Sombras do sol com ray tracing
Ray-traced local shadows ||| Sombras locais com ray tracing
Ray-traced distant lights ||| Luzes distantes com ray tracing
Ray-traced moving shadows ||| Sombras em movimento com ray tracing
See-through shadow quality ||| Qualidade das sombras de superfícies translúcidas
Tinted see-through shadows ||| Sombras tingidas de superfícies translúcidas
Grass shadows ||| Sombras da grama
Long shadows ||| Sombras longas
Particle shadows ||| Sombras das partículas
Soft shadows ||| Sombras suaves
Sharpening strength (adv.) ||| Força de nitidez (avançado)
Screen-space samples ||| Amostras em espaço de tela
Transfer queues ||| Filas de transferência
Tree quality ||| Qualidade das árvores
Tree tessellation ||| Tesselação das árvores
Imposter quality ||| Qualidade dos impostores
Vehicle detail bias ||| Viés de detalhe dos veículos
Vehicle texture limit ||| Limite de texturas dos veículos
High-detail vehicles ||| Veículos de alto detalhe
Volumetric lighting quality ||| Qualidade da iluminação volumétrica
Volumetric full resolution ||| Volumétricos em resolução total
Water lighting quality ||| Qualidade da iluminação da água
Water reflection width ||| Largura do reflexo da água
Water reflection height ||| Altura do reflexo da água
Water screen-space reflection ||| Reflexo da água em espaço de tela
Water simulation quality ||| Qualidade da simulação da água
Water wave simulation ||| Simulação de ondas da água
Water tessellation ||| Tesselação da água
Weapon texture limit ||| Limite de texturas das armas
Height-map shadow quality ||| Qualidade das sombras de mapa de altura
Map multisampling ||| Multiamostragem do mapa
Variable-rate shading ||| Sombreamento de taxa variável
Time-of-day quality ||| Qualidade do ciclo dia/noite
Texture level bias ||| Viés de nível de textura
Output size the title renders at: its window, its back buffers and the targets sized from the output (the render size is a part of it). Takes effect at the next start (the title makes its window and back buffers at this size once, at start). ||| Tamanho de saída em que o jogo renderiza: sua janela, seus buffers traseiros e os alvos dimensionados pela saída (o tamanho de renderização faz parte dele). Tem efeito na próxima inicialização (o jogo cria a janela e os buffers traseiros nesse tamanho uma vez, ao iniciar).
Frames a second the title aims for: the frame interval it asks for and the least step of its game clock. Takes effect at once. ||| Quadros por segundo que o jogo busca: o intervalo de quadros que ele pede e o menor passo do seu relógio de jogo. Tem efeito imediato.
What upscales the picture: NVIDIA DLSS, or AMD FSR (FSR 4 on the AMD cards that have it, else FSR 3.1), in place of the title's own, which renders at two thirds of the output size (off). Takes effect at once: the title makes its renderer's resources again. ||| O que faz o upscale da imagem: NVIDIA DLSS ou AMD FSR (FSR 4 nas placas AMD que o suportam, senão FSR 3.1), no lugar do próprio do jogo, que renderiza em dois terços do tamanho de saída (desligado). Tem efeito imediato: o jogo recria seus recursos de renderização.
Render size while DLSS or FSR upscales, each side as a part of the output's: quality 0.667, balanced 0.58, performance 0.5, ultra performance 0.333, to the nearest multiple of 16 pixels. Takes effect at once: the title makes its renderer's resources again. ||| Tamanho de renderização durante o upscale DLSS ou FSR, cada lado como parte da saída: qualidade 0,667, equilibrado 0,58, desempenho 0,5, desempenho ultra 0,333, arredondado ao múltiplo de 16 pixels mais próximo. Tem efeito imediato: o jogo recria seus recursos de renderização.
Sharpening of the upscaled picture: FSR's own under FSR, NVIDIA Image Scaling's under DLSS, none with the title's own upscaler. The title's own sharpening never runs with an upscaler. Takes effect at once. ||| Nitidez da imagem ampliada: a do FSR com FSR, a do NVIDIA Image Scaling com DLSS, nenhuma com o upscaler do jogo. A nitidez do próprio jogo nunca roda com um upscaler. Tem efeito imediato.
Pictures generated between the title's frames: one, two or three to each (2x to 4x; FSR makes one). Needs DLSS or FSR upscaling. Takes effect at once. ||| Imagens geradas entre os quadros do jogo: uma, duas ou três para cada (2x a 4x; o FSR gera uma). Precisa de upscale DLSS ou FSR. Tem efeito imediato.
What generates the pictures between the title's frames: NVIDIA DLSS frame generation, or AMD FSR's. Either works with either upscaler. Takes effect at once. ||| O que gera os quadros entre os do jogo: a geração de quadros do NVIDIA DLSS ou a do AMD FSR. Qualquer uma funciona com qualquer upscaler. Tem efeito imediato.
The driver starts each frame's game tick as late as the card can take the frame, so what the pad does shows sooner. Boost also holds the card at its highest clock. NVIDIA cards. Takes effect at once. ||| O driver inicia o tick do jogo de cada quadro o mais tarde possível para a placa, então o que o controle faz aparece mais cedo. O Boost também mantém a placa no clock mais alto. Placas NVIDIA. Tem efeito imediato.
Streamed textures one or two levels coarser than the title asks for, at every distance: each level down takes about three quarters off the nearest textures' memory on the card. For a card whose memory fills (the VRAM row of the panel, F9). Takes effect at once. ||| Texturas em streaming um ou dois níveis mais grossas do que o jogo pede, em qualquer distância: cada nível a menos tira cerca de três quartos da memória das texturas mais próximas na placa. Para uma placa cuja memória enche (a linha VRAM do painel, F9). Tem efeito imediato.
The title's temporal anti-aliasing: 0 turns it off, above 0 on (1 is the title's default). Takes effect at once: the title makes its renderer's resources again. ||| O anti-serrilhado temporal do jogo: 0 desliga, acima de 0 liga (1 é o padrão do jogo). Tem efeito imediato: o jogo recria seus recursos de renderização.
Longest blur, the limit of the motion blur's length (the title's default is 16). Takes effect at once. ||| Desfoque mais longo, o limite do comprimento do desfoque de movimento (o padrão do jogo é 16). Tem efeito imediato.
Strength of the motion blur, a factor on its length (the title's default is 1). Takes effect at once. ||| Força do desfoque de movimento, um fator sobre seu comprimento (o padrão do jogo é 1). Tem efeito imediato.
Display refreshes a frame; it sets the frame rate only while the frame-rate cap is 0. Takes effect at once: the title makes its renderer's resources again. ||| A taxa de atualização da tela define um quadro; ela só define a taxa de quadros enquanto o limite de quadros for 0. Tem efeito imediato: o jogo recria seus recursos de renderização.
Quality of the sun's shadows. Takes effect at once: the title makes its renderer's resources again. ||| Qualidade das sombras do sol. Tem efeito imediato: o jogo recria seus recursos de renderização.
Quality of the global illumination. Takes effect at once: the title makes its renderer's resources again. ||| Qualidade da iluminação global. Tem efeito imediato: o jogo recria seus recursos de renderização.
The title's graphics preset number; no reader of it was found. Takes effect at once. ||| Número de predefinição gráfica do jogo; nenhum leitor dele foi encontrado. Tem efeito imediato.
Quality of the lighting. Takes effect at once. ||| Qualidade da iluminação. Tem efeito imediato.
Quality of mirror reflections. Takes effect at once: the title makes its renderer's resources again. ||| Qualidade dos reflexos de espelho. Tem efeito imediato: o jogo recria seus recursos de renderização.
Quality of particles. Takes effect at once. ||| Qualidade das partículas. Tem efeito imediato.
Quality of reflections. Takes effect at once: the title makes its renderer's resources again. ||| Qualidade dos reflexos. Tem efeito imediato: o jogo recria seus recursos de renderização.
Quality of subsurface scattering (skin and the like). Takes effect at once: the title makes its renderer's resources again. ||| Qualidade da dispersão subsuperficial (pele e similares). Tem efeito imediato: o jogo recria seus recursos de renderização.
Tessellation level. Takes effect at once. ||| Nível de tesselação. Tem efeito imediato.
Texture quality; no reader of it was found. Takes effect at once. ||| Qualidade das texturas; nenhum leitor dela foi encontrado. Tem efeito imediato.
Quality of volumetric effects (fog, light shafts). Takes effect at once. ||| Qualidade dos efeitos volumétricos (névoa, raios de luz). Tem efeito imediato.
Quality of water. Takes effect at once. ||| Qualidade da água. Tem efeito imediato.
Quality of light through thin surfaces (leaves, cloth). Takes effect at once. ||| Qualidade da luz através de superfícies finas (folhas, tecidos). Tem efeito imediato.
Quality of the ray-tracing structures. Takes effect at once. ||| Qualidade das estruturas de ray tracing. Tem efeito imediato.
Damage models of vehicles and objects. Takes effect at once. ||| Modelos de dano de veículos e objetos. Tem efeito imediato.
Quality of decals. Takes effect at once. ||| Qualidade dos decalques. Tem efeito imediato.
Quality of deep surfaces (snow, mud, sand that deforms). Takes effect at once: the title makes its renderer's resources again. ||| Qualidade das superfícies profundas (neve, lama, areia que se deforma). Tem efeito imediato: o jogo recria seus recursos de renderização.
Quality of the sun's screen-space shadows. Takes effect at once. ||| Qualidade das sombras do sol em espaço de tela. Tem efeito imediato.
Quality of fur. Takes effect at once. ||| Qualidade do pelo. Tem efeito imediato.
Distance scale of grass detail. Takes effect at once. ||| Escala de distância do detalhe da grama. Tem efeito imediato.
Memory budget of hair on the card. Takes effect at once. ||| Orçamento de memória do cabelo na placa. Tem efeito imediato.
Quality of the hair simulation. Takes effect at once. ||| Qualidade da simulação do cabelo. Tem efeito imediato.
Distance scale of object detail. Takes effect at once. ||| Escala de distância do detalhe dos objetos. Tem efeito imediato.
Size under which small objects are not drawn. Takes effect at once. ||| Tamanho abaixo do qual objetos pequenos não são desenhados. Tem efeito imediato.
Quality of texture streaming. Takes effect at once. ||| Qualidade do streaming de texturas. Tem efeito imediato.
Quality of parallax occlusion mapping. Takes effect at once. ||| Qualidade do mapeamento de oclusão por paralaxe. Tem efeito imediato.
Ray-traced shadows of the sun. Takes effect at once. ||| Sombras do sol com ray tracing. Tem efeito imediato.
Ray-traced shadows of local lights. Takes effect at once. ||| Sombras de luzes locais com ray tracing. Tem efeito imediato.
Ray-traced shadows of distant lights. Takes effect at once. ||| Sombras de luzes distantes com ray tracing. Tem efeito imediato.
Ray-traced shadows of moving objects. Takes effect at once. ||| Sombras de objetos em movimento com ray tracing. Tem efeito imediato.
Quality of shadows of see-through surfaces. Takes effect at once. ||| Qualidade das sombras de superfícies translúcidas. Tem efeito imediato.
Tinted shadows of see-through surfaces. Takes effect at once. ||| Sombras coloridas de superfícies translúcidas. Tem efeito imediato.
Quality of grass shadows. Takes effect at once. ||| Qualidade das sombras da grama. Tem efeito imediato.
Long shadows. Takes effect at once. ||| Sombras longas. Tem efeito imediato.
Shadows of particles. Takes effect at once. ||| Sombras das partículas. Tem efeito imediato.
Soft shadows. Takes effect at once: the title makes its renderer's resources again. ||| Sombras suaves. Tem efeito imediato: o jogo recria seus recursos de renderização.
Samples of the screen-space reflection and occlusion. Takes effect at once. ||| Amostras da reflexão e oclusão em espaço de tela. Tem efeito imediato.
Quality of trees. Takes effect at once. ||| Qualidade das árvores. Tem efeito imediato.
Tessellation of trees. Takes effect at once. ||| Tesselação das árvores. Tem efeito imediato.
Quality of imposters (flat stand-ins for distant objects). Takes effect at once. ||| Qualidade dos impostores (substitutos planos de objetos distantes). Tem efeito imediato.
Detail bias of vehicles. Takes effect at once. ||| Viés de detalhe dos veículos. Tem efeito imediato.
Quality of the lighting of volumetric effects. Takes effect at once: the title makes its renderer's resources again. ||| Qualidade da iluminação dos efeitos volumétricos. Tem efeito imediato: o jogo recria seus recursos de renderização.
Quality of the lighting of water. Takes effect at once: the title makes its renderer's resources again. ||| Qualidade da iluminação da água. Tem efeito imediato: o jogo recria seus recursos de renderização.
Width of the water reflection. Takes effect at once. ||| Largura do reflexo da água. Tem efeito imediato.
Height of the water reflection. Takes effect at once. ||| Altura do reflexo da água. Tem efeito imediato.
Screen-space reflections on water. Takes effect at once. ||| Reflexos em espaço de tela na água. Tem efeito imediato.
Quality of the water simulation. Takes effect at once: the title makes its renderer's resources again. ||| Qualidade da simulação da água. Tem efeito imediato: o jogo recria seus recursos de renderização.
Quality of the water surface wave simulation. Takes effect at once. ||| Qualidade da simulação de ondas na superfície da água. Tem efeito imediato.
Tessellation of water. Takes effect at once. ||| Tesselação da água. Tem efeito imediato.
Quality of the world height-map shadows. Takes effect at once. ||| Qualidade das sombras do mapa de altura do mundo. Tem efeito imediato.
Multisampling of the map. Takes effect at once. ||| Multiamostragem do mapa. Tem efeito imediato.
Variable-rate shading. Takes effect at once. ||| Sombreamento de taxa variável. Tem efeito imediato.
Quality of the time-of-day effects. Takes effect at once. ||| Qualidade dos efeitos do ciclo dia/noite. Tem efeito imediato.
Texture level bias added by hand (below 0 sharper, above 0 blurrier). Takes effect at once. ||| Viés de nível de textura adicionado manualmente (abaixo de 0 mais nítido, acima de 0 mais borrado). Tem efeito imediato.
Screen effects ||| Efeitos de tela
Vignette ||| Vinheta
The picture's own vignette. Off removes it. On is the game's own. Needs a restart. ||| A vinheta própria da imagem. Desligado a remove. Ligado é a do jogo. Precisa reiniciar.
Aim and speed vignette ||| Vinheta de mira e velocidade
The darker vignette when aiming or moving fast. Off removes it; the exposure metering then stays as it is in those moments. On is the game's own. Needs a restart. ||| A vinheta mais escura ao mirar ou se mover rápido. Desligado a remove; a medição de exposição fica como está nesses momentos. Ligado é a do jogo. Precisa reiniciar.
Dark screen edges ||| Bordas escuras da tela
The darkening at the top, bottom and sides. Off removes it. On is the game's own. Needs a restart. ||| O escurecimento no topo, na base e nas laterais. Desligado o remove. Ligado é o do jogo. Precisa reiniciar.
Screen overlay ||| Sobreposição de tela
The full-screen texture over the picture. Off removes it. On is the game's own. Needs a restart. ||| A textura de tela cheia sobre a imagem. Desligado a remove. Ligado é a do jogo. Precisa reiniciar.
Lens flare ||| Lens flare
Lens flare. Off removes it. Patches the 1.0.2.1 executable; another build is left alone. On is the game's own. Needs a restart. ||| Lens flare. Desligado o remove. Altera o executável 1.0.2.1; outra versão fica intacta. Ligado é o do jogo. Precisa reiniciar.
Depth of field ||| Profundidade de campo
The blur of what is nearer or farther than the focus. Off removes it. On is the game's own. Needs a restart. ||| O desfoque do que está mais perto ou mais longe que o foco. Desligado o remove. Ligado é o do jogo. Precisa reiniciar.
The ray tracing of the game: Light, shadows, reflections. Off: Light estimate stands in. Software: The game's own ray tracing, slower and needs more card memory. Hardware: Its rays run on the ray tracing cores of the card. A trial. ||| Ray tracing do jogo: luz, sombras, reflexos. Desligado: a estimativa de luz assume. Software: o ray tracing do próprio jogo, mais lento e precisa de mais memória da placa. Hardware: os raios rodam nos núcleos de ray tracing da placa. Um teste.
Hardware ||| Hardware
Software ||| Software
Installing {0}... ||| Instalando {0}...
{0} = {1} written to settings.ini. ||| {0} = {1} gravado em settings.ini.
Installed for: {0} ||| Instalado para: {0}
Update available: {0} ||| Atualização disponível: {0}
Latest version: {0} ||| Última versão: {0}
Up to date ({0}). ||| Atualizado ({0}).
Installed: {0}. Update available: {1}. ||| Instalado: {0}. Atualização disponível: {1}.
Installed: {0} (up to date). ||| Instalado: {0} (atualizado).
Latest release: {0}. Click Install to download it. ||| Última versão: {0}. Clique em Instalar para baixá-la.
Input: {0} ||| Entrada: {0}
Output: {0} ||| Saída: {0}
■  Stop Game ||| ■  Parar jogo
Updated ||| Atualizado
Updated: {0} ||| Atualizado: {0}
1 level down ||| 1 nível abaixo
2 levels down ||| 2 níveis abaixo
boost ||| boost
full ||| completo
ultra ||| ultra
{0}  (experimental) ||| {0}  (experimental)
Cleared. This Custom Runner's buttons are disabled until a GitHub URL is set. ||| Limpo. Os botões deste runner personalizado ficam desativados até definir uma URL do GitHub.
Saved: {0} ||| Salvo: {0}
This runner has no console selection. ||| Este runner não tem seleção de console.
the latest release has no darner.exe. ||| a última versão não tem darner.exe.
the latest release has no {0}. ||| a última versão não tem {0}.
the latest release has no {0}. Use the Releases page. ||| a última versão não tem {0}. Use a página de versões.
Foxhound.exe was not found in the zip. ||| Foxhound.exe não foi encontrado no zip.
Installed in {0} ||| Instalado em {0}
The installed version is unknown. Latest release: {0}. Click Install to get it. ||| A versão instalada é desconhecida. Última versão: {0}. Clique em Instalar para obtê-la.
Add variable ||| Adicionar variável
No GitHub URL set yet. Set it in Custom Runners above. ||| Nenhuma URL do GitHub definida ainda. Defina-a em Runners personalizados acima.
Exe runs ||| O exe roda
First frame ||| Primeiro quadro
Main menu ||| Menu principal
In the world ||| No mundo
Playable ||| Jogável
Complete ||| Completo
Groundwork ||| Trabalho preliminar
RT on ||| RT ativado
RT off ||| RT desativado
{n0} testers · {n1} with evidence ||| {n0} testadores · {n1} com evidências
All files ||| Todos os arquivos
1080p class: Series S (lightest) ||| Classe 1080p: Series S (a mais leve)
1440p: Series X (tested) ||| 1440p: Series X (testado)
4K: Series X profile ||| 4K: perfil da Series X
Fullscreen (borderless) ||| Tela cheia (sem bordas)
Borderless window ||| Janela sem bordas
Window with a title bar ||| Janela com barra de título
30 fps (the title's own) ||| 30 fps (o próprio do jogo)
60 fps (experimental) ||| 60 fps (experimental)
Detail on demand ||| Detalhe sob demanda
All detail loaded ||| Todo o detalhe carregado
Normal ||| Normal
Above normal ||| Acima do normal
Profile 1 ||| Perfil 1
Profile 2 ||| Perfil 2
Profile 3 ||| Perfil 3
Profile 4 ||| Perfil 4
The title's own render size as a part of the output size; while DLSS or FSR upscales its size is used instead. Takes effect at once: the title makes its renderer's resources again. ||| O tamanho de renderização próprio do jogo como parte do tamanho de saída; enquanto DLSS ou FSR ampliam, usa-se o tamanho dele. Tem efeito imediato: o jogo recria seus recursos de renderização.
Quality of the shadows of local lights. Takes effect at once: the title makes its renderer's resources again. ||| Qualidade das sombras das luzes locais. Tem efeito imediato: o jogo recria seus recursos de renderização.
Lets the title run work on its asynchronous compute queue. Takes effect at once. ||| Permite que o jogo execute trabalho em sua fila de computação assíncrona. Tem efeito imediato.
Resolution of decoration textures, as a power-of-two shift down. Takes effect at once: the title makes its renderer's resources again. ||| Resolução das texturas de decoração, como deslocamento de potência de dois para baixo. Tem efeito imediato: o jogo recria seus recursos de renderização.
Texture detail distance scale, all textures. Takes effect at once. ||| Escala de distância do detalhe de texturas, todas as texturas. Tem efeito imediato.
Texture detail distance scale, high-detail materials. Takes effect at once. ||| Escala de distância do detalhe de texturas, materiais de alto detalhe. Tem efeito imediato.
Texture detail distance scale, medium-detail materials. Takes effect at once. ||| Escala de distância do detalhe de texturas, materiais de detalhe médio. Tem efeito imediato.
Texture detail distance scale, low-detail materials. Takes effect at once. ||| Escala de distância do detalhe de texturas, materiais de baixo detalhe. Tem efeito imediato.
Texture detail distance scale, buildings. Takes effect at once. ||| Escala de distância do detalhe de texturas, edifícios. Tem efeito imediato.
Texture detail distance scale, objects. Takes effect at once. ||| Escala de distância do detalhe de texturas, objetos. Tem efeito imediato.
Texture detail distance scale, high-detail models. Takes effect at once. ||| Escala de distância do detalhe de texturas, modelos de alto detalhe. Tem efeito imediato.
Texture detail distance scale, high-detail models without a parent. Takes effect at once. ||| Escala de distância do detalhe de texturas, modelos de alto detalhe sem pai. Tem efeito imediato.
Texture detail distance scale, distant models. Takes effect at once. ||| Escala de distância do detalhe de texturas, modelos distantes. Tem efeito imediato.
Texture detail distance scale, far models, level 1. Takes effect at once. ||| Escala de distância do detalhe de texturas, modelos distantes, nível 1. Tem efeito imediato.
Texture detail distance scale, far models, level 2. Takes effect at once. ||| Escala de distância do detalhe de texturas, modelos distantes, nível 2. Tem efeito imediato.
Texture detail distance scale, far models, level 3. Takes effect at once. ||| Escala de distância do detalhe de texturas, modelos distantes, nível 3. Tem efeito imediato.
Texture detail distance scale, far models, level 4. Takes effect at once. ||| Escala de distância do detalhe de texturas, modelos distantes, nível 4. Tem efeito imediato.
Texture detail upgrades the streamer makes a frame at most. Takes effect at once. ||| Melhorias de detalhe de textura que o streamer faz no máximo por quadro. Tem efeito imediato.
Resolution of lens flares, as a power-of-two division of the screen. Takes effect at once. ||| Resolução dos lens flares, como divisão de potência de dois da tela. Tem efeito imediato.
Highest texture quality of people. Takes effect at once. ||| Qualidade máxima de textura das pessoas. Tem efeito imediato.
Highest texture quality of people's props. Takes effect at once. ||| Qualidade máxima de textura dos acessórios das pessoas. Tem efeito imediato.
Lets the title use its transfer queues. Takes effect at once. ||| Permite que o jogo use suas filas de transferência. Tem efeito imediato.
Highest texture quality of vehicles. Takes effect at once. ||| Qualidade máxima de textura dos veículos. Tem efeito imediato.
Vehicles in high detail at once. Takes effect at once. ||| Veículos em alto detalhe ao mesmo tempo. Tem efeito imediato.
Ray marching of volumetric effects at an unclamped resolution. Takes effect at once: the title makes its renderer's resources again. ||| Ray marching dos efeitos volumétricos em resolução não limitada. Tem efeito imediato: o jogo recria seus recursos de renderização.
Highest texture quality of weapons. Takes effect at once. ||| Qualidade máxima de textura das armas. Tem efeito imediato.
  by ReTerryDavis ||| por ReTerryDavis
  by readmet3xt-lab ||| por readmet3xt-lab
  by recklessfish ||| por recklessfish
Top 10 of The race, from  ||| Top 10 do The race, de
The title's motion blur. Takes effect at once: the title makes its renderer's resources again. ||| Desfoque de movimento do jogo. Tem efeito imediato: o jogo recria seus recursos de renderização.
The picture's gamma, 2.4 at the title's default of 15 (gamma x 0.0533 + 1.6). Takes effect at once. ||| Gama da imagem, 2,4 no padrão do jogo de 15 (gamma x 0,0533 + 1,6). Tem efeito imediato.
A frame rate the title keeps beside the cap; no reader of it was found. Takes effect at once. ||| Taxa de quadros que o jogo mantém junto ao limite; nenhum leitor foi encontrado. Tem efeito imediato.
A second sharpening strength, of the advanced part; no reader of it was found. Takes effect at once. ||| Uma segunda força de nitidez, da parte avançada; nenhum leitor foi encontrado. Tem efeito imediato.
Installed in {0} (release {1}) ||| Instalado em {0} (versão {1})
Only Install "Update" if you have a full build! ||| Instale "Update" somente se você tiver uma versão completa!
Export/Import Save ||| Exportar/Importar save
Export Save ||| Exportar save
Import Save ||| Importar save
Choose the runner whose save you want to export. ||| Escolha o runner cujo save você quer exportar.
No installed runner has a saves folder yet. ||| Nenhum runner instalado tem uma pasta de saves ainda.
Exported {0}. ||| {0} exportado.
Do not select a sub-folder or a parent folder of the saves folder. You must select the saves folder itself. ||| Não selecione uma subpasta nem uma pasta superior da pasta de saves. Você deve selecionar a própria pasta de saves.
Name this save ||| Nomear este save
Give the save a name: ||| Dê um nome ao save:
A save with this name already exists. ||| Já existe um save com este nome.
Imported {0}. ||| {0} importado.
Export failed: {0} ||| Falha na exportação: {0}
Import failed: {0} ||| Falha na importação: {0}
The folder must be named "saves". Choose the saves folder itself. ||| A pasta deve se chamar "saves". Escolha a própria pasta de saves.
The name contains characters that are not allowed in a file name. ||| O nome contém caracteres não permitidos em nomes de arquivo.
Choose folder ||| Escolher pasta
MFG Unlocker for Nvidia ||| MFG Unlocker para Nvidia
Unlocks Multi Frame Generation for Nvidia cards. It does NOT work on AMD cards! ||| Desbloqueia o Multi Frame Generation para placas Nvidia. NÃO funciona em placas AMD!
Install MFG Unlocker into: ||| Instalar MFG Unlocker em:
Could not read the MFG Unlocker release page: {0} ||| Não foi possível ler a página de versões do MFG Unlocker: {0}
The newest release has no MFGUnlocker zip. ||| A versão mais recente não tem o zip do MFGUnlocker.
Could not read the MFG Unlocker releases: {0} ||| Não foi possível ler as versões do MFG Unlocker: {0}
No MFG Unlocker release with a zip was found. ||| Nenhuma versão do MFG Unlocker com zip foi encontrada.
Choose an MFG Unlocker version to download: ||| Escolha uma versão do MFG Unlocker para baixar:
Install an older MFG Unlocker ||| Instalar uma versão anterior do MFG Unlocker
Delete MFGUnlocker.dll from: {0}? Other mods are not touched. ||| Excluir MFGUnlocker.dll de: {0}? Outros mods não são alterados.
Could not install MFG Unlocker: {0} ||| Não foi possível instalar o MFG Unlocker: {0}
The zip has no MFGUnlocker.dll. ||| O zip não tem MFGUnlocker.dll.
(newest) ||| (mais recente)
Select Version (+ Pre-Release) ||| Escolher build (todos)
Stable Last ||| Última estável
Controller Navigation: ON ||| Navegação com controle: ON
Controller Navigation: OFF ||| Navegação com controle: OFF
Move through the launcher with an Xbox (XInput) controller: D-pad or left stick to move, A to select, B to go back, LB/RB to switch pages. Paused while a game is running. PlayStation pads work through Steam Input or DS4Windows. ||| Navegue pelo launcher com um controle Xbox (XInput): direcional ou analógico esquerdo para mover, A para selecionar, B para voltar, LB/RB para trocar de página. Pausado enquanto um jogo está em execução. Controles PlayStation funcionam via Steam Input ou DS4Windows.
Delete the selected local save. GitHub saves cannot be deleted. ||| Exclui o save local selecionado. Saves do GitHub não podem ser excluídos.
Only local saves can be deleted. Saves from GitHub are not affected. ||| Só é possível excluir saves locais. Os saves do GitHub não são afetados.
Delete this local save? This cannot be undone. ||| Excluir este save local? Não é possível desfazer.
Could not delete the save: {0} ||| Não foi possível excluir o save: {0}
Deleted {0}. ||| {0} excluído.
Quit ||| Sair
Quit Americas Launcher? ||| Sair do Americas Launcher?
Game ||| Jogo
Runners & Storage ||| Runners e armazenamento
Check folders.txt and finish any pending folder move in Darner, then refresh. ||| Verifique o arquivo folders.txt e conclua qualquer mudança de pasta pendente no Darner. Depois, atualize a página.
Check the Vodka data folder in Launch Options before managing saves. ||| Verifique a pasta de dados do Vodka nas opções de inicialização antes de gerenciar os jogos salvos.
Limit startup update checks to once every 10 hours ||| Verificar atualizações ao iniciar no máximo a cada 10 horas
Uninstall Darner… ||| Desinstalar Darner…
Uninstall ReVIctory… ||| Desinstalar ReVIctory…
Saves, data and mods are kept by default. ||| Por padrão, os jogos salvos, dados e mods são mantidos.
Delete only {0}? Other files are kept. ||| Excluir apenas {0}? Os outros arquivos serão mantidos.
Remove {0} and its local files? The game folder is kept. ||| Remover {0} e os arquivos locais? A pasta do jogo será mantida.
Clear this box to also delete saves, data and mods. ||| Desmarque esta opção para excluir também os jogos salvos, dados e mods.
Keep saves, data and mods ||| Manter jogos salvos, dados e mods
Remove only bin\larp.exe? Other files in this custom folder are kept. ||| Remover apenas bin\larp.exe? Os outros arquivos desta pasta personalizada serão mantidos.
Launcher updates ||| Atualizações do launcher
Yes ||| Sim
No ||| Não
Folders ||| Pastas
soon ||| em breve
Update Available ||| Atualização disponível
Launcher Language ||| Idioma do launcher
Show Runners Name: ON ||| Mostrar nome do runner: ON
Show the runner's name on Discord while a game is running. Turn this off to only show GTA VI. ||| Mostra o nome do runner no Discord enquanto um jogo está em execução. Desative para mostrar apenas GTA VI.
Pipeline / shared cache for CNF ||| Pipeline / cache compartilhado do CNF
Pipeline / shared cache for Original CNF ||| Pipeline / cache compartilhado do Original CNF
Pipeline / shared cache for Larpcity ||| Pipeline / cache compartilhado do Larpcity
Pipeline / shared cache for Larp-AMD ||| Pipeline / cache compartilhado do Larp-AMD
Show your Americas Launcher status on Discord while the launcher is open. ||| Mostra o status do Americas Launcher no Discord enquanto o launcher estiver aberto.
Show the active build name on Discord while a game is running. Turn this off to only show GTA VI. ||| Mostra o nome da build ativa no Discord enquanto um jogo estiver em execução. Desative para mostrar apenas GTA VI.
If Windows Security flags Original CNF, keep the file blocked. Check the download source and ask the runner’s maintainers to review the alert before running it. ||| Se a Segurança do Windows exibir um alerta sobre o Original CNF, mantenha o arquivo bloqueado. Confira a origem do download e peça aos responsáveis pelo runner que analisem o alerta antes de executá-lo.
Mods for CNF may not work yet. This has not been tested. ||| Os mods do CNF podem não funcionar ainda. Isso não foi testado.
%LOCALAPPDATA%\CNF-Larp\mods. The launcher creates it if it is missing. The folder cannot be changed here. ||| %LOCALAPPDATA%\CNF-Larp\mods. O launcher o cria se estiver faltando. A pasta não pode ser alterada aqui.
Found automatically: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automaticamente: %LOCALAPPDATA%\CNF-Larp\data\<TITLE_ID>\saves. O ID do título é diferente em cada computador, por isso o launcher o procura para você. A pasta não pode ser alterada aqui.
Not found yet. Start CNF once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Ainda não encontrado. Abra o CNF uma vez para criar a pasta data\TITLE_ID\saves e depois clique em Refresh.
Not found yet. Start CNF once, so its data\TITLE_ID folder is made, then open this page again. ||| Ainda não encontrado. Abra o CNF uma vez para criar a pasta data\TITLE_ID e depois abra esta página de novo.
Play Series S ||| Jogar Series S
Play Series X ||| Jogar Series X
The GitHub addresses of the runners are here. Click a runner to open its page in your browser. ||| Aqui estão os endereços GitHub dos runners. Clique em um runner para abrir a página dele no navegador.
Which runner's saves do you want to bring back? ||| Os saves de qual runner você quer restaurar?
There is no saves.old backup to bring back yet. A backup is made the first time you press Install. ||| Ainda não há backup saves.old para restaurar. O backup é feito na primeira vez que você clica em Install.
Restore the original saves for {0}? ||| Restaurar os saves originais de {0}?
The oldest backup is from {0}. ||| O backup mais antigo é de {0}.
Your current saves will move to saves.replaced and replace any previous copy there. ||| Os saves atuais serão movidos para saves.replaced e substituirão qualquer cópia anterior nessa pasta.
Re-Saved: {0}. ||| Restaurado: {0}.
Installed {0} into {1}. ||| {0} instalado em {1}.
Start {0} once first, so its saves folder (data\<TITLE_ID>\saves) is created. Nothing was installed there. ||| Abra {0} uma vez primeiro, para criar a pasta de saves (data\<TITLE_ID>\saves). Nada foi instalado ali.
Choose a save in the list first. ||| Escolha primeiro um save na lista.
Loading saves... ||| Carregando saves...
No saves in the list yet. ||| Ainda não há saves na lista.
Wait until CNF has finished. ||| Aguarde o CNF terminar.
Set the Game Folder in Settings first. game-dir.txt is written with it. ||| Defina primeiro a Game Folder nas Configurações. O game-dir.txt é escrito com ela.
Install downloads larp.zip, extracts it and writes game-dir.txt with your Game Folder. Play runs series-s.cmd or series-x.cmd. ||| Install baixa o larp.zip, extrai e escreve o game-dir.txt com a sua Game Folder. Play executa series-s.cmd ou series-x.cmd.
Downloads the newest larp.zip. ||| Baixa o larp.zip mais recente.
Different build ||| Outra compilação
Installed build: {0}. Use Install to switch to {1}. ||| Compilação instalada: {0}. Use Instalar para mudar para {1}.
Install save ||| Instalar save
(applied) ||| (aplicado)
This deletes victory.exe and the whole folder {0}, including its settings, cache and saves. Continue? ||| Isto exclui victory.exe e toda a pasta {0}, incluindo configurações, cache e saves. Continuar?
This deletes darner.exe and the whole folder {0}, including its settings, cache, NVIDIA files and any Darner saves. Continue? ||| Isto exclui darner.exe e toda a pasta {0}, incluindo configurações, cache, arquivos NVIDIA e todos os saves do Darner. Continuar?
Delete ViceX-Darner (vicex.dll and the vicex folder) from: {0}? Other mods are not touched. ||| Excluir ViceX-Darner (vicex.dll e a pasta vicex) de: {0}? Os outros mods não são alterados.
Delete worldsmith.dll from: {0}? Other mods are not touched. ||| Excluir worldsmith.dll de: {0}? Os outros mods não são alterados.
Could not check for updates (offline?). ||| Não foi possível verificar atualizações (offline?).
Could not check the release page: {0} ||| Não foi possível verificar a página de versões: {0}
Could not delete everything about ReVIctory: {0} ||| Não foi possível excluir tudo do ReVIctory: {0}
Could not delete everything about darner: {0} ||| Não foi possível excluir tudo do darner: {0}
Could not delete everything: {0} ||| Não foi possível excluir tudo: {0}
Could not delete victory.exe: {0} ||| Não foi possível excluir victory.exe: {0}
Could not install ViceX-Darner: {0} ||| Não foi possível instalar o ViceX-Darner: {0}
Could not install World Smith Trainer VI: {0} ||| Não foi possível instalar o World Smith Trainer VI: {0}
Could not load the CNF releases: {0} ||| Não foi possível carregar as versões do CNF: {0}
Could not load the ReVIctory releases: {0} ||| Não foi possível carregar as versões do ReVIctory: {0}
Could not load the fix releases: {0} ||| Não foi possível carregar as versões do fix: {0}
Could not load the other releases from the release page: {0} ||| Não foi possível carregar as outras versões da página: {0}
Could not load the saves list: {0} ||| Não foi possível carregar a lista de saves: {0}
Could not make the saves.old backup: {0} ||| Não foi possível criar o backup saves.old: {0}
Could not open the file: {0} ||| Não foi possível abrir o arquivo: {0}
Could not read the CNF release page: {0} ||| Não foi possível ler a página de versões do CNF: {0}
Could not read the ViceX-Darner release page: {0} ||| Não foi possível ler a página de versões do ViceX-Darner: {0}
Could not read the World Smith Trainer VI release page: {0} ||| Não foi possível ler a página de versões do World Smith Trainer VI: {0}
Could not read the fix releases: {0} ||| Não foi possível ler as versões do fix: {0}
Could not start Foxhound.exe: {0} ||| Não foi possível iniciar o Foxhound.exe: {0}
Could not start darner.exe: {0} ||| Não foi possível iniciar o darner.exe: {0}
Re-Save failed: {0} ||| Falha no Re-Save: {0}
Failed to delete Darner cache: {0} ||| Não foi possível excluir o cache do Darner: {0}
Failed to delete the CNF cache: {0} ||| Não foi possível excluir o cache do CNF: {0}
Changes are written to {0} at once. Some take effect at the next start. ||| As alterações são gravadas em {0} imediatamente. Algumas valem na próxima inicialização.
Not written: {0} ||| Não gravado: {0}
Install failed (is the game still running?): {0} ||| Falha na instalação (o jogo ainda está em execução?): {0}
Delete failed (is the game still running?): {0} ||| Falha na exclusão (o jogo ainda está em execução?): {0}
Downloading larp.zip... ||| Baixando larp.zip...
Downloading victory.exe... ||| Baixando victory.exe...
Downloads the newest leila.exe into the folder you choose. ||| Baixa o leila.exe mais recente na pasta escolhida.
Downloads the newest victory.exe. ||| Baixa o victory.exe mais recente.
Deletes the victory.exe in the game folder. ||| Exclui o victory.exe da pasta do jogo.
Deletes victory.exe and the revictory folder in %LOCALAPPDATA% (settings, cache, saves). ||| Exclui victory.exe e a pasta revictory em %LOCALAPPDATA% (configurações, cache, saves).
Install darner.exe first (Install last or Install old). ||| Instale primeiro o darner.exe (Install last ou Install old).
Install last downloads the newest victory.exe. Install old lets you pick any release. ||| Install last baixa o victory.exe mais recente. Install old permite escolher qualquer versão.
No Windows fix was found in the releases. ||| Nenhum fix para Windows foi encontrado nas versões.
No darner.exe is in that folder yet. Click Install to download it there. ||| Ainda não há darner.exe nessa pasta. Clique em Install para baixá-lo ali.
No releases with a larp.zip were found. ||| Nenhuma versão com larp.zip foi encontrada.
No releases with a leila.exe were found. ||| Nenhuma versão com leila.exe foi encontrada.
No releases with a victory.exe were found. ||| Nenhuma versão com victory.exe foi encontrada.
Open Release ||| Abrir versão
Open this build's test report on portwatch-vi.xyz ||| Abrir o relatório de teste desta build em portwatch-vi.xyz
Open this project's repository ||| Abrir o repositório do projeto
Opens portwatch-vi.xyz in your browser to report a test. ||| Abre o portwatch-vi.xyz no navegador para relatar um teste.
Pick a victory.exe you put in place yourself. It counts as downloaded; its version is shown as unknown if no release matches. ||| Escolha um victory.exe que você mesmo colocou. Ele conta como baixado; se nenhuma versão corresponder, a versão aparece como desconhecida.
Pick an earlier release of leila.exe. ||| Escolha uma versão anterior do leila.exe.
Pick any ReVIctory release. ||| Escolha qualquer versão do ReVIctory.
Pick any release. ||| Escolha qualquer versão.
Pick the folder where darner.exe is (the folder with the game's exe). Nothing is downloaded. ||| Escolha a pasta onde está o darner.exe (a pasta com o exe do jogo). Nada é baixado.
Stop the game before deleting ReVIctory. ||| Feche o jogo antes de excluir o ReVIctory.
Stop the game before deleting victory.exe. ||| Feche o jogo antes de excluir o victory.exe.
The file must be victory.exe. ||| O arquivo deve ser victory.exe.
Wait until victory.exe has finished. ||| Aguarde o victory.exe terminar.
Choose the victory.exe you added yourself ||| Escolha o victory.exe que você adicionou
Checking victory.exe against all releases... ||| Verificando victory.exe com todas as versões...
Choose a release of leila.exe to download: ||| Escolha uma versão do leila.exe para baixar:
Choose the folder for leila.exe (Leila sets up its game folder on first start) ||| Escolha a pasta do leila.exe (o Leila configura a pasta do jogo no primeiro início)
Closest effort to playable ||| Mais perto de jogável
CNF Mods Folder ||| Pasta de mods do CNF
CNF Save folder ||| Pasta de saves do CNF
Install "{0}" into: ||| Instalar "{0}" em:
Top 10 of The race, from ||| Top 10 de The race, de
The options of the game's F10 menu. Each change is written to settings.ini. ||| As opções do menu F10 do jogo. Cada alteração é gravada em settings.ini.
F9 shows the performance panel (frame rate and time, memory); F10 the settings menu: the upscaler (DLSS or FSR) with its mode and sharpening, frame generation (by DLSS or FSR) and Reflex, kept for the next launch. ||| F9 mostra o painel de desempenho (taxa de quadros e tempo, memória); F10 o menu de configurações: o upscaler (DLSS ou FSR) com seu modo e nitidez, a geração de quadros (por DLSS ou FSR) e o Reflex, mantidos para a próxima inicialização.
First launch only: CNF compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Apenas na primeira inicialização: o CNF compila shaders — pode levar dezenas de minutos (cerca de 30–40 min relatados numa placa de 16 GB); os carregamentos são lentos, não feche. Se o ecrã ficar cinzento/inativo após a compilação, prima Enter uma vez na janela do jogo.
FSR 4 (experimental) ||| FSR 4 (experimental)
Frame rate ||| Taxa de quadros
Graphical fidelity ||| Fidelidade gráfica
Memory use ||| Uso de memória
GPU: N/A ||| GPU: N/D
Game executable (*.exe) ||| Executável do jogo (*.exe)
DLSS {0} draws the input size and upscales it to the output. ||| DLSS {0} desenha o tamanho de entrada e amplia até a saída.
DLSS {0} draws this size and upscales it to 1080p. ||| DLSS {0} desenha este tamanho e amplia para 1080p.
by {0} ||| por {0}
darner-settings.txt does not exist yet. Start Darner once: the game creates it. ||| O darner-settings.txt ainda não existe. Abra o Darner uma vez: o jogo o cria.
Could not connect to git.gtahub.st. The site may be blocked on your network or temporarily unavailable. Check your internet connection (or try a different network), then try again. ||| Não foi possível conectar a git.gtahub.st. O site pode estar bloqueado na sua rede ou indisponível no momento. Verifique sua conexão com a internet (ou tente outra rede) e tente novamente.
Check manually added CNF ||| Verificar CNF adicionado manualmente
Pick a CNF-Larp folder you put in place yourself. Updates, the shared cache and the saves then use that folder. ||| Escolha uma pasta CNF-Larp que você colocou no lugar. Atualizações, o cache compartilhado e os saves passarão a usar essa pasta.
Move CNF folder ||| Mover pasta do CNF
Larpcity (Community) ||| Larpcity (Community)
Downloads the newest worldsmith.dll. ||| Baixa o worldsmith.dll mais recente.
Original CNF Mods Folder ||| Pasta de mods do Original CNF
Mods for Original CNF do not work yet. This has not been tested. ||| Os mods do Original CNF ainda não funcionam. Não foram testados.
Larpcity (Community) Mods Folder ||| Pasta de mods do Larpcity (Community)
The mods folder inside the Community CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Pasta de mods dentro da pasta do Community CNF-Larp. O launcher a cria se estiver faltando. A pasta não pode ser alterada aqui.
Larp-AMD Mods Folder ||| Pasta de mods do Larp-AMD
The mods folder inside the Larp-AMD folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| Pasta de mods dentro da pasta do Larp-AMD. O launcher a cria se estiver faltando. A pasta não pode ser alterada aqui.
Installs worldsmith.dll into the runners you choose: Darner, VIctory Based Runners, Vodka, Community CNF-Larp and Larp-AMD. Original CNF is not included. ||| Instala o worldsmith.dll nos runners que você escolher: Darner, VIctory Based Runners, Vodka, Community CNF-Larp e Larp-AMD. O Original CNF não está incluído.
Choose a World Smith Trainer VI version to download: ||| Escolha uma versão do World Smith Trainer VI para baixar:
Install an older World Smith Trainer VI ||| Instalar uma versão anterior do World Smith Trainer VI
Could not read the World Smith Trainer VI releases: {0} ||| Não foi possível ler as versões do World Smith Trainer VI: {0}
No World Smith Trainer VI release with a worldsmith.dll was found. ||| Nenhuma versão do World Smith Trainer VI com worldsmith.dll foi encontrada.
•  Larpcity (Community) ||| •  Larpcity (Community)
•  Original CNF ||| •  Original CNF
•  Larp-AMD ||| •  Larp-AMD
Original CNF save folder ||| Pasta de saves do CNF original
Larpcity (Community) save folder ||| Pasta de saves do CNF-Larp da comunidade
Phone photos ||| Fotos do celular
Export PNG ||| Exportar PNG
No phone photos found. Choose the game's storage folder. ||| Nenhuma foto encontrada. Escolha a pasta storage do jogo.
Cannot read this folder. Choose the game's storage folder. ||| Não foi possível ler a pasta. Escolha a pasta storage do jogo.
Cannot read this photo. Try another file or refresh. ||| Não foi possível ler a foto. Tente outro arquivo ou atualize a lista.
Could not export. Choose a new PNG file name. ||| Falha ao exportar. Escolha um novo nome para o arquivo PNG.
The game may ignore files in the second saves folder. Back up both folders before making changes. ||| O jogo pode ignorar os arquivos na segunda pasta saves. Faça um backup das duas pastas antes de fazer alterações.
Gimzzy save folder ||| Pasta de saves do Gimzzy
Not found yet. Start Gimzzy once so its data\TITLE_ID\saves folder is created, then press Refresh. ||| Ainda não encontrado. Abra o Gimzzy uma vez para criar a pasta data\TITLE_ID\saves e depois clique em Refresh.
Achievements ||| Conquistas
Only IDs and progress recorded on this PC are available. ||| Apenas os IDs e o progresso registrados neste computador estão disponíveis.
Recorded {0} · Completed {1} ||| Registradas {0} · Concluídas {1}
No local progress yet. LarpCity v1.3.1 and earlier do not record achievements. ||| Ainda não há progresso local. O LarpCity v1.3.1 e as versões anteriores não registram conquistas.
Some records could not be read. Check the data folder and refresh. ||| Não foi possível ler alguns registros. Confira a pasta de dados e atualize a lista.
Choose data folder ||| Escolher pasta de dados
Larp-AMD save folder ||| Pasta de saves do Larp-AMD
Found automatically in the CNF-Larp-Community folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrada automaticamente na pasta CNF-Larp-Community: data\<TITLE_ID>\saves. O ID do título é diferente em cada computador, então o launcher o procura para você. A pasta não pode ser alterada aqui.
Found automatically in the CNF-Larp-AMD folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrada automaticamente na pasta CNF-Larp-AMD: data\<TITLE_ID>\saves. O ID do título é diferente em cada computador, então o launcher o procura para você. A pasta não pode ser alterada aqui.
Install downloads the zip release from git.gtahub.st/github/iceboerg00--larp-amd, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install baixa a versão zip de git.gtahub.st/github/iceboerg00--larp-amd e depois executa configure.cmd no log abaixo. Play executa series-s.cmd ou series-x.cmd.
Original CNF ||| CNF original
original CNF build ||| build original do CNF
Community CNF-Larp ||| CNF-Larp da comunidade
Larp-AMD ||| Larp-AMD
Community Larp for AMD Gpu ||| Larp da comunidade para GPU AMD
Install downloads the nvidia-FULL or amd-FULL release from github.com/larpcity/larp, then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install baixa a versão nvidia-FULL ou amd-FULL de github.com/larpcity/larp e depois executa configure.cmd no log abaixo. Play executa series-s.cmd ou series-x.cmd.
Broken for now. It will be fixed later. ||| Está quebrado no momento. Será corrigido depois.
Please continue from the log below. ||| Continue pelo log abaixo.
Install downloads larp.zip, extracts it and then runs configure.cmd in the log below. Play runs series-s.cmd or series-x.cmd. ||| Install baixa o larp.zip, extrai e depois executa o configure.cmd no log abaixo. Play executa series-s.cmd ou series-x.cmd.
Set the Game Folder in Settings first. configure.cmd asks for it as its first question. ||| Defina primeiro a Game Folder nas Configurações. O configure.cmd a pede como primeira pergunta.
Download it manually and set it up by choosing the CNF folder with the gear icon at the top right. ||| Baixe manualmente e configure escolhendo a pasta do CNF pelo ícone de engrenagem no canto superior direito.
(please extract the file from the zip) ||| (primeiro extraia o arquivo do zip)
Set default folder ||| Definir pasta padrão
Use the standard CNF-Larp folder in your AppData again. Files are not moved. ||| Voltar a usar a pasta padrão do CNF-Larp no AppData. Os arquivos não são movidos.
Move the whole CNF-Larp folder to another place. Updates, the shared cache and the saves then use the new place. ||| Mova toda a pasta CNF-Larp para outro lugar. Atualizações, o cache compartilhado e os saves passarão a usar o novo lugar.
Choose the CNF-Larp folder ||| Escolha a pasta CNF-Larp
Choose where to move CNF-Larp ||| Escolha para onde mover o CNF-Larp
This folder does not look like CNF-Larp. Pick the folder that contains bin\larp.exe, series-s.cmd or series-x.cmd. ||| Esta pasta não parece ser CNF-Larp. Escolha a pasta que contém bin\larp.exe, series-s.cmd ou series-x.cmd.
The CNF-Larp folder will be moved to a new place. Moving it can break system settings that point to the old folder, for example shortcuts or links. Continue carefully? ||| A pasta CNF-Larp será movida para outro lugar. Isso pode quebrar configurações do sistema que apontam para a pasta antiga, como atalhos ou links. Continuar com cuidado?
CNF is not installed here, so there is nothing to move. ||| O CNF não está instalado aqui, então não há nada para mover.
A folder named CNF-Larp already exists in {0}. Pick another place. ||| Já existe uma pasta CNF-Larp em {0}. Escolha outro lugar.
Could not move CNF-Larp: {0} ||| Não foi possível mover o CNF-Larp: {0}
CNF-Larp was moved to: {0} ||| O CNF-Larp foi movido para: {0}
Pick a place outside the CNF-Larp folder. ||| Escolha um lugar fora da pasta CNF-Larp.
Preparing the move... ||| Preparando a movimentação...
Moving CNF-Larp: {0}% ({1} of {2}) ||| Movendo CNF-Larp: {0}% ({1} de {2})
Found automatically in the CNF-Larp folder: data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automaticamente na pasta CNF-Larp: data\<TITLE_ID>\saves. O ID do título é diferente em cada computador, por isso o launcher o procura para você. A pasta não pode ser alterada aqui.
The mods folder inside the CNF-Larp folder. The launcher creates it if it is missing. The folder cannot be changed here. ||| A pasta de mods dentro da pasta CNF-Larp. O launcher a cria se estiver faltando. A pasta não pode ser alterada aqui.
  by ReTerryDavis |||   por ReTerryDavis
  by TrustNo1-Coder |||   por TrustNo1-Coder
  by readmet3xt-lab |||   por readmet3xt-lab
  by recklessfish |||   por recklessfish
%LocalAppData%\darner\cache ||| %LocalAppData%\darner\cache
Add local folder ||| Adicionar pasta local
CNF-Larp was copied to  ||| CNF-Larp foi copiado para 
Change Console ||| Alterar console
Choose the Game Folder and the Game Executable in Settings first. ||| Escolha primeiro a pasta do jogo e o executável do jogo nas Configurações.
Cool Start failed:  ||| Falha no Cool Start: 
Cool Start will delete all installed runners (Victory / XCL), pipeline/shader cache, and reset Americas Launcher local files.\n\nAre you sure you want to start fresh? ||| O Cool Start vai excluir todos os runners instalados (Victory / XCL), o cache de pipeline/shaders e redefinir os arquivos locais do Americas Launcher.\n\nTem certeza de que deseja começar do zero?
Could not check the release page:  ||| Não foi possível verificar a página de versões: 
Could not delete darner.exe:  ||| Não foi possível excluir darner.exe: 
Could not delete everything about ReVIctory:  ||| Não foi possível excluir tudo sobre ReVIctory: 
Could not delete everything about darner:  ||| Não foi possível excluir tudo sobre darner: 
Could not delete everything:  ||| Não foi possível excluir tudo: 
Could not delete victory.exe:  ||| Não foi possível excluir victory.exe: 
Could not install World Smith Trainer VI:  ||| Não foi possível instalar World Smith Trainer VI: 
Could not load the other releases from the release page:  ||| Não foi possível carregar as outras versões da página de versões: 
Could not make the saves.old backup:  ||| Não foi possível criar o backup saves.old: 
Could not move CNF-Larp:  ||| Não foi possível mover CNF-Larp: 
Could not move everything:  ||| Não foi possível mover tudo: 
Could not move the file:  ||| Não foi possível mover o arquivo: 
Could not open browser:  ||| Não foi possível abrir o navegador: 
Could not open the file:  ||| Não foi possível abrir o arquivo: 
Could not open the folder:  ||| Não foi possível abrir a pasta: 
Could not read the World Smith Trainer VI release page:  ||| Não foi possível ler a página de versões do World Smith Trainer VI: 
Could not read the World Smith Trainer VI releases:  ||| Não foi possível ler as versões do World Smith Trainer VI: 
Could not rename the folder to CNF-Larp:  ||| Não foi possível renomear a pasta para CNF-Larp: 
Could not start darner.exe:  ||| Não foi possível iniciar darner.exe: 
Data is fetched live from  ||| Os dados são buscados ao vivo de 
Delete everything in the mods folder of  ||| Excluir tudo na pasta de mods de 
Delete worldsmith.dll from:  ||| Excluir worldsmith.dll de: 
Export a save from this PC into a local zip, or import one back. ||| Exporte um save deste PC para um zip local, ou importe um de volta.
Export/Import ▾ ||| Exportar/Importar ▾
Failed to delete Darner cache:  ||| Falha ao excluir o cache do Darner: 
Failed to delete pipeline cache:  ||| Falha ao excluir o cache de pipeline: 
Found automatically in the CNF-Larp folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automaticamente na pasta CNF-Larp: data\&lt;TITLE_ID&gt;\saves. O ID do título é diferente em cada computador, então o launcher o procura para você. A pasta não pode ser alterada aqui.
Found automatically in the CNF-Larp-AMD folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automaticamente na pasta CNF-Larp-AMD: data\&lt;TITLE_ID&gt;\saves. O ID do título é diferente em cada computador, então o launcher o procura para você. A pasta não pode ser alterada aqui.
Found automatically in the CNF-Larp-Community folder: data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automaticamente na pasta CNF-Larp-Community: data\&lt;TITLE_ID&gt;\saves. O ID do título é diferente em cada computador, então o launcher o procura para você. A pasta não pode ser alterada aqui.
Found automatically: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automaticamente: %LOCALAPPDATA%\darner\data\&lt;TITLE_ID&gt;\saves. O ID do título é diferente em cada computador, então o launcher o procura para você. A pasta não pode ser alterada aqui.
Found automatically: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automaticamente: %LOCALAPPDATA%\victory\data\&lt;TITLE_ID&gt;\saves. O ID do título é diferente em cada computador, então o launcher o procura para você. A pasta não pode ser alterada aqui.
Install failed:  ||| Falha na instalação: 
Launch Options ||| Opções de inicialização
Move folder ||| Mover pasta
Shared saves ||| Salvamentos compartilhados
Share progress across runners and keep each runner’s original saves. ||| Compartilhe o progresso entre runners e mantenha os salvamentos originais de cada um.
Sharing with {0} ||| Compartilhado com {0}
Shared progress is kept. Turn on to resume or change runners. ||| O progresso compartilhado é mantido. Ative para retomar ou mudar os runners.
Shared save folder ||| Pasta de salvamentos compartilhados
View saves ||| Ver salvamentos
Choose runners ||| Escolher runners
Choose at least two runners for the same game. All saves from the starting runner will be copied. ||| Escolha pelo menos dois runners para o mesmo jogo. Todos os salvamentos do runner inicial serão copiados.
Use compatible save versions. The launcher does not merge or convert saves. ||| Use versões de salvamento compatíveis. O launcher não combina nem converte salvamentos.
Start here ||| Começar aqui
Turn on ||| Ativar
Resume shared saves ||| Retomar salvamentos compartilhados
Choose at least two runners. Progress made while sharing was off stays separate. ||| Escolha pelo menos dois runners. O progresso feito enquanto o compartilhamento estava desativado permanece separado.
Resume ||| Retomar
No readable saves ||| Nenhum salvamento legível
Different game title. ||| Jogo diferente.
Start two runners for the same game and save in at least one of them. ||| Inicie dois runners para o mesmo jogo e salve em pelo menos um deles.
Last saved by {0} ||| Último salvamento com {0}
Unknown runner ||| Runner desconhecido
Restore each runner’s original saves? Shared progress will stay in this folder. ||| Restaurar os salvamentos originais de cada runner? O progresso compartilhado ficará nesta pasta.
Could not read shared saves. Check the folder and refresh. ||| Não foi possível ler os salvamentos compartilhados. Verifique a pasta e atualize a tela.
Finish the interrupted move or restore before playing. ||| Conclua a movimentação ou a restauração interrompida antes de jogar.
Turn off sharing to finish restoring the original saves. ||| Desative o compartilhamento para concluir a restauração dos salvamentos originais.
Windows could not switch save folders for {0}. Close File Explorer tabs and apps using the save folders or their subfolders, then try again. ||| O Windows não conseguiu trocar a pasta de salvamentos de {0}. Feche as abas do Explorador de Arquivos e os aplicativos que usam as pastas de salvamentos ou suas subpastas e tente novamente.
Close the game and wait for save or folder operations to finish first. ||| Feche o jogo e aguarde o término das operações com salvamentos ou pastas.
The selected runner folder or its shared link changed. ||| A pasta do runner selecionado ou o link compartilhado mudou.
A saved original already exists. ||| Já existe uma cópia do original.
Shared save backups ||| Backups de salvamentos compartilhados
Move back to the default folder ||| Mover de volta para a pasta padrão
Move shared saves to this folder? ||| Mover os salvamentos compartilhados para esta pasta?
Private saves and backup history will stay where they are. ||| Os salvamentos privados e o histórico de backups permanecerão onde estão.
Restore the shared backup from {0}? ||| Restaurar o backup compartilhado de {0}?
This replaces shared progress for every participating runner. The launcher will verify a backup first. Private saves stay unchanged. ||| O progresso compartilhado será substituído para todos os executores participantes. O inicializador verificará um backup primeiro. Os salvamentos privados permanecerão intactos.
Shared saves and the best independent save each get {0} backup slots. ||| Os salvamentos compartilhados e o melhor salvamento independente têm {0} espaços de backup cada.
New ||| Novo
Not found yet. Start CNF once so its data\\TITLE_ID\\saves folder is created, then press Refresh. ||| Ainda não encontrado. Inicie o CNF uma vez para que a pasta data\\TITLE_ID\\saves seja criada e depois pressione Atualizar.
Open this runner's GitHub page in your browser. ||| Abrir a página do GitHub deste runner no seu navegador.
Please select the required information from the log. ||| Selecione as informações necessárias no log.
Re-Save brings back the saves from before Install for:  ||| O Re-Save restaura os saves anteriores à instalação de: 
Re-Save failed:  ||| Falha no Re-Save: 
Setup completed. ||| Configuração concluída.
Some files could not be deleted:\n ||| Alguns arquivos não puderam ser excluídos:\n
Start  ||| Iniciar 
Streamline folder (bin\\x64) ||| Pasta Streamline (bin\\x64)
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of Quick Play. ||| A versão do console selecionada aqui será salva, e os próximos inícios iniciarão diretamente o console escolhido. Você pode alterar esta opção depois nas configurações no canto superior direito do Quick Play.
The folder must be named \ ||| A pasta deve se chamar \
This deletes darner.exe and the whole folder  ||| Isto exclui darner.exe e toda a pasta 
This deletes victory.exe and the whole folder  ||| Isto exclui victory.exe e toda a pasta 
This folder does not look like CNF-Larp. Pick the folder that contains bin\\larp.exe, series-s.cmd or series-x.cmd. ||| Esta pasta não parece ser CNF-Larp. Escolha a pasta que contém bin\\larp.exe, series-s.cmd ou series-x.cmd.
Top 10 of The race, from  ||| Top 10 da corrida, de 
Wait until the CNF runner has finished, then delete it. ||| Aguarde o runner CNF terminar e depois exclua-o.
Your current save was kept in a backup folder called saves.old, next to the saves folder, for:  ||| Seu save atual foi mantido em uma pasta de backup chamada saves.old, ao lado da pasta saves, para: 
Your own extra arguments and environment variables for each runner. ||| Seus próprios argumentos extras e variáveis de ambiente para cada runner.
darner.exe must be downloaded into the folder where your game files and the game's exe are  ||| O darner.exe deve ser baixado para a pasta onde estão os arquivos do jogo e o exe do jogo 
Adding OptiScaler will be available from the mod list. ||| A adição do OptiScaler estará disponível na lista de mods.
Easier setup: a getting-started guide will be added so new users can get going faster. ||| Configuração mais fácil: um guia de primeiros passos será adicionado para que novos usuários comecem mais rápido.
•  Larp-AMD in CNF ||| •  Larp-AMD no CNF
•  Larpcity in CNF ||| •  Larpcity no CNF
•  Original CNF in CNF ||| •  CNF original no CNF
Quick Play will be more useful and better looking. ||| O Quick Play será mais útil e mais bonito.
The Mods section will be improved and its mod list expanded. ||| A seção de Mods será melhorada e sua lista de mods expandida.
Vodka, Larp-dilih and Gimzzy runners will be added. ||| Os runners Vodka, Larp-dilih e Gimzzy serão adicionados.
Want a new language in the launcher? Send your language request through the questions and requests link in the bottom left. ||| Quer um novo idioma no launcher? Envie seu pedido pelo link de Perguntas e pedidos no canto inferior esquerdo.
Add Custom Runner ||| Adicionar runner personalizado
Add to favourites ||| Adicionar aos favoritos
Remove from favourites ||| Remover dos favoritos
Remove this custom runner? ||| Remover este runner personalizado?
Open page ||| Abrir página
Installed ||| Instalado
Has its own page: Launch > {0} ||| Tem a sua própria página: Iniciar > {0}
Settings on its own page ||| Ajustes na própria página
Open its page: settings, updates and the log. ||| Abre a sua página: definições, atualizações e o registo.
Game Settings ||| Configurações do jogo
The console version you select here will be saved, and subsequent launches will start the selected console directly. You can change this option later from the settings in the top right of the Quick Play card. ||| A versão do console selecionada aqui será salva, e os próximos inícios iniciarão diretamente o console escolhido. Você pode alterar esta opção depois nas configurações no canto superior direito do Quick Play.
# Launcher 3.0 (Vodka, Gimzzy, Larp Based, interface size)
Open Vodka's GitHub page in your browser. ||| Abre a página do Vodka no GitHub no navegador.
Select Version ||| Escolher versão
Pick any GitHub release, pre-releases included. Its commit is downloaded and built. ||| Escolha qualquer versão do GitHub, incluindo pré-lançamentos. O commit dela é baixado e compilado.
Checks whether a newer release or commit is available. ||| Verifica se há uma versão ou commit mais recente.
New source is downloaded. Build it to get vodka.exe. ||| Um código novo foi baixado. Compile-o para obter o vodka.exe.
First launch only: Vodka compiles shaders — this can take tens of minutes (about 30–40 min reported on a 16 GB card); loads are slow, don't close it. If the screen stays grey/idle after compiling, press Enter in the game window once. ||| Só na primeira vez: o Vodka compila os shaders — isso pode levar dezenas de minutos (cerca de 30–40 min relatados numa placa de 16 GB); o carregamento é lento, não feche. Se a tela ficar cinza ou parada depois de compilar, pressione Enter uma vez na janela do jogo.
Larpcity in Larp Based ||| Larpcity no Larp Based
Original CNF in Larp Based ||| CNF original no Larp Based
Larp-AMD in Larp Based ||| Larp-AMD no Larp Based
Built from source (Stable or Select Version) ||| Compilado do código (estável ou versão escolhida)
Gimzzy - Based Larp-CNF Runner ||| Gimzzy - Runner Larp-CNF baseado em Larp
Vodka Mods Folder ||| Pasta de mods do Vodka
The mods folder inside the Vodka folder (%LOCALAPPDATA%\larp\mods by default). Vodka loads every .dll and .asi in it at the next start. It also loads the mods in the mods folder beside vodka.exe, which is not shown here. The folder cannot be changed here. ||| A pasta de mods dentro da pasta do Vodka (%LOCALAPPDATA%\larp\mods por padrão). O Vodka carrega todos os .dll e .asi dela na próxima inicialização. Também carrega os mods da pasta mods ao lado do vodka.exe, que não aparece aqui. A pasta não pode ser alterada aqui.
Gimzzy Mods Folder ||| Pasta de mods do Gimzzy
The mods folder inside the Gimzzy folder. The launcher does not create it. The folder cannot be changed here. ||| A pasta de mods dentro da pasta do Gimzzy. O launcher não a cria. A pasta não pode ser alterada aqui.
Gimzzy does not load mods yet. Files in this folder have no effect. ||| O Gimzzy ainda não carrega mods. Os arquivos desta pasta não têm efeito.
Pipeline / shared cache for Vodka ||| Cache de pipeline / compartilhado do Vodka
Interface size ||| Tamanho da interface
# Play time
Play time ||| Tempo de jogo
No play time yet. It is counted from Play until the game closes. ||| Ainda não há tempo de jogo. É contado desde Jogar até o jogo fechar.
{n0} h {n1} min ||| {n0} h {n1} min
{n0} h ||| {n0} h
{n0} min ||| {n0} min
less than a minute ||| menos de um minuto
Played: {0} ||| Jogado: {0}
In all: {0} ||| No total: {0}
Running now ||| Em execução agora
Last played {0} ||| Última partida {0}
Played {0} this time, {1} in all. ||| Jogou {0} desta vez, {1} no total.
# Start from a shortcut (--play)
Quick Play is not set up yet. Set it up on Home first. ||| O Quick Play ainda não está configurado. Configure-o primeiro no Início.
{0} is not installed. Install it on the Larp Based page first. ||| {0} não está instalado. Instale-o primeiro na página Larp Based.
{0} is not installed. Install it in the launcher first. ||| {0} não está instalado. Instale-o primeiro no launcher.
There is no runner called '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay or a runner's id (vodka, sandbar, ...). ||| Não existe nenhum runner chamado '{0}'. Use cnf-original, cnf-community, cnf-amd, cnf-gimzzy, quickplay ou o id de um runner (vodka, sandbar, ...).
# Discord button
Discord ||| Discord
Join our Discord for support ||| Entre no nosso Discord para obter suporte
# Portwatch Mods
Browse Portwatch mods ||| Explorar mods do Portwatch
Portwatch Mods ||| Mods do Portwatch
Search mods or creators ||| Buscar mods ou criadores
All categories ||| Todas as categorias
Most liked ||| Mais curtidos
Newest ||| Mais recentes
Mod menus ||| Menus de mods
Script hooks ||| Hooks de scripts
Graphics ||| Gráficos
Fun ||| Diversão
Multiplayer ||| Multijogador
Launchers ||| Inicializadores
Other ||| Outros
Choose a runner ||| Escolha um runner
No eligible runners ||| Nenhum runner compatível
Only reported working ||| Somente os que funcionam segundo os usuários
Creator’s page ↗ ||| Página do criador ↗
Compatibility ||| Compatibilidade
Positive reports / total reports ||| Relatos positivos / total de relatos
No compatibility reports yet. ||| Ainda não há relatos de compatibilidade.
Reported working ||| Funciona segundo os usuários
No reports for this runner. Check compatibility with the creator. ||| Não há relatos para este runner. Confirme a compatibilidade com o criador.
Compatibility is uncertain. Check the creator’s instructions. ||| Compatibilidade incerta. Confira as instruções do criador.
Choose a runner in the built-in installer. ||| Escolha um runner no instalador integrado.
Follow the creator’s setup instructions for this project. ||| Siga as instruções do criador para este projeto.
Install a supported runner, then refresh. ||| Instale um runner compatível e atualize a lista.
Choose a runner to review the install. ||| Escolha um runner para revisar a instalação.
Open installer ||| Abrir instalador
Review install ||| Revisar instalação
View project ||| Ver projeto
Review installation ||| Revisar instalação
Only install mods from creators you trust. Mods can run code when you start the runner. ||| Instale apenas mods de criadores confiáveis. Os mods podem executar código quando o runner inicia.
Files to add ||| Arquivos a adicionar
Existing files will not be replaced. ||| Os arquivos existentes não serão substituídos.
VIctory runners share their mods folder. ||| Os runners VIctory compartilham a pasta de mods.
No matching mods. Try a different search or filter. ||| Nenhum mod encontrado. Mude a busca ou o filtro.
See the creator’s page for details. ||| Veja os detalhes na página do criador.
Loading Portwatch mods… ||| Carregando mods do Portwatch…
Live reports are unavailable. Showing Portwatch’s published catalog. ||| Relatos em tempo real indisponíveis. Exibindo o catálogo publicado pelo Portwatch.
Could not load the Portwatch catalog. ||| Não foi possível carregar o catálogo do Portwatch.
Checking the latest release… ||| Verificando a versão mais recente…
Choose the release file for your runner. ||| Escolha o arquivo da versão para o seu runner.
Downloading and checking files… ||| Baixando e verificando os arquivos…
Installing… ||| Instalando…
Cancelled. ||| Cancelado.
The request timed out. Try again. ||| Tempo de espera esgotado. Tente novamente.
No published release was found. Open the creator’s page. ||| Nenhuma versão publicada. Abra a página do criador.
No supported release file with a SHA-256 was found. Open the creator’s page. ||| Nenhum arquivo compatível com SHA-256 encontrado. Abra a página do criador.
This package needs a custom setup. Open the creator’s page for installation instructions. ||| Este pacote precisa de uma configuração especial. Confira as instruções de instalação na página do criador.
The runner changed or is busy. Check the selection and try again. ||| O runner mudou ou está ocupado. Confira a seleção e tente novamente.
This file already exists. No existing files will be replaced. ||| Este arquivo já existe. Nenhum arquivo existente será substituído.
Install VISE with the required plugins in this runner first. ||| Primeiro instale o VISE e os plugins necessários neste runner.
This package needs ViceHook in the runner’s mods folder. ||| Este pacote precisa do ViceHook na pasta de mods do runner.
This ASI needs a single identifiable loader. Check the creator’s instructions for VISE or ViceHook. ||| Este ASI precisa de um único carregador identificado. Veja as instruções do criador para VISE ou ViceHook.
The download does not match GitHub’s SHA-256. No files were installed. ||| O SHA-256 não corresponde ao do GitHub. Nenhum arquivo foi instalado.
GitHub is limiting requests. Try again later or open the creator’s page. ||| O GitHub está limitando as solicitações. Tente mais tarde ou abra a página do criador.
This runner has no dedicated mods folder. Check its settings or use the creator’s instructions. ||| Este runner não tem uma pasta própria de mods. Confira as configurações ou as instruções do criador.
Wait for the current operation or game to finish. ||| Aguarde o fim da operação atual ou do jogo.
Adds one shortcut to Steam that opens the launcher. Steam must be closed while it is added. ||| Adiciona um atalho no Steam que abre o launcher. O Steam deve estar fechado enquanto ele é adicionado.
Adds your own station to the radio wheel: local music, YouTube, Plex or Spotify. Install runs the author's installer for each chosen runner (VISE is installed too if it is missing). Delete keeps your music and settings. VISE is removed too when no other mod uses it. ||| Adiciona sua própria estação à roda de rádio: música local, YouTube, Plex ou Spotify. Instalar executa o instalador do autor para cada runner escolhido (o VISE também é instalado se estiver faltando). Excluir mantém sua música e configurações. O VISE também é removido quando nenhum outro mod o usa.
Allow Co-Op ||| Permitir Co-Op
Before you start the game, press Runtime and download the required files. ||| Antes de iniciar o jogo, pressione Runtime e baixe os arquivos necessários.
Direct3D Agility SDK is missing. Download it in Runtime to enable Play. ||| O Direct3D Agility SDK está faltando. Baixe-o em Runtime para ativar Jogar.
Download a ready-made build from the repository's GitHub releases. Nothing is built. ||| Baixe uma build pronta das releases do GitHub do repositório. Nada é compilado.
Download the runtime files (DLSS, Streamline, FSR, ...) next to vodka.exe. ||| Baixe os arquivos de runtime (DLSS, Streamline, FSR, ...) ao lado de vodka.exe.
Download the runtime files MiniXS uses, into its folder. ||| Baixe os arquivos de runtime que o MiniXS usa, na pasta dele.
Downloads the newest release and runs its installer. ||| Baixa a release mais recente e executa seu instalador.
Downloads the newest stable MiniXS.exe. ||| Baixa o MiniXS.exe estável mais recente.
Drop a runner folder to use it ||| Arraste uma pasta de runner para usá-la
For Darner, enable mods when asked during install. You can also change Load mods under Game Settings → Other settings → Tools. Restart the game, then press F8. ||| Para o Darner, ative os mods quando solicitado durante a instalação. Você também pode alterar Carregar mods em Configurações do jogo → Outras configurações → Ferramentas. Reinicie o jogo e pressione F8.
Found automatically: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. The title ID is different on every computer, so the launcher looks it up for you. The folder cannot be changed here. ||| Encontrado automaticamente: %LOCALAPPDATA%\larp\data\<TITLE_ID>\saves. O ID do título é diferente em cada computador, então o launcher o procura para você. A pasta não pode ser alterada aqui.
Game settings: to change the game's settings, press F10 in the game. ||| Configurações do jogo: para alterar as configurações do jogo, pressione F10 dentro dele.
Gameplay mod for VIctory, darner and the larp runners. Install asks which runner it is for. ||| Mod de gameplay para VIctory, darner e os runners larp. A instalação pergunta de qual runner se trata.
Install Stable ||| Instalar estável
Install latest release ||| Instalar a release mais recente
Keyboard and mouse controls for Vodka, through the release's own installer. Install downloads the newest release and checks it. ||| Controles de teclado e mouse para o Vodka, pelo instalador da própria release. Instalar baixa a release mais recente e a verifica.
More runners will be added in the future. ||| Mais runners serão adicionados no futuro.
Music folder ||| Pasta de música
New Mods ||| Novos mods
Nothing is copied, moved or downloaded. ||| Nada é copiado, movido ou baixado.
Open the LarpCity error guide ||| Abrir o guia de erros do LarpCity
Pick any release, pre-releases included. ||| Escolha qualquer release, incluindo pré-releases.
Remove truekeys from Vodka ||| Remover truekeys do Vodka
Steam shows this name for the Americas Launcher shortcut. Click Add your runner to steam again after changing it. ||| O Steam mostra este nome para o atalho do Americas Launcher. Clique em Adicionar seu runner ao Steam novamente depois de alterá-lo.
The commit of the latest GitHub release (recommended). ||| O commit da release mais recente do GitHub (recomendado).
The newest release with a Windows zip or exe. ||| A release mais recente com um zip ou exe para Windows.
Unlock notifications, a progress list and the 100% checklist. Installs Achievements.dll into the runners you choose: Vodka, Community CNF-Larp, Larp-AMD and MiniXS. Press F11 in the game to see the list. ||| Notificações de desbloqueio, uma lista de progresso e a checklist de 100%. Instala o Achievements.dll nos runners escolhidos: Vodka, Community CNF-Larp, Larp-AMD e MiniXS. Pressione F11 no jogo para ver a lista.
custom3 ||| custom3
dlaa ||| dlaa
dlss ||| dlss
fsr ||| fsr
fsr4 ||| fsr4
gimzzy ||| gimzzy
https://buymeacoffee.com/americaslauncher ||| https://buymeacoffee.com/americaslauncher
https://git.gtahub.st/recklessfish/CNF-Larp/ ||| https://git.gtahub.st/recklessfish/CNF-Larp/
minixs ||| minixs
new:game ||| new:game
new:gimzzy ||| new:gimzzy
new:larp ||| new:larp
new:launch ||| new:launch
new:mods ||| new:mods
new:runtime ||| new:runtime
new:savebackup ||| new:savebackup
new:vodka ||| new:vodka
original ||| original
portwatch-vi.xyz ||| portwatch-vi.xyz
runnerNew ||| runnerNew
series-s ||| series-s
series-x ||| series-x
ultraperformance ||| ultraperformance
vodka ||| vodka
zh-Hans ||| zh-Hans
zh-Hant ||| zh-Hant
Changes are saved at once. The game reads most of them while it runs. ||| As alterações são salvas imediatamente. O jogo lê a maioria delas enquanto está em execução.
Choose a SumoNoir Achievements version to download: ||| Escolha uma versão do SumoNoir Achievements para baixar:
Choose a Vise Mod + Custom Radio version to download: ||| Escolha uma versão do Vise Mod + Custom Radio para baixar:
Choose the folder that has {0} ||| Escolha a pasta que contém {0}
Choose the parent folder of Vodka's data, cache or mods folder. ||| Escolha a pasta-pai da pasta de dados, cache ou mods do Vodka.
Close Steam first, then try again. Steam rewrites its shortcut file while it runs, so the change would be lost. ||| Feche o Steam primeiro e tente novamente. O Steam reescreve o arquivo de atalho enquanto está em execução, então a alteração seria perdida.
Close the game first, then install or remove truekeys. ||| Feche o jogo primeiro e depois instale ou remova o truekeys.
Close the game first. A save cannot be restored while a game is running. ||| Feche o jogo primeiro. Um save não pode ser restaurado enquanto um jogo está em execução.
Continue? ||| Continuar?
Contributions ||| Contribuições
Cool Start ||| Cool Start
Cool Start finished. Your save exports, data, mods and custom folders were kept. ||| Cool Start concluído. Suas exportações de saves, dados, mods e pastas personalizadas foram mantidas.
Could not download Kerosene:  ||| Não foi possível baixar o Kerosene: 
Could not download Menyoo DX12:  ||| Não foi possível baixar o Menyoo DX12: 
Could not download Vise Mod + Custom Radio:  ||| Não foi possível baixar o Vise Mod + Custom Radio: 
Could not get the Vise Mod + Custom Radio installer to remove it:  ||| Não foi possível obter o instalador do Vise Mod + Custom Radio para removê-lo: 
Could not install SumoNoir Achievements:  ||| Não foi possível instalar o SumoNoir Achievements: 
Could not move the MiniXS folder:  ||| Não foi possível mover a pasta do MiniXS: 
Could not move the Vodka folder:  ||| Não foi possível mover a pasta do Vodka: 
Could not open the music folder:  ||| Não foi possível abrir a pasta de música: 
Could not open truekeys.ini:  ||| Não foi possível abrir o truekeys.ini: 
Could not read the SumoNoir Achievements release page:  ||| Não foi possível ler a página de releases do SumoNoir Achievements: 
Could not read the SumoNoir Achievements releases:  ||| Não foi possível ler as releases do SumoNoir Achievements: 
Could not read the Vise Mod + Custom Radio release page:  ||| Não foi possível ler a página de releases do Vise Mod + Custom Radio: 
Could not read the Vise Mod + Custom Radio releases:  ||| Não foi possível ler as releases do Vise Mod + Custom Radio: 
Could not start the Kerosene script:  ||| Não foi possível iniciar o script do Kerosene: 
Could not start the Menyoo installer:  ||| Não foi possível iniciar o instalador do Menyoo: 
Could not start the Vise Mod + Custom Radio installer:  ||| Não foi possível iniciar o instalador do Vise Mod + Custom Radio: 
Delete Achievements.dll from:  ||| Excluir Achievements.dll de: 
Download the runtime files that Vodka uses. "Download all" puts every file next to vodka.exe. ||| Baixe os arquivos de runtime que o Vodka usa. "Baixar tudo" coloca cada arquivo ao lado de vodka.exe.
Enable mods for Darner? Darner will load every DLL in its mods folder the next time it starts. ||| Ativar mods para o Darner? O Darner carregará cada DLL da pasta de mods na próxima vez que iniciar.
Install Achievements.dll into: ||| Instalar Achievements.dll em:
Install an older SumoNoir Achievements ||| Instalar um SumoNoir Achievements anterior
Install an older Vise Mod + Custom Radio ||| Instalar um Vise Mod + Custom Radio anterior
Install into the plugins folder of: ||| Instalar na pasta plugins de:
Installs on this PC ||| Instalados neste PC
Kerosene is not installed for any runner. ||| O Kerosene não está instalado para nenhum runner.
Larp build (not recognised) ||| Build larp (não reconhecida)
LarpCity ·  ||| LarpCity · 
Move Vodka folder ||| Mover pasta do Vodka
No SumoNoir Achievements release with an Achievements.dll was found. ||| Nenhuma release do SumoNoir Achievements com um Achievements.dll foi encontrada.
No Vise Mod + Custom Radio release with  ||| Nenhuma release do Vise Mod + Custom Radio com 
No default builds or caches to remove. Custom folders are kept. ||| Não há builds padrão nem caches para remover. As pastas personalizadas são mantidas.
No larp or Vodka runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Nenhum runner larp ou Vodka com seu exe do jogo foi encontrado. Defina primeiro a pasta do runner (no botão Jogar dele).
No releases with a Windows zip or exe were found. ||| Nenhuma release com zip ou exe para Windows foi encontrada.
No runner has a saves folder yet. Start a runner once so its saves folder (data\TITLE_ID\saves) is created. ||| Nenhum runner tem uma pasta de saves ainda. Inicie um runner uma vez para que sua pasta de saves (data\TITLE_ID\saves) seja criada.
No runner was found in that folder. Drop the folder that holds the runner's .exe. ||| Nenhum runner foi encontrado nessa pasta. Arraste a pasta que contém o .exe do runner.
No runner with its game exe was found. Install the runner first, then try again. ||| Nenhum runner com seu exe do jogo foi encontrado. Instale o runner primeiro e tente novamente.
No runner with its game exe was found. Set the runner's folder first (under its Play button). ||| Nenhum runner com seu exe do jogo foi encontrado. Defina primeiro a pasta do runner (no botão Jogar dele).
No saves were found in that folder. Choose a saves folder, the data folder that holds TITLE_ID\saves, or the runner folder that holds data. ||| Nenhum save foi encontrado nessa pasta. Escolha uma pasta de saves, a pasta data que contém TITLE_ID\saves, ou a pasta do runner que contém data.
Nothing found. Drag the runner's folder onto the launcher instead. ||| Nada encontrado. Arraste a pasta do runner para o launcher.
Pick a place outside the Vodka folder. ||| Escolha um local fora da pasta do Vodka.
Portable mode needs a writable folder. Move the launcher to a folder you can write to. ||| O modo portátil precisa de uma pasta com permissão de gravação. Mova o launcher para uma pasta onde você possa gravar.
Remove truekeys from the game folder? Its truekeys.ini (your key bindings) is deleted too. Copy that file first if you want to keep it. ||| Remover o truekeys da pasta do jogo? O truekeys.ini (suas teclas configuradas) também será excluído. Copie esse arquivo antes se quiser mantê-lo.
Restore this save into  ||| Restaurar este save em 
Search finished. ||| Pesquisa concluída.
Set the game first (its folder and game.exe). truekeys goes into the game's folder. ||| Defina primeiro o jogo (a pasta e o game.exe). O truekeys vai para a pasta do jogo.
Several runners use this folder. Check the folder shown under each runner's Play button before deleting it. ||| Vários runners usam esta pasta. Confira a pasta mostrada abaixo do botão Jogar de cada runner antes de excluí-la.
Something went wrong. The launcher stays open; restart it if it does not behave as expected. The details are also in crash.log. ||| Algo deu errado. O launcher continua aberto; reinicie-o se não funcionar como esperado. Os detalhes também estão em crash.log.
That folder is gone. ||| Essa pasta não existe mais.
The Vodka folder was moved to:  ||| A pasta do Vodka foi movida para: 
The current save there is backed up first, then replaced. The replaced folder is also kept as saves.replaced until the next restore or install. ||| O save atual ali é copiado primeiro para um backup e depois substituído. A pasta substituída também é mantida como saves.replaced até a próxima restauração ou instalação.
The game has not created its settings file yet. Start the game once (Launch Game), then open Game Settings again. ||| O jogo ainda não criou seu arquivo de configurações. Inicie o jogo uma vez (Iniciar jogo) e abra as Configurações do jogo novamente.
The game is in more than one folder. Choose the one to play; you can change it in Settings. ||| O jogo está em mais de uma pasta. Escolha a que deseja usar; você pode alterar isso em Configurações.
The game was not found. Choose the Game Folder and Game Executable yourself. ||| O jogo não foi encontrado. Escolha você mesmo a Pasta do jogo e o Executável do jogo.
The launcher does not know this build. Choose the page that should run it. Install or Update on that page would replace its files, and the launcher asks before it does. ||| O launcher não reconhece esta build. Escolha a página que deve executá-la. Instalar ou Atualizar nessa página substituiria os arquivos dela, e o launcher pergunta antes.
The minixs folder in that location is not empty. Pick another folder. ||| A pasta minixs nesse local não está vazia. Escolha outra pasta.
The save folder is gone. Start Vodka once, then press Refresh. ||| A pasta de saves sumiu. Inicie o Vodka uma vez e pressione Atualizar.
The save folder is gone. Start a Victory based runner once, then press Refresh. ||| A pasta de saves sumiu. Inicie um runner baseado em Victory uma vez e pressione Atualizar.
The save folder is gone. Start the runner once, then press Refresh. ||| A pasta de saves sumiu. Inicie o runner uma vez e pressione Atualizar.
The setup was not completed: configure did not finish. Check the log, then choose this CNF version in Quick Play again to run configure again. ||| A configuração não foi concluída: o configure não terminou. Verifique o log e escolha esta versão do CNF no Início Rápido novamente para executar o configure outra vez.
This backup is locked. ||| Este backup está bloqueado.
This replaces the runner files in a folder you chose yourself: ||| Isto substitui os arquivos do runner em uma pasta escolhida por você:
This runs the program below with nvprofile. It changes the NVIDIA driver profile for vodka.exe and any other applications sharing it. The setting stays after uninstalling Vodka. ||| Isto executa o programa abaixo com o nvprofile. Altera o perfil do driver NVIDIA para o vodka.exe e quaisquer outros aplicativos que o compartilhem. A configuração permanece após desinstalar o Vodka.
This truekeys release has no SHA-256 list, so its download cannot be checked. Install it anyway? ||| Esta release do truekeys não tem uma lista SHA-256, então o download não pode ser verificado. Instalar mesmo assim?
This victory.exe does not say which runner it is. Choose the runner that should use it. ||| Este victory.exe não informa a qual runner pertence. Escolha o runner que deve usá-lo.
To add a CNF folder you downloaded yourself, click Choose folder under the Play button, or drop the folder onto the launcher. ||| Para adicionar uma pasta CNF que você baixou, clique em Escolher pasta abaixo do botão Jogar, ou arraste a pasta para o launcher.
Use this folder for {0}? ||| Usar esta pasta para {0}?
VISE was not removed, because its installer could not be downloaded:  ||| O VISE não foi removido, porque o instalador dele não pôde ser baixado: 
VIctory build (not recognised) ||| Build VIctory (não reconhecida)
Vodka now uses  ||| O Vodka agora usa 
Wait for the current operation or game to finish before changing a Custom Runner. ||| Aguarde a operação ou o jogo atual terminar antes de alterar um Custom Runner.
Wait for the current operation or game to finish before changing the folder. ||| Aguarde a operação ou o jogo atual terminar antes de alterar a pasta.
Wait for the current operation or game to finish before deleting files. ||| Aguarde a operação ou o jogo atual terminar antes de excluir arquivos.
Wait for the current operation or game to finish before resetting storage. ||| Aguarde a operação ou o jogo atual terminar antes de redefinir o armazenamento.
Which CNF version should Quick Play use? ||| Qual versão do CNF o Início Rápido deve usar?
Which copy of the game? ||| Qual cópia do jogo?
Which runner is Kerosene for? ||| Para qual runner é o Kerosene?
Which runner is Menyoo for? ||| Para qual runner é o Menyoo?
Which runner is this? ||| Qual runner é este?
You can change it in Settings. ||| Você pode alterar isso em Configurações.
You have ||| Você tem
Your game was found and selected: ||| Seu jogo foi encontrado e selecionado:
is ready to install ||| está pronto para instalar
truekeys is not installed in the game folder yet. ||| O truekeys ainda não está instalado na pasta do jogo.
{0} is not in that folder. Pick the folder that holds its .exe. ||| {0} não está nessa pasta. Escolha a pasta que contém o .exe dele.
Select your language ||| Selecione o seu idioma
Welcome to Americas Launcher. This launcher automatically sets up, updates, builds, and launches Xbox Series X|S (GDK) compatibility layers. This project is intended only for games you legally own, unpacked on your own PC. Americas Launcher does not include, download, or distribute games, keys, or console SDK files. ||| Bem-vindo ao Americas Launcher. Este launcher configura, atualiza, compila e inicia automaticamente as camadas de compatibilidade do Xbox Series X|S (GDK). Este projeto destina-se apenas a jogos que você possui legalmente, descompactados no seu próprio PC. O Americas Launcher não inclui, não baixa nem distribui jogos, chaves ou arquivos SDK de console.
Lets Start: ||| Vamos começar:
Select Game folder and exe: ||| Selecione a pasta e o exe do jogo:
We recommend selecting the game folder and exe. ||| Recomendamos selecionar a pasta e o exe do jogo.
The game exe must be directly inside the game folder. If it is not, first move the game exe into the game folder. ||| O exe do jogo deve estar diretamente dentro da pasta do jogo. Se não estiver, primeiro mova o exe do jogo para a pasta do jogo.
Let's begin ||| Vamos começar
Welcome to ||| Boas-vindas ao
Press Play to start the game with your runner. If you skipped the runner, press Start setup here first. ||| Pressione Jogar para iniciar o jogo com o seu runner. Se você pulou o runner, pressione primeiro Iniciar configuração aqui.
Install, update and start the other runners. ||| Instale, atualize e inicie os outros runners.
Add mods to your runners and open their mod folders. ||| Adicione mods aos seus runners e abra as pastas de mods.
Change the game folder, the exe, the language and more. ||| Altere a pasta do jogo, o exe, o idioma e muito mais.
You can choose them on the first page of this setup. ||| Você pode escolhê-los na primeira página desta configuração.
Set folder and exe ||| Pasta e exe
How to use ||| Como usar
empty ||| vazio
Back ||| Voltar
Skip ||| Pular
Finish ||| Concluir
Welcome ||| Bem-vindo
to ||| ao
Setup your Runner ||| Configure seu runner
Xbox console ||| Console Xbox
Resolution ||| Resolução
Installing ||| Instalando
Install Done ||| Instalação concluída
Building ||| Compilando
Build Done ||| Compilação concluída
The install did not finish. Check the log. ||| A instalação não foi concluída. Verifique o log.
The build did not finish. Check the log. ||| A compilação não foi concluída. Verifique o log.
Building can take 5 to 10 minutes. Please wait. ||| A compilação pode levar de 5 a 10 minutos. Aguarde, por favor.
MiniXS installs its latest stable release. Nothing needs to be built. ||| O MiniXS instala a versão estável mais recente. Não é preciso compilar nada.
Click one of the runners below to set up your runner, or click Other runners to install other runners. ||| Clique em um dos runners abaixo para configurar o seu runner, ou em Outros runners para instalar outros runners.
Other runners ||| Outros runners
Some files in this runner's source were changed on this PC, and the update changes them too: ||| Alguns arquivos do código-fonte deste runner foram alterados neste PC, e a atualização também os altera:
Replace them with the new version? A copy of your files is saved first. ||| Substituí-los pela nova versão? Antes, uma cópia dos seus arquivos é salva.
Uninstall ||| Desinstalar
Uninstall this recomp from your device. ||| Desinstalar este recomp do seu dispositivo.
Uninstall Darner from your device. ||| Desinstalar o Darner do seu dispositivo.
Uninstall this CNF runner from your device. ||| Desinstalar este runner CNF do seu dispositivo.
Delete FoxHound's installed files? ||| Eliminar os ficheiros instalados do FoxHound?
The launcher did not download this copy, so it does not delete it. ||| O launcher não transferiu esta cópia, por isso não a elimina.
VarIable Weather Everywhere ||| VarIable Weather Everywhere
SixM ||| SixM
More varied weather ||| Clima mais variado
When this mod runs, Vodka's own Weather fix setting is turned off. ||| Quando este mod é executado, a opção Weather fix própria do Vodka é desligada.
Weather Settings ||| Configurações do clima
Opens VarIableWeather.ini in the mods folder. ||| Abre o VarIableWeather.ini na pasta de mods.
Weather comes in spells: fair weather from the game, then unsettled weather of clouds, rain, thunder and storms. Install asks which runner it is for. Weather Settings edits VarIableWeather.ini (spell lengths, variance, hurricanes). ||| O clima vem em períodos: primeiro o clima do jogo, depois um clima instável de nuvens, chuva, trovões e tempestades. A instalação pergunta para qual runner é. Configurações do clima edita o VarIableWeather.ini (duração dos períodos, variação, furacões).
Press F8 in the game to open the SixM menu. Choose a server to join and play together. ||| Pressione F8 no jogo para abrir o menu do SixM. Escolha um servidor para jogar juntos.
Host server ||| Hospedar servidor
Opens the hosting guide. ||| Abre o guia de hospedagem.
Multiplayer for Larp: see each other, drive, fight and talk together. Install asks which runner it is for. Host server explains how to run a server. ||| Multijogador para Larp: ver uns aos outros, dirigir, lutar e conversar juntos. A instalação pergunta para qual runner é. Hospedar servidor explica como executar um.
Vodka-RDNA ||| Vodka-RDNA
Vodka - AMD Radeon ||| Vodka - AMD Radeon
Theme ||| Tema
Dark ||| Escuro
Light ||| Claro
System ||| Sistema
Off by default. Turn it on to share one save folder between runners of the same game. Each runner keeps its own settings. ||| Desativado por padrão. Ative para compartilhar uma pasta de saves entre os runners do mesmo jogo. Cada runner mantém suas próprias configurações.
""";
}
