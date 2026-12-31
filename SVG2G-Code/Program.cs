using System.Text.RegularExpressions;
using System.Xml.Linq;

// 引数チェック
if (args.Length < 1)
{
    Console.WriteLine("引数が足りません。Usage: [SVGパス] [出力先パス]");
    return 1;
}

// SVG読み込み
string svgPath = args[0];
XDocument svg = XDocument.Load(svgPath);
//svgの名前空間取得
XNamespace? ns = svg.Root?.Name.Namespace;
if (ns == null)
{
    Console.WriteLine("SVGの名前空間がnullです");
    return 1;
}

//pathタグ取得
IEnumerable<XElement> elms = svg.Descendants(ns + "path");

Console.WriteLine(svg);
Console.WriteLine("============================区切り線=========================");
Console.WriteLine("取得数: " +elms.Count());

Console.WriteLine("============================区切り線=========================");

foreach (XElement elem in elms)
{
    var elm_attribute = elem.Attribute("d")?.Value;

    MatchCollection attributes_splited = Regex.Matches(elm_attribute, "[MLC]|[-+]?(?:\\d+\\.?\\d*|\\.\\d+)(?:[eE][-+]?\\d+)?");

   foreach (Match m in attributes_splited)
    {
        Console.WriteLine(m.Value);
    }
}


return 0;
