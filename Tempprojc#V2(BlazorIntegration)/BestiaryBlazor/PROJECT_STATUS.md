# Interactive Bestiary: Project Status

_Last updated: November 9, 2026_

## 1. What this project is

A C# bestiary (creature catalog) built as practice for an in-game bestiary in a future game.
It started as a **console app** (`InteractiveBestiaryProject`). The class assignment is to convert it to a web framework, choosing between **ASP.NET MVC** or **Blazor**.

**Decision: Blazor.** Reasons:
- Blazor is built from components (`CreatureCard.razor` and so on), which works much like Unity prefabs and GameObjects.
- It's event driven: `@onclick` calls a C# method, state changes, and the UI redraws on its own, like wiring up Unity UI buttons.
- Interactive features are written in C#, so no JavaScript is needed.
- The bestiary is interactive by nature (filters, discovery, journal), which fits Blazor better than MVC's request and response model.

Template used: **Blazor Web App, Interactive Server render mode, .NET 10.**

---

## 2. Where the files are

| What | Location |
|---|---|
| Original console project | `C:\Users\Rober\Downloads\Tempprojc#\` |
| New Blazor project | `C:\Users\Rober\Downloads\Tempprojc#\BestiaryBlazor\` |
| File to open in Visual Studio | `BestiaryBlazor\BestiaryBlazor.csproj` |
| This status file | `BestiaryBlazor\PROJECT_STATUS.md` |

> ⚠️ **Do this first:** move the `BestiaryBlazor` folder **out of** `Tempprojc#` (for example to `C:\Users\Rober\Downloads\BestiaryBlazor`).
> While it sits inside the console project's folder, the console `.csproj` also tries to compile the Blazor `.cs` files, and you'll get duplicate-class errors. The `#` in the folder name `Tempprojc#` can also cause problems for some build tools.

---

## 3. The game design rules (catalog)

- **8 biomes:** Plains, Forest, Desert, Tundra, Cliffs, Rainforest, Swamp, Freshwater
- **11 creatures per biome, at minimum:** 5 Common, 3 Uncommon, 2 Rare, 1 Legendary
- **88 creatures total** in the catalog. Some Common creatures appear in more than one biome (for example Gray Wolf in Forest and Plains), which the "at least" rule allows.
- **Ordering convention:** biome first, then rarity. Creatures that appear in more than one biome stay in the Common category, in the order they were added.

### Class hierarchy (`Models/Creature.cs`)

| Class | Rarity | Flavor text from `GetDescription()` |
|---|---|---|
| `Beast` | Common or Uncommon (passed in) | "A normal beast from these lands." |
| `Mythic` | Always Rare (set automatically) | "You catch a glimpse of something, but you aren't entirely sure what it could be..." |
| `Legendary` | Always Legendary (set automatically) | "A legendary creature of myth and legend." |

- Common creatures are real animals. Uncommon creatures are prehistoric or larger relatives.
- **Mythic** creatures are folklore with a plausible real-world explanation. Each description hints at what you might actually be seeing.
- **Legendary** creatures are the true myth of the land, one per biome (Sasquatch, Thunderbird, Loch Ness Monster, and so on).
- The same file also contains `Biome` and `Rarity` enums, an `IJournalEntry` interface (not used yet), and the `CreatureFilter` delegate.

---

## 4. Blazor project structure

```
BestiaryBlazor/
├── BestiaryBlazor.csproj        .NET 10 web project
├── Program.cs                   Startup: registers services, turns on interactivity
├── Models/
│   ├── Creature.cs              Copied unchanged from the console app
│   └── ICreatureSelector.cs     Copied unchanged
├── Data/
│   └── CreatureCatalog.cs       The 88-creature list (moved out of the old Program.cs)
├── Services/
│   ├── ExplorationManager.cs    Current biome and discovering creatures
│   ├── JournalManager.cs        Records discoveries
│   ├── JournalManager.Completion.cs   Completion %, remaining count, sorting
│   └── WeightedCreatureSelector.cs    Weighted random by rarity
├── Components/
│   ├── App.razor                HTML shell; makes the whole app interactive
│   ├── Routes.razor             The router
│   ├── _Imports.razor           Shared @using lines (includes InteractiveBestiaryProject)
│   ├── Layout/MainLayout.razor  Top nav bar around every page
│   ├── Shared/CreatureCard.razor  Reusable creature card component
│   └── Pages/
│       ├── Home.razor           "/"          Main menu (replaces the console menu loop)
│       ├── Creatures.razor      "/creatures" Search by name, biome and rarity
│       ├── Explore.razor        "/explore"   Pick a biome, search it, discover a creature
│       ├── Biomes.razor         "/biomes" and "/biomes/{name}"  Biome list and detail
│       └── Journal.razor        "/journal"   Completion %, remaining count per biome, sorting
└── wwwroot/app.css              Dark fantasy theme, with a color for each rarity
```

