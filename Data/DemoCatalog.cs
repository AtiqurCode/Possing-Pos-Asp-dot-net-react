using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Possing.Data;

/// <summary>
/// Demo shop catalog. The migration inserts anything that is not already there,
/// matched by category name, subcategory name, and product SKU.
/// </summary>
public static class DemoCatalog
{
    private const string Stamp = "2026-11-29 00:00:00+00";

    private readonly record struct CategorySeed(string Name);

    private readonly record struct SubCategorySeed(string Category, string Name);

    private readonly record struct ProductSeed(
        string Category,
        string SubCategory,
        string Sku,
        int Sequence,
        string Name,
        string Description,
        decimal Price,
        int Quantity,
        int MinStock);

    private static readonly CategorySeed[] Categories =
    [
        new("Beverages"),
        new("Snacks"),
        new("Groceries"),
        new("Dairy"),
        new("Household"),
        new("Bakery"),
    ];

    private static readonly SubCategorySeed[] SubCategories =
    [
        new("Beverages", "Soft Drinks"),
        new("Beverages", "Tea & Coffee"),
        new("Beverages", "Juice"),
        new("Snacks", "Chips"),
        new("Snacks", "Noodles"),
        new("Groceries", "Rice & Lentils"),
        new("Groceries", "Oil & Spices"),
        new("Dairy", "Milk"),
        new("Dairy", "Butter"),
        new("Household", "Cleaning"),
        new("Household", "Personal Care"),
        new("Bakery", "Bread"),
        new("Bakery", "Biscuits"),
    ];

