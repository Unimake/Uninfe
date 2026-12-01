@ECHO OFF
SETLOCAL
CHCP 65001
::Variáveis
FOR %%I IN ("%~dp0..\..\Unimake.DFe") DO SET "dfeRepoDir=%%~fI"
SET "filesDir=%dfeRepoDir%\source\Unimake.DFe\Compilacao\INTEROP_Release"
FOR %%I IN ("%dfeRepoDir%\..\..\instaladores") DO SET "setupOutputDir=%%~fI"
SET istool="c:\Program Files (x86)\Inno Setup 6\ISCC.exe"
SET "caminhoAssinar=\\192.168.0.48\assinar"

IF NOT EXIST "%dfeRepoDir%\source\Unimake.DFe.sln" (
   ECHO ERRO: checkout Unimake.DFe nao encontrado ao lado do UniNFe.
   EXIT /B 1
)
PUSHD "%~dp0"
IF ERRORLEVEL 1 EXIT /B 1

::Prepara
DEL /S /Q "%cd%\err"
RD /S /Q "%filesDir%"

if /i "%1"=="windev" goto setupWindev

goto setupNormal

:setupWindev
@ECHO ----------------------------------------------------------------------------------
@ECHO Compilando Unimake.DFe para WINDEV
@ECHO ----------------------------------------------------------------------------------

goto compilarDLL

:setupNormal
@ECHO ----------------------------------------------------------------------------------
@ECHO Compilando Unimake.DFe
@ECHO ----------------------------------------------------------------------------------

goto compilarDLL

:compilarDLL
dotnet build "%dfeRepoDir%\source\Unimake.DFe.sln" --configuration INTEROP_Release --force
IF ERRORLEVEL 1 GOTO erroGeracao

pause

@ECHO:
@ECHO:
@ECHO:
@ECHO:
@ECHO:
@ECHO ----------------------------------------------------------------------------------
@ECHO Limpando diretório de release
@ECHO ----------------------------------------------------------------------------------

::Apaga os arquivos desnecessários
DEL /S /Q "%filesDir%\*.xml"
DEL /S /Q "%filesDir%\*.pdb"
DEL /S /Q "%filesDir%\*.json"
DEL /S /Q "%filesDir%\App.config"
DEL /S /Q "%filesDir%\TesteDLL_Unimake.Business.DFe.exe"
DEL /S /Q "%filesDir%\Microsoft.VisualStudio.QualityTools.UnitTestFramework.dll"
DEL /S /Q "%filesDir%\TesteDLL_Unimake.Business.DFe.exe.config"

::Apaga os arquivos desnecessários
DEL /S /Q "%filesDir%\net462\*.xml"
DEL /S /Q "%filesDir%\net462\*.pdb"
DEL /S /Q "%filesDir%\net462\*.json"
DEL /S /Q "%filesDir%\net462\App.config"

::Apaga os arquivos desnecessários
DEL /S /Q "%filesDir%\net472\*.xml"
DEL /S /Q "%filesDir%\net472\*.pdb"
DEL /S /Q "%filesDir%\net472\*.json"
DEL /S /Q "%filesDir%\net472\App.config"
DEL /S /Q "%filesDir%\net472\Unimake.Business.DFe.dll"

::As dependencias Unimake.* sao as produzidas pelo build atual, sem sobrescrita por testes antigos.

::Valida as DLLs de runtime da Unimake.DFe (CIOT, AACBS e demais servicos)
@ECHO ----------------------------------------------------------------------------------
@ECHO Validando DLLs de runtime da Unimake.DFe
@ECHO ----------------------------------------------------------------------------------

Goto validarDllsCIOT

:validarDllsCIOT
   if not exist "%filesDir%\netstandard2.0\GeradorCIOTShared.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\Microsoft.Bcl.AsyncInterfaces.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Buffers.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Memory.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Net.Http.Json.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Numerics.Vectors.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Runtime.CompilerServices.Unsafe.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Text.Encodings.Web.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Text.Json.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Threading.Tasks.Extensions.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Net.Http.WinHttpHandler.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\Unimake.Business.DFe.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\Unimake.Utils.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\Unimake.Cryptography.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\Unimake.Extensions.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\Newtonsoft.Json.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Security.Cryptography.Xml.dll" goto erroDllsCIOT
   if not exist "%filesDir%\net472\Unimake.Security.Platform.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\BouncyCastle.Cryptography.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\Microsoft.Bcl.Cryptography.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\Microsoft.CSharp.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Formats.Asn1.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.IO.Pipelines.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Security.AccessControl.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Security.Cryptography.Cng.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Security.Cryptography.Pkcs.dll" goto erroDllsCIOT
   if not exist "%filesDir%\netstandard2.0\System.Security.Principal.Windows.dll" goto erroDllsCIOT
   goto assinarDlls

