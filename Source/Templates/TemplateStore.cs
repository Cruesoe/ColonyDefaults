using System;
using System.Collections.Generic;

namespace ColonyDefaults;

// Named templates of one kind, kept in the mod settings.
public sealed class TemplateStore<T> where T : SavedTemplate
{
    private readonly Func<List<T>> list;

    public TemplateStore(Func<List<T>> list)
    {
        this.list = list;
    }

    public List<T> All => list();

    public T? Named(string name)
    {
        List<T> all = All;
        for (int i = 0; i < all.Count; i++)
        {
            if (all[i].name == name)
            {
                return all[i];
            }
        }

        return null;
    }

    public void Put(T template)
    {
        T? existing = Named(template.name);
        if (existing != null)
        {
            All[All.IndexOf(existing)] = template;
        }
        else
        {
            All.Add(template);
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