    // Original four are included so a brand new database gets them from this
    // migration. Inserts skip any SKU or sequence that is already present.
    private static readonly ProductSeed[] Products =
    [
        new("Beverages", "Soft Drinks", "SKU-COLA-001", 1001, "Cola 500ml", "Chilled cola bottle", 40m, 50, 10),
        new("Beverages", "Soft Drinks", "SKU-WATER-001", 1002, "Mineral Water 500ml", "Purified drinking water", 20m, 8, 15),
        new("Beverages", "Tea & Coffee", "SKU-TEA-001", 1003, "Masala Tea", "Hot masala tea cup", 25m, 100, 20),
        new("Snacks", "Chips", "SKU-CHIPS-001", 1004, "Potato Chips", "Salted potato chips pack", 30m, 3, 10),
        new("Beverages", "Soft Drinks", "SKU-DEMO-2001", 2001, "Lemon Soda 250ml", "Chilled lemon soda can", 25m, 40, 10),
        new("Beverages", "Soft Drinks", "SKU-DEMO-2002", 2002, "Energy Drink 250ml", "Canned energy drink", 80m, 2, 12),
        new("Beverages", "Soft Drinks", "SKU-DEMO-2003", 2003, "Orange Juice 1L", "No-pulp orange juice", 140m, 18, 6),
        new("Beverages", "Tea & Coffee", "SKU-DEMO-2004", 2004, "Black Coffee", "Hot black coffee cup", 35m, 60, 10),
        new("Beverages", "Tea & Coffee", "SKU-DEMO-2005", 2005, "Green Tea 10 bags", "Plain green tea bags", 90m, 22, 8),
        new("Beverages", "Juice", "SKU-DEMO-2006", 2006, "Mango Juice 250ml", "Mango juice pack", 30m, 36, 10),
        new("Beverages", "Juice", "SKU-DEMO-2007", 2007, "Apple Juice 1L", "Clear apple juice", 160m, 7, 8),
        new("Snacks", "Chips", "SKU-DEMO-2008", 2008, "Masala Chips", "Spiced potato chips pack", 35m, 28, 10),
        new("Snacks", "Chips", "SKU-DEMO-2009", 2009, "Nacho Cheese", "Cheese flavoured nachos", 45m, 15, 8),
        new("Snacks", "Noodles", "SKU-DEMO-2010", 2010, "Instant Noodles", "Single pack instant noodles", 20m, 80, 20),
        new("Snacks", "Noodles", "SKU-DEMO-2011", 2011, "Cup Noodles", "Ready cup noodles", 45m, 5, 12),
        new("Groceries", "Rice & Lentils", "SKU-DEMO-2012", 2012, "Miniket Rice 5kg", "Steam miniket rice bag", 420m, 16, 4),
        new("Groceries", "Rice & Lentils", "SKU-DEMO-2013", 2013, "Basmati Rice 1kg", "Long grain basmati", 180m, 12, 4),
        new("Groceries", "Rice & Lentils", "SKU-DEMO-2014", 2014, "Red Lentils 1kg", "Masoor dal", 150m, 3, 8),
        new("Groceries", "Oil & Spices", "SKU-DEMO-2015", 2015, "Soybean Oil 2L", "Cooking soybean oil", 360m, 10, 3),
        new("Groceries", "Oil & Spices", "SKU-DEMO-2016", 2016, "Mustard Oil 500ml", "Cold pressed mustard oil", 210m, 9, 4),
        new("Groceries", "Oil & Spices", "SKU-DEMO-2017", 2017, "Turmeric Powder 100g", "Ground turmeric", 55m, 24, 8),
        new("Groceries", "Oil & Spices", "SKU-DEMO-2018", 2018, "Chili Powder 100g", "Dried red chili powder", 60m, 0, 8),
        new("Dairy", "Milk", "SKU-DEMO-2019", 2019, "Fresh Milk 1L", "Pasteurised full cream milk", 90m, 20, 6),
        new("Dairy", "Milk", "SKU-DEMO-2020", 2020, "Sweet Yogurt 100g", "Set yogurt cup", 35m, 30, 10),
        new("Dairy", "Butter", "SKU-DEMO-2021", 2021, "Salted Butter 200g", "Salted dairy butter", 180m, 6, 4),
        new("Dairy", "Butter", "SKU-DEMO-2022", 2022, "Cheese Slice 10pc", "Processed cheese slices", 160m, 4, 6),
        new("Household", "Cleaning", "SKU-DEMO-2023", 2023, "Dishwash Liquid 500ml", "Lemon dishwash liquid", 95m, 14, 5),
        new("Household", "Cleaning", "SKU-DEMO-2024", 2024, "Laundry Bar", "Detergent laundry bar", 30m, 40, 10),
        new("Household", "Personal Care", "SKU-DEMO-2025", 2025, "Bath Soap", "Neem bath soap bar", 40m, 25, 8),
        new("Household", "Personal Care", "SKU-DEMO-2026", 2026, "Toothpaste 100g", "Fluoride toothpaste", 85m, 1, 6),
        new("Bakery", "Bread", "SKU-DEMO-2027", 2027, "White Bread", "Sliced white loaf", 55m, 12, 4),
        new("Bakery", "Bread", "SKU-DEMO-2028", 2028, "Paratha 5pc", "Frozen plain paratha", 70m, 8, 4),
        new("Bakery", "Biscuits", "SKU-DEMO-2029", 2029, "Digestive Biscuits", "Wheat digestive pack", 50m, 18, 6),
        new("Bakery", "Biscuits", "SKU-DEMO-2030", 2030, "Cream Biscuits", "Vanilla cream sandwich biscuits", 40m, 11, 6),
    ];

    private static readonly string[] RemovableCategories = ["Groceries", "Dairy", "Household", "Bakery"];

    private static readonly SubCategorySeed[] RemovableSubCategories =
    [
        new("Beverages", "Juice"),
        new("Snacks", "Noodles"),
        new("Groceries", "Rice & Lentils"),
        new("Groceries", "Oil & Spices"),
        new("Dairy", "Milk"),
        new("Dairy", "Butter"),
        new("Household", "Cleaning"),
        new("Household", "Personal Care"),
        new("Bakery", "Bread"),
        new("Bakery", "Biscuits"),
    ];

