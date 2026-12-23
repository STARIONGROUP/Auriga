#:project ../Auriga.Reporting/Auriga.Reporting.csproj
#:property PublishAot=false

// ------------------------------------------------------------------------------------------------
// <copyright file="CompareDiagrams.cs" company="Starion Group S.A.">
//
//   Copyright 2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

// Writes an HTML page that shows every diagram as exported from Capella next to the same diagram as
// rendered by Auriga.Reporting. Runnable from the repository root with the .NET SDK:
//
//     dotnet run tools/CompareDiagrams.cs
//
// To see what a change does, keep the renders from before it and pass them the next time:
//
//     dotnet run tools/CompareDiagrams.cs -- --output diagram-comparison/before
//     (make the change)
//     dotnet run tools/CompareDiagrams.cs -- --before diagram-comparison/before/rendered
//
// The page opens straight from disk. It links to the Capella exports where they are and does not copy
// them, so it only works on the machine, and in the checkout, that it was made in.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Xml.Linq;

using Auriga.Reporting.Generators;

using SkiaSharp;

var model = Path.Combine("TestData", "in-flight-entertainment-system", "In-Flight Entertainment System.aird");
var capella = Path.Combine("TestData", "in-flight-entertainment-system", "diagrams");
var output = "diagram-comparison";
string? before = null;

for (var index = 0; index < args.Length; index++)
{
    switch (args[index])
    {
        case "--model":
            model = ValueOf(args, ref index);
            break;
        case "--capella":
            capella = ValueOf(args, ref index);
            break;
        case "--before":
            before = ValueOf(args, ref index);
            break;
        case "--output":
            output = ValueOf(args, ref index);
            break;
        case "--help":
        case "-h":
            Usage();
            return 0;
        default:
            Console.Error.WriteLine($"Unknown argument '{args[index]}'.");
            Usage();
            return 1;
    }
}

if (!File.Exists(model))
{
    Console.Error.WriteLine($"{model} not found. Run this from the repository root, or name the .aird with --model.");
    return 1;
}

foreach (var folder in new[] { capella, before })
{
    if (folder != null && !Directory.Exists(folder))
    {
        Console.Error.WriteLine($"The folder {folder} does not exist.");
        return 1;
    }
}

output = Path.GetFullPath(output);
var rendered = Path.Combine(output, "rendered");

if (before != null && string.Equals(Path.GetFullPath(before).TrimEnd(Path.DirectorySeparatorChar), rendered, StringComparison.OrdinalIgnoreCase))
{
    Console.Error.WriteLine("--before names the folder this run renders into, so it would compare the new renders with themselves. Choose another --output.");
    return 1;
}

Console.WriteLine($"Rendering {model} ...");
var svgs = new DiagramReportGenerator()
    .Generate(new FileInfo(model), new DirectoryInfo(rendered), new DiagramReportOptions { Formats = DiagramFormats.Svg })
    .Select(file => file.FullName)
    .ToList();

var exports = Directory.EnumerateFiles(capella)
    .Where(file => Path.GetExtension(file).ToLowerInvariant() is ".jpg" or ".jpeg" or ".png")
    .OrderBy(file => file, StringComparer.OrdinalIgnoreCase)
    .ToList();

var pairs = Pair(exports, svgs);
var diagrams = new JsonArray();

foreach (var export in exports)
{
    if (!pairs.TryGetValue(export, out var svg))
    {
        Console.WriteLine($"  no diagram of the model matches {Path.GetFileName(export)}");
        continue;
    }

    var current = Routes(svg);
    var entry = new JsonObject
    {
        ["name"] = Path.GetFileNameWithoutExtension(export),
        ["edges"] = current.Count,
        ["slanted"] = current.Count(IsSlanted),
        ["capella"] = Link(output, export),
        ["auriga"] = Link(output, svg),
    };

    var earlier = before == null ? null : Path.Combine(before, Path.GetFileName(svg));

    if (earlier != null && File.Exists(earlier))
    {
        entry["before"] = Link(output, earlier);
        entry["slantedBefore"] = Routes(earlier).Count(IsSlanted);
        entry["changed"] = File.ReadAllText(earlier) != File.ReadAllText(svg);
    }

    diagrams.Add((JsonNode)entry);
}

if (diagrams.Count == 0)
{
    Console.Error.WriteLine($"No export in {capella} matches a diagram of {model}.");
    return 1;
}

var page = Path.Combine(output, "index.html");
File.WriteAllText(page, Page().Replace("/*DIAGRAMS*/[]", diagrams.ToJsonString(), StringComparison.Ordinal), new UTF8Encoding(false));

