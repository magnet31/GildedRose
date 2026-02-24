using System;
using System.Collections.Generic;

namespace GildedRoseKata;

public static class GildedRose
{

    public static void UpdateQuality(IList<Item> items)
    {
        for (var i = 0; i < items.Count; i++)
        {
            switch (items[i].Name)
            {
                case "Aged Brie": UpdateQualityForAgedBries(items[i]); break;
                case "Backstage passes to a TAFKAL80ETC concert": UpdateQualityForBackStagePasses(items[i]); break;
                case "Sulfuras, Hand of Ragnaros": break;
                default:
                    UpdateQualityDefault(items[i]);
                    break;
            }
        }
    }

    private static void UpdateQualityForAgedBries(Item item)
    {
        if (item.Quality < 50)
            item.Quality += 1;

        item.SellIn -= 1;

        if (item.SellIn < 0 && item.Quality < 50)
            item.Quality += 1;
    }

    private static void UpdateQualityForBackStagePasses(Item item)
    {
        if (item.Quality < 50)
        {
            item.Quality += 1;

            if (item.SellIn < 11 && item.Quality < 50)
                item.Quality += 1;

            if (item.SellIn < 6 && item.Quality < 50)
                item.Quality += 1;
        }

        item.SellIn -= 1;

        if (item.SellIn < 0)
            item.Quality = 0;
    }

    private static void UpdateQualityDefault(Item item)
    {
        if (item.Quality > 0)
            item.Quality -= 1;

        item.SellIn -= 1;

        if (item.SellIn < 0 && item.Quality > 0)
            item.Quality -= 1;
    }


    private static void UpdateQualityBeforeRefacto(IList<Item> items, int i)
    {
        if (items[i].Name != "Aged Brie" && items[i].Name != "Backstage passes to a TAFKAL80ETC concert")
        {
            if (items[i].Quality > 0)
            {
                if (items[i].Name != "Sulfuras, Hand of Ragnaros")
                {
                    items[i].Quality = items[i].Quality - 1;
                }
            }
        }
        else
        {
            if (items[i].Quality < 50)
            {
                items[i].Quality = items[i].Quality + 1;

                if (items[i].Name == "Backstage passes to a TAFKAL80ETC concert")
                {
                    if (items[i].SellIn < 11)
                    {
                        if (items[i].Quality < 50)
                        {
                            items[i].Quality = items[i].Quality + 1;
                        }
                    }

                    if (items[i].SellIn < 6)
                    {
                        if (items[i].Quality < 50)
                        {
                            items[i].Quality = items[i].Quality + 1;
                        }
                    }
                }
            }
        }

        if (items[i].Name != "Sulfuras, Hand of Ragnaros")
        {
            items[i].SellIn = items[i].SellIn - 1;
        }

        if (items[i].SellIn < 0)
        {
            if (items[i].Name != "Aged Brie")
            {
                if (items[i].Name != "Backstage passes to a TAFKAL80ETC concert")
                {
                    if (items[i].Quality > 0)
                    {
                        if (items[i].Name != "Sulfuras, Hand of Ragnaros")
                        {
                            items[i].Quality = items[i].Quality - 1;
                        }
                    }
                }
                else
                {
                    items[i].Quality = items[i].Quality - items[i].Quality;
                }
            }
            else
            {
                if (items[i].Quality < 50)
                {
                    items[i].Quality = items[i].Quality + 1;
                }
            }
        }
    }
}