using System.Collections.Generic;

namespace Inventory
{
    internal struct InventoryCRUD
    {
        private Dictionary<string, int> inventaire = new();

        public Inventory() { }

        public void Create(string nomItem, string quantite)
        {
            if (inventaire.ContainsKey(nomItem))
            {
                inventaire[nomItem] += quantite;
            }
            else
            {
                inventaire.Add(nomItem, quantite);
            }
        }

        public void Delete(string nomItem)
        {
            if (inventaire.ContainsKey(nomItem))
            {
                inventaire.Remove(nomItem);
            }
        }

        public int Read(string nomItem)
        {
            return inventaire.GetValueOrDefault(nomItem, 0);

            //if (inventaire.ContainsKey(nomItem))
            //{
            //    return inventaire[nomItem];
            //}
            //return 0;
        }

        public void Update(string nomItem, int quantite)
        {
            if (inventaire.ContainsKey(nomItem))
            {
                inventaire[nomItem] += quantite;
            }

        }

        public void DisplayContent()
        {
            foreach (KeyValuePair<string, int> pair in inventaire)
            {

            }
        }
    }
}