Console.WriteLine($"{diagrams.Count} of {exports.Count} exports compared.");
Console.WriteLine($"Open {page}");
return 0;

static void Usage()
{
    Console.WriteLine("Usage: dotnet run tools/CompareDiagrams.cs -- [--model <file.aird>] [--capella <folder>] [--before <folder>] [--output <folder>]");
}

static string ValueOf(string[] arguments, ref int index)
{
    if (index + 1 >= arguments.Length)
    {
        Console.Error.WriteLine($"{arguments[index]} needs a value.");
        Environment.Exit(1);
    }

    return arguments[++index];
}

// Pairs each Capella export with a render. A render is named after its diagram and may end in the
// diagram's id; an export carries the id only when it was added by hand. Where several diagrams share
// a name and the export has no id, the one whose proportions are closest is taken.
static Dictionary<string, string> Pair(IReadOnlyList<string> exports, IReadOnlyList<string> svgs)
{
    var free = svgs.ToDictionary(svg => Path.GetFileNameWithoutExtension(svg), svg => svg, StringComparer.OrdinalIgnoreCase);
    var pairs = new Dictionary<string, string>();

    foreach (var export in exports)
    {
        if (free.Remove(Path.GetFileNameWithoutExtension(export), out var svg))
        {
            pairs[export] = svg;
        }
    }

    foreach (var export in exports.Where(export => !pairs.ContainsKey(export)))
    {
        var name = Path.GetFileNameWithoutExtension(export);
        var candidates = free
            .Where(candidate => string.Equals(Regex.Replace(candidate.Key, @" \([\w-]{20,24}\)$", string.Empty), name, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (candidates.Count > 1)
        {
            var proportions = ExportProportions(export);
            candidates = candidates.OrderBy(candidate => Math.Abs(Math.Log(RenderProportions(candidate.Value) / proportions))).ToList();
            Console.WriteLine($"  {candidates.Count} diagrams are named {name}; took {candidates[0].Key} by its proportions");
        }

        if (candidates.Count > 0)
        {
            pairs[export] = candidates[0].Value;
            free.Remove(candidates[0].Key);
        }
    }

    return pairs;
}

static double ExportProportions(string image)
{
    using var codec = SKCodec.Create(image) ?? throw new InvalidDataException($"{image} is not a readable image.");
    return (double)codec.Info.Width / codec.Info.Height;
}

static double RenderProportions(string svg)
{
    var viewBox = Numbers(XDocument.Load(svg).Root!.Attribute("viewBox")!.Value);
    return viewBox[2] / viewBox[3];
}

// The routes of the edges in a render: its unfilled paths made of straight segments only.
static List<List<double>> Routes(string svg)
{
    return XDocument.Load(svg).Descendants()
        .Where(element => element.Name.LocalName == "path" && element.Attribute("fill")?.Value == "none")
        .Select(element => element.Attribute("d")?.Value ?? string.Empty)
        .Where(data => Regex.IsMatch(data, @"^[ML\d\s.,E+-]+$"))
        .Select(Numbers)
        .ToList();
}

static bool IsSlanted(List<double> route)
{
    for (var index = 2; index + 1 < route.Count; index += 2)
    {
        if (Math.Abs(route[index] - route[index - 2]) > 0.01 && Math.Abs(route[index + 1] - route[index - 1]) > 0.01)
        {
            return true;
        }
    }

    return false;
}

static List<double> Numbers(string text)
{
    return Regex.Matches(text, @"-?\d+(\.\d+)?(E[+-]?\d+)?")
        .Select(match => double.Parse(match.Value, CultureInfo.InvariantCulture))
        .ToList();
}

// A link from the page to a file: relative where there is a relative path, else a file address.
static string Link(string folder, string file)
{
    var relative = Path.GetRelativePath(folder, Path.GetFullPath(file));

    return Path.IsPathRooted(relative)
        ? new Uri(relative).AbsoluteUri
        : string.Join('/', relative.Split(Path.DirectorySeparatorChar).Select(Uri.EscapeDataString));
}

static string Page()
{
    return """
<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Capella and Auriga diagrams</title>
<style>
* { box-sizing: border-box; }
body { margin: 0; display: flex; height: 100vh; font: 14px system-ui, sans-serif; color: #1c2430; background: #e9ecf0; }
aside { width: 330px; flex: none; display: flex; flex-direction: column; background: #fff; border-right: 1px solid #c9cfd8; }
.filter { padding: 12px; border-bottom: 1px solid #dde1e7; }
.filter input[type=search] { width: 100%; padding: 7px; font: inherit; }
.filter label { display: block; margin-top: 8px; }
.filter p { margin: 8px 0 0; color: #566072; }
#list { flex: 1; overflow: auto; }
#list button { display: flex; justify-content: space-between; gap: 10px; width: 100%; padding: 7px 12px; border: 0; background: none; font: inherit; text-align: left; cursor: pointer; }
#list button:hover { background: #f1f4f8; }
#list button[aria-current=true] { background: #1f4e8c; color: #fff; }
#list span:last-child { white-space: nowrap; font-variant-numeric: tabular-nums; }
main { flex: 1; min-width: 0; display: flex; flex-direction: column; }
header { display: flex; flex-wrap: wrap; align-items: center; gap: 8px 18px; padding: 10px 16px; background: #fff; border-bottom: 1px solid #c9cfd8; }
h1 { flex: 1 1 300px; margin: 0; font-size: 16px; }
#panels { flex: 1; overflow: auto; padding: 14px; display: flex; flex-wrap: wrap; gap: 14px; align-content: flex-start; align-items: flex-start; }
figure { flex: none; margin: 0; background: #fff; border: 1px solid #c9cfd8; }
figcaption { padding: 6px 10px; font-weight: 600; }
img { display: block; width: 100%; }
[hidden] { display: none !important; }
</style>
</head>
<body>
<aside>
  <div class="filter">
    <input type="search" id="search" placeholder="Filter diagrams" aria-label="Filter diagrams">
    <label id="changed-only"><input type="checkbox" id="changed"> Only diagrams that changed</label>
    <p id="legend"></p>
  </div>
  <div id="list"></div>
</aside>
<main>
  <header>
    <h1 id="title"></h1>
    <label><input type="checkbox" class="panel" value="capella" checked> Capella</label>
    <label><input type="checkbox" class="panel" value="auriga" checked> Auriga</label>
    <label id="before-panel"><input type="checkbox" class="panel" value="before" checked> Auriga, before</label>
    <label>Zoom <input type="range" id="zoom" min="20" max="400" value="48"></label>
  </header>
  <div id="panels"></div>
</main>
<script>
const diagrams = /*DIAGRAMS*/[];
const captions = { capella: 'Capella', auriga: 'Auriga', before: 'Auriga, before' };
const find = id => document.getElementById(id);
const hasBefore = diagrams.some(diagram => diagram.before);
let current;

function count(diagram) {
  return diagram.before ? diagram.slantedBefore + ' \u2192 ' + diagram.slanted : String(diagram.slanted);
}

function resize() {
  document.querySelectorAll('figure').forEach(figure => { figure.style.width = find('zoom').value + '%'; });
}

function show(diagram) {
  current = diagram;
  find('title').textContent = diagram.name + ' (slanted edges: ' + count(diagram) + ' of ' + diagram.edges + ')';
  const shown = [...document.querySelectorAll('.panel:checked')].map(box => box.value).filter(kind => diagram[kind]);
  find('panels').replaceChildren(...shown.map(kind => {
    const figure = document.createElement('figure');
    const caption = document.createElement('figcaption');
    const image = new Image();
    caption.textContent = captions[kind];
    image.alt = captions[kind] + ': ' + diagram.name;
    image.src = diagram[kind];
    figure.append(caption, image);
    return figure;
  }));
  resize();
  document.querySelectorAll('#list button').forEach(button => button.setAttribute('aria-current', button.dataset.name === diagram.name));
}

function list() {
  const text = find('search').value.toLowerCase();
  const visible = diagrams.filter(diagram => diagram.name.toLowerCase().includes(text) && (!find('changed').checked || diagram.changed));
  find('list').replaceChildren(...visible.map(diagram => {
    const button = document.createElement('button');
    const name = document.createElement('span');
    const slanted = document.createElement('span');
    name.textContent = diagram.name;
    slanted.textContent = count(diagram);
    button.append(name, slanted);
    button.dataset.name = diagram.name;
    button.setAttribute('aria-current', diagram === current);
    button.onclick = () => { show(diagram); find('panels').scrollTo(0, 0); };
    return button;
  }));
}

find('changed-only').hidden = !hasBefore;
find('before-panel').hidden = !hasBefore;
find('changed').checked = diagrams.some(diagram => diagram.changed);
find('legend').textContent = hasBefore ? 'Number of slanted edges, before \u2192 now' : 'Number of slanted edges';
find('search').oninput = list;
find('changed').onchange = list;
find('zoom').oninput = resize;
document.querySelectorAll('.panel').forEach(box => { box.onchange = () => show(current); });
list();
show(diagrams.find(diagram => diagram.changed) || diagrams[0]);
</script>
</body>
</html>
""";
}
