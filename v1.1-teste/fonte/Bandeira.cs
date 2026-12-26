// A alteração é aplicada exclusivamente depois de conferir o SHA-256 do menu 1.0.
using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Reflection;
using System.Linq;

internal static class Bandeira {
    static readonly UTF8Encoding Utf=new UTF8Encoding(false,true);
    static readonly string Cabecalho=Carregar();
    static string Carregar() {
        using (var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("bandeira.lua"))
        using (var sr=new StreamReader(s,Utf)) return sr.ReadToEnd().TrimEnd()+"\r\n";
    }
    // Só chamadas de texto do item de idioma, nunca a definição de funções.
    // O dono da chamada é preservado tanto para métodos (:) quanto para funções (.).
    const string Receptor=@"[A-Za-z_]\w*(?:\.[A-Za-z_]\w*)*";
    static readonly Regex Chamada=new Regex(
        @"(?<![\w.:])(?<obj>"+Receptor+@")(?=\s*[:.]\s*(?:write\w*|print\w*|drawText\w*|drawString\w*|renderText\w*)\s*\(\s*[^\s)])",
        RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
    static readonly Regex Adaptado=new Regex(@"\bgcPtBR\(("+Receptor+@")\)");
    static string Alterar(string t) {
        if (!t.Contains("self.option_displayString[\"PT\"]") || !t.Contains("\"PT-BR\"") || t.Contains("gcPtBR"))
            throw new InvalidDataException("O campo PT-BR não foi reconhecido no menu. Nada foi gravado.");
        int trocas=0;
        var novo=Chamada.Replace(t, m => {
            int linha=t.LastIndexOf('\n',m.Index)+1;
            string antes=t.Substring(linha,m.Index-linha);
            if (antes.Contains("--") || Regex.IsMatch(antes,@"\bfunction\s*$")) return m.Value;
            trocas++;
            return "gcPtBR("+m.Value+")";
        });
        if (trocas==0)
            throw new InvalidDataException("Não identifiquei a rotina de texto deste menu. Nenhum arquivo foi alterado. Confira languageChoiceSubheader.lua na instalação 1.0.");
        // Manter eventual BOM no primeiro byte.
        return novo.Insert(novo.StartsWith("\uFEFF",StringComparison.Ordinal)?1:0,Cabecalho);
    }
    internal static byte[] Aplicar(byte[] original) {
        return Utf.GetBytes(Alterar(Utf.GetString(original)));
    }
    internal static bool Valida(byte[] bytes,string shaBase) {
        string t=Utf.GetString(bytes);
        int pos=t.StartsWith("\uFEFF",StringComparison.Ordinal)?1:0;
        if (t.IndexOf(Cabecalho,StringComparison.Ordinal)!=pos) return false;
        string base10=Adaptado.Replace(t.Remove(pos,Cabecalho.Length),"$1");
        if (Traducao.Resumo(Utf.GetBytes(base10))!=shaBase) return false;
        return bytes.SequenceEqual(Aplicar(Utf.GetBytes(base10)));
    }
}
