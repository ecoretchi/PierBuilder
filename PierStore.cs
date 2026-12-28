using System.Collections.Generic;
using UnityEngine;
namespace PierBuilder
{
    internal sealed class PierStore
    {
        readonly List<Pier> objects=new List<Pier>();
        readonly Dictionary<int,Structure> views=new Dictionary<int,Structure>();
        int nextId=1;
        internal IEnumerable<Pier> Items=>objects;
        internal Structure View(Pier p)=>views[p.Id];
        internal Pier Last=>objects.Count==0?null:objects[objects.Count-1];
        internal Pier Pick(Ray ray)=>Picking.Nearest(objects,ray.origin,ray.direction);
        internal void Visible(Pier item,bool visible)=>views[item.Id].Visible(visible);
        internal Pier Commit(Pier original,Plan plan,Style style,Structure view){
            var item=new Pier(original?.Id??nextId++,plan,style);
            if(original==null)objects.Add(item);
            else{
                objects[objects.IndexOf(original)]=item;
                views[original.Id].Dispose();
            }
            views[item.Id]=view;
            return item;
        }
        internal void Remove(Pier item){
            if(item==null||!objects.Remove(item))return;
            views[item.Id].Dispose();views.Remove(item.Id);
        }
        internal void Clear(){
            foreach(var view in views.Values)view.Dispose();
            views.Clear();objects.Clear();nextId=1;
        }
    }
}