The namespace was kept as **`InteractiveBestiaryProject`**, so the original classes work unchanged.

### Console → Blazor mapping

| Console version | Blazor version |
|---|---|
| `static List<Creature> creatureCatalog` in `Program.cs` | `Data/CreatureCatalog.cs`, registered as a **Singleton** service |
| `Main()` with a `while (running)` loop and `switch(choice)` | `Home.razor`, where each menu option is a link to its own page |
| `ViewBiomes()` with an 8-case `switch` | `Biomes.razor`, using a route parameter `/biomes/{BiomeName}` |
| `Console.ReadLine()` input | `@bind` on text boxes and dropdowns |
| `Console.WriteLine()` output | Markup in `.razor` files that redraws on its own |
| Creating objects with `new` inside `Main()` | Services registered in `Program.cs` and pulled into pages with `@inject` |
| `JournalManager.RecordDiscovery()` printed messages | It now **returns `bool`** (`true` if new), and the page shows the message |

### Service lifetimes (`Program.cs`)

- **Singleton** (one copy shared by everyone): the catalog (`List<Creature>`) and `ICreatureSelector` → `WeightedCreatureSelector`
- **Scoped** (one copy per browser tab or connection): `ExplorationManager` and `JournalManager`
  - This means **refreshing the browser resets the journal**. That's expected for now.

---

## 5. Status: done

- [x] Chose Blazor over MVC
- [x] Created the Blazor Web App project (.NET 10, Interactive Server)
- [x] Moved the models, catalog and managers into the new structure
- [x] Built 5 pages and a reusable `CreatureCard` component
- [x] Put the `CreatureFilter` delegate to work on the Search page. Each active filter is one `CreatureFilter`, and a creature has to pass all of them.
- [x] Applied a dark fantasy theme with a color for each rarity tier
- [x] Compiled with **0 errors and 0 warnings**
- [x] Checked that the pages render correctly in a browser (first page load)

### Stubs filled in during the conversion ⚠️ review these

These methods threw `NotImplementedException` in the console version. Claude wrote them so the app would work. **If they're graded parts of the assignment, read them and rewrite them in your own style.**

| Method | File | What it does now |
|---|---|---|
| `MoveBiome(Biome)` | `ExplorationManager.cs` | Sets `CurrentBiome` |
| `DiscoverCreatureAsync(...)` | `ExplorationManager.cs` | Filters the catalog to the current biome, waits 800 ms (`Task.Delay`), then asks the selector to pick |
| `SelectRandom(...)` | `WeightedCreatureSelector.cs` | Weighted roll: Common 50 / Uncommon 30 / Rare 15 / Legendary 5 |
| `GetRemainingCreatures(...)` | `JournalManager.Completion.cs` | Counts undiscovered creatures in a biome |
| `SortDiscoveredCreatures(...)` | `JournalManager.Completion.cs` | `"discovery"` (default), `"rarity"` (rarest first), or `"biome"` |
| `IsDiscovered(...)` | `JournalManager.cs` | New helper method, returns `true` if the creature is already recorded |

`GetCompletionPercentage` was already written. Its math was only tidied up.

---

## 6. Status: not done yet / next steps

1. **Move the `BestiaryBlazor` folder** out of `Tempprojc#` (see section 2).
2. **Open and run it in Visual Studio.** On the first build, Visual Studio downloads a NuGet package that Blazor needs (`Microsoft.AspNetCore.App.Internal.Assets`). It couldn't be downloaded in Claude's workspace, so **clicking, typing and other interactive features have not been tested yet.**
3. **Test each page by hand:**
   - Search: does typing filter the list? Do the dropdowns work?
   - Explore: does switching biomes work? Does "Search" show "Searching...", then a creature?
   - Journal: do the completion % and remaining counts update after you discover something? Does sorting work?
   - Biomes: does clicking a biome open its detail page? Does "← All biomes" go back?
   - Cards: does clicking a card show its description?
4. **Review the stubs** in section 5 and rewrite them if they're graded.
5. If something breaks, copy the error text and bring it back to Claude.

### Ideas for later (optional)

- **Save the journal** so it survives a refresh, using browser storage or a file or database.
- **Use `IJournalEntry`** for player-written notes on each discovered creature.
- **Hide undiscovered creatures** on the Search and Biomes pages (show "???" until found), so it plays more like a real game bestiary.
- **Add creature art** to the cards.
- **Add creatures** through a form page. The old console menu had an "Add Creature" option.

---

## 7. Quick vocabulary (Blazor ↔ Unity)

| Blazor | Closest Unity idea |
|---|---|
| Component (`.razor` file) | Prefab |
| `[Parameter]` | Public field set in the Inspector |
| `@onclick="Method"` | Button OnClick event |
| `async` handler with `await` | Coroutine with `yield` |
| `@inject` service | A manager singleton that scripts look up |
| Layout (`MainLayout.razor`) | A persistent HUD around the loaded scene |
| Page route (`@page "/explore"`) | Loading a scene |
