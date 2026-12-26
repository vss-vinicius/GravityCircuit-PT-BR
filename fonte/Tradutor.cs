// Gravity Circuit para Windows, Steam 23498764. Instalador local da tradução PT-BR.
// Requer .NET Framework 4.5 ou mais recente. Não altera o executável nem solicita privilégios.
using System;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using System.Windows.Forms;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Reflection;
using Microsoft.Win32;
using System.Linq;

public sealed class Item {
    public string name {get;set;}
    public string sha {get;set;}
    public string src {get;set;}
    public long offset {get;set;}
    public int size {get;set;}
    public object[][] changes {get;set;}
}
public sealed class Tabela {
    public long size {get;set;}
    public Item[] files {get;set;}
    public Item[] scripts {get;set;}
}
internal sealed class Traducao {
    internal static readonly string Pasta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"Gravity Circuit");
    internal const string Build = "Steam para Windows   /   1.2.2   /   build 23498764";
    static readonly UTF8Encoding utf = new UTF8Encoding(false,true);
    readonly Dictionary<string,byte[]> recursos = new Dictionary<string,byte[]>();
    readonly Tabela lista;
    readonly Item[] itens;
    readonly string raiz;
    internal static string Resumo(byte[] b) {
        using (SHA256 h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(b)).Replace("-","").ToLowerInvariant();
    }
    internal Traducao(string destino) {
        raiz = Path.GetFullPath(destino);
        using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("dados.zip"))
        using (ZipArchive z = new ZipArchive(s,ZipArchiveMode.Read)) {
            foreach (var e in z.Entries) using (var a=e.Open()) using (var b=new MemoryStream()) {
                a.CopyTo(b); recursos.Add(e.FullName,b.ToArray());
            }
        }
        lista = new JavaScriptSerializer().Deserialize<Tabela>(utf.GetString(recursos["patch.json"]));
        itens = lista.files.Concat(lista.scripts).ToArray();
        if (itens.Length!=59 || itens.Select(i=>i.name).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=59) throw new InvalidDataException("O pacote está incompleto.");
        foreach (Item i in lista.files) if (Resumo(recursos[i.name])!=i.sha) throw new InvalidDataException("Falha de integridade em "+i.name);
    }
    internal static string Detectar() {
        var pastas = new List<string>{@"D:\SteamLibrary",Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam")};
        try {
            string steam=Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string;
            if (!String.IsNullOrWhiteSpace(steam)) pastas.Add(steam);
        } catch (System.Security.SecurityException) {} catch (UnauthorizedAccessException) {}
        foreach (string p in pastas.ToArray()) {
            string v=Path.Combine(p,@"steamapps\libraryfolders.vdf");
            if (File.Exists(v)) foreach (string linha in File.ReadLines(v)) {
                Match m=Regex.Match(linha,"^\\s*\"path\"\\s*\"([^\"]+)\"");
                if (m.Success) pastas.Add(m.Groups[1].Value.Replace(@"\\",@"\"));
            }
        }
        foreach (string p in pastas) {
            string exe=Path.Combine(p,@"steamapps\common\Gravity Circuit\win64_steam\GravityCircuit.exe");
            if (File.Exists(exe)) return exe;
        }
        return "";
    }
    string Alvo(Item i) {
        if (!Regex.IsMatch(i.name,@"^(content|lua)/([a-zA-Z0-9_-]+/)*[a-zA-Z0-9_-]+\.(lua|csv|png)$")) throw new InvalidDataException("Caminho inválido.");
        string path=Path.Combine(raiz,i.name.Replace('/','\\'));
        for (string p=path;p!=null && p.Length>=raiz.Length;p=Path.GetDirectoryName(p)) {
            if ((File.Exists(p)||Directory.Exists(p)) && (File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)
                throw new IOException("Não é possível aplicar a tradução em pastas ou arquivos redirecionados. Confira "+p);
        }
        return path;
    }
    internal List<Item> Conferir() {
        var atuais=new List<Item>();
        foreach (Item i in itens) {
            string p=Alvo(i);
            if (!File.Exists(p)) continue;
            if (Resumo(File.ReadAllBytes(p))!=i.sha) throw new IOException("Arquivo diferente encontrado em "+p+". Confira se há outro mod. O arquivo foi preservado.");
            atuais.Add(i);
        }
        return atuais;
    }
    static void JogoFechado() {
        if (Process.GetProcessesByName("GravityCircuit").Length!=0) throw new IOException("Feche o Gravity Circuit e tente de novo.");
    }
    internal void Instalar(string jogo) {
        JogoFechado();
        var atuais=Conferir();
        if (!File.Exists(jogo)||!Path.GetFileName(jogo).Equals("GravityCircuit.exe",StringComparison.OrdinalIgnoreCase)) throw new FileNotFoundException("Selecione GravityCircuit.exe na pasta win64_steam.");
        using (var arq=File.OpenRead(jogo)) {
            if (arq.Length!=lista.size) throw new InvalidDataException("Versão incompatível. Use o build 23498764 da Steam. Nenhum arquivo foi gravado.");
            foreach (var i in lista.scripts) {
                arq.Position=i.offset;
                byte[] bytes;
                using (var br=new BinaryReader(arq,utf,true)) bytes=br.ReadBytes(i.size);
                using (var entrada=new MemoryStream(bytes))
                using (var d=new DeflateStream(entrada,CompressionMode.Decompress))
                using (var saida=new MemoryStream()) {
                    d.CopyTo(saida);bytes=saida.ToArray();
                }
                if (Resumo(bytes)!=i.src) throw new InvalidDataException("A versão do jogo difere da esperada. Nada foi gravado.");
                string t=utf.GetString(bytes);
                foreach (var op in i.changes) {
                    int pos=Convert.ToInt32(op[0]);
                    t=t.Remove(pos,Convert.ToInt32(op[1])).Insert(pos,(string)op[2]);
                }
                bytes=utf.GetBytes(t);
                if (Resumo(bytes)!=i.sha) throw new InvalidDataException("Falha na validação de "+i.name);
                recursos[i.name]=bytes;
            }
        }
        var novos=new List<string>();
        try {
            foreach (var i in itens.Except(atuais)) {
                string caminho=Alvo(i);
                Directory.CreateDirectory(Path.GetDirectoryName(caminho));
                using (var s=new FileStream(caminho,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                    novos.Add(caminho);
                    byte[] bytes=recursos[i.name];
                    s.Write(bytes,0,bytes.Length);
                }
            }
            if (Conferir().Count!=itens.Length) throw new IOException("A instalação não foi concluída.");
        } catch {
            foreach (string p in novos) if (File.Exists(p)) File.Delete(p);
            throw;
        }
    }
    internal void Remover() {
        JogoFechado();
        foreach (var i in Conferir()) {
            string p=Alvo(i);
            if (Resumo(File.ReadAllBytes(p))==i.sha) File.Delete(p);
        }
    }
}

internal sealed class Janela : Form {
    readonly Traducao pacote = new Traducao(Traducao.Pasta);
    readonly Color vinho = Color.FromArgb(169,24,57), tinta = Color.FromArgb(43,35,56);
    Label estado;
    TextBox caminho;
    Button instalar, remover;
    Label Texto(string s, int x, int y, int w, int h, float em, FontStyle estilo, Color cor) {
        var l=new Label {Text=s,Bounds=new Rectangle(x,y,w,h),Font=new Font("Segoe UI",em,estilo,GraphicsUnit.Pixel),ForeColor=cor,BackColor=Color.Transparent,TextAlign=ContentAlignment.MiddleLeft};
        Controls.Add(l);return l;
    }
    Button Botao(string s, int x, int y, int w, int h, Color fundo, Color cor, Action a) {
        var b=new Button {Text=s, Bounds=new Rectangle(x,y,w,h), BackColor=fundo,ForeColor=cor,FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",14,FontStyle.Bold,GraphicsUnit.Pixel),Cursor=Cursors.Hand};
        b.FlatAppearance.BorderSize=0;
        b.Click+=(o,e)=>{try{a();}catch(Exception ex){MessageBox.Show(this,ex.Message,"Gravity Circuit | PT-BR",MessageBoxButtons.OK,MessageBoxIcon.Warning);}};
        Controls.Add(b);return b;
    }
    internal Janela() {
        Text="Gravity Circuit | Português do Brasil";
        StartPosition=FormStartPosition.CenterScreen; FormBorderStyle=FormBorderStyle.FixedDialog;
        MaximizeBox=false;ShowIcon=false;ClientSize=new Size(612,352);
        BackColor=Color.FromArgb(250,249,252);
        Texto("GRAVITY CIRCUIT     /     TRADUÇÃO NÃO OFICIAL     1.0",26,20,560,20,13,FontStyle.Bold,vinho);
        Texto("Português do Brasil",24,42,570,46,33,FontStyle.Bold,tinta);
        Texto(Traducao.Build,26,88,550,25,15,FontStyle.Regular,tinta);
        Texto("Executável do jogo",26,131,540,22,14,FontStyle.Bold,tinta);
        caminho=new TextBox {Bounds=new Rectangle(27,161,447,30), ReadOnly=true,Font=new Font("Segoe UI",15,FontStyle.Regular,GraphicsUnit.Pixel),Text=Traducao.Detectar(), BackColor=Color.White};
        Controls.Add(caminho);
        Color claro=Color.FromArgb(231,228,237);
        Botao("Procurar",484,158,101,32,claro,tinta,Escolher);
        estado=Texto("",26,202,565,36,15,FontStyle.Bold,vinho);
        Texto("Os arquivos da Steam e os seus saves ficam intactos.",26,237,565,22,14,FontStyle.Regular,tinta);
        instalar=Botao("Instalar PT-BR",26,281,220,45,vinho,Color.White,()=>{
            if (String.IsNullOrEmpty(caminho.Text)) Escolher();
            if (String.IsNullOrEmpty(caminho.Text))return;
            pacote.Instalar(caminho.Text); Atualizar();
            MessageBox.Show(this,"Tradução instalada e conferida. Abra o jogo pela Steam.","Tudo pronto");
        });
        Botao("Verificar",258,281,152,45,claro,tinta,Atualizar);
        remover=Botao("Remover PT-BR",422,281,163,45,claro,vinho,()=>{
            if(MessageBox.Show(this,"Remover somente os arquivos desta tradução?","Remover PT-BR",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes){pacote.Remover();Atualizar();}
        });
        Atualizar();
    }
    void Atualizar(){
        var n=pacote.Conferir().Count;
        estado.Text=n==59?"PT-BR instalado. Os 59 arquivos foram verificados.":n==0?"PT-BR ainda não instalado.":"Instalação parcial. "+n+" de 59 arquivos presentes.";
        instalar.Enabled=n<59;remover.Enabled=n>0;
    }
    void Escolher() {
        using (var d=new OpenFileDialog{Title="Localizar o jogo",Filter="Gravity Circuit|GravityCircuit.exe",CheckFileExists=true}) {
            if(d.ShowDialog(this)==DialogResult.OK)caminho.Text=d.FileName;
        }
    }
    [STAThread] static void Main() {
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        try { Application.Run(new Janela()); } catch(Exception e) {MessageBox.Show(e.Message,"Gravity Circuit | PT-BR",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
    }
}
