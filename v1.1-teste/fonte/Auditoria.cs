// Leitura estática do ZIP anexado ao jogo. Não extrai arquivos nem executa código Lua.
using System;
using System.IO;
using System.IO.Compression;
using System.IO.MemoryMappedFiles;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Linhas = System.Collections.Generic.Dictionary<string, string>;

internal static class Auditoria {
    static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);
    static readonly Regex Tabela = new Regex(@"^content/csv/(?:lua/)?(en|pt)/([^/]+)\.(csv|lua)$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    static readonly Regex Versao = new Regex(@"\bversion\s*:|[""']\s*(?:game\s+)?ver(?:sion)?\.?\s*[:\d""']",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    // ZIP convencional. O deslocamento do diretório pode ser absoluto ou relativo ao início do ZIP.
    static MemoryMappedFile AbrirZip(FileStream arq, out long origem, out long comprimento) {
        using (var br = new BinaryReader(arq, Utf8, true)) {
            long inicio = Math.Max(0, arq.Length - 1024 * 1024);
            arq.Position = inicio;
            byte[] fim = br.ReadBytes((int)(arq.Length - inicio));
            for (int i = fim.Length - 22; i >= 0; --i) {
                if (fim[i] != 80 || BitConverter.ToUInt32(fim,i) != 0x06054b50) continue;
                int total = BitConverter.ToUInt16(fim,i+10);
                long tamanho = BitConverter.ToUInt32(fim,i+12);
                long diretorio = inicio + i - tamanho;
                origem = diretorio - BitConverter.ToUInt32(fim,i+16);
                long limite = inicio + i + 22 + BitConverter.ToUInt16(fim,i+20);
                if (origem < 0 || limite > arq.Length || total == 0 || total == 65535 ||
                    tamanho < 46L * total || tamanho > 32 * 1024 * 1024 ||
                    BitConverter.ToUInt32(fim,i+4) != 0 || BitConverter.ToUInt16(fim,i+8) != total) continue;
                arq.Position = diretorio;
                if (br.ReadUInt32() != 0x02014b50) continue;
                comprimento = limite - origem;
                return MemoryMappedFile.CreateFromFile(arq, null, 0, MemoryMappedFileAccess.Read,
                    HandleInheritability.None, true);
            }
        }
        throw new InvalidDataException("ZIP do jogo ausente, incompleto ou em formato não compatível.");
    }

    static string Ler(ZipArchiveEntry e, ref long restante) {
        if (e.Length > 8 * 1024 * 1024 || e.Length > restante)
            throw new InvalidDataException("Limite de leitura excedido.");
        restante -= e.Length;
        using (Stream s = e.Open())
        using (var br = new BinaryReader(s, Utf8)) {
            byte[] b = br.ReadBytes((int)e.Length);
            if (b.Length != e.Length || s.ReadByte() != -1)
                throw new InvalidDataException("Tamanho de entrada inconsistente.");
            return Utf8.GetString(b).TrimStart('\uFEFF');
        }
    }

    static void Adicionar(Linhas d, string k, string v) {
        if (k.StartsWith("[KEY]", StringComparison.OrdinalIgnoreCase)) return;
        if (String.IsNullOrWhiteSpace(k) || d.ContainsKey(k))
            throw new InvalidDataException("Chave vazia ou repetida em " + k);
        d.Add(k, v);
    }

    // CSV do Gravity Circuit. Aceita aspas duplicadas, campo final vazio e quebras entre aspas.
    static void Csv(string s, Linhas d) {
        var campos = new List<string>();
        var valor = new StringBuilder();
        bool aspas = false;
        for (int i = 0; i <= s.Length; i++) {
            char c = i < s.Length ? s[i] : '\n';
            if (aspas) {
                if (c != '"') valor.Append(c);
                else if (i + 1 < s.Length && s[i+1] == '"') { valor.Append(c); i++; }
                else aspas = false;
            } else if (c == '"' && valor.Length == 0) aspas = true;
            else if (c == ';' || c == '\n' || c == '\r') {
                campos.Add(valor.ToString());
                valor.Clear();
                if (c == ';') continue;
                if (campos.Any(v => !String.IsNullOrWhiteSpace(v))) {
                    if (campos.Count < 2) throw new InvalidDataException("Linha sem separador CSV.");
                    Adicionar(d, campos[0], campos[1]);
                }
                campos.Clear();
            } else valor.Append(c);
        }
        if (aspas) throw new InvalidDataException("Aspas incompletas no CSV.");
    }

    // Reconhece apenas tabelas estáticas. Nunca avalia expressões do arquivo.
    const string Literal = @"""(?:\\[\s\S]|[^""\\])*""|'(?:\\[\s\S]|[^'\\])*'|\[\[[\s\S]*?\]\]";
    const string Espaco = @"(?:\s|--[^\r\n]*)*";
    static readonly Regex Inicio = new Regex(@"\A" + Espaco + @"(?:return\s*|(?:local\s+)?\w+\s*=\s*)?\{");
    static readonly Regex Par = new Regex(@"\G" + Espaco + @"(?:\[\s*(" + Literal +
        @")\s*\]|([A-Za-z_]\w*))\s*=\s*(" + Literal + @")\s*(?:[,;]|(?=\}))");
    static readonly Regex Fim = new Regex(@"\G" + Espaco + @"\}\s*;?\s*(?:return\s+\w+\s*;?)?" + Espaco + @"\z");

    static string LerLiteral(string s) {
        if (s[0] == '[') return s.Substring(2, s.Length-4);
        return Regex.Replace(s.Substring(1,s.Length-2), @"\\(\d{1,3}|x[0-9a-fA-F]{2}|[\s\S])", m => {
            string a = m.Groups[1].Value;
            if (a.Length == 3 && a[0] == 'x') return ((char)Convert.ToInt32(a.Substring(1),16)).ToString();
            if (Char.IsDigit(a[0])) return ((char)Int32.Parse(a)).ToString();
            int i = "abfnrtv".IndexOf(a[0]);
            return i < 0 ? a : "\a\b\f\n\r\t\v"[i].ToString();
        });
    }

    static Linhas Analisar(string s, bool lua) {
        var d = new Linhas(StringComparer.Ordinal);
        if (!lua) Csv(s,d);
        else {
            Match m = Inicio.Match(s);
            if (!m.Success) throw new InvalidDataException("Tabela Lua não reconhecida.");
            int pos = m.Length;
            while ((m = Par.Match(s,pos)).Success) {
                string k = m.Groups[1].Success ? LerLiteral(m.Groups[1].Value) : m.Groups[2].Value;
                Adicionar(d, k, LerLiteral(m.Groups[3].Value));
                pos += m.Length;
            }
            if (!Fim.IsMatch(s,pos)) throw new InvalidDataException("Tabela Lua com sintaxe não reconhecida.");
        }
        if (d.Count == 0) throw new InvalidDataException("Tabela vazia.");
        return d;
    }

    sealed class Idioma {
        internal readonly Dictionary<string,Linhas> grupos = new Dictionary<string,Linhas>(StringComparer.Ordinal);
        internal readonly HashSet<string> vistos = new HashSet<string>(StringComparer.Ordinal);
        internal void Carregar(string caminho, string nome, Func<string> ler, List<string> avisos) {
            vistos.Add(nome);
            try {
                Linhas dados = Analisar(ler().TrimStart('\uFEFF'), caminho.EndsWith(".lua",StringComparison.OrdinalIgnoreCase));
                Linhas anterior;
                if (grupos.TryGetValue(nome, out anterior)) {
                    int divergencias = 0;
                    foreach (var kv in anterior) {
                        if (!dados.ContainsKey(kv.Key)) { dados.Add(kv.Key, kv.Value); divergencias++; }
                        else if (dados[kv.Key] != kv.Value) divergencias++;
                    }
                    if (divergencias != 0 || dados.Count != anterior.Count)
                        avisos.Add(caminho + " diverge da outra tabela. Confira as duas versões.");
                }
                grupos[nome] = dados;
            } catch (Exception ex) { avisos.Add(caminho + " não foi lido. " + ex.Message); }
        }
    }

    static void Secao(StringBuilder sb, string titulo, List<string> lista) {
        sb.AppendLine().AppendLine(titulo + " (" + lista.Count + ")");
        foreach (string item in lista.Take(200)) sb.AppendLine("  " + item);
        if (lista.Count > 200) sb.AppendLine("  Exibidos os primeiros 200 itens.");
    }

    static string Relatar(Idioma en, Idioma pt, List<string> avisos, List<string> locais, int scripts) {
        var sb = new StringBuilder();
        var ausentes = new List<string>();
        var faltas = new List<string>();
        var iguais = new List<string>();
        var botoes = new List<string>();
        var nomes = new List<string>();
        var simples = new List<string>();
        int total = 0, comuns = 0, pares = 0;
        foreach (var g in en.grupos.OrderBy(x => x.Key)) {
            Linhas traduzido;
            total += g.Value.Count;
            if (!pt.grupos.TryGetValue(g.Key,out traduzido)) {
                if (!pt.vistos.Contains(g.Key)) ausentes.Add(g.Key + " (" + g.Value.Count + " chaves)");
                continue;
            }
            comuns++;
            foreach (var linha in g.Value.OrderBy(x => x.Key)) {
                string id = g.Key + " / " + linha.Key;
                string v;
                if (!traduzido.TryGetValue(linha.Key,out v)) { faltas.Add(id); continue; }
                if (String.IsNullOrWhiteSpace(v) && !String.IsNullOrWhiteSpace(linha.Value)) {
                    faltas.Add(id + " (sem texto)"); continue;
                }
                pares++;
                if (v.Trim() != linha.Value.Trim()) continue;
                string texto = Regex.Replace(v, @"\{[^{}]*\}|<<[^>]*>>", "").Trim();
                var categoria = g.Key.StartsWith("buttonLabelStrings",StringComparison.Ordinal) ? botoes :
                    g.Key == "characterNames" ? nomes :
                    (texto.Length < 2 || !texto.Any(Char.IsLetter)) ? simples : iguais;
                texto = Regex.Replace(texto, @"\s+", " ");
                categoria.Add(id + "  " + texto.Substring(0,Math.Min(100,texto.Length)));
            }
        }
        foreach (string nome in pt.grupos.Keys.Except(en.vistos))
            avisos.Add(nome + " não foi localizado em inglês e ficou fora da comparação.");
        if (comuns == 0 || pares == 0) sb.AppendLine("Não foi possível comparar textos. Não há pares de chaves legíveis.");
        else if (avisos.Count > 0) sb.AppendLine("Comparação com ressalvas. Confira os avisos.");
        else sb.AppendLine("Comparação dos textos em inglês com o pacote PT-BR.");
        sb.AppendLine("Foram lidos " + en.grupos.Count + " grupos em inglês e " + pt.grupos.Count + " em português.");
        sb.AppendLine(comuns + " grupos em comum. Foram comparadas " + pares + " de " + total + " chaves lidas em inglês.");
        sb.AppendLine("A igualdade pode ser intencional. Textos diferentes também podem conter inglês. Esta análise não verifica a aparência no jogo.");
        Secao(sb,"Avisos",avisos);
        if (en.grupos.Count != 0 && pt.grupos.Count != 0) {
            Secao(sb,"Grupos em inglês ausentes no pacote",ausentes);
            Secao(sb,"Chaves ausentes ou vazias nos grupos em comum",faltas);
            Secao(sb,"Textos iguais para revisar",iguais);
            Secao(sb,"Botões iguais",botoes);
            Secao(sb,"Nomes de personagens iguais",nomes);
            Secao(sb,"Sinais, números e textos mínimos iguais",simples);
        }
        sb.AppendLine().AppendLine(scripts + " scripts Lua lidos fora das tabelas.");
        Secao(sb,"Possíveis rótulos de versão por arquivo e linha",locais);
        sb.AppendLine("A busca textual pode incluir comentários e não identifica rótulos montados em tempo de execução.");
        return sb.ToString();
    }

    internal static string Comparar(string jogo, Dictionary<string,byte[]> recursos) {
        try {
            if (!File.Exists(jogo) || !String.Equals(Path.GetFileName(jogo),"GravityCircuit.exe",StringComparison.OrdinalIgnoreCase))
                return "Selecione GravityCircuit.exe na pasta win64_steam. Nenhuma comparação foi feita.";
            var en = new Idioma();
            var pt = new Idioma();
            var avisos = new List<string>();
            var locais = new List<string>();
            int scripts = 0;
            long restante = 128L * 1024 * 1024;
            foreach (var r in recursos.OrderBy(p => p.Key)) {
                Match m = Tabela.Match(r.Key);
                if (m.Success && m.Groups[1].Value == "pt")
                    pt.Carregar(r.Key, m.Groups[2].Value, () => Utf8.GetString(r.Value), avisos);
            }
            long origem, comprimento;
            using (var arq = File.OpenRead(jogo))
            using (var mapa = AbrirZip(arq, out origem, out comprimento))
            using (var parte = mapa.CreateViewStream(origem, comprimento, MemoryMappedFileAccess.Read))
            using (var zip = new ZipArchive(parte, ZipArchiveMode.Read, true)) {
                foreach (var e in zip.Entries.OrderBy(x => x.FullName)) {
                    string caminho = e.FullName.Replace('\\','/').TrimStart('/');
                    if (caminho.StartsWith("./",StringComparison.Ordinal)) caminho = caminho.Substring(2);
                    Match m = Tabela.Match(caminho);
                    if (m.Success && String.Equals(m.Groups[1].Value,"en",StringComparison.OrdinalIgnoreCase)) {
                        en.Carregar(caminho, m.Groups[2].Value, () => Ler(e,ref restante), avisos);
                    } else if (caminho.EndsWith(".lua",StringComparison.OrdinalIgnoreCase) &&
                               !caminho.StartsWith("content/csv/",StringComparison.OrdinalIgnoreCase)) {
                        try {
                            string s = Ler(e,ref restante);
                            scripts++;
                            Match v = Versao.Match(s);
                            if (v.Success) locais.Add(caminho + "  linha " + (1 + s.Take(v.Index).Count(c => c == '\n')));
                        } catch (Exception ex) { avisos.Add(caminho + " não foi lido. " + ex.Message); }
                    }
                }
            }
            return Relatar(en,pt,avisos,locais,scripts);
        } catch (Exception ex) {
            return "Não foi possível concluir a comparação. " + ex.Message;
        }
    }
}
