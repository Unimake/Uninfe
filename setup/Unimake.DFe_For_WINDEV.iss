#include ReadReg(HKEY_LOCAL_MACHINE,'Software\Sherlock Software\InnoTools\Downloader','ScriptPath','')

#ifndef DFeRoot
#define DFeRoot "..\..\Unimake.DFe"
#endif

#define MyAppName "Unimake.DFe"
#define MyAppVersion GetVersionNumbersString(DFeRoot + "\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\Unimake.Business.DFe.dll")
#define MyAppPublisher "Unimake Software"
#define MyAppURL "http://www.uninfe.com.br"
#define MyAppExeName "Unimake.Business.DFe.dll"

[Setup]
; NOTE: The value of AppId uniquely identifies this application.
; Do not use the same AppId value in installers for other applications.
; (To generate a new GUID, click Tools | Generate GUID inside the IDE.)
AppId={{2D3EF4D3-10CF-4225-9669-2993963D6CEF}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
;AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
VersionInfoCompany=Unimake Software
DefaultDirName={commonpf}\Unimake\{#MyAppName}
DisableDirPage=yes
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
; LicenseFile="..\..\fontes\Package\licen�as\licenca.txt"
OutputDir=\projetos\instaladores
OutputBaseFilename=Install_Unimake.DFe
Compression=lzma
SolidCompression=yes
AppCopyright=Unimake Software
AppMutex=Unimake.DFe_MUTEX
AllowUNCPath=False
VersionInfoVersion={#MyAppVersion}
VersionInfoCopyright=2020 - Todos os direitos reservados
VersionInfoProductName=Unimake.DFe
VersionInfoProductVersion={#MyAppVersion}
VersionInfoProductTextVersion={#MyAppVersion}
UsePreviousAppDir=False
PrivilegesRequired=admin

[Languages]
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Icons]

[ThirdParty]
UseRelativePaths=True

[LangOptions]

[Files]
;----------------------------------------------------------------------------------------------------
;Exemplo e dll em WINDEV
;----------------------------------------------------------------------------------------------------
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Security.Cryptography.Xml.dll"; DestDir: "{app}"; Flags: ignoreversion
;----------------------------------------------------------------------------------------------------
;Registrar
;----------------------------------------------------------------------------------------------------
Source: "Register_UnimakeDFe.bat"; DestDir: "{app}"; Flags: ignoreversion
Source: "Unregister_UnimakeDFe.bat"; DestDir: "{app}"; Flags: ignoreversion
;----------------------------------------------------------------------------------------------------
;.netstandard
;----------------------------------------------------------------------------------------------------
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\Unimake.Business.DFe.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\Unimake.Utils.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\Unimake.Cryptography.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\Unimake.Extensions.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\Newtonsoft.Json.dll"; DestDir: "{app}"; Flags: ignoreversion
;----------------------------------------------------------------------------------------------------
;Gerador de CIOT em produção e dependências
;----------------------------------------------------------------------------------------------------
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\GeradorCIOTShared.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\Microsoft.Bcl.AsyncInterfaces.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Buffers.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Memory.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Net.Http.Json.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Numerics.Vectors.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Runtime.CompilerServices.Unsafe.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Text.Encodings.Web.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Text.Json.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Threading.Tasks.Extensions.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Net.Http.WinHttpHandler.dll"; DestDir: "{app}"; Flags: ignoreversion

;----------------------------------------------------------------------------------------------------
;Dependencias de runtime da compilacao INTEROP (inclui o parser JSON do AACBS).
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\BouncyCastle.Cryptography.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\Microsoft.Bcl.Cryptography.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\Microsoft.CSharp.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Formats.Asn1.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.IO.Pipelines.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Security.AccessControl.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Security.Cryptography.Cng.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Security.Cryptography.Pkcs.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\netstandard2.0\System.Security.Principal.Windows.dll"; DestDir: "{app}"; Flags: ignoreversion
;DLLs net472
;----------------------------------------------------------------------------------------------------
Source: "{#DFeRoot}\source\Unimake.DFe\Compilacao\INTEROP_Release\net472\Unimake.Security.Platform.dll"; DestDir: "{app}"; Flags: ignoreversion

[Run]
Filename: "{app}\Register_UnimakeDFe.bat"; Flags: runhidden; StatusMsg: "Registrando dll"

[UninstallDelete]
Type: filesandordirs; Name: "{app}\Unimake.DFe"

[Code]
//incialização do setup. É sempre chamada pelo Inno ao iniciar o setup
procedure InitializeWizard();
var
    filename  : string;
    regresult : cardinal;
begin
    // verifica se o framework 4.7.2 sp1 está instalado.
    // mais detalhes para outros frameworks: https://msdn.microsoft.com/pt-br/library/Hh925568(v=VS.110).aspx
    RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\full', 'Release', regresult);
    //< 461808 
    if regresult < 461808 then begin
      // definir o caminho do arquivo
      filename := expandconstant('{tmp}\fx472.exe');

      // não está instalado. Exibir a mensagem para o usuário se deseja instalar o fw
      if MsgBox('Para continuar a instalação é necessário fazer o download do Framework 4.7.2. Deseja continuar?', mbInformation, mb_YesNo) = idYes then begin
          //iniciar o itd
          itd_init;

          //adiciona um arquivo na fila de downloads. (pode se adicionar quantos forem necessários)
          itd_addfile('http://unimake2.com.br/NDP472-KB4054530-x86-x64-AllOS-ENU.exe', filename);
          itd_addmirror('http://74.222.1.252/download/NDP472-KB4054530-x86-x64-AllOS-ENU.exe', filename)

          //aqui dizemos ao itd que é para fazer o download após o inno exibir a tela de preparação do setup
          itd_downloadafter(wpReady);
        end else begin
          // o usuário optou por não fazer o download do fw, então avisamos de onde ele pode baixar
          MsgBox('O link para download manual do framework � http://go.microsoft.com/fwlink/?linkid=863265', mbInformation, mb_Ok);
      end
    end
end;

//Este método é chamado pelo Inno ao clicar em próximo. Neste momento a interface já está criada
procedure CurStepChanged(CurStep: TSetupStep);
var
    filename  : string;
    ErrorCode: Integer;
begin

filename := expandconstant('{tmp}\fx472.exe');

if CurStep = ssInstall then begin
    
    // este passo só irá acontecer após o download do arquivo.
    // para evitar erros, validamos se o arquivo foi baixado. Se não foi, continua com o setup.
    if fileExists(filename) then begin
       // foi baixado. Executar o instalador do fw.
       if not ShellExec('', filename,'', '', SW_SHOW, ewWaitUntilTerminated, ErrorCode) then begin
         // Xi! Deu erro.
         if ErrorCode <> 0 then begin
              MsgBox('Erro ao executar o arquivo ' + filename + chr(13) + SysErrorMessage(ErrorCode), mbError, mb_Ok);
         end;
       end
    end;
end;
end;
