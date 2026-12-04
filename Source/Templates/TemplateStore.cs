using System;
using System.Collections.Generic;

namespace ColonyDefaults.Templates;

public sealed class TemplateStore<T> where T : SavedTemplate
{
    private readonly Func<List<T>> list;

    public TemplateStore(Func<List<T>> list)
    {
        this.list = list;
    }

    public List<T> All => list();

    public void Put(T template)
    {
        List<T> all = All;
        int index = all.FindIndex(existing => existing.SameSlot(template));
        if (index >= 0)
        {
            all[index] = template;
        }
        else
        {
            all.Add(template);
        }

        SavedTemplate.Revision++;
        ColonyDefaultsMod.Save();
    }

    public bool Remove(SavedTemplate template)
    {
        if (template is not T typed || !All.Remove(typed))
        {
            return false;
        }

        SavedTemplate.Revision++;
        ColonyDefaultsMod.Save();
        return true;
    }
}