:erroDllsCIOT
   @ECHO ----------------------------------------------------------------------------------
   @ECHO ERRO: DLLs de runtime da Unimake.DFe (CIOT, AACBS e demais servicos) não foram encontradas.
   @ECHO Verifique a compilação INTEROP_Release antes de gerar o setup.
   @ECHO ----------------------------------------------------------------------------------
   pause
   POPD
   exit /B 1

:assinarDlls

::Ações
@ECHO ----------------------------------------------------------------------------------
@ECHO Assinando executáveis e dlls
@ECHO ----------------------------------------------------------------------------------
copy "%filesDir%\netstandard2.0" \\192.168.0.48\assinar\arquivos

echo. > "%caminhoAssinar%\assinar.txt"

Goto loopAssinarStandard

:loopAssinarStandard
   echo Aguardando arquivos serem assinados...
   timeout /t 5 >nul  
   if not exist "%caminhoAssinar%\assinado.txt" goto loopAssinarStandard
   del "%caminhoAssinar%\assinado.txt" /q
   goto copiarStandard

:copiarStandard

   copy \\192.168.0.48\assinar\arquivos "%filesDir%\netstandard2.0"
   del \\192.168.0.48\assinar\arquivos\*.dll

   copy "%filesDir%\net472" \\192.168.0.48\assinar\arquivos
   
   echo. > "%caminhoAssinar%\assinar.txt"
   
   goto loopAssinarNet472
   
:loopAssinarNet472
   echo Aguardando arquivos serem assinados...
   timeout /t 5 >nul  
   if not exist "%caminhoAssinar%\assinado.txt" goto loopAssinarNet472
   del "%caminhoAssinar%\assinado.txt" /q
   goto copiarNet472
   
:copiarNet472   
   copy \\192.168.0.48\assinar\arquivos "%filesDir%\net472"
   del \\192.168.0.48\assinar\arquivos\*.dll
	
	goto gerarSetup

:gerarSetup
@ECHO ----------------------------------------------------------------------------------
@ECHO Compilando script
@ECHO ----------------------------------------------------------------------------------

 if /i "%1"=="windev" goto windev

 CALL %istool% /DDFeRoot="%dfeRepoDir%" /O"%setupOutputDir%" Unimake.DFe.iss
 IF ERRORLEVEL 1 GOTO erroGeracao
 
 Goto gerarSetupFim
 
:windev 
 CALL %istool% /DDFeRoot="%dfeRepoDir%" /O"%setupOutputDir%" Unimake.DFe_For_WINDEV.iss
 IF ERRORLEVEL 1 GOTO erroGeracao
 Goto gerarSetupFim

:gerarSetupFim
@ECHO:
@ECHO ----------------------------------------------------------------------------------
@ECHO Verifique as mensagens de erro. Pressione CTRL+C para terminar a compilação ou ...
@ECHO ----------------------------------------------------------------------------------

@ECHO:
@ECHO:
@ECHO:
@ECHO:
@ECHO:
@ECHO:
@ECHO ----------------------------------------------------------------------------------
@ECHO Assinando o instalador
@ECHO ----------------------------------------------------------------------------------

copy "%setupOutputDir%\Install_Unimake.DFe.exe" \\192.168.0.48\assinar\arquivos\Install_Unimake.DFe.exe
echo. > "%caminhoAssinar%\assinar.txt"

:loopAssinarSetup
   echo Aguardando arquivos serem assinados...
   timeout /t 5 >nul  
   if not exist "%caminhoAssinar%\assinado.txt" goto loopAssinarSetup
   del "%caminhoAssinar%\assinado.txt" /q

   copy \\192.168.0.48\assinar\arquivos\Install_Unimake.DFe.exe "%setupOutputDir%\Install_Unimake.DFe.exe"
   del \\192.168.0.48\assinar\arquivos\Install_Unimake.DFe.exe
   
   if /i "%1"=="windev" goto fimWindev
   
   python "c:\program files (x86)\s3cmd\s3cmd" put "%setupOutputDir%\Install_Unimake.DFe.exe" s3://unimakedownload/Install_Unimake.DFe.exe --acl-public
   call sendftp.bat "Install_Unimake.DFe.exe"
  
   goto ok
   
:fimWindev
 del "%setupOutputDir%\Install_Unimake.DFe_for_windev.exe"
 ren "%setupOutputDir%\Install_Unimake.DFe.exe" Install_Unimake.DFe_for_windev.exe
 goto ok

:ok
 POPD
 exit /B 0
:erroGeracao
 ECHO ERRO: build ou compilacao do instalador falhou. Geracao interrompida antes da proxima etapa.
 POPD
 EXIT /B 1
