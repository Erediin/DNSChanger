<p align="center"><img src="assets/icon.png" width="96" alt="DNS Changer"></p>
<h1 align="center">DNS Changer</h1>
<p align="center">Troque o DNS de uma conexão do Windows em poucos cliques.</p>
<p align="center">
  <a href="https://github.com/Erediin/DNSChanger/releases/latest/download/Setup.exe"><img alt="Baixar instalador" src="https://img.shields.io/badge/Baixar_instalador-7844DC?style=for-the-badge&amp;logo=github&amp;logoColor=white"></a>
  <a href="https://github.com/Erediin/DNSChanger/releases/latest/download/DNSChanger.exe"><img alt="Baixar portátil" src="https://img.shields.io/badge/Vers%C3%A3o_port%C3%A1til-28233F?style=for-the-badge&amp;logo=github&amp;logoColor=white"></a>
</p>

Escolha uma conexão ativa, confira os servidores atuais e aplique **Cloudflare**, **Google**, **Quad9** ou **Automático (DHCP)**. Por padrão, só o IPv4 é alterado. Ative o IPv6 se quiser configurar os dois protocolos.

<p align="center"><img src="docs/preview.png" width="480" alt="DNS Changer com Ethernet e Cloudflare selecionados"></p>

## Downloads

Windows 10 ou 11 de 64 bits com .NET Framework 4.8. Interface em português.

| Arquivo | Uso |
| --- | --- |
| [Setup.exe](https://github.com/Erediin/DNSChanger/releases/latest/download/Setup.exe) | Instala no perfil do usuário e cria atalhos. Abra novamente para reinstalar ou remover. |
| [DNSChanger.exe](https://github.com/Erediin/DNSChanger/releases/latest/download/DNSChanger.exe) | Portátil. Abra diretamente, sem instalar. |
| [DNSChanger-Setup.zip](https://github.com/Erediin/DNSChanger/releases/latest/download/DNSChanger-Setup.zip) | Instalador compactado. Extraia antes de abrir. |
| [SHA256SUMS.txt](https://github.com/Erediin/DNSChanger/releases/latest/download/SHA256SUMS.txt) | Compare com a saída de `Get-FileHash .\DNSChanger.exe` no PowerShell. |

Os executáveis não têm assinatura digital. O Windows pode exibir um aviso de editor desconhecido.

## Como usar

1. Selecione a conexão. Use o botão de atualizar se acabou de conectar uma VPN ou trocar de rede.
2. Anote os endereços atuais caso precise recuperar uma configuração manual. Escolha o provedor e confira a opção de IPv6.
3. Clique em **Aplicar** e autorize o Windows. O aplicativo usa o netsh para alterar a conexão escolhida. Confira o resultado em **DNS atual**.

**Automático** volta a usar os servidores fornecidos pela rede. Se você alterou o IPv6, ative a opção também ao restaurar. Desinstalar o programa mantém o DNS configurado. Redes corporativas e VPNs podem depender de servidores internos.

## Compilar e testar

No Windows, abra o terminal na raiz do projeto e execute ` .\build.cmd `. O script usa o compilador C# do .NET Framework e o Windows PowerShell. Os quatro arquivos de distribuição ficam em `dist`.

- `dist\DNSChanger.exe /test` testa a interface e os comandos planejados sem aplicar DNS. Requer uma conexão IPv4 ativa e gera imagens na pasta atual. Confira os dados de rede antes de compartilhar capturas.
- `dist\Setup.exe /test` testa instalação, reinstalação, atalhos e remoção em uma pasta temporária.

Para publicar, atualize a versão em Version.cs e Setup.cs e envie uma tag como `v1.0.0`. O GitHub Actions compila o projeto e anexa os quatro arquivos à release.

[Licença MIT](LICENSE) · [Relatar um problema](https://github.com/Erediin/DNSChanger/issues)
