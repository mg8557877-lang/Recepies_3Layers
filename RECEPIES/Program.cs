using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace RECEPIES
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            GetMenusWithRecipesByHours(2);
        }

        // פונקציה השולפת נתונים עם תנאי (Where) ועם נתונים קשורים (Include)
        static void GetMenusWithRecipesByHours(int minHours)
        {
            using (var context = new RecipesContext())
            {
                var filteredMenus = context.Menus
                    .Include(m => m.Kitchen)           // טעינת נתונים קשורים: טבלת מטבחים (JOIN)
                    .Include(m => m.Specific_Recipes)  // טעינת נתונים קשורים: טבלת מתכונים (JOIN)
                    .Where(m => m.EstimatedHours >= minHours) // תנאי סינון
                    .ToList();

                foreach (var menu in filteredMenus)
                {
                    Console.WriteLine($"תפריט: {menu.Name} | מטבח: {menu.Kitchen?.Name} | שעות הכנה: {menu.EstimatedHours} | מנות: {menu.ServingsCount}");
                    foreach (var recipe in menu.Specific_Recipes)
                    {
                        Console.WriteLine($"   - מתכון: {recipe.Name}");
                    }
                    Console.WriteLine("--------------------------------------------------");
                }
            }
        }
    }
}