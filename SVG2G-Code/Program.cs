using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Xml.Linq;

List<string> errList = [];

// 引数チェック
if (args.Length < 1)
{
    Console.WriteLine("引数が足りません。Usage: [SVGパス] [出力先パス]");
    return 1;
}

// SVG読み込み
string svgPath = args[0];
Console.WriteLine("SVGファイルパス: " + svgPath);
XDocument svg;
try
{
    svg = XDocument.Load(svgPath);
}
catch (FileNotFoundException)
{
    Console.Error.WriteLine("SVGファイルが見つかりません。");
    return 1;
}
catch (DirectoryNotFoundException)
{
    Console.Error.WriteLine("指定されたディレクトリが存在しません。");
    return 1;
}
catch (UnauthorizedAccessException)
{
    Console.Error.WriteLine("ファイルへのアクセス権限がありません。");
    return 1;
}
catch (System.Xml.XmlException ex)
{
    Console.Error.WriteLine("XMLの構文が不正です。");
    Console.Error.WriteLine($"行: {ex.LineNumber}, 列: {ex.LinePosition}");
    Console.Error.WriteLine(ex.Message);
    return 1;
}
catch (IOException ex)
{
    Console.Error.WriteLine($"ファイルの読み込みに失敗しました: {ex.Message}");
    return 1;
}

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

List<Vector2> coordinateList = [];

foreach (XElement elem in elms)
{
    var elm_attribute = elem.Attribute("d")?.Value;

    MatchCollection attributes_splited = Regex.Matches(elm_attribute, "[MLC]|[-+]?(?:\\d+\\.?\\d*|\\.\\d+)(?:[eE][-+]?\\d+)?");


    int readCount = 0;
    string currentType = "";

    float tmpX = 0;
    float tmpY = 0;
    Vector2 lastP_0 = Vector2.Zero;
    Vector2 tmpP_1 = Vector2.Zero;
    Vector2 tmpP_2 = Vector2.Zero;
    Vector2 tmpP_3 = Vector2.Zero;

    foreach (Match m in attributes_splited)
    {
        //Console.WriteLine(m.Value);


        switch (m.Value)
        {
            case "M": // 始点の記号
                Console.WriteLine("分岐しました: M 始点");
                readCount = 0;
                currentType = "M";
                break;
            case "L": // 終点の記号
                Console.WriteLine("分岐しました: L 終点");
                currentType = "L";
                readCount = 0;
                break;
            case "C": // 3次ベジェ曲線の記号
                Console.WriteLine("分岐しました: C 3次ベジェ曲線");
                currentType = "C";
                readCount = 0;
                break;
            // 座標が来たときの処理
            case string s when float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float coordinate):
                Console.WriteLine($"分岐しました: 座標 {coordinate}");

                switch (currentType)
                {
                    case "M": // 始点の座標の場合
                        Console.WriteLine("M: 始点として処理します: "+readCount+"回目のループです");
                        if (readCount == 0)
                        {
                            tmpX = coordinate;
                            readCount++;
                        }
                        else if (readCount == 1)
                        {
                            tmpY = coordinate;
                            Console.WriteLine($"始点座標: ({tmpX}, {tmpY})");
                            lastP_0 = new Vector2(tmpX, tmpY);
                            coordinateList.Add(lastP_0);
                        }
                        break;
                    case "L": // 終点の座標の場合
                        Console.WriteLine("L: 終点として処理します: " + readCount + "回目のループです");
                        if (readCount == 0)
                        {
                            tmpX = coordinate;
                            readCount++;
                        }
                        else if (readCount == 1)
                        {
                            tmpY = coordinate;
                            Console.WriteLine($"終点座標: ({tmpX}, {tmpY})");
                            coordinateList.Add(new Vector2(tmpX, tmpY));
                        }
                        break;
                    case "C": // 3次ベジェ曲線の座標の場合
                        Console.WriteLine("3次ベジェ曲線の座標として処理します: " + readCount + "回目のループです");

                        switch (readCount)
                        {
                            case 0:
                                readCount++;
                                tmpX = coordinate;
                                Console.WriteLine("P1のX座標: " + tmpX);
                                break;
                            case 1:
                                readCount++;
                                tmpY = coordinate;
                                tmpP_1 = new Vector2(tmpX, tmpY);
                                Console.WriteLine("P1: " + tmpP_1);
                                break;
                            case 2:
                                readCount++;
                                tmpX = coordinate;
                                Console.WriteLine("P2のX座標: " + tmpX);
                                break;
                            case 3:
                                readCount++;
                                tmpY = coordinate;
                                tmpP_2 = new Vector2(tmpX, tmpY);
                                Console.WriteLine("P2: " + tmpP_2);
                                break;
                            case 4:
                                readCount++;
                                tmpX = coordinate;
                                Console.WriteLine("P3のX座標: " + tmpX);
                                break;
                            case 5:
                                readCount++;
                                tmpY = coordinate;
                                tmpP_3 = new Vector2(tmpX, tmpY);
                                Console.WriteLine("P3: " + tmpP_3);

                                // 3次ベジェ曲線における各点の計算に必要な要素がそろったので、tを0から1まで微小に増やしていって各点の座標を得る
                                // (0<=t<=1)
                                int repeatCount = 10; // ベジェ曲線上における何点の座標を得たいか
                                float deltaT = 1.0f / repeatCount; // tの増分
                                for (float t=0; t<=1; t += deltaT)
                                {
                                    Vector2 p = CubicBezier(t, lastP_0, tmpP_1, tmpP_2, tmpP_3);
                                    coordinateList.Add(p);
                                    Console.WriteLine("ベジェ曲線B(" + t + ")の座標: " + p);
                                }

                                lastP_0 = coordinateList[^1]; // ベジェ曲線の最終点の座標が次の始点になるので、lastP_0を更新する
                                break;
                            default:
                                RecordError("例外です。3次ベジェ曲線の座標処理中に、想定外のreadCountが検出されました: " + readCount);
                                break;
                        }


                        break;
                    default:
                        RecordError($"例外です。座標の処理中に、想定外のタイプが検出されました: {currentType}");
                        break;
                }
                break;
            default:
                RecordError($"例外です。M, L, Cのどれかに分類されませんでした: {m.Value}");
                currentType = "";
                break;
        }

    }
    Console.WriteLine("============================次のpathへ移ります=========================");
}

// 座標ベクトル一覧
Console.WriteLine("位置ベクトル一覧\n"+string.Join("\n", coordinateList));
Console.WriteLine("Goodbye!");

Console.WriteLine("エラー一覧\n" + string.Join("\n", errList));

return 0;

Vector2 CubicBezier(float t, Vector2 P_0, Vector2 P_1, Vector2 P_2, Vector2 P_3)
{
    // 3次ベジェ曲線の計算式 (0<=t<=1)
    // B(t) = (1-t)^3 * P_0 + 3(1-t)^2 * t * P_1 + 3(1-t) * t^2 * P_2 + t^3 * P_3
    return MathF.Pow((1 - t), 3) * P_0 + 3 * MathF.Pow((1 - t), 2) * t * P_1 + 3 * (1 - t) * MathF.Pow(t, 2) * P_2 + MathF.Pow(t, 3) * P_3;
}

void RecordError(string msg)
{
    errList.Add(msg);
    Console.Error.WriteLine(msg);
}

void ConvertToGCode(List<Vector2> Coordinates, float scale)
{

}