    public static void Apply(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(BuildUpSql());

    public static void Remove(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql(BuildDownSql());

    public static string BuildUpSql()
    {
        var sql = new StringBuilder();

        foreach (var category in Categories)
        {
            sql.AppendLine($"""
                INSERT INTO "Categories" ("Id", "Name", "CreatedAt")
                SELECT gen_random_uuid(), '{Sql(category.Name)}', TIMESTAMPTZ '{Stamp}'
                WHERE NOT EXISTS (
                    SELECT 1 FROM "Categories" WHERE "Name" = '{Sql(category.Name)}'
                );
                """);
        }

        foreach (var sub in SubCategories)
        {
            sql.AppendLine($"""
                INSERT INTO "SubCategories" ("Id", "CategoryId", "Name", "CreatedAt")
                SELECT gen_random_uuid(), c."Id", '{Sql(sub.Name)}', TIMESTAMPTZ '{Stamp}'
                FROM (
                    SELECT "Id" FROM "Categories"
                    WHERE "Name" = '{Sql(sub.Category)}'
                    ORDER BY "CreatedAt"
                    LIMIT 1
                ) c
                WHERE NOT EXISTS (
                    SELECT 1 FROM "SubCategories" s
                    WHERE s."CategoryId" = c."Id" AND s."Name" = '{Sql(sub.Name)}'
                );
                """);
        }

        foreach (var product in Products)
        {
            var price = product.Price.ToString("0.00", CultureInfo.InvariantCulture);
            sql.AppendLine($"""
                INSERT INTO "Products" (
                    "Id", "Sku", "SequenceNumber", "Name", "Description", "Price", "Quantity",
                    "MinStockLevel", "ImagePath", "SubCategoryId", "IsActive", "CreatedAt", "UpdatedAt")
                SELECT
                    gen_random_uuid(),
                    '{Sql(product.Sku)}',
                    {product.Sequence},
                    '{Sql(product.Name)}',
                    '{Sql(product.Description)}',
                    {price},
                    {product.Quantity},
                    {product.MinStock},
                    NULL,
                    s."Id",
                    TRUE,
                    TIMESTAMPTZ '{Stamp}',
                    TIMESTAMPTZ '{Stamp}'
                FROM "SubCategories" s
                JOIN "Categories" c ON c."Id" = s."CategoryId"
                WHERE c."Name" = '{Sql(product.Category)}'
                  AND s."Name" = '{Sql(product.SubCategory)}'
                  AND NOT EXISTS (SELECT 1 FROM "Products" WHERE "Sku" = '{Sql(product.Sku)}')
                  AND NOT EXISTS (SELECT 1 FROM "Products" WHERE "SequenceNumber" = {product.Sequence})
                LIMIT 1;
                """);
        }

        return sql.ToString();
    }

    public static string BuildDownSql()
    {
        var sql = new StringBuilder();
        sql.AppendLine("""DELETE FROM "Products" WHERE "Sku" LIKE 'SKU-DEMO-%';""");

        var pairs = string.Join(", ", RemovableSubCategories.Select(s => $"('{Sql(s.Category)}', '{Sql(s.Name)}')"));
        sql.AppendLine($"""
            DELETE FROM "SubCategories" s
            USING "Categories" c
            WHERE s."CategoryId" = c."Id"
              AND (c."Name", s."Name") IN ({pairs})
              AND NOT EXISTS (SELECT 1 FROM "Products" p WHERE p."SubCategoryId" = s."Id");
            """);

        var names = string.Join(", ", RemovableCategories.Select(name => $"'{Sql(name)}'"));
        sql.AppendLine($"""
            DELETE FROM "Categories" c
            WHERE c."Name" IN ({names})
              AND NOT EXISTS (SELECT 1 FROM "SubCategories" s WHERE s."CategoryId" = c."Id");
            """);

        return sql.ToString();
    }

    private static string Sql(string value) => value.Replace("'", "''", StringComparison.Ordinal);
}
