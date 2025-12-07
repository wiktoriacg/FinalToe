using System.Collections.Generic;

namespace FinalProject.Items
{
    public class GiftInventory
    {
        public List<Gift> Gifts = new List<Gift>();

        public void AddGift(Gift gift)
        {
            Gifts.Add(gift);
        }

        public Gift RemoveGift(int index)
        {
            if (index < 0 || index >= Gifts.Count) return null;

            var g = Gifts[index];
            Gifts.RemoveAt(index);
            return g;
        }
    }
}
