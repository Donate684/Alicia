using Alicia.Server.Data;

namespace Alicia.Server.Game;

public static class FactoryProduction
{
    public static int Room(Dictionary<string, int> buffer, string item, TableAssetsLoader tables)
    {
        if (!tables.FactoryItemStorage.TryGetValue(item, out var def) ||
            (!buffer.ContainsKey(item) && buffer.Count >= tables.FactoryConstants.MachineCrafterBufferSlotCount)) return 0;
        int limit = def.BuildingBufferStackLimit == -1 ? int.MaxValue : def.BuildingBufferStackLimit;
        return Math.Max(0, limit - buffer.GetValueOrDefault(item));
    }

    public static bool Advance(SavedFactoryMachine state, string template, TableAssetsLoader tables, long frames,
        Action<string, long>? record = null)
    {
        if (frames <= 0 || !tables.FactoryMachines.TryGetValue(template, out var machine) || machine.Speed <= 0)
            return false;
        long work = Math.Min(frames, long.MaxValue / machine.Speed) * machine.Speed;
        bool changed = CancelCycleWithoutInputs(state, template, tables);
        while (work > 0)
        {
            FactoryRecipeDef? recipe = null;
            long capacity = 0;
            foreach (var id in machine.CraftList)
            {
                if (state.Progress > 0 && state.FormulaId != id) continue;
                if (!tables.FactoryRecipes.TryGetValue(id, out var candidate) || candidate.MachineId != template ||
                    candidate.TotalProgress <= 0 || state.Progress >= candidate.TotalProgress) continue;
                capacity = CyclesAvailable(candidate, machine, state, tables);
                if (capacity <= 0) continue;
                recipe = candidate;
                break;
            }
            if (recipe == null) break;
            long available = Math.Min(work, capacity * recipe.TotalProgress - state.Progress);
            long progress = state.Progress + available;
            int cycles = (int)(progress / recipe.TotalProgress);
            state.FormulaId = recipe.Id;
            state.Progress = progress % recipe.TotalProgress;
            work -= available;
            changed = true;
            if (cycles == 0) break;

            Apply(recipe.Ingredients, 41, -cycles);
            Apply(recipe.Outcomes, 51, cycles);
            state.LastFormulaId = recipe.Id;
        }
        return changed;

        void Apply(List<FactoryRecipeGroup> groups, int first, int cycles)
        {
            for (int i = 0; i < groups.Count; i++)
            {
                if (!state.Buffers.TryGetValue(first + i, out var buffer)) state.Buffers[first + i] = buffer = [];
                foreach (var item in groups[i].Group)
                {
                    int count = checked(buffer.GetValueOrDefault(item.Id) + (int)item.Count * cycles);
                    if (count == 0) buffer.Remove(item.Id);
                    else buffer[item.Id] = count;
                    record?.Invoke(item.Id, (long)item.Count * cycles);
                }
            }
        }
    }

    public static long FramesToNextCycle(SavedFactoryMachine state, string template, TableAssetsLoader tables)
    {
        if (!tables.FactoryMachines.TryGetValue(template, out var machine) || machine.Speed <= 0)
            return long.MaxValue;
        long progress = ValidProgress(state, template, machine, tables);
        foreach (var id in machine.CraftList)
        {
            if (progress > 0 && state.FormulaId != id) continue;
            if (!tables.FactoryRecipes.TryGetValue(id, out var candidate) || candidate.MachineId != template ||
                candidate.TotalProgress <= 0) continue;
            if (CyclesAvailable(candidate, machine, state, tables) <= 0) continue;
            long remaining = candidate.TotalProgress - progress;
            return (remaining + machine.Speed - 1) / machine.Speed;
        }
        return long.MaxValue;
    }

    public static (string Formula, bool Blocked, long Progress) Describe(SavedFactoryMachine? state, string template, TableAssetsLoader tables)
    {
        if (state == null) return ("", false, 0);
        var machine = tables.FactoryMachines[template];
        long progress = ValidProgress(state, template, machine, tables);
        foreach (string id in machine.CraftList)
        {
            if (progress > 0 && state.FormulaId != id) continue;
            if (!tables.FactoryRecipes.TryGetValue(id, out var recipe) || recipe.MachineId != template ||
                recipe.TotalProgress <= 0) continue;
            if (CyclesAvailable(recipe, machine, state, tables) > 0) return (id, false, progress);
            if (CyclesAvailable(recipe, machine, state, tables, inputsOnly: true) > 0) return (id, true, progress);
        }
        return ("", false, 0);
    }

    public static bool CancelCycleWithoutInputs(SavedFactoryMachine state, string template, TableAssetsLoader tables)
    {
        if (state.Progress == 0 || !tables.FactoryMachines.TryGetValue(template, out var machine) ||
            ValidProgress(state, template, machine, tables) > 0) return false;
        state.Progress = 0;
        state.FormulaId = "";
        return true;
    }

    private static long ValidProgress(SavedFactoryMachine state, string template, FactoryMachineDef machine,
        TableAssetsLoader tables) =>
        state.Progress > 0 && machine.CraftList.Contains(state.FormulaId) &&
        tables.FactoryRecipes.TryGetValue(state.FormulaId, out var recipe) && recipe.MachineId == template &&
        state.Progress < recipe.TotalProgress && CyclesAvailable(recipe, machine, state, tables, inputsOnly: true) > 0
            ? state.Progress : 0;

    private static long CyclesAvailable(FactoryRecipeDef recipe, FactoryMachineDef machine,
        SavedFactoryMachine state, TableAssetsLoader tables, bool inputsOnly = false)
    {
        long limit = int.MaxValue;
        if (!Check(recipe.Ingredients, machine.IngredientBufferBinding, 41, true) ||
            (!inputsOnly && !Check(recipe.Outcomes, machine.OutcomeBufferBinding, 51, false))) return 0;
        return limit;

        bool Check(List<FactoryRecipeGroup> groups, List<FactoryBufferBinding> bindings, int first, bool input)
        {
            if (groups.Count == 0 || groups.Count > bindings.Count) return false;
            for (int i = 0; i < groups.Count; i++)
            {
                var group = groups[i].Group;
                if (bindings[i].BindingPortIndices.Count == 0 || group.Count == 0) return false;
                var buffer = state.Buffers.GetValueOrDefault(first + i) ?? [];
                if (!input && buffer.Keys.Union(group.Select(x => x.Id)).Count() > tables.FactoryConstants.MachineCrafterBufferSlotCount) return false;
                foreach (var items in group.GroupBy(x => x.Id))
                {
                    long cost = items.Sum(x => (long)x.Count);
                    if (cost <= 0 || cost > int.MaxValue) return false;
                    int quantity = input ? buffer.GetValueOrDefault(items.Key) : Room(buffer, items.Key, tables);
                    limit = Math.Min(limit, quantity / cost);
                }
            }
            return limit > 0;
        }
    }
}
