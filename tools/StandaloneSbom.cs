// -------------------------------------------------------------------------------------------------
// <copyright file="StandaloneSbom.cs" company="Starion Group S.A.">
//
//   Copyright (C) 2026 Starion Group S.A.
//
//   Licensed under the Apache License, Version 2.0 (the "License");
//   you may not use this file except in compliance with the License.
//   You may obtain a copy of the License at
//
//       http://www.apache.org/licenses/LICENSE-2.0
//
//   Unless required by applicable law or agreed to in writing, software
//   distributed under the License is distributed on an "AS IS" BASIS,
//   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
//   See the License for the specific language governing permissions and
//   limitations under the License.
//
// </copyright>
// -------------------------------------------------------------------------------------------------

// Makes the CycloneDX SBOM of the aurigatools project list what one standalone executable holds, as
// recorded in the .deps.json of its publish: components that are not in the executable (build tools,
// the native libraries of other platforms) are removed, and the Auriga libraries, the .NET runtime
// and the application host are added.
//
//     dotnet run tools/StandaloneSbom.cs -- <sbom.cdx.json> <Auriga.Tools.deps.json>

#:property PublishAot=false

using System.Text.Json.Nodes;

if (args.Length != 2)
{
    Console.Error.WriteLine("usage: StandaloneSbom <sbom.cdx.json> <deps.json>");
    return 1;
}

const string runtimePackPrefix = "runtimepack.";
const string runtimeName = "Microsoft.NETCore.App.Runtime.";

var sbom = JsonNode.Parse(File.ReadAllText(args[0]))!.AsObject();
var deps = JsonNode.Parse(File.ReadAllText(args[1]))!.AsObject();

var components = sbom["components"]!.AsArray();
var dependencies = sbom["dependencies"]!.AsArray();
var root = (string)sbom["metadata"]!["component"]!["bom-ref"]!;

// "name/version" -> "package", "project", "reference" or "runtimepack"
var libraries = deps["libraries"]!.AsObject()
    .ToDictionary(x => x.Key, x => (string)x.Value!["type"]!, StringComparer.OrdinalIgnoreCase);

// the deps.json also names packages that put no file into this publish, such as the native libraries
// of other platforms
var assets = deps["targets"]![(string)deps["runtimeTarget"]!["name"]!]!.AsObject();
string[] assetGroups = ["runtime", "native", "resources"];

foreach (var library in assets.Where(x => !assetGroups.Any(group => x.Value![group] is not null)))
{
    libraries.Remove(library.Key);
}

var removed = new HashSet<string>();

foreach (var component in components.ToList())
{
    if (!libraries.ContainsKey($"{component!["name"]}/{component["version"]}"))
    {
        removed.Add((string)component["bom-ref"]!);
        components.Remove(component);
    }
}

foreach (var dependency in dependencies.ToList())
{
    if (removed.Contains((string)dependency!["ref"]!))
    {
        dependencies.Remove(dependency);
        continue;
    }

    foreach (var target in dependency["dependsOn"]?.AsArray().ToList() ?? [])
    {
        if (removed.Contains((string)target!))
        {
            dependency["dependsOn"]!.AsArray().Remove(target);
        }
    }
}

var added = new List<(string Name, string Version, string Type)>();

foreach (var (key, type) in libraries)
{
    var name = key[..key.LastIndexOf('/')];
    var version = key[(key.LastIndexOf('/') + 1)..];

    // the application itself is a project too: it is the subject of the SBOM, not a component of it
    if (type == "project" && name.StartsWith("mbse.", StringComparison.OrdinalIgnoreCase))
    {
        added.Add((name, version, "library"));
    }
    else if (type == "runtimepack")
    {
        var runtime = name[runtimePackPrefix.Length..];
        added.Add((runtime, version, "framework"));
        added.Add((runtime.Replace(runtimeName, "Microsoft.NETCore.App.Host."), version, "framework"));
    }
}

if (!added.Any(x => x.Name.StartsWith(runtimeName, StringComparison.Ordinal)))
{
    Console.Error.WriteLine($"{args[1]} has no {runtimeName}* runtime pack: it is not of a self-contained publish.");
    return 1;
}

var rootDependency = dependencies.FirstOrDefault(x => (string)x!["ref"]! == root);

if (rootDependency is null)
{
    rootDependency = new JsonObject { ["ref"] = root };
    dependencies.Add(rootDependency);
}

rootDependency["dependsOn"] ??= new JsonArray();

foreach (var (name, version, type) in added)
{
    var purl = $"pkg:nuget/{name}@{version}";

    components.Add((JsonNode)new JsonObject
    {
        ["type"] = type,
        ["bom-ref"] = purl,
        ["name"] = name,
        ["version"] = version,
        ["purl"] = purl
    });

    dependencies.Add((JsonNode)new JsonObject { ["ref"] = purl });
    rootDependency["dependsOn"]!.AsArray().Add((JsonNode)purl);
}

File.WriteAllText(args[0], sbom.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));

Console.WriteLine($"{Path.GetFileName(args[0])}: {components.Count} components, {removed.Count} removed, {added.Count} added");

return 0;
